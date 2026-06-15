using System.Windows.Forms;

namespace Ticketing_system
{
    // Wires the customer header's Browse / My Bookings labels to a navigation request
    // that cascades back to CustomerDashboardForm through stacked modal child forms.
    internal static class HeaderNav
    {
        public static void Wire(Form owner, Label browse, Label myBookings)
        {
            if (browse != null)
            {
                browse.Cursor = Cursors.Hand;
                browse.Click += (s, e) =>
                {
                    AppSession.NavigationRequest = NavTarget.Browse;
                    owner.Close();
                };
            }

            if (myBookings != null)
            {
                myBookings.Cursor = Cursors.Hand;
                myBookings.Click += (s, e) =>
                {
                    AppSession.NavigationRequest = NavTarget.MyBookings;
                    owner.Close();
                };
            }
        }

        // Call after any ShowDialog() returns. If a nav request is pending, this form
        // closes too so the request keeps bubbling up to the dashboard.
        public static void PropagateIfRequested(Form owner)
        {
            if (AppSession.NavigationRequest != NavTarget.None)
                owner.Close();
        }
    }
}
