using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Almadena.Data;
using Almadena.Data.Repositories;

namespace Almadena.UI;

/// <summary>
/// الشاشة الرئيسية للتطبيق
/// </summary>
public partial class MainForm : Form
{
    private readonly DatabaseContext _dbContext;
    private UserSession? _currentUser;

    public MainForm()
    {
        _dbContext = new DatabaseContext();
        
        InitializeComponent();
        SetupMainMenu();
    }

    private void InitializeComponent()
    {
        this.Text = "🏪 المدينة NextGen - النظام الرئيسي";
        this.Size = new System.Drawing.Size(1280, 800);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;
        this.IsMdiContainer = true;
        
        // أيقونة التطبيق (مؤقتة)
        this.Icon = null;
    }

    private void SetupMainMenu()
    {
        // شريط القوائم
        var menuStrip = new MenuStrip();
        menuStrip.RightToLeft = RightToLeft.Yes;
        menuStrip.Font = new Font("Segoe UI", 11F);

        // قائمة المبيعات
        var salesMenu = new ToolStripMenuItem("📁 المبيعات");
        salesMenu.DropDownItems.Add("فاتورة مبيعات جديدة", null, (s, e) => OpenSalesInvoice());
        salesMenu.DropDownItems.Add("عرض الفواتير", null, (s, e) => ShowMessage("قريباً"));
        salesMenu.DropDownItems.Add("مرتجع مبيعات", null, (s, e) => ShowMessage("قريباً"));

        // قائمة المشتريات
        var purchasesMenu = new ToolStripMenuItem("📁 مشتريات");
        purchasesMenu.DropDownItems.Add("فاتورة مشتريات", null, (s, e) => ShowMessage("قريباً"));
        purchasesMenu.DropDownItems.Add("أمر توريد", null, (s, e) => ShowMessage("قريباً"));

        // قائمة المخازن
        var inventoryMenu = new ToolStripMenuItem("📁 مخازن");
        inventoryMenu.DropDownItems.Add("حركة مخزون", null, (s, e) => ShowMessage("قريباً"));
        inventoryMenu.DropDownItems.Add("جرد فعلي", null, (s, e) => ShowMessage("قريباً"));

        // قائمة العملاء
        var customersMenu = new ToolStripMenuItem("📁 عملاء");
        customersMenu.DropDownItems.Add("إضافة عميل", null, (s, e) => ShowMessage("قريباً"));
        customersMenu.DropDownItems.Add("كشف حساب", null, (s, e) => ShowMessage("قريباً"));

        // قائمة الصندوق
        var cashboxMenu = new ToolStripMenuItem("📁 صندوق");
        cashboxMenu.DropDownItems.Add("حركة نقدية", null, (s, e) => ShowMessage("قريباً"));
        cashboxMenu.DropDownItems.Add("ختام اليوم", null, (s, e) => ShowMessage("قريباً"));

        // قائمة التقارير
        var reportsMenu = new ToolStripMenuItem("📁 تقارير");
        reportsMenu.DropDownItems.Add("مبيعات اليوم", null, (s, e) => ShowMessage("قريباً"));
        reportsMenu.DropDownItems.Add("تقرير شهري", null, (s, e) => ShowMessage("قريباً"));

        // قائمة الإعدادات
        var settingsMenu = new ToolStripMenuItem("⚙️ إعدادات");
        settingsMenu.DropDownItems.Add("المستخدمين", null, (s, e) => ShowMessage("قريباً"));
        settingsMenu.DropDownItems.Add("نسخ احتياطي", null, (s, e) => ShowMessage("قريباً"));
        settingsMenu.DropDownItems.Add("بيانات المنشأة", null, (s, e) => ShowMessage("قريباً"));

        menuStrip.Items.AddRange(new ToolStripItem[] {
            salesMenu, purchasesMenu, inventoryMenu,
            customersMenu, cashboxMenu, reportsMenu, settingsMenu
        });

        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        // شريط الحالة
        var statusStrip = new StatusStrip();
        statusStrip.RightToLeft = RightToLeft.Yes;
        statusStrip.Font = new Font("Segoe UI", 9F);

        var lblUser = new ToolStripStatusLabel($"المستخدم: {_currentUser?.FullName ?? \"غير مسجل\"}");
        var lblDate = new ToolStripStatusLabel($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        var lblVersion = new ToolStripStatusLabel("الإصدار: 1.0.0");

        statusStrip.Items.AddRange(new ToolStripItem[] { lblUser, lblDate, lblVersion });
        this.Controls.Add(statusStrip);

        // تحديث الوقت كل ثانية
        var timer = new Timer { Interval = 1000 };
        timer.Tick += (s, e) => lblDate.Text = $"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        timer.Start();
    }

    private void OpenSalesInvoice()
    {
        try
        {
            var form = new Forms.Sales.SalesInvoiceForm(_dbContext, _currentUser);
            form.MdiParent = this;
            form.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"خطأ في فتح شاشة المبيعات: {ex.Message}", 
                "المدينة NextGen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowMessage(string message)
    {
        MessageBox.Show(this, $"{message}\n\nهذه الشاشة قيد التطوير", 
            "المدينة NextGen", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// نقطة الدخول الرئيسية للتطبيق
    /// </summary>
    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        // إنشاء قاعدة البيانات إذا لم تكن موجودة
        using var dbContext = new DatabaseContext();
        
        // تشغيل الشاشة الرئيسية
        Application.Run(new MainForm());
    }
}
