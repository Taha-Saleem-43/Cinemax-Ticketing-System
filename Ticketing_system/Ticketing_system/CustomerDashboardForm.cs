using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class CustomerDashboardForm : Form
    {
        private const int PageSize = 5;

        private Panel[] _cards;
        private Panel[] _images;
        private Label[] _titles;
        private Label[] _genres;
        private Label[] _cardRatings;
        private readonly Movie[] _cardMovies = new Movie[5];
        private Movie _heroMovie;

        private List<Movie> _allMovies = new List<Movie>();
        private int _page;

        public CustomerDashboardForm()
        {
            InitializeComponent();

            _cards = new[] { panelMovie1, panelMovie2, panelMovie3, panelMovie4, panelMovie5 };
            _images = new[] { panelMovie1Image, panelMovie2Image, panelMovie3Image, panelMovie4Image, panelMovie5Image };
            _titles = new[] { lblMovie1Title, lblMovie2Title, lblMovie3Title, lblMovie4Title, lblMovie5Title };
            _genres = new[] { lblMovie1Genre, lblMovie2Genre, lblMovie3Genre, lblMovie4Genre, lblMovie5Genre };
            _cardRatings = new[] { lblMovie1Rating, lblMovie2Rating, lblMovie3Rating, lblMovie4Rating, lblMovie5Rating };

            for (int i = 0; i < _cards.Length; i++)
            {
                int idx = i;
                EventHandler open = (s, e) => OpenCard(idx);
                _cards[i].Click += open;
                _images[i].Click += open;
                _titles[i].Click += open;
                _genres[i].Click += open;
                _cards[i].Cursor = Cursors.Hand;
                _images[i].Cursor = Cursors.Hand;
            }

            btnFilterAllMovies.Click += (s, e) => LoadMovies(null, null);
            btnFilterNowPlaying.Click += (s, e) => LoadMovies("NowPlaying", null);
            btnFilterComingSoon.Click += (s, e) => LoadMovies("ComingSoon", null);
            btnFilterAction.Click += (s, e) => LoadMovies(null, "Action");
            btnFilterSciFi.Click += (s, e) => LoadMovies(null, "Sci-Fi");
            btnFilterDrama.Click += (s, e) => LoadMovies(null, "Drama");

            btnPrevPage.Click += (s, e) => { _page--; RenderPage(); };
            btnNextPage.Click += (s, e) => { _page++; RenderPage(); };

            lblNavMyBookings.Click += (s, e) => OpenBookings();
            lblNavMyBookings.Cursor = Cursors.Hand;
            btnBookNow.Click += (s, e) => { if (_heroMovie != null) OpenDetails(_heroMovie); };

            this.Load += (s, e) => LoadMovies(null, null);
        }

        private void LoadMovies(string status, string genre)
        {
            try
            {
                _allMovies = ServiceFactory.Movies().GetVisible(status, genre) ?? new List<Movie>();
                _page = 0;

                // Hero reflects the whole result set (not just the current page).
                _heroMovie = _allMovies.Find(m => m.IsFeatured);
                if (_heroMovie == null && _allMovies.Count > 0) _heroMovie = _allMovies[0];

                if (_allMovies.Count == 0) ShowEmptyState();
                else ShowHero(_heroMovie);

                RenderPage();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load movies. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_allMovies.Count / (double)PageSize));
            if (_page < 0) _page = 0;
            if (_page > totalPages - 1) _page = totalPages - 1;

            int start = _page * PageSize;
            for (int i = 0; i < _cards.Length; i++)
            {
                int srcIdx = start + i;
                if (srcIdx < _allMovies.Count)
                {
                    var m = _allMovies[srcIdx];
                    _cardMovies[i] = m;
                    _titles[i].Text = m.Title;
                    _genres[i].Text = FormatGenre(m);
                    _cardRatings[i].Text = m.Rating.HasValue ? "★ " + m.Rating.Value.ToString("0.0") : "NR";
                    SetPosterBackground(_images[i], m.PosterPath, ImageLayout.Zoom);
                    _cards[i].Visible = true;
                }
                else
                {
                    _cardMovies[i] = null;
                    SetPosterBackground(_images[i], null, ImageLayout.Zoom);
                    _cards[i].Visible = false;
                }
            }

            bool hasMovies = _allMovies.Count > 0;
            lblPageInfo.Visible = btnPrevPage.Visible = btnNextPage.Visible = hasMovies;
            lblPageInfo.Text = "Page " + (_page + 1) + " of " + totalPages;
            btnPrevPage.Enabled = _page > 0;
            btnNextPage.Enabled = _page < totalPages - 1;
        }

        private void ShowHero(Movie m)
        {
            btnBookNow.Enabled = true;
            lblHeroBadge.Text = m.Status == "ComingSoon" ? "COMING SOON" : "NOW PLAYING";
            lblHeroTitle1.Text = m.Title.ToUpper();
            lblHeroTitle2.Text = string.Empty;
            lblHeroDescription.Text = string.IsNullOrWhiteSpace(m.Synopsis)
                ? "No synopsis available for this title yet."
                : m.Synopsis;
            lblHeroRating.Text = m.Rating.HasValue ? "★ " + m.Rating.Value.ToString("0.0") + " Rating" : "Not rated";
        }

        private void ShowEmptyState()
        {
            _heroMovie = null;
            btnBookNow.Enabled = false;
            lblHeroBadge.Text = "NO RESULTS";
            lblHeroTitle1.Text = "NO MOVIES FOUND";
            lblHeroTitle2.Text = string.Empty;
            lblHeroDescription.Text = "There are no movies matching this filter. Try a different category.";
            lblHeroRating.Text = string.Empty;
        }

        private static void SetPosterBackground(Panel target, string posterPath, ImageLayout layout)
        {
            var previous = target.BackgroundImage;
            target.BackgroundImage = null;
            if (previous != null) previous.Dispose();

            var absolute = ServiceFactory.Posters().ResolveAbsolutePath(posterPath);
            if (absolute == null) return;

            try
            {
                using (var fs = new FileStream(absolute, FileMode.Open, FileAccess.Read))
                {
                    target.BackgroundImage = Image.FromStream(fs);
                    target.BackgroundImageLayout = layout;
                }
            }
            catch
            {
                // Corrupt or unreadable image — leave the placeholder background.
            }
        }

        private static string FormatGenre(Movie m)
        {
            string g = string.IsNullOrWhiteSpace(m.Genre) ? "" : m.Genre.ToUpper();
            if (m.DurationMinutes.HasValue)
            {
                int h = m.DurationMinutes.Value / 60, mm = m.DurationMinutes.Value % 60;
                string dur = h + "H " + mm + "M";
                return string.IsNullOrEmpty(g) ? dur : g + "  •  " + dur;
            }
            return g;
        }

        private void OpenCard(int idx)
        {
            if (_cardMovies[idx] != null) OpenDetails(_cardMovies[idx]);
        }

        private void OpenDetails(Movie movie)
        {
            using (var f = new MovieDetailsForm(movie.MovieId))
                f.ShowDialog(this);
            HandleNavRequest();
        }

        private void OpenBookings()
        {
            using (var f = new BookingHistoryForm())
                f.ShowDialog(this);
            HandleNavRequest();
        }

        // The dashboard is "Browse". When a child modal closes after the user clicked a
        // header-nav link, this consumes the pending request: Browse means stay here,
        // MyBookings means open the bookings page now that we've returned to the top.
        private void HandleNavRequest()
        {
            var target = AppSession.NavigationRequest;
            AppSession.NavigationRequest = NavTarget.None;
            if (target == NavTarget.MyBookings)
            {
                using (var f = new BookingHistoryForm())
                    f.ShowDialog(this);
                HandleNavRequest();
            }
        }

        private void panelHero_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
