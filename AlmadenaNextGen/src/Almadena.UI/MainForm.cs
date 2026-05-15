using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Almadena.Core.Services;
using Almadena.Data.Repositories;

namespace Almadena.UI;

/// <summary>
/// الشاشة الرئيسية للبرنامج
/// </summary>
public partial class MainForm : Form
{
    private MenuStrip menuStrip;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblUser;
    private ToolStripStatusLabel lblDate;
    private Panel pnlMain;
    
    private Almadena.Data.DatabaseContext? _db;
    private UserSession? _currentUser;
    private UserService? _userService;

    public MainForm()
    {
        InitializeComponent();
        SetupArabicInterface();
    }

    private void InitializeComponent()
    {
        this.Text = "🏪 المدينة NextGen - نظام الكاشير المتقدم";
        this.Size = new System.Drawing.Size(1280, 800);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;
        this.BackColor = Color.FromArgb(245, 245, 245);

        // القائمة الرئيسية
        menuStrip = new MenuStrip();
        menuStrip.Font = new Font("Segoe UI", 11F);
        menuStrip.RightToLeft = RightToLeft.Yes;
        menuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);

        // قائمة المبيعات
        var salesMenu = new ToolStripMenuItem("المبيعات");
        var newSaleItem = new ToolStripMenuItem("فاتورة مبيعات جديدة", null, NewSale_Click);
        newSaleItem.ShortcutKeys = Keys.Control | Keys.S;
        salesMenu.DropDownItems.Add(newSaleItem);
        
        salesMenu.DropDownItems.Add(new ToolStripSeparator());
        salesMenu.DropDownItems.Add(new ToolStripMenuItem("عرض الفواتير", null, ViewSales_Click));
        salesMenu.DropDownItems.Add(new ToolStripMenuItem("مرتجعات المبيعات", null, SalesReturns_Click));
        menuStrip.Items.Add(salesMenu);

        // قائمة المشتريات
        var purchasesMenu = new ToolStripMenuItem("المشتريات");
        purchasesMenu.DropDownItems.Add(new ToolStripMenuItem("فاتورة مشتريات جديدة", null, (s, e) => ShowComingSoon()));
        purchasesMenu.DropDownItems.Add(new ToolStripMenuItem("أمر توريد", null, (s, e) => ShowComingSoon()));
        menuStrip.Items.Add(purchasesMenu);

        // قائمة المخازن
        var inventoryMenu = new ToolStripMenuItem("المخازن");
        inventoryMenu.DropDownItems.Add(new ToolStripMenuItem("حركة الأصناف", null, (s, e) => ShowComingSoon()));
        inventoryMenu.DropDownItems.Add(new ToolStripMenuItem("الجرد الفعلي", null, (s, e) => ShowComingSoon()));
        inventoryMenu.DropDownItems.Add(new ToolStripMenuItem("تنبيهات المخزون", null, LowStockAlert_Click));
        menuStrip.Items.Add(inventoryMenu);

        // قائمة العملاء
        var customersMenu = new ToolStripMenuItem("العملاء");
        customersMenu.DropDownItems.Add(new ToolStripMenuItem("إدارة العملاء", null, (s, e) => ShowComingSoon()));
        customersMenu.DropDownItems.Add(new ToolStripMenuItem("كشف حساب", null, (s, e) => ShowComingSoon()));
        menuStrip.Items.Add(customersMenu);

        // قائمة التقارير
        var reportsMenu = new ToolStripMenuItem("التقارير");
        reportsMenu.DropDownItems.Add(new ToolStripMenuItem("مبيعات اليوم", null, TodaySales_Click));
        reportsMenu.DropDownItems.Add(new ToolStripMenuItem("التقارير الشهرية", null, (s, e) => ShowComingSoon()));
        menuStrip.Items.Add(reportsMenu);

