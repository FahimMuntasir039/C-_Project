namespace BloodConnect.Forms;

partial class AdminDashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        btnLogout = new Button();
        lblWelcome = new Label();
        topPanel = new Panel();
        tabControl1 = new TabControl();
        tabDonors = new TabPage();
        btnApproveDonorSchedule = new Button();
        cmbDonorFilterGroup = new ComboBox();
        dgvDonors = new DataGridView();
        btnDeleteDonor = new Button();
        btnSearchDonors = new Button();
        label1 = new Label();
        tabRequests = new TabPage();
        dgvRequests = new DataGridView();
        btnDeleteRequest = new Button();
        btnReject = new Button();
        btnApprove = new Button();
        btnSearchRequests = new Button();
        cmbRequestFilterGroup = new ComboBox();
        cmbStatusFilter = new ComboBox();
        label3 = new Label();
        label2 = new Label();
        tabStock = new TabPage();
        dgvStock = new DataGridView();
        btnDeleteStock = new Button();
        btnRefreshStock = new Button();
        btnSaveStock = new Button();
        txtStockHospital = new TextBox();
        cmbStockGroup = new ComboBox();
        nudStockQty = new NumericUpDown();
        label6 = new Label();
        label5 = new Label();
        label4 = new Label();
        tabSchedule = new TabPage();
        dgvScheduleMatches = new DataGridView();
        btnRefreshSchedule = new Button();
        btnSchedule = new Button();
        cmbScheduleStatus = new ComboBox();
        dtpScheduleDate = new DateTimePicker();
        label8 = new Label();
        label7 = new Label();
        tabReport = new TabPage();
        lstReport = new ListBox();
        btnRefreshReport = new Button();
        topPanel.SuspendLayout();
        tabControl1.SuspendLayout();
        tabDonors.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDonors).BeginInit();
        tabRequests.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
        tabStock.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStockQty).BeginInit();
        tabSchedule.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvScheduleMatches).BeginInit();
        tabReport.SuspendLayout();
        SuspendLayout();
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(1259, 19);
        btnLogout.Margin = new Padding(3, 4, 3, 4);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(91, 40);
        btnLogout.TabIndex = 1;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.White;
        lblWelcome.Location = new Point(18, 24);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(275, 28);
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Welcome Admin Dashboard";
        // 
        // topPanel
        // 
        topPanel.BackColor = Color.FromArgb(33, 37, 41);
        topPanel.Controls.Add(lblWelcome);
        topPanel.Controls.Add(btnLogout);
        topPanel.Dock = DockStyle.Top;
        topPanel.ForeColor = Color.Red;
        topPanel.Location = new Point(0, 0);
        topPanel.Margin = new Padding(3, 4, 3, 4);
        topPanel.Name = "topPanel";
        topPanel.Size = new Size(1371, 77);
        topPanel.TabIndex = 0;
        // 
        // tabControl1
        // 
        tabControl1.Controls.Add(tabDonors);
        tabControl1.Controls.Add(tabRequests);
        tabControl1.Controls.Add(tabStock);
        tabControl1.Controls.Add(tabSchedule);
        tabControl1.Controls.Add(tabReport);
        tabControl1.Dock = DockStyle.Fill;
        tabControl1.Font = new Font("Segoe UI", 12F);
        tabControl1.ItemSize = new Size(190, 40);
        tabControl1.Location = new Point(0, 77);
        tabControl1.Margin = new Padding(3, 4, 3, 4);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new Size(1371, 883);
        tabControl1.SizeMode = TabSizeMode.Fixed;
        tabControl1.TabIndex = 1;
        // 
        // tabDonors
        // 
        tabDonors.Controls.Add(btnApproveDonorSchedule);
        tabDonors.Controls.Add(cmbDonorFilterGroup);
        tabDonors.Controls.Add(dgvDonors);
        tabDonors.Controls.Add(btnDeleteDonor);
        tabDonors.Controls.Add(btnSearchDonors);
        tabDonors.Controls.Add(label1);
        tabDonors.Location = new Point(4, 44);
        tabDonors.Margin = new Padding(3, 4, 3, 4);
        tabDonors.Name = "tabDonors";
        tabDonors.Padding = new Padding(3, 4, 3, 4);
        tabDonors.Size = new Size(1363, 835);
        tabDonors.TabIndex = 0;
        tabDonors.Text = "Manage Donors";
        tabDonors.UseVisualStyleBackColor = true;
        // 
        // btnApproveDonorSchedule
        // 
        btnApproveDonorSchedule.Location = new Point(575, 32);
        btnApproveDonorSchedule.Margin = new Padding(3, 4, 3, 4);
        btnApproveDonorSchedule.Name = "btnApproveDonorSchedule";
        btnApproveDonorSchedule.Size = new Size(215, 37);
        btnApproveDonorSchedule.TabIndex = 6;
        btnApproveDonorSchedule.Text = "Approve Schedule";
        btnApproveDonorSchedule.UseVisualStyleBackColor = true;
        btnApproveDonorSchedule.Click += btnApproveDonorSchedule_Click;
        // 
        // cmbDonorFilterGroup
        // 
        cmbDonorFilterGroup.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDonorFilterGroup.FormattingEnabled = true;
        cmbDonorFilterGroup.Items.AddRange(new object[] { "*", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbDonorFilterGroup.Location = new Point(172, 33);
        cmbDonorFilterGroup.Margin = new Padding(3, 4, 3, 4);
        cmbDonorFilterGroup.Name = "cmbDonorFilterGroup";
        cmbDonorFilterGroup.Size = new Size(104, 36);
        cmbDonorFilterGroup.TabIndex = 5;
        // 
        // dgvDonors
        // 
        dgvDonors.AllowUserToAddRows = false;
        dgvDonors.AllowUserToDeleteRows = false;
        dgvDonors.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDonors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvDonors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvDonors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvDonors.DefaultCellStyle = dataGridViewCellStyle2;
        dgvDonors.Location = new Point(32, 89);
        dgvDonors.Margin = new Padding(3, 4, 3, 4);
        dgvDonors.MultiSelect = false;
        dgvDonors.Name = "dgvDonors";
        dgvDonors.ReadOnly = true;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Control;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        dgvDonors.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvDonors.RowHeadersWidth = 51;
        dgvDonors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDonors.Size = new Size(1299, 697);
        dgvDonors.TabIndex = 4;
        // 
        // btnDeleteDonor
        // 
        btnDeleteDonor.Location = new Point(397, 32);
        btnDeleteDonor.Margin = new Padding(3, 4, 3, 4);
        btnDeleteDonor.Name = "btnDeleteDonor";
        btnDeleteDonor.Size = new Size(171, 37);
        btnDeleteDonor.TabIndex = 3;
        btnDeleteDonor.Text = "Delete Selected Donor";
        btnDeleteDonor.UseVisualStyleBackColor = true;
        btnDeleteDonor.Click += btnDeleteDonor_Click;
        // 
        // btnSearchDonors
        // 
        btnSearchDonors.Location = new Point(284, 32);
        btnSearchDonors.Margin = new Padding(3, 4, 3, 4);
        btnSearchDonors.Name = "btnSearchDonors";
        btnSearchDonors.Size = new Size(91, 37);
        btnSearchDonors.TabIndex = 2;
        btnSearchDonors.Text = "Search";
        btnSearchDonors.UseVisualStyleBackColor = true;
        btnSearchDonors.Click += btnSearchDonors_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(32, 37);
        label1.Name = "label1";
        label1.Size = new Size(129, 28);
        label1.TabIndex = 0;
        label1.Text = "Blood Group:";
        // 
        // tabRequests
        // 
        tabRequests.Controls.Add(dgvRequests);
        tabRequests.Controls.Add(btnDeleteRequest);
        tabRequests.Controls.Add(btnReject);
        tabRequests.Controls.Add(btnApprove);
        tabRequests.Controls.Add(btnSearchRequests);
        tabRequests.Controls.Add(cmbRequestFilterGroup);
        tabRequests.Controls.Add(cmbStatusFilter);
        tabRequests.Controls.Add(label3);
        tabRequests.Controls.Add(label2);
        tabRequests.Location = new Point(4, 44);
        tabRequests.Margin = new Padding(3, 4, 3, 4);
        tabRequests.Name = "tabRequests";
        tabRequests.Padding = new Padding(3, 4, 3, 4);
        tabRequests.Size = new Size(1363, 835);
        tabRequests.TabIndex = 1;
        tabRequests.Text = "Manage Requests";
        tabRequests.UseVisualStyleBackColor = true;
        // 
        // dgvRequests
        // 
        dgvRequests.AllowUserToAddRows = false;
        dgvRequests.AllowUserToDeleteRows = false;
        dgvRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = SystemColors.Control;
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgvRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = SystemColors.Window;
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
        dgvRequests.DefaultCellStyle = dataGridViewCellStyle5;
        dgvRequests.Location = new Point(32, 89);
        dgvRequests.Margin = new Padding(3, 4, 3, 4);
        dgvRequests.MultiSelect = false;
        dgvRequests.Name = "dgvRequests";
        dgvRequests.ReadOnly = true;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Control;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        dgvRequests.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvRequests.RowHeadersWidth = 51;
        dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRequests.Size = new Size(1299, 697);
        dgvRequests.TabIndex = 8;
        // 
        // btnDeleteRequest
        // 
        btnDeleteRequest.Location = new Point(868, 32);
        btnDeleteRequest.Margin = new Padding(3, 4, 3, 4);
        btnDeleteRequest.Name = "btnDeleteRequest";
        btnDeleteRequest.Size = new Size(137, 37);
        btnDeleteRequest.TabIndex = 7;
        btnDeleteRequest.Text = "Delete Selected";
        btnDeleteRequest.UseVisualStyleBackColor = true;
        btnDeleteRequest.Click += btnDeleteRequest_Click;
        // 
        // btnReject
        // 
        btnReject.Location = new Point(769, 32);
        btnReject.Margin = new Padding(3, 4, 3, 4);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(91, 37);
        btnReject.TabIndex = 6;
        btnReject.Text = "Reject";
        btnReject.UseVisualStyleBackColor = true;
        btnReject.Click += btnReject_Click;
        // 
        // btnApprove
        // 
        btnApprove.Location = new Point(590, 32);
        btnApprove.Margin = new Padding(3, 4, 3, 4);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(170, 37);
        btnApprove.TabIndex = 5;
        btnApprove.Text = "Approve";
        btnApprove.UseVisualStyleBackColor = true;
        btnApprove.Click += btnApprove_Click;
        // 
        // btnSearchRequests
        // 
        btnSearchRequests.Location = new Point(491, 32);
        btnSearchRequests.Margin = new Padding(3, 4, 3, 4);
        btnSearchRequests.Name = "btnSearchRequests";
        btnSearchRequests.Size = new Size(91, 37);
        btnSearchRequests.TabIndex = 4;
        btnSearchRequests.Text = "Search";
        btnSearchRequests.UseVisualStyleBackColor = true;
        btnSearchRequests.Click += btnSearchRequests_Click;
        // 
        // cmbRequestFilterGroup
        // 
        cmbRequestFilterGroup.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRequestFilterGroup.FormattingEnabled = true;
        cmbRequestFilterGroup.Items.AddRange(new object[] { "*", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbRequestFilterGroup.Location = new Point(372, 36);
        cmbRequestFilterGroup.Margin = new Padding(3, 4, 3, 4);
        cmbRequestFilterGroup.Name = "cmbRequestFilterGroup";
        cmbRequestFilterGroup.Size = new Size(114, 36);
        cmbRequestFilterGroup.TabIndex = 3;
        // 
        // cmbStatusFilter
        // 
        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatusFilter.FormattingEnabled = true;
        cmbStatusFilter.Items.AddRange(new object[] { "*", "Pending", "Approved", "Rejected" });
        cmbStatusFilter.Location = new Point(87, 36);
        cmbStatusFilter.Margin = new Padding(3, 4, 3, 4);
        cmbStatusFilter.Name = "cmbStatusFilter";
        cmbStatusFilter.Size = new Size(125, 36);
        cmbStatusFilter.TabIndex = 1;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(235, 40);
        label3.Name = "label3";
        label3.Size = new Size(129, 28);
        label3.TabIndex = 2;
        label3.Text = "Blood Group:";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(32, 40);
        label2.Name = "label2";
        label2.Size = new Size(69, 28);
        label2.TabIndex = 0;
        label2.Text = "Status:";
        // 
        // tabStock
        // 
        tabStock.Controls.Add(dgvStock);
        tabStock.Controls.Add(btnDeleteStock);
        tabStock.Controls.Add(btnRefreshStock);
        tabStock.Controls.Add(btnSaveStock);
        tabStock.Controls.Add(txtStockHospital);
        tabStock.Controls.Add(cmbStockGroup);
        tabStock.Controls.Add(nudStockQty);
        tabStock.Controls.Add(label6);
        tabStock.Controls.Add(label5);
        tabStock.Controls.Add(label4);
        tabStock.Location = new Point(4, 44);
        tabStock.Margin = new Padding(3, 4, 3, 4);
        tabStock.Name = "tabStock";
        tabStock.Padding = new Padding(3, 4, 3, 4);
        tabStock.Size = new Size(1363, 835);
        tabStock.TabIndex = 2;
        tabStock.Text = "Manage Stock";
        tabStock.UseVisualStyleBackColor = true;
        // 
        // dgvStock
        // 
        dgvStock.AllowUserToAddRows = false;
        dgvStock.AllowUserToDeleteRows = false;
        dgvStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = SystemColors.Control;
        dataGridViewCellStyle7.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
        dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
        dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle8.BackColor = SystemColors.Window;
        dataGridViewCellStyle8.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
        dgvStock.DefaultCellStyle = dataGridViewCellStyle8;
        dgvStock.Location = new Point(32, 89);
        dgvStock.Margin = new Padding(3, 4, 3, 4);
        dgvStock.MultiSelect = false;
        dgvStock.Name = "dgvStock";
        dgvStock.ReadOnly = true;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = SystemColors.Control;
        dataGridViewCellStyle9.Font = new Font("Segoe UI", 12F);
        dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
        dgvStock.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
        dgvStock.RowHeadersWidth = 51;
        dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStock.Size = new Size(1299, 697);
        dgvStock.TabIndex = 9;
        // 
        // btnDeleteStock
        // 
        btnDeleteStock.Location = new Point(962, 32);
        btnDeleteStock.Margin = new Padding(3, 4, 3, 4);
        btnDeleteStock.Name = "btnDeleteStock";
        btnDeleteStock.Size = new Size(120, 37);
        btnDeleteStock.TabIndex = 8;
        btnDeleteStock.Text = "Delete Selected";
        btnDeleteStock.UseVisualStyleBackColor = true;
        btnDeleteStock.Click += btnDeleteStock_Click;
        // 
        // btnRefreshStock
        // 
        btnRefreshStock.Location = new Point(864, 32);
        btnRefreshStock.Margin = new Padding(3, 4, 3, 4);
        btnRefreshStock.Name = "btnRefreshStock";
        btnRefreshStock.Size = new Size(91, 37);
        btnRefreshStock.TabIndex = 7;
        btnRefreshStock.Text = "Refresh";
        btnRefreshStock.UseVisualStyleBackColor = true;
        btnRefreshStock.Click += btnRefreshStock_Click;
        // 
        // btnSaveStock
        // 
        btnSaveStock.Location = new Point(766, 32);
        btnSaveStock.Margin = new Padding(3, 4, 3, 4);
        btnSaveStock.Name = "btnSaveStock";
        btnSaveStock.Size = new Size(91, 37);
        btnSaveStock.TabIndex = 6;
        btnSaveStock.Text = "Save";
        btnSaveStock.UseVisualStyleBackColor = true;
        btnSaveStock.Click += btnSaveStock_Click;
        // 
        // txtStockHospital
        // 
        txtStockHospital.Location = new Point(535, 36);
        txtStockHospital.Margin = new Padding(3, 4, 3, 4);
        txtStockHospital.Name = "txtStockHospital";
        txtStockHospital.Size = new Size(217, 34);
        txtStockHospital.TabIndex = 5;
        // 
        // cmbStockGroup
        // 
        cmbStockGroup.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStockGroup.FormattingEnabled = true;
        cmbStockGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbStockGroup.Location = new Point(112, 36);
        cmbStockGroup.Margin = new Padding(3, 4, 3, 4);
        cmbStockGroup.Name = "cmbStockGroup";
        cmbStockGroup.Size = new Size(114, 36);
        cmbStockGroup.TabIndex = 1;
        // 
        // nudStockQty
        // 
        nudStockQty.Location = new Point(334, 36);
        nudStockQty.Margin = new Padding(3, 4, 3, 4);
        nudStockQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudStockQty.Name = "nudStockQty";
        nudStockQty.Size = new Size(80, 34);
        nudStockQty.TabIndex = 3;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(437, 40);
        label6.Name = "label6";
        label6.Size = new Size(89, 28);
        label6.TabIndex = 4;
        label6.Text = "Hospital:";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(245, 40);
        label5.Name = "label5";
        label5.Size = new Size(92, 28);
        label5.TabIndex = 2;
        label5.Text = "Quantity:";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(32, 40);
        label4.Name = "label4";
        label4.Size = new Size(72, 28);
        label4.TabIndex = 0;
        label4.Text = "Group:";
        // 
        // tabSchedule
        // 
        tabSchedule.Controls.Add(dgvScheduleMatches);
        tabSchedule.Controls.Add(btnRefreshSchedule);
        tabSchedule.Controls.Add(btnSchedule);
        tabSchedule.Controls.Add(cmbScheduleStatus);
        tabSchedule.Controls.Add(dtpScheduleDate);
        tabSchedule.Controls.Add(label8);
        tabSchedule.Controls.Add(label7);
        tabSchedule.Location = new Point(4, 44);
        tabSchedule.Margin = new Padding(3, 4, 3, 4);
        tabSchedule.Name = "tabSchedule";
        tabSchedule.Padding = new Padding(3, 4, 3, 4);
        tabSchedule.Size = new Size(1363, 835);
        tabSchedule.TabIndex = 3;
        tabSchedule.Text = "Schedule";
        tabSchedule.UseVisualStyleBackColor = true;
        tabSchedule.Click += tabSchedule_Click;
        // 
        // dgvScheduleMatches
        // 
        dgvScheduleMatches.AllowUserToAddRows = false;
        dgvScheduleMatches.AllowUserToDeleteRows = false;
        dgvScheduleMatches.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvScheduleMatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvScheduleMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvScheduleMatches.Location = new Point(32, 147);
        dgvScheduleMatches.Margin = new Padding(3, 4, 3, 4);
        dgvScheduleMatches.MultiSelect = false;
        dgvScheduleMatches.Name = "dgvScheduleMatches";
        dgvScheduleMatches.ReadOnly = true;
        dgvScheduleMatches.RowHeadersWidth = 51;
        dgvScheduleMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvScheduleMatches.Size = new Size(1299, 639);
        dgvScheduleMatches.TabIndex = 8;
        // 
        // btnRefreshSchedule
        // 
        btnRefreshSchedule.Location = new Point(378, 82);
        btnRefreshSchedule.Margin = new Padding(3, 4, 3, 4);
        btnRefreshSchedule.Name = "btnRefreshSchedule";
        btnRefreshSchedule.Size = new Size(112, 41);
        btnRefreshSchedule.TabIndex = 7;
        btnRefreshSchedule.Text = "Refresh";
        btnRefreshSchedule.UseVisualStyleBackColor = true;
        btnRefreshSchedule.Click += tabSchedule_Click;
        // 
        // btnSchedule
        // 
        btnSchedule.Location = new Point(203, 82);
        btnSchedule.Margin = new Padding(3, 4, 3, 4);
        btnSchedule.Name = "btnSchedule";
        btnSchedule.Size = new Size(160, 41);
        btnSchedule.TabIndex = 5;
        btnSchedule.Text = "Apply Status";
        btnSchedule.UseVisualStyleBackColor = true;
        btnSchedule.Click += btnSchedule_Click;
        // 
        // cmbScheduleStatus
        // 
        cmbScheduleStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScheduleStatus.FormattingEnabled = true;
        cmbScheduleStatus.Items.AddRange(new object[] { "Approved", "Completed", "Rejected" });
        cmbScheduleStatus.Location = new Point(32, 86);
        cmbScheduleStatus.Margin = new Padding(3, 4, 3, 4);
        cmbScheduleStatus.Name = "cmbScheduleStatus";
        cmbScheduleStatus.Size = new Size(148, 36);
        cmbScheduleStatus.TabIndex = 4;
        // 
        // dtpScheduleDate
        // 
        dtpScheduleDate.Format = DateTimePickerFormat.Short;
        dtpScheduleDate.Location = new Point(1088, 84);
        dtpScheduleDate.Margin = new Padding(3, 4, 3, 4);
        dtpScheduleDate.Name = "dtpScheduleDate";
        dtpScheduleDate.Size = new Size(114, 34);
        dtpScheduleDate.TabIndex = 2;
        dtpScheduleDate.Visible = false;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(32, 55);
        label8.Name = "label8";
        label8.Size = new Size(111, 28);
        label8.TabIndex = 3;
        label8.Text = "Set Status:";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(32, 24);
        label7.Name = "label7";
        label7.Size = new Size(205, 28);
        label7.TabIndex = 0;
        label7.Text = "Select a schedule row";
        // 
        // tabReport
        // 
        tabReport.Controls.Add(lstReport);
        tabReport.Controls.Add(btnRefreshReport);
        tabReport.Location = new Point(4, 44);
        tabReport.Margin = new Padding(3, 4, 3, 4);
        tabReport.Name = "tabReport";
        tabReport.Padding = new Padding(3, 4, 3, 4);
        tabReport.Size = new Size(1363, 835);
        tabReport.TabIndex = 4;
        tabReport.Text = "Report";
        tabReport.UseVisualStyleBackColor = true;
        // 
        // lstReport
        // 
        lstReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstReport.Font = new Font("Segoe UI", 11F);
        lstReport.FormattingEnabled = true;
        lstReport.Location = new Point(32, 89);
        lstReport.Margin = new Padding(3, 4, 3, 4);
        lstReport.Name = "lstReport";
        lstReport.Size = new Size(1299, 679);
        lstReport.TabIndex = 1;
        // 
        // btnRefreshReport
        // 
        btnRefreshReport.Location = new Point(32, 32);
        btnRefreshReport.Margin = new Padding(3, 4, 3, 4);
        btnRefreshReport.Name = "btnRefreshReport";
        btnRefreshReport.Size = new Size(126, 37);
        btnRefreshReport.TabIndex = 0;
        btnRefreshReport.Text = "Refresh Report";
        btnRefreshReport.UseVisualStyleBackColor = true;
        btnRefreshReport.Click += btnRefreshReport_Click;
        // 
        // AdminDashboardForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1371, 960);
        Controls.Add(tabControl1);
        Controls.Add(topPanel);
        Margin = new Padding(3, 4, 3, 4);
        Name = "AdminDashboardForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Admin Dashboard";
        Load += AdminDashboardForm_Load;
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        tabControl1.ResumeLayout(false);
        tabDonors.ResumeLayout(false);
        tabDonors.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDonors).EndInit();
        tabRequests.ResumeLayout(false);
        tabRequests.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
        tabStock.ResumeLayout(false);
        tabStock.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStockQty).EndInit();
        tabSchedule.ResumeLayout(false);
        tabSchedule.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvScheduleMatches).EndInit();
        tabReport.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Button btnLogout;
    private Label lblWelcome;
    private Panel topPanel;
    internal TabControl tabControl1;
    private TabPage tabDonors;
    private DataGridView dgvDonors;
    private Button btnDeleteDonor;
    private Button btnSearchDonors;
    private Label label1;
    private TabPage tabRequests;
    private DataGridView dgvRequests;
    private Button btnDeleteRequest;
    private Button btnReject;
    private Button btnApprove;
    private Button btnSearchRequests;
    private ComboBox cmbRequestFilterGroup;
    private ComboBox cmbStatusFilter;
    private Label label3;
    private Label label2;
    private TabPage tabStock;
    private DataGridView dgvStock;
    private Button btnDeleteStock;
    private Button btnRefreshStock;
    private Button btnSaveStock;
    private TextBox txtStockHospital;
    private ComboBox cmbStockGroup;
    private NumericUpDown nudStockQty;
    private Label label6;
    private Label label5;
    private Label label4;
    private TabPage tabSchedule;
    private DataGridView dgvScheduleMatches;
    private Button btnRefreshSchedule;
    private Button btnSchedule;
    private ComboBox cmbScheduleStatus;
    private DateTimePicker dtpScheduleDate;
    private Label label8;
    private Label label7;
    private TabPage tabReport;
    private ListBox lstReport;
    private Button btnRefreshReport;
    private ComboBox cmbDonorFilterGroup;
    private Button btnApproveDonorSchedule;
}

