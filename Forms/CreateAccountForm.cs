using BloodConnect.Models;
using BloodConnect.Services;
using Microsoft.Data.SqlClient;

namespace BloodConnect.Forms;

public partial class CreateAccountForm : Form
{
    private AuthService? _authService;
    private DonorService? _donorService;
    private ReceiverService? _receiverService;

    public string CreatedEmail { get; private set; } = string.Empty;

    public CreateAccountForm()
    {
        InitializeComponent();
        Text = "Registration";
        lblHeader.Text = "Registration";
        btnCreate.Text = "Register";
        cmbRole.SelectedIndex = 0;
        InitializeBloodGroupInput();
        txtPassword.UseSystemPasswordChar = true;
        txtConfirmPassword.UseSystemPasswordChar = true;
        UpdateRoleFields();
    }

    public CreateAccountForm(
        AuthService authService,
        DonorService donorService,
        ReceiverService receiverService) : this()
    {
        _authService = authService;
        _donorService = donorService;
        _receiverService = receiverService;
    }

    private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateRoleFields();
    }

    private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
    {
        var show = chkShowPassword.Checked;
        txtPassword.UseSystemPasswordChar = !show;
        txtConfirmPassword.UseSystemPasswordChar = !show;
    }

    private void UpdateRoleFields()
    {
        var isDonor = SelectedRole == Roles.Donor;
        lblBloodGroup.Text = "Blood Group";

        lblBloodGroup.Visible = isDonor;
        cmbBloodGroup.Visible = isDonor;
        lblAge.Visible = isDonor;
        nudAge.Visible = isDonor;
        lblLastDonation.Visible = isDonor;
        dtpLastDonation.Visible = isDonor;

        if (!isDonor)
        {
            dtpLastDonation.Checked = false;
            cmbBloodGroup.SelectedIndex = -1;
        }
        else if (cmbBloodGroup.Items.Count > 0 && cmbBloodGroup.SelectedIndex < 0)
        {
            cmbBloodGroup.SelectedIndex = 0;
        }
    }

    private string SelectedRole => cmbRole.SelectedItem?.ToString() ?? Roles.Receiver;

    private void btnCreate_Click(object sender, EventArgs e)
    {
        try
        {
            if (_authService is null || _donorService is null || _receiverService is null)
            {
                MessageBox.Show("Services are not initialized.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var role = SelectedRole;
            var name = txtName.Text.Trim();
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;
            var confirmPassword = txtConfirmPassword.Text;
            var phone = txtPhone.Text.Trim();
            var address = txtAddress.Text.Trim();
            var bloodGroup = GetBloodGroupText();

            if (HasAnyBlank(name, email, password, confirmPassword, phone, address))
            {
                MessageBox.Show("Please fill all required fields.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                MessageBox.Show("Password and Confirm Password must match.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (role == Roles.Donor && string.IsNullOrWhiteSpace(bloodGroup))
            {
                MessageBox.Show("Please select blood group for donor registration.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Receivers do not need blood group; DB column is NVARCHAR(5), so keep this short.
            if (role != Roles.Donor && string.IsNullOrWhiteSpace(bloodGroup))
            {
                bloodGroup = "N/A";
            }

            var userId = _authService.RegisterUser(name, email, password, role);
            if (userId < 0)
            {
                MessageBox.Show("Email already exists.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool profileSaved;

            if (role == Roles.Donor)
            {
                profileSaved = _donorService.UpsertDonorProfile(
                    userId,
                    bloodGroup,
                    Convert.ToInt32(nudAge.Value),
                    phone,
                    address,
                    dtpLastDonation.Checked ? dtpLastDonation.Value.Date : null);
            }
            else
            {
                profileSaved = _receiverService.UpsertReceiverProfile(
                    userId,
                    bloodGroup,
                    phone,
                    address);
            }

            if (!profileSaved)
            {
                MessageBox.Show("Account created, but profile could not be saved.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedEmail = email;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Database error while creating account.\n\n{ex.Message}",
                "BloodConnect",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Registration failed.\n\n{ex.Message}",
                "BloodConnect",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static bool HasAnyBlank(params string[] values)
    {
        return values.Any(string.IsNullOrWhiteSpace);
    }

    private void InitializeBloodGroupInput()
    {
        if (cmbBloodGroup.Items.Count > 0 && cmbBloodGroup.SelectedIndex < 0)
        {
            cmbBloodGroup.SelectedIndex = 0;
        }
    }

    private string GetBloodGroupText()
    {
        return (cmbBloodGroup.SelectedItem?.ToString() ?? cmbBloodGroup.Text).Trim();
    }
}
