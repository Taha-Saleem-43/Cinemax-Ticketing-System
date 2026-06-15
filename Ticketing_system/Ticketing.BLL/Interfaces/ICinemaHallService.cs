using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface ICinemaHallService
    {
        List<CinemaHall> GetAll();
        CinemaHall GetById(int hallId);
        int CreateHall(string name, int numberOfRows, int seatsPerRow,
                       string vipRowsDefinition, string features);
        void UpdateHall(int hallId, string name, int numberOfRows, int seatsPerRow,
                        string vipRowsDefinition, string features);
        List<Seat> GetSeats(int hallId);
        void Delete(int hallId);
    }
}
