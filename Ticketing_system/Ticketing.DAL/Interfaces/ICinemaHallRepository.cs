using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface ICinemaHallRepository
    {
        List<CinemaHall> GetAll();
        CinemaHall GetById(int hallId);
        int Insert(CinemaHall hall);
        void Update(CinemaHall hall);
        void InsertSeats(List<Seat> seats);
        void DeleteSeats(int hallId);
        List<Seat> GetSeatsByHall(int hallId);
        List<Seat> GetSeatsByIds(List<int> seatIds);
        int CountShowtimes(int hallId);
        void Delete(int hallId);
    }
}
