using System.Collections.Generic;
using Ticketing.BLL.Interfaces;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reports;

        public ReportService(IReportRepository reports)
        {
            _reports = reports;
        }

        public DashboardReport GetDashboard()
        {
            return _reports.GetDashboard();
        }

        public List<RecentBooking> GetRecentBookings(int top)
        {
            if (top <= 0) top = 5;
            return _reports.GetRecentBookings(top);
        }
    }
}
