using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Almadena.Core.Services;
using Almadena.Data.Repositories;

namespace Almadena.UI.Forms.Sales;

/// <summary>
/// شاشة فاتورة المبيعات - الكاشير الرئيسي
/// </summary>
public partial class SalesInvoiceForm : Forms.BaseForm
{
    private DataGridView dgvItems;
    private TextBox txtBarcode;
    private TextBox txtCustomerName;
    private Label lblTotal;
    private Label lblDiscount;
    private Label lblNet;
    private TextBox txtPaid;
    private Label lblRemaining;
    private ComboBox cmbPaymentMethod;
    private Button btnNew;
    private Button btnHold;
    private Button btnSave;
    private Button btnPrint;
    
    private List<InvoiceItem> _items = new();
    private InvoiceService? _invoiceService;
    private ProductRepository? _productRepo;

    public SalesInvoiceForm()
    {
        InitializeComponent();
        SetupArabicInterface();
    }

    private void InitializeComponent()
    {
        this.Text = "فاتورة مبيعات جديدة";
        this.Size = new System.Drawing.Size(1024, 768);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;

        // لوحة العلوية - معلومات الفاتورة
        var pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 120,
            BackColor = Color.White
        };

        // رقم الفاتورة
        var lblInvNum = new Label
        {
            Text = "رقم الفاتورة: #جديد",
            Location = new System.Drawing.Point(20, 15),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            AutoSize = true
        };
        pnlTop.Controls.Add(lblInvNum);

        // التاريخ
        var lblDate = new Label
        {
            Text = $"التاريخ: {DateTime.Now:yyyy-MM-dd}",
            Location = new System.Drawing.Point(20, 45),
            AutoSize = true
        };
        pnlTop.Controls.Add(lblDate);

        // العميل
        var lblCustomer = new Label
        {
            Text = "العميل:",
            Location = new System.Drawing.Point(300, 15),
            AutoSize = true
        };
        pnlTop.Controls.Add(lblCustomer);

        txtCustomerName = new TextBox
        {
            Location = new System.Drawing.Point(360, 12),
            Width = 300,
            Font = new Font("Segoe UI", 10F)
        };
        pnlTop.Controls.Add(txtCustomerName);

        // طريقة الدفع
        var lblPayment = new Label
        {
            Text = "الدفع:",
            Location = new System.Drawing.Point(300, 45),
            AutoSize = true
        };
        pnlTop.Controls.Add(lblPayment);

