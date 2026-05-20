using BloodConnect.Models;
using BloodConnect.Services;

namespace BloodConnect.Forms;

public partial class DonorDashboardForm : Form
{
    private readonly User _user;
    private DonorService? _donorService;
    private int? _selectedRequestId;

    public DonorDashboardForm()
    {
        InitializeComponent();
        ConfigureTabAppearance();
        _user = new User();
        dgvUrgent.SelectionChanged += dgvUrgent_SelectionChanged;
    }

    public DonorDashboardForm(User user, DonorService donorService) : this()
    {
        _user = user;
        _donorService = donorService;
        lblWelcome.Text = $"Welcome {_user.Name} (Donor)";
    }

    private void DonorDashboardForm_Load(object sender, EventArgs e)
    {
        if (_donorService is null)
        {
            return;
        }

        tabUrgent.Text = "Approved Requests";
        btnRefreshUrgent.Text = "Refresh Approved Requests";
        btnRequestAppointment.Text = "Request Schedule";

        LoadProfile();
        RefreshAppointments();
        RefreshHistory();
        RefreshUrgent();
    }

    private bool Ready()
    {
        if (_donorService is not null)
        {
            return true;
        }

        MessageBox.Show("Donor service is not initialized.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private Donor? GetCurrentDonor()
    {
        return _donorService?.GetDonorByUserId(_user.UserId);
    }

    private void LoadProfile()
    {
        var donor = GetCurrentDonor();
        if (donor is null)
        {
            return;
        }

        txtBloodGroup.Text = donor.BloodGroup;
        nudAge.Value = donor.Age;
        txtPhone.Text = donor.Phone;
        txtAddress.Text = donor.Address;

        if (donor.LastDonationDate.HasValue)
        {
            dtpLastDonation.Checked = true;
            dtpLastDonation.Value = donor.LastDonationDate.Value;
        }
        else
        {
            dtpLastDonation.Checked = false;
        }
    }

    private void btnSaveProfile_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBloodGroup.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Please fill profile fields.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var saved = _donorService!.UpsertDonorProfile(
            _user.UserId,
            txtBloodGroup.Text.Trim(),
            Convert.ToInt32(nudAge.Value),
            txtPhone.Text.Trim(),
            txtAddress.Text.Trim(),
            dtpLastDonation.Checked ? dtpLastDonation.Value.Date : null);

        MessageBox.Show(saved ? "Profile saved." : "Could not save profile.", "BloodConnect", MessageBoxButtons.OK, saved ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        if (saved)
        {
            RefreshUrgent();
        }
    }

    private void btnCheckEligibility_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var donor = GetCurrentDonor();
        if (donor is null)
        {
            lblEligibility.Text = "Profile not found. Save profile first.";
            return;
        }

        var eligibility = _donorService!.CheckEligibility(donor.DonorId);
        lblEligibility.Text = $"Eligible: {(eligibility.IsEligible ? "Yes" : "No")} | {eligibility.Reason}";
    }

    private void btnRequestAppointment_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var donor = GetCurrentDonor();
        if (donor is null)
        {
            MessageBox.Show("Profile not found. Save profile first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        UpdateSelectedRequestFromGrid();
        if (!_selectedRequestId.HasValue)
        {
            MessageBox.Show(
                "Select an approved blood request first from the Approved Requests tab.",
                "BloodConnect",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var requested = _donorService!.RequestAppointment(donor.DonorId, _selectedRequestId.Value, dtpAppointment.Value.Date);
        MessageBox.Show(
            requested
                ? $"Schedule request sent for Request #{_selectedRequestId.Value}. Waiting for admin approval."
                : "Could not request schedule.",
            "BloodConnect",
            MessageBoxButtons.OK,
            requested ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        RefreshAppointments();
    }

    private void btnRefreshAppointments_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshAppointments();
        }
    }

    private void btnDeleteAppointment_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var donor = GetCurrentDonor();
        if (donor is null)
        {
            return;
        }

        if (!TryGetSelectedId(dgvAppointments, out var appointmentId))
        {
            MessageBox.Show("Select appointment row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var deleted = _donorService!.DeletePendingAppointment(donor.DonorId, appointmentId);
        MessageBox.Show(
            deleted
                ? "Pending appointment deleted."
                : "Could not delete appointment. Only Pending appointments can be deleted.",
            "BloodConnect",
            MessageBoxButtons.OK,
            deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshAppointments();
    }

    private void RefreshAppointments()
    {
        var donor = GetCurrentDonor();
        if (donor is null)
        {
            dgvAppointments.DataSource = null;
            return;
        }

        var list = _donorService!.GetAppointments(donor.DonorId)
            .Select(x => new
            {
                Id = x.AppointmentId,
                RequestId = x.RequestId?.ToString() ?? "N/A",
                Date = x.AppointmentDate.ToString("yyyy-MM-dd"),
                x.BloodGroup,
                x.Quantity,
                x.Status,
                Message = GetAppointmentMessage(x),
                CreatedAt = x.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            })
            .ToList();

        dgvAppointments.DataSource = list;
    }

    private static string GetAppointmentMessage(DonationAppointment appointment)
    {
        if (appointment.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(appointment.ReceiverPhone))
            {
                return "Approved by admin.";
            }

            return $"Approved by admin. Receiver phone: {appointment.ReceiverPhone}";
        }

        if (appointment.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
        {
            return "Rejected by admin.";
        }

        return "Waiting for admin approval.";
    }

    private void btnRefreshHistory_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshHistory();
        }
    }

    private void RefreshHistory()
    {
        var donor = GetCurrentDonor();
        if (donor is null)
        {
            dgvHistory.DataSource = null;
            return;
        }

        var list = _donorService!.GetDonationHistory(donor.DonorId)
            .Select(x => new
            {
                Id = x.HistoryId,
                Date = x.DonationDate.ToString("yyyy-MM-dd"),
                x.BloodGroup,
                x.Quantity
            })
            .ToList();

        dgvHistory.DataSource = list;
    }

    private void btnRefreshUrgent_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshUrgent();
        }
    }

    private void RefreshUrgent()
    {
        var donor = GetCurrentDonor();
        if (donor is null)
        {
            dgvUrgent.DataSource = null;
            _selectedRequestId = null;
            return;
        }

        var list = _donorService!.GetUrgentRequestsForDonor(donor.DonorId)
            .Select(x => new
            {
                Id = x.RequestId,
                x.BloodGroup,
                x.Quantity,
                x.Status,
                Date = x.RequestDate.ToString("yyyy-MM-dd HH:mm")
            })
            .ToList();

        dgvUrgent.DataSource = list;
        UpdateSelectedRequestFromGrid();
    }

    private void dgvUrgent_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateSelectedRequestFromGrid();
    }

