using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Ticketing.BLL.Interfaces;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class CinemaHallService : ICinemaHallService
    {
        private readonly ICinemaHallRepository _halls;

        public CinemaHallService(ICinemaHallRepository halls)
        {
            _halls = halls;
        }

        public List<CinemaHall> GetAll()
        {
            return _halls.GetAll();
        }

        public CinemaHall GetById(int hallId)
        {
            return _halls.GetById(hallId);
        }

        public List<Seat> GetSeats(int hallId)
        {
            return _halls.GetSeatsByHall(hallId);
        }

        public int CreateHall(string name, int numberOfRows, int seatsPerRow,
                              string vipRowsDefinition, string features)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessException("Hall name is required.");
            if (numberOfRows <= 0 || numberOfRows > 26)
                throw new BusinessException("Number of rows must be between 1 and 26.");
            if (seatsPerRow <= 0 || seatsPerRow > 50)
                throw new BusinessException("Seats per row must be between 1 and 50.");

            var hall = new CinemaHall
            {
                Name = name.Trim(),
                NumberOfRows = numberOfRows,
                SeatsPerRow = seatsPerRow,
                VipRowsDefinition = vipRowsDefinition,
                Features = features
            };
            int hallId = _halls.Insert(hall);

            var vipRows = ParseVipRows(vipRowsDefinition, numberOfRows);
            var seats = new List<Seat>();
            for (int row = 0; row < numberOfRows; row++)
            {
                string rowLabel = ((char)('A' + row)).ToString();
                bool isVip = vipRows.Contains(row);
                for (int n = 1; n <= seatsPerRow; n++)
                {
                    seats.Add(new Seat
                    {
                        HallId = hallId,
                        RowLabel = rowLabel,
                        SeatNumber = n,
                        SeatType = isVip ? "VIP" : "Standard"
                    });
                }
            }
            _halls.InsertSeats(seats);
            return hallId;
        }

        public void UpdateHall(int hallId, string name, int numberOfRows, int seatsPerRow,
                               string vipRowsDefinition, string features)
        {
            if (hallId <= 0)
                throw new BusinessException("Invalid hall selected.");
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessException("Hall name is required.");
            if (numberOfRows <= 0 || numberOfRows > 26)
                throw new BusinessException("Number of rows must be between 1 and 26.");
            if (seatsPerRow <= 0 || seatsPerRow > 50)
                throw new BusinessException("Seats per row must be between 1 and 50.");

            var current = _halls.GetById(hallId);
            if (current == null)
                throw new BusinessException("The selected hall no longer exists.");

            bool dimensionsChanged = current.NumberOfRows != numberOfRows
                                  || current.SeatsPerRow != seatsPerRow;

            if (dimensionsChanged && _halls.CountShowtimes(hallId) > 0)
                throw new BusinessException(
                    "Cannot change rows or seats-per-row: this hall already has scheduled showtimes. " +
                    "Remove the showtimes first, or edit only the name / VIP rows / features.");

            var hall = new CinemaHall
            {
                HallId = hallId,
                Name = name.Trim(),
                NumberOfRows = numberOfRows,
                SeatsPerRow = seatsPerRow,
                VipRowsDefinition = vipRowsDefinition,
                Features = features
            };
            _halls.Update(hall);

            // Always rebuild the seat map so VIP-row changes apply consistently.
            _halls.DeleteSeats(hallId);
            var vipRows = ParseVipRows(vipRowsDefinition, numberOfRows);
            var seats = new List<Seat>();
            for (int row = 0; row < numberOfRows; row++)
            {
                string rowLabel = ((char)('A' + row)).ToString();
                bool isVip = vipRows.Contains(row);
                for (int n = 1; n <= seatsPerRow; n++)
                {
                    seats.Add(new Seat
                    {
                        HallId = hallId,
                        RowLabel = rowLabel,
                        SeatNumber = n,
                        SeatType = isVip ? "VIP" : "Standard"
                    });
                }
            }
            _halls.InsertSeats(seats);
        }

        public void Delete(int hallId)
        {
            if (hallId <= 0)
                throw new BusinessException("Invalid hall selected.");
            if (_halls.CountShowtimes(hallId) > 0)
                throw new BusinessException(
                    "Cannot delete this hall: it has scheduled showtimes. Remove them first.");
            _halls.Delete(hallId);
        }

        /// <summary>
        /// Parses a VIP-rows definition into a set of 0-based row indices.
        /// Supports: "First N rows", "Last N rows", "Row A-D", "Row A".
        /// </summary>
        private static HashSet<int> ParseVipRows(string definition, int numberOfRows)
        {
            var result = new HashSet<int>();
            if (string.IsNullOrWhiteSpace(definition)) return result;
            string d = definition.Trim();

            var first = Regex.Match(d, @"first\s+(\d+)", RegexOptions.IgnoreCase);
            if (first.Success)
            {
                int n = Math.Min(int.Parse(first.Groups[1].Value), numberOfRows);
                for (int i = 0; i < n; i++) result.Add(i);
                return result;
            }

            var last = Regex.Match(d, @"last\s+(\d+)", RegexOptions.IgnoreCase);
            if (last.Success)
            {
                int n = Math.Min(int.Parse(last.Groups[1].Value), numberOfRows);
                for (int i = numberOfRows - n; i < numberOfRows; i++)
                    if (i >= 0) result.Add(i);
                return result;
            }

            var range = Regex.Match(d, @"row\s+([A-Za-z])\s*-\s*([A-Za-z])", RegexOptions.IgnoreCase);
            if (range.Success)
            {
                int start = char.ToUpper(range.Groups[1].Value[0]) - 'A';
                int end = char.ToUpper(range.Groups[2].Value[0]) - 'A';
                for (int i = start; i <= end && i < numberOfRows; i++)
                    if (i >= 0) result.Add(i);
                return result;
            }

            var single = Regex.Match(d, @"row\s+([A-Za-z])", RegexOptions.IgnoreCase);
            if (single.Success)
            {
                int i = char.ToUpper(single.Groups[1].Value[0]) - 'A';
                if (i >= 0 && i < numberOfRows) result.Add(i);
            }
            return result;
        }
    }
}
