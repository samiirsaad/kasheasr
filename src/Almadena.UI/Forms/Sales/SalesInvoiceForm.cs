using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Almadena.Data;
using Almadena.Data.Repositories;

namespace Almadena.UI.Forms.Sales;

/// <summary>
/// شاشة فاتورة المبيعات - الكاشير الرئيسي
/// </summary>
public partial class SalesInvoiceForm : BaseForm
{
    private readonly InvoiceRepository _invoiceRepo;
    private readonly ProductRepository _productRepo;
    
    private DataGridView _gridItems = null!;
    private TextBox _txtBarcode = null!;
    private TextBox _txtCustomer = null!;
    private Label _lblTotal = null!;
    private Label _lblPaid = null!;
    private Label _lblRemaining = null!;
    
    private decimal _subtotal;
    private decimal _discount;
    private decimal _total;

    public SalesInvoiceForm(DatabaseContext dbContext, UserSession? currentUser = null) 
        : base(dbContext, currentUser)
    {
        _invoiceRepo = new InvoiceRepository(dbContext);
        _productRepo = new ProductRepository(dbContext);
        
        InitializeComponent();
        SetupGrid();
        LoadData();
    }

    protected override void SetupGrid()
    {
        _gridItems = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            RightToLeft = RightToLeft.Yes,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };

