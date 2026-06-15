using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class ManageCinemaHallsForm : Form
    {
        private const string NamePlaceholder = "e.g. IMAX Theater";
        private const string VipPlaceholder = "First 2 rows";

        private static readonly Color CardBg       = Color.FromArgb(20, 20, 20);
        private static readonly Color CardBgVip    = Color.FromArgb(28, 25, 15);
        private static readonly Color CardBgActive = Color.FromArgb(45, 20, 24);
        private static readonly Color Brand        = Color.FromArgb(229, 9, 20);
        private static readonly Color VipGold      = Color.Goldenrod;
        private static readonly Color FeatureBg    = Color.FromArgb(38, 38, 38);
        private static readonly Color FeatureBgVip = Color.FromArgb(45, 40, 25);

        private int _editingHallId;   // 0 when adding a new hall

        public ManageCinemaHallsForm()
        {
            InitializeComponent();

            btnSaveCinemaHall.Click += btnSave_Click;
            btnDeleteHall.Click     += btnDelete_Click;
            btnCancelEdit.Click     += (s, e) => EndEditMode();
            btnLogout.Click         += (s, e) => Close();
            btnAddNewMovie.Click    += (s, e) => OpenAddMovie();
            this.Load              += (s, e) => { RefreshHalls(); RefreshStats(); };
        }

        // ---------- Save (Create or Update) ----------

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = (txtHallName.Text ?? string.Empty).Trim();
                if (string.Equals(name, NamePlaceholder, StringComparison.OrdinalIgnoreCase))
                    name = string.Empty;

                string vip = (txtVipRows.Text ?? string.Empty).Trim();
                if (string.Equals(vip, VipPlaceholder, StringComparison.OrdinalIgnoreCase))
                    vip = string.Empty;

                int rows, seats;
                int.TryParse((txtNumRows.Text ?? string.Empty).Trim(), out rows);
                int.TryParse((txtSeatsPerRow.Text ?? string.Empty).Trim(), out seats);

                if (_editingHallId > 0)
                {
                    ServiceFactory.Halls().UpdateHall(_editingHallId, name, rows, seats, vip, null);
                    MessageBox.Show("Cinema hall updated.", "Cinema Halls",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ServiceFactory.Halls().CreateHall(name, rows, seats, vip, null);
                    MessageBox.Show("Cinema hall created together with its seat map.",
                        "Cinema Halls", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                EndEditMode();
                RefreshHalls();
                RefreshStats();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Cinema Halls",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not save the hall. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Delete ----------

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_editingHallId <= 0) return;
            var confirm = MessageBox.Show(
                "Delete this hall and all of its seats? This cannot be undone.",
                "Delete Hall", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                ServiceFactory.Halls().Delete(_editingHallId);
                EndEditMode();
                RefreshHalls();
                RefreshStats();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Cinema Halls",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not delete the hall.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Refresh halls list ----------

        private void RefreshHalls()
        {
            flowHallsList.SuspendLayout();
            foreach (Control c in flowHallsList.Controls.OfType<Control>().ToList())
                c.Dispose();
            flowHallsList.Controls.Clear();

            List<CinemaHall> halls;
            try
            {
                halls = ServiceFactory.Halls().GetAll();
            }
            catch
            {
                halls = new List<CinemaHall>();
            }

            if (halls.Count == 0)
            {
                lblNoHalls.Visible = true;
                flowHallsList.Visible = false;
            }
            else
            {
                lblNoHalls.Visible = false;
                flowHallsList.Visible = true;
                foreach (var h in halls)
                    flowHallsList.Controls.Add(BuildHallCard(h));
            }

            flowHallsList.ResumeLayout();
        }

        private Panel BuildHallCard(CinemaHall hall)
        {
            bool isVip = HasVipRows(hall);
            bool isActive = _editingHallId == hall.HallId;
            Color accent = isVip ? VipGold : Color.White;

            var card = new Panel
            {
                Width  = 275,
                Height = 115,
                Margin = new Padding(0, 0, 0, 12),
                BackColor = isActive ? CardBgActive : (isVip ? CardBgVip : CardBg),
                Cursor = Cursors.Hand,
                Tag = hall
            };

            var lblName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(15, 12),
                Text = (hall.Name ?? string.Empty).ToUpper() + (isVip ? "  ⭐" : ""),
                Cursor = Cursors.Hand
            };

            var lblCap = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gainsboro,
                Location = new Point(15, 45),
                Text = "Capacity: " + hall.Capacity + " Seats • " +
                       hall.NumberOfRows + " Rows × " + hall.SeatsPerRow,
                Cursor = Cursors.Hand
            };

            var lblFeature = new Label
            {
                BackColor = isVip ? FeatureBgVip : FeatureBg,
                ForeColor = accent,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(15, 75),
                Size = new Size(120, 23),
                Text = isVip ? "VIP ROWS" : "STANDARD",
                Cursor = Cursors.Hand
            };

            var lblVipDef = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = isVip ? VipGold : Color.Gray,
                Location = new Point(140, 78),
                Text = isVip ? (hall.VipRowsDefinition ?? "") : "",
                Cursor = Cursors.Hand
            };

            var lblEdit = new Label
            {
                AutoSize = true,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 13F),
                ForeColor = accent,
                Location = new Point(240, 10),
                Text = "✎"
            };

            EventHandler open = (s, e) => BeginEditMode(hall);
            card.Click     += open;
            lblName.Click  += open;
            lblCap.Click   += open;
            lblFeature.Click += open;
            lblVipDef.Click  += open;
            lblEdit.Click    += open;

            card.Controls.Add(lblName);
            card.Controls.Add(lblCap);
            card.Controls.Add(lblFeature);
            card.Controls.Add(lblVipDef);
            card.Controls.Add(lblEdit);
            return card;
        }

        private static bool HasVipRows(CinemaHall h)
        {
            return !string.IsNullOrWhiteSpace(h.VipRowsDefinition);
        }

        // ---------- Stats ----------

        private void RefreshStats()
        {
            try
            {
                var halls = ServiceFactory.Halls().GetAll();
                int totalCapacity = halls.Sum(h => h.Capacity);
                int vipCapacity = halls.Where(HasVipRows).Sum(h => h.Capacity);
                int vipPct = totalCapacity > 0 ? (int)Math.Round(100.0 * vipCapacity / totalCapacity) : 0;

                lblStatCapSub.Text = totalCapacity + " ACTIVE SEATS";
                lblStatCapValue.Text = halls.Count + " HALLS";
                lblStatVipSub.Text = vipPct + "% VIP SHARE";
            }
            catch
            {
                // Stats are non-critical; ignore if the DB is unavailable at load.
            }
        }

        // ---------- Edit mode helpers ----------

        private void BeginEditMode(CinemaHall hall)
        {
            _editingHallId = hall.HallId;

            txtHallName.Text     = hall.Name ?? string.Empty;
            txtHallName.ForeColor = Color.White;
            txtNumRows.Text      = hall.NumberOfRows.ToString();
            txtSeatsPerRow.Text  = hall.SeatsPerRow.ToString();
            txtVipRows.Text      = hall.VipRowsDefinition ?? string.Empty;
            txtVipRows.ForeColor = Color.White;

            lblConfigTitle.Text       = "✎  EDIT HALL";
            btnSaveCinemaHall.Text    = "UPDATE CINEMA HALL";
            btnDeleteHall.Visible     = true;
            btnCancelEdit.Visible     = true;

            // Re-render cards so the selected one is highlighted.
            RefreshHalls();
        }

        private void EndEditMode()
        {
            _editingHallId = 0;
            ClearForm();

            lblConfigTitle.Text       = "⊞  CONFIGURATION";
            btnSaveCinemaHall.Text    = "SAVE CINEMA HALL";
            btnDeleteHall.Visible     = false;
            btnCancelEdit.Visible     = false;

            RefreshHalls();
        }

        private void ClearForm()
        {
            txtHallName.Text      = NamePlaceholder;
            txtHallName.ForeColor = Color.Gray;
            txtNumRows.Text       = string.Empty;
            txtSeatsPerRow.Text   = string.Empty;
            txtVipRows.Text       = VipPlaceholder;
            txtVipRows.ForeColor  = Color.Gray;
        }

        private void OpenAddMovie()
        {
            using (var f = new AddMovieForm())
                f.ShowDialog(this);
        }
    }
}
