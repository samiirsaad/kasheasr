using Almadena.Core.Models;
using Almadena.Core.Enums;
using System.Data.SQLite;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع بيانات الفواتير
/// </summary>
public class InvoiceRepository
{
    private readonly DatabaseContext _dbContext;

    public InvoiceRepository(DatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// الحصول على جميع الفواتير
    /// </summary>
    public List<Invoice> GetAll(int limit = 100)
    {
        var invoices = new List<Invoice>();
        var sql = @"
            SELECT i.*, 
                   c.name as customer_name, 
                   s.name as supplier_name,
                   u.full_name as user_name
            FROM invoices i
            LEFT JOIN customers c ON i.customer_id = c.id
            LEFT JOIN suppliers s ON i.supplier_id = s.id
            LEFT JOIN users u ON i.user_id = u.id
            ORDER BY i.created_at DESC
            LIMIT @limit";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@limit", limit);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            invoices.Add(MapToInvoice(reader));
        }
        
        return invoices;
    }

    /// <summary>
    /// الحصول على فاتورة بالمعرف
    /// </summary>
    public Invoice? GetById(int id)
    {
        var sql = @"
            SELECT i.*, 
                   c.name as customer_name, 
                   s.name as supplier_name,
                   u.full_name as user_name
            FROM invoices i
            LEFT JOIN customers c ON i.customer_id = c.id
            LEFT JOIN suppliers s ON i.supplier_id = s.id
            LEFT JOIN users u ON i.user_id = u.id
            WHERE i.id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@id", id);
        
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var invoice = MapToInvoice(reader);
            invoice.Items = GetInvoiceItems(id);
            return invoice;
        }
        
        return null;
    }

    /// <summary>
    /// الحصول على فاتورة برقم الفاتورة
    /// </summary>
    public Invoice? GetByNumber(string invoiceNumber)
    {
        var sql = @"
            SELECT i.*, 
                   c.name as customer_name, 
                   s.name as supplier_name,
                   u.full_name as user_name
            FROM invoices i
            LEFT JOIN customers c ON i.customer_id = c.id
            LEFT JOIN suppliers s ON i.supplier_id = s.id
            LEFT JOIN users u ON i.user_id = u.id
            WHERE i.invoice_number = @invoiceNumber";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@invoiceNumber", invoiceNumber);
        
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var invoice = MapToInvoice(reader);
            invoice.Items = GetInvoiceItems(invoice.Id);
            return invoice;
        }
        
        return null;
    }

    /// <summary>
    /// إضافة فاتورة جديدة
    /// </summary>
    public int Insert(Invoice invoice, SQLiteTransaction transaction)
    {
        var sql = @"
            INSERT INTO invoices (invoice_number, invoice_type, customer_id, supplier_id,
                                  user_id, date, subtotal, discount_amount, total, paid,
                                  remaining, payment_method, notes, status, created_at)
            VALUES (@invoice_number, @invoice_type, @customer_id, @supplier_id,
                    @user_id, @date, @subtotal, @discount_amount, @total, @paid,
                    @remaining, @payment_method, @notes, @status, datetime('now'));
            SELECT last_insert_rowid();";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection, transaction);
        AddInvoiceParameters(cmd, invoice);
        
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// إضافة بنود الفاتورة
    /// </summary>
    public void InsertItems(List<InvoiceItem> items, int invoiceId, SQLiteTransaction transaction)
    {
        var sql = @"
            INSERT INTO invoice_items (invoice_id, product_id, barcode, quantity,
                                       unit_price, cost_price, discount_percent,
                                       discount_amount, total, batch_number, expiry_date)
            VALUES (@invoice_id, @product_id, @barcode, @quantity,
                    @unit_price, @cost_price, @discount_percent,
                    @discount_amount, @total, @batch_number, @expiry_date)";
        
        foreach (var item in items)
        {
            using var cmd = new SQLiteCommand(sql, _dbContext.Connection, transaction);
            cmd.Parameters.AddWithValue("@invoice_id", invoiceId);
            cmd.Parameters.AddWithValue("@product_id", item.ProductId);
            cmd.Parameters.AddWithValue("@barcode", (object?)item.Barcode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@unit_price", item.UnitPrice);
            cmd.Parameters.AddWithValue("@cost_price", item.CostPrice);
            cmd.Parameters.AddWithValue("@discount_percent", item.DiscountPercent);
            cmd.Parameters.AddWithValue("@discount_amount", item.DiscountAmount);
            cmd.Parameters.AddWithValue("@total", item.Total);
            cmd.Parameters.AddWithValue("@batch_number", (object?)item.BatchNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@expiry_date", (object?)item.ExpiryDate ?? DBNull.Value);
            
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// تحديث حالة الفاتورة
    /// </summary>
    public void UpdateStatus(int invoiceId, InvoiceStatus status)
    {
        var sql = "UPDATE invoices SET status = @status WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@status", (int)status);
        cmd.Parameters.AddWithValue("@id", invoiceId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// الحصول على بنود الفاتورة
    /// </summary>
    private List<InvoiceItem> GetInvoiceItems(int invoiceId)
    {
        var items = new List<InvoiceItem>();
        var sql = @"
            SELECT ii.*, p.name_ar as product_name
            FROM invoice_items ii
            LEFT JOIN products p ON ii.product_id = p.id
            WHERE ii.invoice_id = @invoiceId";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@invoiceId", invoiceId);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new InvoiceItem
            {
                Id = reader.GetInt32(0),
                InvoiceId = reader.GetInt32(1),
                ProductId = reader.GetInt32(2),
                Barcode = reader.IsDBNull(3) ? null : reader.GetString(3),
                Quantity = reader.GetDecimal(4),
                UnitPrice = reader.GetDecimal(5),
                CostPrice = reader.GetDecimal(6),
                DiscountPercent = reader.GetDecimal(7),
                DiscountAmount = reader.GetDecimal(8),
                Total = reader.GetDecimal(9),
                BatchNumber = reader.IsDBNull(10) ? null : reader.GetString(10),
                ExpiryDate = reader.IsDBNull(11) ? null : reader.GetDateTime?(11),
                ProductName = reader.IsDBNull(12) ? null : reader.GetString(12)
            });
        }
        
        return items;
    }

    /// <summary>
    /// الحصول على آخر رقم فاتورة
    /// </summary>
    public string GetLastInvoiceNumber(InvoiceType type)
    {
        var prefix = type switch
        {
            InvoiceType.Sale => "INV",
            InvoiceType.Purchase => "PUR",
            InvoiceType.SaleReturn => "SRN",
            InvoiceType.PurchaseReturn => "PRN",
            _ => "INV"
        };
        
        var sql = @"
            SELECT invoice_number FROM invoices 
            WHERE invoice_type = @type 
            ORDER BY id DESC 
            LIMIT 1";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@type", (int)type);
        
        var result = cmd.ExecuteScalar();
        if (result != null && result != DBNull.Value)
        {
            return result.ToString()!;
        }
        
        // إنشاء رقم جديد
        return $"{prefix}-{DateTime.Now:yyyyMMdd}-001";
    }

    private void AddInvoiceParameters(SQLiteCommand cmd, Invoice invoice)
    {
        cmd.Parameters.AddWithValue("@invoice_number", invoice.InvoiceNumber);
        cmd.Parameters.AddWithValue("@invoice_type", (int)invoice.InvoiceType);
        cmd.Parameters.AddWithValue("@customer_id", (object?)invoice.CustomerId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@supplier_id", (object?)invoice.SupplierId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@user_id", invoice.UserId);
        cmd.Parameters.AddWithValue("@date", invoice.Date.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.Parameters.AddWithValue("@subtotal", invoice.Subtotal);
        cmd.Parameters.AddWithValue("@discount_amount", invoice.DiscountAmount);
        cmd.Parameters.AddWithValue("@total", invoice.Total);
        cmd.Parameters.AddWithValue("@paid", invoice.Paid);
        cmd.Parameters.AddWithValue("@remaining", invoice.Remaining);
        cmd.Parameters.AddWithValue("@payment_method", (int)invoice.PaymentMethod);
        cmd.Parameters.AddWithValue("@notes", (object?)invoice.Notes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", (int)invoice.Status);
    }

    private Invoice MapToInvoice(SQLiteDataReader reader)
    {
        return new Invoice
        {
            Id = reader.GetInt32(0),
            InvoiceNumber = reader.GetString(1),
            InvoiceType = (InvoiceType)reader.GetInt32(2),
            CustomerId = reader.IsDBNull(3) ? null : reader.GetInt32?(3),
            SupplierId = reader.IsDBNull(4) ? null : reader.GetInt32?(4),
            UserId = reader.GetInt32(5),
            Date = DateTime.Parse(reader.GetString(6)),
            Subtotal = reader.GetDecimal(7),
            DiscountAmount = reader.GetDecimal(8),
            Total = reader.GetDecimal(9),
            Paid = reader.GetDecimal(10),
            Remaining = reader.GetDecimal(11),
            PaymentMethod = (PaymentMethod)reader.GetInt32(12),
            Notes = reader.IsDBNull(13) ? null : reader.GetString(13),
            Status = (InvoiceStatus)reader.GetInt32(14),
            CreatedAt = reader.GetDateTime(15),
            CustomerName = reader.IsDBNull(16) ? null : reader.GetString(16),
            SupplierName = reader.IsDBNull(17) ? null : reader.GetString(17),
            UserName = reader.IsDBNull(18) ? null : reader.GetString(18)
        };
    }
}