        // الأعمدة
        _gridItems.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            Name = "ProductName", 
            HeaderText = "الصنف", 
            DataPropertyName = "ProductName",
            Width = 200
        });
        
        _gridItems.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            Name = "Quantity", 
            HeaderText = "الكمية", 
            DataPropertyName = "Quantity",
            Width = 80
        });
        
        _gridItems.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            Name = "UnitPrice", 
            HeaderText = "سعر الوحدة", 
            DataPropertyName = "UnitPrice",
            Width = 100
        });
        
        _gridItems.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            Name = "Discount", 
            HeaderText = "خصم", 
            DataPropertyName = "Discount",
            Width = 80
        });
        
        _gridItems.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            Name = "Total", 
            HeaderText = "الإجمالي", 
            DataPropertyName = "Total",
            Width = 100
        });

        this.Controls.Add(_gridItems);
    }

    protected override void LoadData()
    {
        // تفريغ الحقول لفاتورة جديدة
        ClearForm();
    }

    protected override bool ValidateInput()
    {
        if (_gridItems.Rows.Count == 0)
        {
            ShowStatusMessage("يجب إضافة صنف واحد على الأقل", MessageType.Error);
            return false;
        }

        return true;
    }

    private void InitializeComponent()
    {
        this.Text = "فاتورة مبيعات جديدة";
        this.Size = new System.Drawing.Size(1024, 768);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;

        // لوحة علوية
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 80 };
        
        _txtBarcode = new TextBox 
        { 
            Location = new System.Drawing.Point(10, 10),
            Size = new System.Drawing.Size(200, 30),
            Font = new Font("Segoe UI", 14F),
            PlaceholderText = "امسح الباركود (F3)"
        };
        _txtBarcode.KeyDown += TxtBarcode_KeyDown;
        
        _txtCustomer = new TextBox 
        { 
            Location = new System.Drawing.Point(220, 10),
            Size = new System.Drawing.Size(250, 30),
            Font = new Font("Segoe UI", 12F),
            PlaceholderText = "العميل (بحث F3)"
        };
        
        var lblInfo = new Label
        {
            Location = new System.Drawing.Point(500, 10),
            Size = new System.Drawing.Size(300, 60),
            Text = $"الكاشير: {CurrentUser?.FullName ?? \"غير معروف\"}\nالتاريخ: {DateTime.Now:yyyy-MM-dd HH:mm}",
            TextAlign = System.Drawing.ContentAlignment.MiddleRight
        };

        topPanel.Controls.AddRange(new Control[] { _txtBarcode, _txtCustomer, lblInfo });
        this.Controls.Add(topPanel);

        // لوحة سفلية للإجماليات
        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 120 };
        
        _lblTotal = new Label
        {
            Location = new System.Drawing.Point(10, 10),
            Size = new System.Drawing.Size(200, 40),
            Text = "الإجمالي: 0.00",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            BackColor = System.Drawing.Color.LightBlue
        };
        
        var lblDiscount = new Label
        {
            Location = new System.Drawing.Point(220, 10),
            Size = new System.Drawing.Size(150, 40),
            Text = "الخصم: 0.00",
            Font = new Font("Segoe UI", 14F)
        };
        
        _lblRemaining = new Label
        {
            Location = new System.Drawing.Point(380, 10),
            Size = new System.Drawing.Size(200, 40),
            Text = "الباقي: 0.00",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = System.Drawing.Color.Green
        };
        
        var btnSave = new Button
        {
            Location = new System.Drawing.Point(10, 60),
            Size = new System.Drawing.Size(120, 40),
            Text = "حفظ (F1)",
            BackColor = System.Drawing.Color.Green,
            ForeColor = System.Drawing.Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        btnSave.Click += BtnSave_Click;
        
        var btnNew = new Button
        {
            Location = new System.Drawing.Point(140, 60),
            Size = new System.Drawing.Size(120, 40),
            Text = "جديد (F2)",
            BackColor = System.Drawing.Color.Blue,
            ForeColor = System.Drawing.Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        btnNew.Click += (s, e) => ClearForm();
        
        var btnSuspend = new Button
        {
            Location = new System.Drawing.Point(270, 60),
            Size = new System.Drawing.Size(120, 40),
            Text = "تعليق (F8)",
            BackColor = System.Drawing.Color.Orange,
            ForeColor = System.Drawing.Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        
        var btnPrint = new Button
        {
            Location = new System.Drawing.Point(400, 60),
            Size = new System.Drawing.Size(120, 40),
            Text = "طباعة (F12)",
            BackColor = System.Drawing.Color.Purple,
            ForeColor = System.Drawing.Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };

        bottomPanel.Controls.AddRange(new Control[] { 
            _lblTotal, lblDiscount, _lblRemaining,
            btnSave, btnNew, btnSuspend, btnPrint 
        });
        this.Controls.Add(bottomPanel);
    }

    private void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            AddProductByBarcode(_txtBarcode.Text.Trim());
            _txtBarcode.Clear();
            e.SuppressKeyPress = true;
        }
    }

    private void AddProductByBarcode(string barcode)
    {
        if (string.IsNullOrEmpty(barcode)) return;

        var product = _productRepo.GetByBarcode(barcode);
        
        if (product == null)
        {
            ShowStatusMessage($"صنف غير موجود: {barcode}", MessageType.Error);
            return;
        }

        // البحث عن صنف موجود بالفعل
        foreach (DataGridViewRow row in _gridItems.Rows)
        {
            if (row.Cells["ProductName"].Value?.ToString() == product.NameAr)
            {
                var qty = Convert.ToDecimal(row.Cells["Quantity"].Value);
                row.Cells["Quantity"].Value = qty + 1;
                RecalculateTotals();
                return;
            }
        }

        // إضافة سطر جديد
        var item = new InvoiceItem
        {
            ProductId = product.Id,
            ProductName = product.NameAr,
            Quantity = 1,
            UnitPrice = product.PriceRetail,
            CostPrice = product.CostPrice,
            Discount = 0,
            Total = product.PriceRetail
        };

        _gridItems.Rows.Add(
            item.ProductName,
            item.Quantity,
            item.UnitPrice,
            item.Discount,
            item.Total
        );

        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        _subtotal = 0;
        
        foreach (DataGridViewRow row in _gridItems.Rows)
        {
            if (row.Cells["Total"].Value != null)
            {
                var qty = Convert.ToDecimal(row.Cells["Quantity"].Value);
                var price = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                var discount = Convert.ToDecimal(row.Cells["Discount"].Value);
                
                var total = (qty * price) - discount;
                row.Cells["Total"].Value = total;
                _subtotal += total;
            }
        }

        _total = _subtotal - _discount;
        
        _lblTotal.Text = $"الإجمالي: {_total:F2}";
        _lblRemaining.Text = $"الباقي: {_total:F2}";
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        using var transaction = DbContext.BeginTransaction();
        try
        {
            // إنشاء رقم الفاتورة
            var invoiceNumber = _invoiceRepo.GetLastInvoiceNumber(InvoiceType.Sale);
            
            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                InvoiceType = InvoiceType.Sale,
                UserId = CurrentUser?.UserId ?? 1,
                Date = DateTime.Now,
                Subtotal = _subtotal,
                DiscountAmount = _discount,
                Total = _total,
                Paid = _total, // افتراضياً نقدي
                Remaining = 0,
                PaymentMethod = PaymentMethod.Cash,
                Status = InvoiceStatus.Active
            };

            // حفظ الفاتورة
            var invoiceId = _invoiceRepo.Insert(invoice, transaction);

            // حفظ البنود
            var items = new List<InvoiceItem>();
            foreach (DataGridViewRow row in _gridItems.Rows)
            {
                var item = new InvoiceItem
                {
                    ProductId = _productRepo.GetByBarcode(row.Cells["ProductName"].Value?.ToString()!)?.Id ?? 0,
                    Quantity = Convert.ToDecimal(row.Cells["Quantity"].Value),
                    UnitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value),
                    DiscountAmount = Convert.ToDecimal(row.Cells["Discount"].Value),
                    Total = Convert.ToDecimal(row.Cells["Total"].Value)
                };
                items.Add(item);
            }

            _invoiceRepo.InsertItems(items, invoiceId, transaction);

            // تحديث المخزون
            foreach (var item in items)
            {
                _productRepo.UpdateStock(item.ProductId, -item.Quantity);
            }

            transaction.Commit();

            ShowStatusMessage($"تم حفظ الفاتورة بنجاح: {invoiceNumber}", MessageType.Success);
            LogAudit(AuditAction.Create, "invoices", invoiceId);

            ClearForm();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            ShowStatusMessage($"خطأ: {ex.Message}", MessageType.Error);
        }
    }

    private void ClearForm()
    {
        _gridItems.Rows.Clear();
        _txtBarcode.Clear();
        _txtCustomer.Clear();
        _subtotal = 0;
        _discount = 0;
        _total = 0;
        _lblTotal.Text = "الإجمالي: 0.00";
        _lblRemaining.Text = "الباقي: 0.00";
        _txtBarcode.Focus();
    }
}
