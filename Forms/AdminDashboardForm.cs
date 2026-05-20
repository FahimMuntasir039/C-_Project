using BloodConnect.Services;

namespace BloodConnect.Forms;

public partial class AdminDashboardForm : Form
{
    private AdminService? _adminService;
    private List<ScheduleRequestOption> _scheduleOptions = new();

    public AdminDashboardForm()
    {
        InitializeComponent();
        tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl1.DrawItem += tabControl1_DrawItem;
        dgvScheduleMatches.SelectionChanged += dgvScheduleMatches_SelectionChanged;
    }

    public AdminDashboardForm(AdminService adminService) : this()
    {
        _adminService = adminService;
    }

    private void AdminDashboardForm_Load(object sender, EventArgs e)
    {
        if (_adminService is null)
        {
            return;
        }

        try
        {
            if (!cmbStatusFilter.Items.Contains("Completed"))
            {
                cmbStatusFilter.Items.Add("Completed");
            }

            cmbStatusFilter.SelectedIndex = 0;
            cmbRequestFilterGroup.SelectedIndex = 0;
            cmbDonorFilterGroup.SelectedIndex = 0;
            cmbStockGroup.SelectedIndex = -1;

            btnApprove.Text = "Approve / Complete";
            label7.Text = "Select a schedule row";
            label8.Text = "Set Status";
            btnSchedule.Text = "Apply Status";
            tabSchedule.Text = "Approve Schedule";

            if (cmbScheduleStatus.Items.Contains("Approved"))
            {
                cmbScheduleStatus.SelectedItem = "Approved";
            }
            else
            {
                cmbScheduleStatus.SelectedIndex = 0;
            }

            RefreshDonors();
            RefreshRequests();
            RefreshStock();
            LoadScheduleRequests();
            RefreshReport();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Admin dashboard could not load data.\n\n{ex.Message}",
                "BloodConnect",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private bool Ready()
    {
        if (_adminService is not null)
        {
            return true;
        }

        MessageBox.Show("Admin service is not initialized.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private void btnSearchDonors_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshDonors();
        }
    }

    private void btnDeleteDonor_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedId(dgvDonors, out var donorId))
        {
            MessageBox.Show("Select donor row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var deleted = _adminService!.DeleteDonor(donorId);
        MessageBox.Show(deleted ? "Donor deleted." : "Could not delete donor.", "BloodConnect", MessageBoxButtons.OK, deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshDonors();
        LoadScheduleRequests();
    }

    private void btnApproveDonorSchedule_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedId(dgvDonors, out var donorId))
        {
            MessageBox.Show("Select donor row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var pendingSchedule = _adminService!.SearchAppointments("Pending")
            .Where(a => a.DonorId == donorId && a.RequestId.HasValue)
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefault();

        if (pendingSchedule is null)
        {
            MessageBox.Show("No pending donor schedule for the selected donor.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var ok = _adminService.UpdateAppointmentStatus(pendingSchedule.AppointmentId, "Approved");
        MessageBox.Show(
            ok
                ? $"Donor schedule approved for Request #{pendingSchedule.RequestId}."
                : "Could not approve donor schedule. Make sure the blood request is approved and blood groups match.",
            "BloodConnect",
            MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        RefreshDonors();
        RefreshRequests();
        LoadScheduleRequests();
        RefreshReport();
    }

    private void RefreshDonors()
    {
        var selectedGroup = cmbDonorFilterGroup.SelectedItem?.ToString();
        var group = selectedGroup == "*" ? null : selectedGroup;
        var donorSchedules = _adminService!.SearchAppointments(null)
            .Where(a => a.RequestId.HasValue)
            .OrderByDescending(a => a.CreatedAt)
            .GroupBy(a => a.DonorId)
            .ToDictionary(g => g.Key, g => g.First());

        var list = _adminService!.SearchDonors(group)
            .Select(x => new
            {
                DonorId = x.DonorId,
                DonorName = string.IsNullOrWhiteSpace(x.Name) ? "N/A" : x.Name,
                x.UserId,
                x.BloodGroup,
                x.Age,
                x.Phone,
                x.Address,
                LastDonationDate = x.LastDonationDate?.ToString("yyyy-MM-dd") ?? "N/A",
                DonorRequestId = donorSchedules.TryGetValue(x.DonorId, out var latestSchedule)
                    ? latestSchedule.RequestId?.ToString() ?? "N/A"
                    : "N/A",
                ScheduleStatus = donorSchedules.TryGetValue(x.DonorId, out latestSchedule)
                    ? latestSchedule.Status
                    : "N/A",
                ScheduleDate = donorSchedules.TryGetValue(x.DonorId, out latestSchedule)
                    ? latestSchedule.AppointmentDate.ToString("yyyy-MM-dd")
                    : "N/A"
            })
            .ToList();

        dgvDonors.DataSource = list;
        if (dgvDonors.Columns.Contains("DonorId"))
        {
            var donorIdColumn = dgvDonors.Columns["DonorId"];
            if (donorIdColumn is not null)
            {
                donorIdColumn.Visible = false;
            }
        }

        if (dgvDonors.Columns.Contains("DonorName"))
        {
            var donorNameColumn = dgvDonors.Columns["DonorName"];
            if (donorNameColumn is not null)
            {
                donorNameColumn.HeaderText = "Donor Name";
                donorNameColumn.DisplayIndex = 0;
            }
        }
    }

    private void btnSearchRequests_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshRequests();
        }
    }

    private void btnApprove_Click(object sender, EventArgs e)
    {
        UpdateRequestStatus("Approved");
    }

    private void btnReject_Click(object sender, EventArgs e)
    {
        UpdateRequestStatus("Rejected");
    }

    private void btnDeleteRequest_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedId(dgvRequests, out var requestId))
        {
            MessageBox.Show("Select request row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var deleted = _adminService!.DeleteRequest(requestId);
        MessageBox.Show(deleted ? "Request deleted." : "Could not delete request.", "BloodConnect", MessageBoxButtons.OK, deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshRequests();
        LoadScheduleRequests();
    }

    private void UpdateRequestStatus(string status)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedId(dgvRequests, out var requestId))
        {
            MessageBox.Show("Select request row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selectedStatus = GetSelectedCellText(dgvRequests, "Status");

        if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase)
            && selectedStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            var completed = _adminService!.CompleteRequestAndUpdateHistory(requestId);
            MessageBox.Show(
                completed
                    ? "Request marked as Completed and donor history updated."
                    : "Could not complete request. Make sure one donor schedule is Approved for this request.",
                "BloodConnect",
                MessageBoxButtons.OK,
                completed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            RefreshRequests();
            LoadScheduleRequests();
            RefreshReport();
            return;
        }

        if (selectedStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("This request is already completed.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var updated = _adminService!.UpdateRequestStatus(requestId, status);
        MessageBox.Show(updated ? $"Request marked as {status}." : "Could not update request.", "BloodConnect", MessageBoxButtons.OK, updated ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshRequests();
        LoadScheduleRequests();
        RefreshReport();
    }

    private void RefreshRequests()
    {
        var status = cmbStatusFilter.SelectedItem?.ToString();
        status = status == "*" ? null : status;
        var selectedGroup = cmbRequestFilterGroup.SelectedItem?.ToString();
        var group = selectedGroup == "*" ? null : NormalizeBlank(selectedGroup ?? string.Empty);

        var list = _adminService!.SearchRequests(status, group)
            .Select(x => new
            {
                Id = x.RequestId,
                RequestedBy = string.IsNullOrWhiteSpace(x.ReceiverName) ? $"Receiver #{x.ReceiverId}" : x.ReceiverName,
                x.BloodGroup,
                x.Quantity,
                x.Status,
                ReceiverPhone = x.ReceiverPhone,
                Date = x.RequestDate.ToString("yyyy-MM-dd HH:mm")
            })
            .ToList();

        dgvRequests.DataSource = list;
        if (dgvRequests.Columns.Contains("RequestedBy"))
        {
            var requestedByColumn = dgvRequests.Columns["RequestedBy"];
            if (requestedByColumn is not null)
            {
                requestedByColumn.HeaderText = "Requested By";
            }
        }
    }

    private void btnSaveStock_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        var stockGroup = cmbStockGroup.SelectedItem?.ToString()?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(stockGroup) || string.IsNullOrWhiteSpace(txtStockHospital.Text))
        {
            MessageBox.Show("Stock group and hospital are required.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var saved = _adminService!.UpsertBloodStock(
            stockGroup,
            Convert.ToInt32(nudStockQty.Value),
            txtStockHospital.Text.Trim());

        MessageBox.Show(saved ? "Stock saved." : "Could not save stock.", "BloodConnect", MessageBoxButtons.OK, saved ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        RefreshStock();
    }

    private void btnRefreshStock_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshStock();
        }
    }

    private void btnDeleteStock_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedId(dgvStock, out var stockId))
        {
            MessageBox.Show("Select stock row first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var deleted = _adminService!.DeleteBloodStock(stockId);
        MessageBox.Show(deleted ? "Stock deleted." : "Could not delete stock.", "BloodConnect", MessageBoxButtons.OK, deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshStock();
    }

    private void RefreshStock()
    {
        var list = _adminService!.GetAllBloodStock()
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

    private void btnSchedule_Click(object sender, EventArgs e)
    {
        if (!Ready())
        {
            return;
        }

        if (!TryGetSelectedScheduleOption(out var selected))
        {
            MessageBox.Show("Select a row from the schedule table first.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var status = cmbScheduleStatus.SelectedItem?.ToString() ?? "Approved";
        var normalizedStatus = status.Trim();
        var resultMessage = string.Empty;
        var success = false;

        if (selected.RequestStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("This request is already completed.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        switch (normalizedStatus)
        {
            case "Approved":
                if (!selected.IsMatch)
                {
                    resultMessage = "Cannot approve. Donor blood group and request blood group do not match.";
                    break;
                }

                if (selected.RequestStatus.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    resultMessage = "Cannot approve because request is Rejected.";
                    break;
                }

                var requestApproved = selected.RequestStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase)
                    || _adminService!.UpdateRequestStatus(selected.RequestId, "Approved");

                if (!requestApproved)
                {
                    resultMessage = "Could not approve request status.";
                    break;
                }

                success = _adminService!.UpdateAppointmentStatus(selected.AppointmentId, "Approved");
                resultMessage = success
                    ? "Approved. Donor and receiver can now see each other's contact number."
                    : "Could not approve schedule.";
                break;

            case "Completed":
                success = _adminService!.CompleteRequestAndUpdateHistory(selected.RequestId);
                resultMessage = success
                    ? "Completed. Donation history updated."
                    : "Could not complete. Make sure schedule is Approved before completing.";
                break;

            case "Rejected":
                var scheduleRejected = _adminService!.UpdateAppointmentStatus(selected.AppointmentId, "Rejected");
                var requestRejected = _adminService.UpdateRequestStatus(selected.RequestId, "Rejected");
                success = scheduleRejected && requestRejected;
                resultMessage = success
                    ? "Rejected. Request and schedule status updated."
                    : "Could not reject schedule/request.";
                break;

            default:
                resultMessage = "Invalid status selected.";
                break;
        }

        MessageBox.Show(
            resultMessage,
            "BloodConnect",
            MessageBoxButtons.OK,
            success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        RefreshDonors();
        RefreshRequests();
        LoadScheduleRequests();
        RefreshReport();
    }

    private void btnRefreshReport_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            RefreshReport();
        }
    }

    private void RefreshReport()
    {
        var report = _adminService!.GenerateReport();
        lstReport.DataSource = report.Select(x => $"{x.Key}: {x.Value}").ToList();
    }

    private static bool TryGetSelectedId(DataGridView grid, out int id)
    {
        id = 0;
        if (grid.CurrentRow is null || grid.CurrentRow.Cells.Count == 0)
        {
            return false;
        }

        if (grid.Columns.Contains("DonorId"))
        {
            return int.TryParse(grid.CurrentRow.Cells["DonorId"].Value?.ToString(), out id);
        }

        if (grid.Columns.Contains("Id"))
        {
            return int.TryParse(grid.CurrentRow.Cells["Id"].Value?.ToString(), out id);
        }

        return int.TryParse(grid.CurrentRow.Cells[0].Value?.ToString(), out id);
    }

    private static string? NormalizeBlank(string value)
    {
        var text = value.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static string GetSelectedCellText(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow is null || !grid.Columns.Contains(columnName))
        {
            return string.Empty;
        }

        var value = grid.CurrentRow.Cells[columnName].Value?.ToString();
        return value?.Trim() ?? string.Empty;
    }

    private void LoadScheduleRequests()
    {
        if (_adminService is null)
        {
            return;
        }

        _scheduleOptions = BuildScheduleOptions();

        var gridRows = _scheduleOptions
            .Select(x => new
            {
                ScheduleId = x.AppointmentId,
                RequestId = x.RequestId,
                x.DonorId,
                x.ReceiverId,
                DonorGroup = x.DonorBloodGroup,
                RequestGroup = x.RequestBloodGroup,
                Match = x.IsMatch ? "Matched" : "Not Matched",
                RequestStatus = x.RequestStatus,
                ScheduleStatus = x.ScheduleStatus,
                Date = x.AppointmentDate.ToString("yyyy-MM-dd")
            })
            .ToList();

        dgvScheduleMatches.DataSource = gridRows;
        dtpScheduleDate.Value = _scheduleOptions.Count == 0
            ? DateTime.Today
            : _scheduleOptions[0].AppointmentDate.Date;
    }

    private List<ScheduleRequestOption> BuildScheduleOptions()
    {
        if (_adminService is null)
        {
            return new List<ScheduleRequestOption>();
        }

        var donors = _adminService.SearchDonors(null)
            .ToDictionary(x => x.DonorId, x => x);
        var requests = _adminService.SearchRequests(null, null)
            .ToDictionary(x => x.RequestId, x => x);

        return _adminService.SearchAppointments(null)
            .Where(x => x.RequestId.HasValue)
            .Select(x =>
            {
                var requestId = x.RequestId!.Value;
                requests.TryGetValue(requestId, out var request);
                donors.TryGetValue(x.DonorId, out var donor);

                var donorGroup = donor?.BloodGroup ?? string.Empty;
                var requestGroup = request?.BloodGroup ?? x.BloodGroup;
                var requestStatus = request?.Status ?? "Pending";
                var isMatched = !string.IsNullOrWhiteSpace(donorGroup)
                    && donorGroup.Equals(requestGroup, StringComparison.OrdinalIgnoreCase);

                return new ScheduleRequestOption
                {
                    AppointmentId = x.AppointmentId,
                    RequestId = requestId,
                    DonorId = x.DonorId,
                    ReceiverId = request?.ReceiverId ?? 0,
                    DonorBloodGroup = donorGroup,
                    RequestBloodGroup = requestGroup,
                    RequestStatus = requestStatus,
                    ScheduleStatus = x.Status,
                    AppointmentDate = x.AppointmentDate,
                    IsMatch = isMatched,
                    Display = $"Sch#{x.AppointmentId} | Req#{requestId} | D:{donorGroup} R:{requestGroup} | Req:{requestStatus} | Sch:{x.Status}"
                };
            })
            .OrderByDescending(x => x.AppointmentId)
            .ToList();
    }

    private void dgvScheduleMatches_SelectionChanged(object? sender, EventArgs e)
    {
        if (!TryGetSelectedScheduleOption(out var option))
        {
            return;
        }

        dtpScheduleDate.Value = option.AppointmentDate.Date;
    }

    private bool TryGetSelectedScheduleOption(out ScheduleRequestOption option)
    {
        option = default!;
        if (dgvScheduleMatches.CurrentRow is null || !dgvScheduleMatches.Columns.Contains("ScheduleId"))
        {
            return false;
        }

        var raw = dgvScheduleMatches.CurrentRow.Cells["ScheduleId"].Value?.ToString();
        if (!int.TryParse(raw, out var scheduleId))
        {
            return false;
        }

        var selected = _scheduleOptions.FirstOrDefault(x => x.AppointmentId == scheduleId);
        if (selected is null)
        {
            return false;
        }

        option = selected;
        return true;
    }

    private sealed class ScheduleRequestOption
    {
        public int AppointmentId { get; init; }
        public int RequestId { get; init; }
        public int DonorId { get; init; }
        public int ReceiverId { get; init; }
        public string DonorBloodGroup { get; init; } = string.Empty;
        public string RequestBloodGroup { get; init; } = string.Empty;
        public string RequestStatus { get; init; } = string.Empty;
        public string ScheduleStatus { get; init; } = string.Empty;
        public bool IsMatch { get; init; }
        public DateTime AppointmentDate { get; init; }
        public string Display { get; init; } = string.Empty;
    }

    private void tabControl1_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= tabControl1.TabPages.Count)
        {
            return;
        }

        var tabPage = tabControl1.TabPages[e.Index];
        e.DrawBackground();
        TextRenderer.DrawText(
            e.Graphics,
            tabPage.Text,
            tabControl1.Font,
            e.Bounds,
            tabPage.ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        e.DrawFocusRectangle();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void tabSchedule_Click(object sender, EventArgs e)
    {
        if (Ready())
        {
            LoadScheduleRequests();
        }
    }
}
