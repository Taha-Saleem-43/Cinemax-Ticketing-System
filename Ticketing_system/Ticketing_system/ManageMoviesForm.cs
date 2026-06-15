using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class ManageMoviesForm : Form
    {
        private DataGridView _grid;
        private string _genreFilter;   // null = show all

        public ManageMoviesForm()
        {
            InitializeComponent();
            BuildGrid();

            btnAddNewMovie.Click += (s, e) => OpenEditor(null);
            btnManageHalls.Click += (s, e) => { using (var f = new ManageCinemaHallsForm()) f.ShowDialog(this); };
            btnLogout.Click += (s, e) => Close();

            btnFilterAll.Click += (s, e) => { _genreFilter = null; LoadMovies(); };
            btnFilterAction.Click += (s, e) => { _genreFilter = "Action"; LoadMovies(); };
            btnFilterDrama.Click += (s, e) => { _genreFilter = "Drama"; LoadMovies(); };
            btnFilterSciFi.Click += (s, e) => { _genreFilter = "Sci-Fi"; LoadMovies(); };

            this.Load += (s, e) => LoadMovies();
        }

        /// <summary>
        /// The designed table uses three static mock rows. We hide them and host a real
        /// data-bound DataGridView (plus Edit/Delete actions) inside the same panel.
        /// </summary>
        private void BuildGrid()
        {
            panelTableHeader.Visible = false;
            panelRow1.Visible = false;
            panelRow2.Visible = false;
            panelRow3.Visible = false;

            var actions = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = panelTable.BackColor };
            var btnEdit = MakeActionButton("Edit Selected", 12, Color.FromArgb(40, 40, 40));
            var btnShowtimes = MakeActionButton("Manage Showtimes", 152, Color.FromArgb(229, 9, 20));
            var btnDelete = MakeActionButton("Delete Selected", 292, Color.FromArgb(70, 20, 24));
            btnEdit.Click += (s, e) => EditSelected();
            btnShowtimes.Click += (s, e) => ManageShowtimesForSelected();
            btnDelete.Click += (s, e) => DeleteSelected();
            actions.Controls.Add(btnEdit);
            actions.Controls.Add(btnShowtimes);
            actions.Controls.Add(btnDelete);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AllowUserToResizeRows = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.FromArgb(18, 18, 18),
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 38;
            _grid.DefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            _grid.DefaultCellStyle.ForeColor = Color.Gainsboro;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 9, 20);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.RowTemplate.Height = 34;
            _grid.GridColor = Color.FromArgb(40, 40, 40);

            AddColumn("Title", "Title", 220);
            AddColumn("Genre", "Genre", 110);
            AddColumn("DurationMinutes", "Duration (min)", 110);
            AddColumn("Rating", "Rating", 70);
            AddColumn("Status", "Status", 110);
            var dateCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReleaseDate",
                HeaderText = "Release",
                FillWeight = 100
            };
            dateCol.DefaultCellStyle.Format = "yyyy-MM-dd";
            _grid.Columns.Add(dateCol);

            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            panelTable.Controls.Add(_grid);
            panelTable.Controls.Add(actions);
            _grid.BringToFront();
        }

        private Button MakeActionButton(string text, int left, Color back)
        {
            return new Button
            {
                Text = text,
                Left = left,
                Top = 8,
                Width = 132,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = back,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }

        private void AddColumn(string prop, string header, int fillWeight)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = fillWeight
            });
        }

        private void LoadMovies()
        {
            try
            {
                List<Movie> movies = ServiceFactory.Movies().GetAll();
                if (_genreFilter != null)
                    movies = movies.Where(m =>
                        string.Equals(m.Genre, _genreFilter, StringComparison.OrdinalIgnoreCase)).ToList();

                _grid.DataSource = movies;
                lblShowing.Text = "Showing " + movies.Count + " movie(s)";
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load movies. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Movie GetSelected()
        {
            return _grid.CurrentRow != null ? _grid.CurrentRow.DataBoundItem as Movie : null;
        }

        private void EditSelected()
        {
            var m = GetSelected();
            if (m == null) { MessageBox.Show("Please select a movie first."); return; }
            OpenEditor(m);
        }

        private void ManageShowtimesForSelected()
        {
            var m = GetSelected();
            if (m == null) { MessageBox.Show("Please select a movie first."); return; }
            using (var f = new ManageShowtimesForm(m.MovieId, m.Title))
                f.ShowDialog(this);
        }

        private void OpenEditor(Movie movie)
        {
            using (var f = movie == null ? new AddMovieForm() : new AddMovieForm(movie))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadMovies();
            }
        }

        private void DeleteSelected()
        {
            var m = GetSelected();
            if (m == null) { MessageBox.Show("Please select a movie first."); return; }
            if (MessageBox.Show("Delete \"" + m.Title + "\"?", "Confirm delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ServiceFactory.Movies().Delete(m.MovieId);
                LoadMovies();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Delete movie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not delete this movie. It may have existing showtimes or bookings.",
                    "Delete movie", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
