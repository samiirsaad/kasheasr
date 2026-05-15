using Almadena.Core.Models;
using Almadena.Core.Enums;
using Dapper;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع الفواتير - إدارة المبيعات والمشتريات
/// </summary>
public class InvoiceRepository
{
    private readonly DatabaseContext _db;

    public InvoiceRepository(DatabaseContext db)
    {
        _db = db;
    }

    /// <summary>
    /// الحصول على كل الفواتير
    /// </summary>
    public List<Invoice> GetAll(int limit = 100)
    {
        var sql = @"
            SELECT i.*, c.name as CustomerName, s.name as SupplierName, u.full_name as UserName
            FROM invoices i
            LEFT JOIN customers c ON i.customer_id = c.id
            LEFT JOIN suppliers s ON i.supplier_id = s.id
            LEFT JOIN users u ON i.user_id = u.id
            ORDER BY i.created_at DESC
            LIMIT @Limit
        ";
        return _db.Connection.Query<Invoice, Customer, Supplier, User, Invoice>(
            sql,
            (invoice, customer, supplier, user) =>
            {
                invoice.Customer = customer;
                invoice.Supplier = supplier;
                invoice.User = user;
                return invoice;
            },
            new { Limit = limit },
            splitOn: "CustomerName"
        ).ToList();
    }

    /// <summary>
    /// الحصول على فاتورة بالمعرف
    /// </summary>
    public Invoice? GetById(int id)
    {
        var sql = @"
            SELECT * FROM invoices WHERE id = @Id
        ";
        var invoice = _db.Connection.QueryFirstOrDefault<Invoice>(sql, new { Id = id });
        
        if (invoice != null)
        {
            invoice.Items = GetItems(id);
        }
        
        return invoice;
    }

    /// <summary>
    /// الحصول على بنود الفاتورة
    /// </summary>
    private List<InvoiceItem> GetItems(int invoiceId)
    {
        var sql = @"
            SELECT ii.*, p.name_ar as ProductName
            FROM invoice_items ii
            LEFT JOIN products p ON ii.product_id = p.id
            WHERE ii.invoice_id = @InvoiceId
        ";
        return _db.Connection.Query<InvoiceItem>(sql, new { InvoiceId = invoiceId }).ToList();
    }

    /// <summary>
    /// إضافة فاتورة جديدة
    /// </summary>
    public int Insert(Invoice invoice, IDbTransaction transaction)
    {
        var sql = @"
            INSERT INTO invoices (invoice_number, invoice_type, customer_id, supplier_id,
                                  user_id, date, subtotal, discount_amount, total, paid,
                                  remaining, payment_method, status, notes, created_at)
            VALUES (@InvoiceNumber, @InvoiceType, @CustomerId, @SupplierId,
                    @UserId, @Date, @Subtotal, @DiscountAmount, @Total, @Paid,
                    @Remaining, @PaymentMethod, @Status, @Notes, datetime('now'));
            SELECT last_insert_rowid();
        ";
        return _db.Connection.ExecuteScalar<int>(sql, invoice, transaction);
    }

    /// <summary>
    /// إضافة بند فاتورة
    /// </summary>
    public void InsertItem(InvoiceItem item, IDbTransaction transaction)
    {
        var sql = @"
            INSERT INTO invoice_items (invoice_id, product_id, barcode, quantity,
                                       unit_price, cost_price, discount_percent,
                                       discount_amount, total, batch_number, expiry_date)
            VALUES (@InvoiceId, @ProductId, @Barcode, @Quantity,
                    @UnitPrice, @CostPrice, @DiscountPercent,
                    @DiscountAmount, @Total, @BatchNumber, @ExpiryDate);
        ";
        _db.Connection.Execute(sql, item, transaction);
    }

    /// <summary>
    /// تحديث حالة الفاتورة
    /// </summary>
    public bool UpdateStatus(int id, InvoiceStatus status)
    {
        var sql = "UPDATE invoices SET status = @Status WHERE id = @Id";
        return _db.Connection.Execute(sql, new { Id = id, Status = (int)status }) > 0;
    }

    /// <summary>
    /// إلغاء فاتورة
    /// </summary>
    public bool Cancel(int id)
    {
        return UpdateStatus(id, InvoiceStatus.Cancelled);
    }

    /// <summary>
    /// تعليق فاتورة
    /// </summary>
    public bool Suspend(int id)
    {
        return UpdateStatus(id, InvoiceStatus.Suspended);
    }

    /// <summary>
    /// الحصول على آخر رقم فاتورة
    /// </summary>
    public string GetLastInvoiceNumber(InvoiceType type)
    {
        var sql = @"
            SELECT invoice_number FROM invoices
            WHERE invoice_type = @Type
            ORDER BY id DESC
            LIMIT 1
        ";
        return _db.Connection.QueryFirstOrDefault<string>(sql, new { Type = (int)type }) ?? "";
    }

    /// <summary>
    /// البحث عن فواتير بتاريخ معين
    /// </summary>
    public List<Invoice> GetByDateRange(DateTime startDate, DateTime endDate, InvoiceType? type = null)
    {
        var sql = @"
            SELECT * FROM invoices
            WHERE date(@Date) BETWEEN @StartDate AND @EndDate
            AND (@Type IS NULL OR invoice_type = @Type)
            ORDER BY created_at DESC
        ";
        return _db.Connection.Query<Invoice>(sql, new { 
            StartDate = startDate.ToString("yyyy-MM-dd"),
            EndDate = endDate.ToString("yyyy-MM-dd"),
            Type = type.HasValue ? (int?)type.Value : null
        }).ToList();
    }

    /// <summary>
    /// الحصول على إجمالي مبيعات اليوم
    /// </summary>
    public decimal GetTodaySales()
    {
        var sql = @"
            SELECT COALESCE(SUM(total), 0) FROM invoices
            WHERE invoice_type = 1
            AND date(created_at) = date('now')
            AND status = 1
        ";
        return _db.Connection.ExecuteScalar<decimal>(sql);
    }

    /// <summary>
    /// الحصول على عدد فواتير اليوم
    /// </summary>
    public int GetTodayInvoiceCount()
    {
        var sql = @"
            SELECT COUNT(*) FROM invoices
            WHERE invoice_type = 1
            AND date(created_at) = date('now')
            AND status = 1
        ";
        return _db.Connection.ExecuteScalar<int>(sql);
    }
}
