using System;
using System.Windows.Forms;

namespace Almadena.UI;

/// <summary>
/// شاشة تسجيل الدخول
/// </summary>
public partial class LoginForm : Form
{
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnCancel;
    private Label lblTitle;

    public string Username => txtUsername.Text;
    public string Password => txtPassword.Text;

    public LoginForm()
    {
        InitializeComponent();
        SetupArabicInterface();
    }

    private void InitializeComponent()
    {
        this.Text = "تسجيل الدخول - المدينة NextGen";
        this.Size = new System.Drawing.Size(450, 350);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.White;

        // العنوان
        lblTitle = new Label
        {
            Text = "🏪 المدينة NextGen\nنظام الكاشير المتقدم",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            AutoSize = false,
            Size = new System.Drawing.Size(400, 80),
            Location = new System.Drawing.Point(25, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(lblTitle);

        // اسم المستخدم
        var lblUsername = new Label
        {
            Text = "اسم المستخدم:",
            Font = new Font("Segoe UI", 11F),
            AutoSize = true,
            Location = new System.Drawing.Point(280, 120)
        };
        this.Controls.Add(lblUsername);

        txtUsername = new TextBox
        {
            Font = new Font("Segoe UI", 11F),
            Location = new System.Drawing.Point(80, 145),
            Width = 290,
            Height = 35
        };
        txtUsername.KeyPress += TxtUsername_KeyPress;
        this.Controls.Add(txtUsername);

        // كلمة المرور
        var lblPassword = new Label
        {
            Text = "كلمة المرور:",
            Font = new Font("Segoe UI", 11F),
            AutoSize = true,
            Location = new System.Drawing.Point(290, 185)
        };
        this.Controls.Add(lblPassword);

        txtPassword = new TextBox
        {
            Font = new Font("Segoe UI", 11F),
            Location = new System.Drawing.Point(80, 210),
            Width = 290,
            Height = 35,
            PasswordChar = '•',
            UseSystemPasswordChar = true
        };
        txtPassword.KeyPress += TxtPassword_KeyPress;
        this.Controls.Add(txtPassword);

        // زر تسجيل الدخول
        btnLogin = new Button
        {
            Text = "تسجيل الدخول",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Location = new System.Drawing.Point(80, 260),
            Width = 140,
            Height = 45,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnLogin.Click += BtnLogin_Click;
        this.Controls.Add(btnLogin);

        // زر إلغاء
        btnCancel = new Button
        {
            Text = "إلغاء",
            Font = new Font("Segoe UI", 11F),
            Location = new System.Drawing.Point(230, 260),
            Width = 140,
            Height = 45,
            BackColor = Color.Gray,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancel.Click += BtnCancel_Click;
        this.Controls.Add(btnCancel);

        // ملاحظة
        var lblNote = new Label
        {
            Text = "الافتراضي: admin / 1234",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new System.Drawing.Point(150, 315)
        };
        this.Controls.Add(lblNote);

        // تعيين القيم الافتراضية
        txtUsername.Text = "admin";
        txtPassword.Text = "1234";
        txtUsername.SelectAll();
    }

    private void SetupArabicInterface()
    {
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
    }

    private void TxtUsername_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            btnLogin.PerformClick();
        }
    }

    private void TxtPassword_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            btnLogin.PerformClick();
        }
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show(this, "الرجاء إدخال اسم المستخدم", "تنبيه",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show(this, "الرجاء إدخال كلمة المرور", "تنبيه",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
