using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class ManageShowtimesForm : Form
    {
        private readonly int _movieId;
        private readonly string _movieTitle;

        private ComboBox _cmbHall;
        private DateTimePicker _dtDate;
        private DateTimePicker _dtTime;
        private ComboBox _cmbFormat;
        private TextBox _txtBasePrice;
        private TextBox _txtVipPrice;
        private Button _btnAdd;
        private DataGridView _grid;
        private Button _btnDelete;

        // Palette
        private static readonly Color FieldBack = Color.FromArgb(30, 30, 30);
        private static readonly Color FieldFore = Color.White;
        private static readonly Color FieldBorder = Color.FromArgb(55, 55, 55);
        private static readonly Color LabelFore = Color.FromArgb(200, 200, 200);
        private static readonly Color Accent = Color.FromArgb(229, 9, 20);
        private static readonly Color DangerBack = Color.FromArgb(70, 20, 24);

        public ManageShowtimesForm(int movieId, string movieTitle)
        {
            InitializeComponent();
            _movieId = movieId;
            _movieTitle = movieTitle;

            lblSubtitle.Text = string.IsNullOrWhiteSpace(movieTitle)
                ? "Assign halls and timings to this movie."
                : "Assign halls and timings for: " + movieTitle;

            BuildForm();
            BuildGrid();

            btnClose.Click += (s, e) => Close();
            this.Load += (s, e) => { LoadHalls(); LoadShowtimes(); };
        }

        // ---------------------------------------------------------------- Form
        private void BuildForm()
        {
            // Column positions inside panelForm (260 high).
            // Layout: 3 input columns + a tall "Add" button on the right.
            const int row1LabelY = 70;
            const int row1FieldY = 96;
            const int row2LabelY = 158;
            const int row2FieldY = 184;
            const int fieldHeight = 34;

            // Column 1 — Hall / Format
            const int col1X = 28;
            const int col1W = 260;
            // Column 2 — Show Date / Show Time
            const int col2X = 308;
            const int col2W = 220;
            // Column 3 — Base Price / VIP Price
            const int col3X = 548;
            const int col3W = 170;
            // Add button
            const int btnAddX = 748;
            const int btnAddW = 224;
            const int btnAddY = row1FieldY;
            const int btnAddH = (row2FieldY + fieldHeight) - row1FieldY;

            // ---- Column 1
            AddLabel("HALL", col1X, row1LabelY);
            _cmbHall = MakeCombo(col1X, row1FieldY, col1W);
            panelForm.Controls.Add(_cmbHall);

            AddLabel("FORMAT", col1X, row2LabelY);
            _cmbFormat = MakeCombo(col1X, row2FieldY, col1W);
            _cmbFormat.Items.AddRange(new object[] { "Standard", "IMAX 4K", "Dolby Atmos", "3D" });
            _cmbFormat.SelectedIndex = 0;
            panelForm.Controls.Add(_cmbFormat);

            // ---- Column 2
            AddLabel("SHOW DATE", col2X, row1LabelY);
            _dtDate = new DateTimePicker
            {
                Left = col2X, Top = row1FieldY, Width = col2W, Height = fieldHeight,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10F),
                MinDate = DateTime.Today,
                CalendarMonthBackground = FieldBack,
                CalendarForeColor = FieldFore,
                CalendarTitleBackColor = Accent,
                CalendarTitleForeColor = Color.White,
                CalendarTrailingForeColor = Color.Gray
            };
            panelForm.Controls.Add(_dtDate);

            AddLabel("SHOW TIME", col2X, row2LabelY);
            _dtTime = new DateTimePicker
            {
                Left = col2X, Top = row2FieldY, Width = col2W, Height = fieldHeight,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "hh:mm tt",
                ShowUpDown = true,
                Font = new Font("Segoe UI", 10F),
                Value = DateTime.Today.AddHours(18)
            };
            panelForm.Controls.Add(_dtTime);

            // ---- Column 3
            AddLabel("BASE PRICE ($)", col3X, row1LabelY);
            _txtBasePrice = MakeMoneyBox(col3X, row1FieldY, col3W, "12.00");
            panelForm.Controls.Add(WrapTextBox(_txtBasePrice, col3X, row1FieldY, col3W));

            AddLabel("VIP PRICE ($)", col3X, row2LabelY);
            _txtVipPrice = MakeMoneyBox(col3X, row2FieldY, col3W, "18.00");
            panelForm.Controls.Add(WrapTextBox(_txtVipPrice, col3X, row2FieldY, col3W));

            // ---- Add button (spans both rows)
            _btnAdd = new Button
            {
                Left = btnAddX, Top = btnAddY, Width = btnAddW, Height = btnAddH,
                Text = "+   Add Showtime",
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Accent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _btnAdd.FlatAppearance.BorderSize = 0;
            _btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 0, 15);
            _btnAdd.Click += (s, e) => AddShowtime();
            panelForm.Controls.Add(_btnAdd);
        }

        private void AddLabel(string text, int left, int top)
        {
            panelForm.Controls.Add(new Label
            {
                Text = text,
                Left = left, Top = top,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                ForeColor = LabelFore
            });
        }

        private ComboBox MakeCombo(int left, int top, int width)
        {
            return new ComboBox
            {
                Left = left, Top = top, Width = width, Height = 34,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = FieldBack,
                ForeColor = FieldFore,
                Font = new Font("Segoe UI", 10F)
            };
        }

        private TextBox MakeMoneyBox(int left, int top, int width, string defaultValue)
        {
            // Inner TextBox is borderless — outer Panel wrapper paints the border for a thicker, polished look.
            return new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = FieldBack,
                ForeColor = FieldFore,
                Font = new Font("Segoe UI", 11F),
                Text = defaultValue,
                TextAlign = HorizontalAlignment.Left
            };
        }

        // Borderless TextBoxes look better wrapped in a tinted panel that draws the border.
        private Panel WrapTextBox(TextBox inner, int left, int top, int width)
        {
            const int wrapH = 34;
            var wrap = new Panel
            {
                Left = left,
                Top = top,
                Width = width,
                Height = wrapH,
                BackColor = FieldBack,
                BorderStyle = BorderStyle.FixedSingle
            };
            inner.Width = width - 16;
            inner.Left = 8;
            inner.Top = (wrapH - inner.PreferredHeight) / 2;
            wrap.Controls.Add(inner);
            return wrap;
        }

        // ---------------------------------------------------------------- Grid
        private void BuildGrid()
        {
            // Top action bar (delete) inside the list panel — feels native to the list.
            var actionBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = panelList.BackColor,
                Padding = new Padding(0, 12, 0, 12)
            };

            _btnDelete = new Button
            {
                Text = "🗑   Delete Selected",
                Dock = DockStyle.Right,
                Width = 200,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = DangerBack,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _btnDelete.FlatAppearance.BorderSize = 0;
            _btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(96, 28, 32);
            _btnDelete.Click += (s, e) => DeleteSelected();
            actionBar.Controls.Add(_btnDelete);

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
                AllowUserToResizeColumns = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.FromArgb(14, 14, 14),
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 24, 24);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(200, 200, 200);
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 0, 0);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 40;

            _grid.DefaultCellStyle.BackColor = Color.FromArgb(14, 14, 14);
            _grid.DefaultCellStyle.ForeColor = Color.Gainsboro;
            _grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            _grid.DefaultCellStyle.Padding = new Padding(14, 0, 0, 0);
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 40, 40);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;

            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            _grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 40, 40);

            _grid.RowTemplate.Height = 38;
            _grid.GridColor = Color.FromArgb(30, 30, 30);

            AddColumn("HallName", "HALL", 130);
            AddColumn("ShowDate", "DATE", 110, "yyyy-MM-dd");
            AddColumn("ShowTime", "TIME", 90, @"hh\:mm");
            AddColumn("Format", "FORMAT", 110);
            AddColumn("BasePrice", "BASE ($)", 90, "0.00");
            AddColumn("VipPrice", "VIP ($)", 90, "0.00");

            _grid.SelectionChanged += (s, e) =>
            {
                _btnDelete.Enabled = _grid.CurrentRow != null;
            };

            // Order matters: actionBar (Top) goes above the grid (Fill).
            panelList.Controls.Add(_grid);
            panelList.Controls.Add(actionBar);
        }

        private void AddColumn(string prop, string header, int fillWeight, string format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = fillWeight
            };
            if (format != null) col.DefaultCellStyle.Format = format;
            _grid.Columns.Add(col);
        }

        // ---------------------------------------------------------------- Data
        private void LoadHalls()
        {
            try
            {
                var halls = ServiceFactory.Halls().GetAll();
                _cmbHall.DataSource = halls;
                _cmbHall.DisplayMember = "Name";
                _cmbHall.ValueMember = "HallId";
                if (halls.Count == 0)
                {
                    _btnAdd.Enabled = false;
                    MessageBox.Show(
                        "There are no halls defined yet. Please add a cinema hall first from the Halls Manager.",
                        "No halls available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load halls. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadShowtimes()
        {
            try
            {
                var list = ServiceFactory.Showtimes().GetByMovie(_movieId);
                _grid.DataSource = list;
                lblListCount.Text = list.Count == 1
                    ? "1 showtime"
                    : list.Count + " showtimes";
                _btnDelete.Enabled = _grid.CurrentRow != null;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load showtimes. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddShowtime()
        {
            if (_cmbHall.SelectedValue == null)
            {
                MessageBox.Show("Please select a hall.", "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal basePrice, vipPrice;
            if (!decimal.TryParse(_txtBasePrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out basePrice))
            {
                MessageBox.Show("Please enter a valid base price.", "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(_txtVipPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out vipPrice))
            {
                MessageBox.Show("Please enter a valid VIP price.", "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int hallId = Convert.ToInt32(_cmbHall.SelectedValue);
                string format = _cmbFormat.SelectedItem != null
                    ? _cmbFormat.SelectedItem.ToString() : null;
                TimeSpan timeOfDay = _dtTime.Value.TimeOfDay;
                timeOfDay = new TimeSpan(timeOfDay.Hours, timeOfDay.Minutes, 0);

                ServiceFactory.Showtimes().AddShowtime(
                    _movieId, hallId, _dtDate.Value.Date, timeOfDay,
                    format, basePrice, vipPrice);

                LoadShowtimes();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the showtime. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelected()
        {
            var st = _grid.CurrentRow != null ? _grid.CurrentRow.DataBoundItem as Showtime : null;
            if (st == null)
            {
                MessageBox.Show("Please select a showtime first.", "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(
                    "Remove the showtime in " + st.HallName + " on "
                    + st.ShowDate.ToString("yyyy-MM-dd") + " at " + st.ShowTime + "?",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
                return;

            try
            {
                ServiceFactory.Showtimes().Delete(st.ShowtimeId);
                LoadShowtimes();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Manage Showtimes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not delete this showtime.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
