using BloodConnect.Models;
using BloodConnect.Services;

namespace BloodConnect.Forms;

public partial class LoginForm : Form
{
    private AuthService? _authService;
    private DonorService? _donorService;
    private ReceiverService? _receiverService;
    private AdminService? _adminService;

    public LoginForm()
    {
        InitializeComponent();
        lnkCreateAccount.Text = "Registration";
    }

    public LoginForm(
        AuthService authService,
        DonorService donorService,
        ReceiverService receiverService,
        AdminService adminService) : this()
    {
        _authService = authService;
        _donorService = donorService;
        _receiverService = receiverService;
        _adminService = adminService;
    }

    private bool ServicesReady()
    {
        if (_authService is not null && _donorService is not null && _receiverService is not null && _adminService is not null)
        {
            return true;
        }

        MessageBox.Show(
            "Services are not initialized. Start the app from Program.cs.",
            "BloodConnect",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        return false;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        btnLogin.Enabled = false;
        UseWaitCursor = true;
        try
        {
            if (!ServicesReady())
            {
                return;
            }

            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter email and password.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _authService!.Login(email, password);
            if (user is null)
            {
                MessageBox.Show("Invalid email or password.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var normalizedRole = (user.Role ?? string.Empty).Trim();
            Form? dashboard = null;

            if (string.Equals(normalizedRole, Roles.Donor, StringComparison.OrdinalIgnoreCase))
            {
                dashboard = new DonorDashboardForm(user, _donorService!);
            }
            else if (string.Equals(normalizedRole, Roles.Receiver, StringComparison.OrdinalIgnoreCase))
            {
                dashboard = new ReceiverDashboardForm(user, _receiverService!);
            }
            else if (string.Equals(normalizedRole, Roles.Admin, StringComparison.OrdinalIgnoreCase))
            {
                dashboard = new AdminDashboardForm(_adminService!);
            }

            if (dashboard is null)
            {
                MessageBox.Show(
                    $"This account has unsupported role value: '{user.Role}'.",
                    "BloodConnect",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            dashboard.ShowInTaskbar = false;
            dashboard.StartPosition = FormStartPosition.CenterScreen;
            dashboard.WindowState = FormWindowState.Normal;
            dashboard.Shown += (_, _) =>
            {
                dashboard.BringToFront();
                dashboard.Activate();
            };
            WindowState = FormWindowState.Normal;
            Activate();
            dashboard.ShowDialog(this);
            txtPassword.Clear();
            txtPassword.Focus();
            return;
        }
        catch (Exception ex)
        {
            Show();
            MessageBox.Show(
                $"Login or dashboard open failed.\n\n{ex.Message}",
                "BloodConnect",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            btnLogin.Enabled = true;
        }
    }

    private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        if (!ServicesReady())
        {
            return;
        }

        using var createForm = new CreateAccountForm(_authService!, _donorService!, _receiverService!);
        if (createForm.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        txtEmail.Text = createForm.CreatedEmail;
        txtPassword.Clear();
        txtPassword.Focus();

        MessageBox.Show("Account created. Please login.", "BloodConnect", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void cardPanel_Paint(object sender, PaintEventArgs e)
    {
    }
}