        cmbPaymentMethod = new ComboBox
        {
            Location = new System.Drawing.Point(360, 42),
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F)
        };
        cmbPaymentMethod.Items.Add("نقدي");
        cmbPaymentMethod.Items.Add("آجل");
        cmbPaymentMethod.Items.Add("شيك");
        cmbPaymentMethod.SelectedIndex = 0;
        pnlTop.Controls.Add(cmbPaymentMethod);

        this.Controls.Add(pnlTop);

        // شبكة الأصناف
        dgvItems = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.Fixed3D,
            RowHeadersVisible = false,
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 250, 250)
            }
        };

        // أعمدة الشبكة
        var colId = new DataGridViewTextBoxColumn
        {
            HeaderText = "#",
            Name = "colId",
            Width = 50,
            ReadOnly = true
        };
        dgvItems.Columns.Add(colId);

        var colBarcode = new DataGridViewTextBoxColumn
        {
            HeaderText = "الباركود",
            Name = "colBarcode",
            Width = 120
        };
        dgvItems.Columns.Add(colBarcode);

        var colProduct = new DataGridViewTextBoxColumn
        {
            HeaderText = "الصنف",
            Name = "colProduct",
            Width = 250
        };
        dgvItems.Columns.Add(colProduct);

        var colQty = new DataGridViewTextBoxColumn
        {
            HeaderText = "الكمية",
            Name = "colQty",
            Width = 80
        };
        dgvItems.Columns.Add(colQty);

        var colPrice = new DataGridViewTextBoxColumn
        {
            HeaderText = "السعر",
            Name = "colPrice",
            Width = 80
        };
        dgvItems.Columns.Add(colPrice);

        var colTotal = new DataGridViewTextBoxColumn
        {
            HeaderText = "الإجمالي",
            Name = "colTotal",
            Width = 100,
            ReadOnly = true
        };
        dgvItems.Columns.Add(colTotal);

        this.Controls.Add(dgvItems);

        // لوحة السفلية - الإجماليات والأزرار
        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 150,
            BackColor = Color.White
        };

        // حقل الباركود
        var lblBarcode = new Label
        {
            Text = "مسح باركود (F3):",
            Location = new System.Drawing.Point(20, 15),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblBarcode);

        txtBarcode = new TextBox
        {
            Location = new System.Drawing.Point(140, 12),
            Width = 250,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            BackColor = Color.LightYellow
        };
        txtBarcode.KeyDown += TxtBarcode_KeyDown;
        pnlBottom.Controls.Add(txtBarcode);

        // الإجماليات
        var lblTotalLabel = new Label
        {
            Text = "الإجمالي:",
            Location = new System.Drawing.Point(500, 15),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblTotalLabel);

        lblTotal = new Label
        {
            Text = "0.00",
            Location = new System.Drawing.Point(580, 15),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.Blue,
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblTotal);

        var lblDiscountLabel = new Label
        {
            Text = "خصم:",
            Location = new System.Drawing.Point(500, 45),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblDiscountLabel);

        lblDiscount = new Label
        {
            Text = "0.00",
            Location = new System.Drawing.Point(580, 45),
            ForeColor = Color.Red,
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblDiscount);

        var lblNetLabel = new Label
        {
            Text = "الصافي:",
            Location = new System.Drawing.Point(500, 75),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblNetLabel);

        lblNet = new Label
        {
            Text = "0.00",
            Location = new System.Drawing.Point(580, 75),
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.Green,
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblNet);

        // المدفوع والباقي
        var lblPaidLabel = new Label
        {
            Text = "المدفوع:",
            Location = new System.Drawing.Point(750, 15),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblPaidLabel);

        txtPaid = new TextBox
        {
            Location = new System.Drawing.Point(820, 12),
            Width = 120,
            Font = new Font("Segoe UI", 11F),
            TextAlign = HorizontalAlignment.Right
        };
        txtPaid.TextChanged += TxtPaid_TextChanged;
        pnlBottom.Controls.Add(txtPaid);

        var lblRemainingLabel = new Label
        {
            Text = "الباقي:",
            Location = new System.Drawing.Point(750, 45),
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblRemainingLabel);

        lblRemaining = new Label
        {
            Text = "0.00",
            Location = new System.Drawing.Point(820, 45),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.Orange,
            AutoSize = true
        };
        pnlBottom.Controls.Add(lblRemaining);

        // الأزرار
        btnNew = new Button
        {
            Text = "جديد F2",
            Location = new System.Drawing.Point(20, 90),
            Width = 100,
            Height = 40,
            BackColor = Color.Gray,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnNew.Click += BtnNew_Click;
        pnlBottom.Controls.Add(btnNew);

        btnHold = new Button
        {
            Text = "تعليق F8",
            Location = new System.Drawing.Point(130, 90),
            Width = 100,
            Height = 40,
            BackColor = Color.Orange,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        pnlBottom.Controls.Add(btnHold);

        btnSave = new Button
        {
            Text = "حفظ F1",
            Location = new System.Drawing.Point(850, 90),
            Width = 100,
            Height = 40,
            BackColor = Color.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSave.Click += BtnSave_Click;
        pnlBottom.Controls.Add(btnSave);

        btnPrint = new Button
        {
            Text = "طباعة F12",
            Location = new System.Drawing.Point(960, 90),
            Width = 100,
            Height = 40,
            BackColor = Color.Blue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        pnlBottom.Controls.Add(btnPrint);

        this.Controls.Add(pnlBottom);
    }

    private void SetupArabicInterface()
    {
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
    }

    protected override void SetupGrid()
    {
        // تم الإعداد في InitializeComponent
    }

    protected override void LoadData()
    {
        if (DbContext != null)
        {
            _productRepo = new ProductRepository(DbContext);
            _invoiceService = new InvoiceService(
                new InvoiceRepository(DbContext),
                _productRepo,
                DbContext
            );
        }
        
        RefreshTotals();
    }

    protected override bool ValidateInput()
    {
        if (_items.Count == 0)
        {
            ShowStatusMessage("يجب إضافة صنف واحد على الأقل", MessageType.Error);
            return false;
        }

        if (cmbPaymentMethod.SelectedIndex == 0) // نقدي
        {
            var paid = decimal.TryParse(txtPaid.Text, out var p) ? p : 0;
            var net = _items.Sum(i => i.Total);
            if (paid < net)
            {
                ShowStatusMessage($"المبلغ المدفوع غير كافٍ. الباقي المطلوب: {net - paid:C}", MessageType.Warning);
                return false;
            }
        }

        return true;
    }

    private void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtBarcode.Text))
        {
            AddProductByBarcode(txtBarcode.Text);
            txtBarcode.Clear();
            e.SuppressKeyPress = true;
        }
    }

    private void AddProductByBarcode(string barcode)
    {
        if (_productRepo == null) return;

        var product = _productRepo.GetByBarcode(barcode);
        if (product == null)
        {
            ShowStatusMessage($"صنف غير موجود: {barcode}", MessageType.Error);
            return;
        }

        // التحقق من وجود الصنف بالفعل
        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity++;
            existingItem.Total = existingItem.Quantity * existingItem.UnitPrice;
        }
        else
        {
            _items.Add(new InvoiceItem
            {
                ProductId = product.Id,
                Barcode = product.Barcode,
                Quantity = 1,
                UnitPrice = product.PriceRetail,
                CostPrice = product.CostPrice,
                Total = product.PriceRetail
            });
        }

        UpdateGrid();
        RefreshTotals();
    }

    private void UpdateGrid()
    {
        dgvItems.Rows.Clear();
        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            dgvItems.Rows.Add(
                i + 1,
                item.Barcode,
                item.ProductId, // يجب جلب اسم الصنف
                item.Quantity,
                item.UnitPrice.ToString("F2"),
                item.Total.ToString("F2")
            );
        }
    }

    private void RefreshTotals()
    {
        var subtotal = _items.Sum(i => i.Total);
        var discount = 0m; // يمكن إضافته لاحقاً
        var net = subtotal - discount;

        lblTotal.Text = subtotal.ToString("F2");
        lblDiscount.Text = discount.ToString("F2");
        lblNet.Text = net.ToString("F2");

        TxtPaid_TextChanged(null, EventArgs.Empty);
    }

    private void TxtPaid_TextChanged(object? sender, EventArgs e)
    {
        var net = decimal.TryParse(lblNet.Text, out var n) ? n : 0;
        var paid = decimal.TryParse(txtPaid.Text, out var p) ? p : 0;
        var remaining = net - paid;

        lblRemaining.Text = remaining.ToString("F2");
        lblRemaining.ForeColor = remaining > 0 ? Color.Red : Color.Green;
    }

    private void BtnNew_Click(object? sender, EventArgs e)
    {
        OnNew();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        OnSave();
    }

    protected override void OnSave()
    {
        if (!ValidateInput() || CurrentUser == null)
            return;

        try
        {
            var invoice = new Invoice
            {
                InvoiceType = InvoiceType.Sale,
                CustomerId = null, // يمكن إضافته لاحقاً
                Items = _items,
                DiscountAmount = 0,
                Paid = decimal.TryParse(txtPaid.Text, out var p) ? p : 0,
                PaymentMethod = (PaymentMethod)(cmbPaymentMethod.SelectedIndex + 1)
            };

            if (_invoiceService!.SaveInvoice(invoice, CurrentUser))
            {
                ShowStatusMessage("تم حفظ الفاتورة بنجاح", MessageType.Success);
                LogAudit("CREATE", "invoices", invoice.Id, null, "فاتورة جديدة");
                OnNew();
            }
        }
        catch (Exception ex)
        {
            ShowStatusMessage($"خطأ: {ex.Message}", MessageType.Error);
        }
    }

    protected override void OnNew()
    {
        _items.Clear();
        UpdateGrid();
        txtBarcode.Clear();
        txtCustomerName.Clear();
        txtPaid.Clear();
        cmbPaymentMethod.SelectedIndex = 0;
        RefreshTotals();
        txtBarcode.Focus();
    }

    protected override void OnSearch()
    {
        txtBarcode.Focus();
    }
}