        // قائمة الإعدادات
        var settingsMenu = new ToolStripMenuItem("الإعدادات");
        settingsMenu.DropDownItems.Add(new ToolStripMenuItem("إدارة المستخدمين", null, Users_Click));
        settingsMenu.DropDownItems.Add(new ToolStripMenuItem("النسخ الاحتياطي", null, Backup_Click));
        settingsMenu.DropDownItems.Add(new ToolStripSeparator());
        settingsMenu.DropDownItems.Add(new ToolStripMenuItem("تسجيل الخروج", null, Logout_Click));
        settingsMenu.DropDownItems.Add(new ToolStripMenuItem("خروج", null, Exit_Click));
        menuStrip.Items.Add(settingsMenu);

        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        // اللوحة الرئيسية
        pnlMain = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20)
        };
        this.Controls.Add(pnlMain);

        // شريط الحالة
        statusStrip = new StatusStrip();
        statusStrip.Font = new Font("Segoe UI", 9F);
        statusStrip.RightToLeft = RightToLeft.Yes;

        lblUser = new ToolStripStatusLabel
        {
            Text = "المستخدم: غير متصل",
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        };
        statusStrip.Items.Add(lblUser);

        lblDate = new ToolStripStatusLabel
        {
            Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            AutoSize = true
        };
        statusStrip.Items.Add(lblDate);

        this.Controls.Add(statusStrip);

        // تحديث الوقت كل ثانية
        var timer = new Timer();
        timer.Interval = 1000;
        timer.Tick += (s, e) => lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        timer.Start();
    }

    private void SetupArabicInterface()
    {
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
    }

    /// <summary>
    /// تسجيل الدخول
    /// </summary>
    public bool Login(string username, string password)
    {
        try
        {
            _db = new Almadena.Data.DatabaseContext();
            _userService = new UserService(new UserRepository(_db));
            
            _currentUser = _userService.Login(username, password);
            
            if (_currentUser != null)
            {
                lblUser.Text = $"المستخدم: {_currentUser.FullName} ({GetRoleName(_currentUser.Role)})";
                ShowWelcomeScreen();
                return true;
            }
            
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ في تسجيل الدخول: {ex.Message}", "خطأ", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private string GetRoleName(UserRole role)
    {
        return role switch
        {
            UserRole.Cashier => "كاشير",
            UserRole.Accountant => "محاسب",
            UserRole.Admin => "مدير",
            _ => "غير معروف"
        };
    }

    private void ShowWelcomeScreen()
    {
        pnlMain.Controls.Clear();

        var welcomeLabel = new Label
        {
            Text = "مرحباً بك في نظام المدينة NextGen",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            AutoSize = true,
            Dock = DockStyle.Top
        };
        pnlMain.Controls.Add(welcomeLabel);

        var statsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(20),
            BackColor = Color.White
        };

        // إحصائيات سريعة
        AddStatCard(statsPanel, "مبيعات اليوم", "0.00 جنيه", Color.Green);
        AddStatCard(statsPanel, "فواتير اليوم", "0", Color.Blue);
        AddStatCard(statsPanel, "الأصناف منخفضة المخزون", "0", Color.Orange);

        pnlMain.Controls.Add(statsPanel);
    }

    private void AddStatCard(TableLayoutPanel panel, string title, string value, Color color)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10),
            BackColor = color,
            MinimumSize = new System.Drawing.Size(200, 120)
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 12F),
            ForeColor = Color.White,
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var valueLabel = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(titleLabel);
        panel.Controls.Add(card);
    }

    // أحداث القوائم
    private void NewSale_Click(object? sender, EventArgs e)
    {
        if (_db == null || _currentUser == null) return;

        var form = new Forms.Sales.SalesInvoiceForm();
        form.Initialize(_db, _currentUser);
        form.ShowDialog(this);
    }

    private void ViewSales_Click(object? sender, EventArgs e) => ShowComingSoon();
    private void SalesReturns_Click(object? sender, EventArgs e) => ShowComingSoon();
    
    private void LowStockAlert_Click(object? sender, EventArgs e)
    {
        if (_db == null) return;
        
        var productRepo = new ProductRepository(_db);
        var lowStockProducts = productRepo.GetLowStock();
        
        if (lowStockProducts.Count > 0)
        {
            var message = "الأصناف التالية منخفضة المخزون:\n\n";
            foreach (var p in lowStockProducts.Take(10))
            {
                message += $"• {p.NameAr} - الرصيد: {p.CurrentStock}\n";
            }
            
            MessageBox.Show(this, message, "تنبيه المخزون", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            MessageBox.Show(this, "جميع الأصناف بأرصدة جيدة", "المدينة NextGen",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void TodaySales_Click(object? sender, EventArgs e)
    {
        if (_db == null) return;
        
        var invoiceService = new InvoiceService(
            new InvoiceRepository(_db),
            new ProductRepository(_db),
            _db
        );
        
        var todaySales = invoiceService.GetTodaySales();
        var invoiceCount = invoiceService.GetTodayInvoiceCount();
        
        MessageBox.Show(this, 
            $"مبيعات اليوم: {todaySales:C}\nعدد الفواتير: {invoiceCount}",
            "مبيعات اليوم",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Users_Click(object? sender, EventArgs e) => ShowComingSoon();
    private void Backup_Click(object? sender, EventArgs e) => ShowComingSoon();
    
    private void Logout_Click(object? sender, EventArgs e)
    {
        _currentUser = null;
        lblUser.Text = "المستخدم: غير متصل";
        pnlMain.Controls.Clear();
        
        var loginForm = new LoginForm();
        if (loginForm.ShowDialog(this) == DialogResult.OK)
        {
            Login(loginForm.Username, loginForm.Password);
        }
    }

    private void Exit_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private void ShowComingSoon()
    {
        MessageBox.Show(this, "هذه الميزة قيد التطوير - ستكون متاحة قريباً", 
            "المدينة NextGen", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
