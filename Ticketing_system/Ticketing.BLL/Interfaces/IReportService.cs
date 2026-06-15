using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface IReportService
    {
        DashboardReport GetDashboard();
        List<RecentBooking> GetRecentBookings(int top);
    }
}
