using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class AddMovieForm : Form
    {
        private const string TitlePlaceholder = "Enter full movie name";
        private const string RatingPlaceholder = "e.g. 8.4";
        private const string SynopsisPlaceholder = "Write a compelling summary for the movie...";



        private readonly Movie _editing;
        private string _pendingPosterSourcePath; // local file chosen this session, not yet copied
        private string _existingPosterPath;      // already-saved PosterPath (edit mode)

        public AddMovieForm()
        {
            InitializeComponent();
            btnSaveMovie.Click += btnSaveMovie_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnLogout.Click += (s, e) => Close();

            WirePosterUpload();

            // New movies are visible in Browse by default (edit mode overrides this in LoadMovie).
            chkVisibleBrowse.Checked = true;
        }

        public AddMovieForm(Movie movie) : this()
        {
            _editing = movie;
            LoadMovie(movie);
        }

        private void LoadMovie(Movie m)
        {
            if (m == null) return;
            txtMovieTitle.Text = m.Title;
            txtMovieTitle.ForeColor = Color.White;
            SelectGenre(m.Genre);
            txtDuration.Text = m.DurationMinutes.HasValue ? FormatDuration(m.DurationMinutes.Value) : string.Empty;
            txtRating.Text = m.Rating.HasValue ? m.Rating.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtRating.ForeColor = Color.White;
            txtReleaseDate.Text = m.ReleaseDate.HasValue ? m.ReleaseDate.Value.ToString("yyyy-MM-dd") : string.Empty;
            txtSynopsis.Text = m.Synopsis ?? string.Empty;
            txtSynopsis.ForeColor = Color.White;
            chkVisibleBrowse.Checked = m.IsVisible;
            chkFeaturedHero.Checked = m.IsFeatured;

            _existingPosterPath = m.PosterPath;
            var absolute = ServiceFactory.Posters().ResolveAbsolutePath(m.PosterPath);
            if (absolute != null) ShowPosterPreview(absolute);
        }

        private void btnSaveMovie_Click(object sender, EventArgs e)
        {
            try
            {
                var movie = _editing ?? new Movie();
                movie.Title = Clean(txtMovieTitle.Text, TitlePlaceholder);
                movie.Genre = cmbGenre.SelectedItem != null ? cmbGenre.SelectedItem.ToString() : null;
                movie.DurationMinutes = ParseDuration(txtDuration.Text);
                movie.Rating = ParseRating(txtRating.Text);
                movie.ReleaseDate = ParseDate(txtReleaseDate.Text);
                movie.Synopsis = Clean(txtSynopsis.Text, SynopsisPlaceholder);
                movie.IsVisible = chkVisibleBrowse.Checked;
                movie.IsFeatured = chkFeaturedHero.Checked;
                if (string.IsNullOrWhiteSpace(movie.Status)) movie.Status = "NowPlaying";

                if (!string.IsNullOrEmpty(_pendingPosterSourcePath))
                    movie.PosterPath = ServiceFactory.Posters().SavePoster(_pendingPosterSourcePath);
                else
                    movie.PosterPath = _existingPosterPath;

                ServiceFactory.Movies().Save(movie);

                var openShowtimes = MessageBox.Show(
                    "Movie saved successfully.\n\nDo you want to assign halls and showtimes for this movie now?",
                    "Movie Manager",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (openShowtimes == DialogResult.Yes)
                {
                    using (var f = new ManageShowtimesForm(movie.MovieId, movie.Title))
                        f.ShowDialog(this);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Movie Manager",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not save the movie. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre)) return;
            int idx = cmbGenre.FindStringExact(genre);
            if (idx < 0) idx = cmbGenre.Items.Add(genre);
            cmbGenre.SelectedIndex = idx;
            cmbGenre.ForeColor = Color.White;
        }

        private static string Clean(string text, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            return string.Equals(text, placeholder, StringComparison.OrdinalIgnoreCase) ? null : text;
        }

        private static int? ParseDuration(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            if (text.Contains(":"))
            {
                var parts = text.Split(':');
                int h, m;
                if (parts.Length == 2 && int.TryParse(parts[0], out h) && int.TryParse(parts[1], out m))
                    return h * 60 + m;
                return null;
            }
            int mins;
            return int.TryParse(text, out mins) ? mins : (int?)null;
        }

        private static string FormatDuration(int minutes)
        {
            return (minutes / 60) + ":" + (minutes % 60).ToString("D2");
        }

        private static decimal? ParseRating(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            if (string.Equals(text, RatingPlaceholder, StringComparison.OrdinalIgnoreCase)) return null;
            decimal r;
            return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out r) ? r : (decimal?)null;
        }

        private static DateTime? ParseDate(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            DateTime dt;
            return DateTime.TryParse(text.Trim(), out dt) ? dt : (DateTime?)null;
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txtMovieTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void WirePosterUpload()
        {
            panelPoster.Cursor = Cursors.Hand;
            panelPoster.Click += PosterArea_Click;
            foreach (Control child in panelPoster.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += PosterArea_Click;
            }
        }

        private void PosterArea_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select Movie Poster";
                dlg.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ShowPosterPreview(dlg.FileName);
                    _pendingPosterSourcePath = dlg.FileName;
                }
                catch (Exception)
                {
                    MessageBox.Show("The selected file is not a valid image.",
                        "Movie Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ShowPosterPreview(string absolutePath)
        {
            // Load via stream so the file isn't locked while the form is open.
            Image img;
            using (var fs = new FileStream(absolutePath, FileMode.Open, FileAccess.Read))
                img = Image.FromStream(fs);

            var previous = panelPoster.BackgroundImage;
            panelPoster.BackgroundImage = img;
            panelPoster.BackgroundImageLayout = ImageLayout.Zoom;
            if (previous != null) previous.Dispose();

            lblPosterIcon.Visible = false;
            lblPosterTitle.Visible = false;
            lblPosterSubtitle.Visible = false;
        }

    }
}
