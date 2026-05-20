using BloodConnect.Models;
using BloodConnect.Services;

namespace BloodConnect.Forms;

public partial class ReceiverDashboardForm : Form
{
    private readonly User _user;
    private ReceiverService? _receiverService;

    public ReceiverDashboardForm()
    {
        InitializeComponent();
        ConfigureTabAppearance();
        _user = new User();
    }

    public ReceiverDashboardForm(User user, ReceiverService receiverService) : this()
    {
        _user = user;
        _receiverService = receiverService;
        lblWelcome.Text = $"Welcome {_user.Name} (Receiver)";
    }

    private void ReceiverDashboardForm_Load(object sender, EventArgs e)
    {
        if (_receiverService is null)
        {
            return;
        }

        LoadProfile();
        RefreshRequests();
        RefreshHospitals();
    }

    private bool Ready()
    {
        if (_receiverService is not null)
        {
            return true;
        }

        MessageBox.Show("Receiver service is not initialized.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private Receiver? GetCurrentReceiver()
    {
        return _receiverService?.GetReceiverByUserId(_user.UserId);
    }

    private void LoadProfile()
    {
        var receiver = GetCurrentReceiver();
        if (receiver is null)
        {
            return;
        }

        SetBloodGroupSelection(receiver.BloodGroupNeeded);
        txtPhone.Text = receiver.Phone;
        txtAddress.Text = receiver.Address;
    }

    private void btnSaveProfile_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBloodGroupNeeded.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Please fill profile fields.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var bloodGroup = txtBloodGroupNeeded.Text.Trim();
        var saved = _receiverService!.UpsertReceiverProfile(
            _user.UserId,
            bloodGroup,
            txtPhone.Text.Trim(),
            txtAddress.Text.Trim());

        MessageBox.Show(saved ? "Profile saved." : "Could not save profile.", "BloodConnect", MessageBoxButtons.OK, saved ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void btnSearchStock_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var group = NormalizeBlank(txtSearchGroup.Text);
        var location = NormalizeBlank(txtSearchLocation.Text);

        var list = _receiverService!.SearchBloodStock(group, location)
            .Select(x => new
            {
                Id = x.StockId,
                x.BloodGroup,
                x.Quantity,
                x.HospitalName
            })
            .ToList();

        dgvStock.DataSource = list;
    }

    private void btnSendRequest_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var receiver = GetCurrentReceiver();
        if (receiver is null)
        {
            MessageBox.Show("Profile not found. Save profile first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var requestGroup = NormalizeBlank(txtRequestGroup.Text);
        if (requestGroup is null)
        {
            requestGroup = NormalizeBlank(txtBloodGroupNeeded.Text);
            SetComboBoxSelection(txtRequestGroup, requestGroup);
        }

        if (requestGroup is null)
        {
            MessageBox.Show("Select blood group.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var sent = _receiverService!.SendBloodRequest(
            receiver.ReceiverId,
            requestGroup,
            Convert.ToInt32(nudQuantity.Value));

        MessageBox.Show(sent ? "Request sent." : "Could not send request.", "BloodConnect", MessageBoxButtons.OK, sent ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        RefreshRequests();
    }

    private void btnRefreshRequests_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshRequests();
        }
    }

    private void btnDeleteRequest_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var receiver = GetCurrentReceiver();
        if (receiver is null)
        {
            return;
        }

        if (!TryGetSelectedId(dgvRequests, out var requestId))
        {
            MessageBox.Show("Select request row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var deleted = _receiverService!.DeletePendingRequest(receiver.ReceiverId, requestId);
        MessageBox.Show(deleted ? "Pending request deleted." : "Could not delete request.", "BloodConnect", MessageBoxButtons.OK, deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshRequests();
    }

    private void RefreshRequests()
    {
        var receiver = GetCurrentReceiver();
        if (receiver is null)
        {
            dgvRequests.DataSource = null;
            return;
        }

        var list = _receiverService!.GetRequestsByReceiver(receiver.ReceiverId)
            .Select(x => new
            {
                Id = x.RequestId,
                x.BloodGroup,
                x.Quantity,
                x.Status,
                Donor = string.IsNullOrWhiteSpace(x.DonorName) ? "N/A" : x.DonorName,
                DonorPhone = string.IsNullOrWhiteSpace(x.DonorPhone) ? "N/A" : x.DonorPhone,
                Schedule = string.IsNullOrWhiteSpace(x.ScheduleStatus) ? "N/A" : x.ScheduleStatus,
                Message = GetReceiverRequestMessage(x),
                Date = x.RequestDate.ToString("yyyy-MM-dd HH:mm")
            })
            .ToList();

        dgvRequests.DataSource = list;
    }

    private static string GetReceiverRequestMessage(BloodRequest request)
    {
        if (request.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            return "Donation completed. Thank you.";
        }

        if (request.ScheduleStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(request.DonorPhone))
            {
                return "Donor schedule approved.";
            }

            return $"Donor schedule approved. Contact donor: {request.DonorPhone}";
        }

        if (request.ScheduleStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            return "Donor requested a schedule. Waiting for admin approval.";
        }

        if (request.ScheduleStatus.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
        {
            return "Donor schedule was rejected by admin.";
        }

        if (request.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            return "Request approved. Waiting for donor schedule.";
        }

        if (request.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            return "Waiting for admin to approve this request.";
        }

        if (request.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
        {
            return "Request was rejected by admin.";
        }

        return string.Empty;
    }

    private void btnRefreshHospitals_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshHospitals();
        }
    }

    private void RefreshHospitals()
    {
        var hospitals = _receiverService!.GetAvailableHospitals();
        lstHospitals.DataSource = hospitals.ToList();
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

    private static string? NormalizeBlank(string value)
    {
        var text = value.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private void SetBloodGroupSelection(string bloodGroup)
    {
        SetComboBoxSelection(txtBloodGroupNeeded, bloodGroup);
    }

    private static void SetComboBoxSelection(ComboBox comboBox, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            comboBox.SelectedIndex = -1;
            return;
        }

        var index = comboBox.Items.IndexOf(value.Trim());
        comboBox.SelectedIndex = index >= 0 ? index : -1;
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
