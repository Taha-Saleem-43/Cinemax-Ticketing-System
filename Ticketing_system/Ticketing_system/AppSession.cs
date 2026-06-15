using System;
using Ticketing.Entities;

namespace Ticketing_system
{
    public enum NavTarget { None, Browse, MyBookings }

    /// <summary>Holds the currently signed-in user for the lifetime of the app session.</summary>
    public static class AppSession
    {
        public static User CurrentUser { get; set; }

        // Set by a child form's header-nav click; checked by parent forms after ShowDialog
        // returns so a request from a deeply nested modal cascades back to the dashboard.
        public static NavTarget NavigationRequest;

        public static bool IsAuthenticated { get { return CurrentUser != null; } }

        public static bool IsAdmin
        {
            get
            {
                return CurrentUser != null &&
                       string.Equals(CurrentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static void Clear()
        {
            CurrentUser = null;
            NavigationRequest = NavTarget.None;
        }
    }
}
