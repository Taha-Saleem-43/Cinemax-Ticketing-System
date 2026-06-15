using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface IReportRepository
    {
        DashboardReport GetDashboard();
        List<RecentBooking> GetRecentBookings(int top);
    }
}