    private void UpdateSelectedRequestFromGrid()
    {
        _selectedRequestId = TryGetSelectedId(dgvUrgent, out var requestId) ? requestId : null;
    }

    private static bool TryGetSelectedId(DataGridView grid, out int id)
    {
        id = 0;
        if (grid.CurrentRow is null || grid.CurrentRow.Cells.Count == 0)
        {
            return false;
        }

        return int.TryParse(grid.CurrentRow.Cells[0].Value?.ToString(), out id);
    }

    private void ConfigureTabAppearance()
    {
        tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl1.DrawItem += tabControl1_DrawItem;
        tabControl1.SelectedIndexChanged += (_, _) => tabControl1.Invalidate();
    }

    private void tabControl1_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= tabControl1.TabPages.Count)
        {
            return;
        }

        var isSelected = e.Index == tabControl1.SelectedIndex;
        var backColor = isSelected ? Color.FromArgb(13, 110, 253) : Color.FromArgb(240, 240, 240);
        var textColor = isSelected ? Color.White : Color.Black;

        using var backBrush = new SolidBrush(backColor);
        using var borderPen = new Pen(Color.Gainsboro);
        e.Graphics.FillRectangle(backBrush, e.Bounds);
        e.Graphics.DrawRectangle(borderPen, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);

        TextRenderer.DrawText(
            e.Graphics,
            tabControl1.TabPages[e.Index].Text,
            tabControl1.Font,
            e.Bounds,
            textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        Close();
    }
}
