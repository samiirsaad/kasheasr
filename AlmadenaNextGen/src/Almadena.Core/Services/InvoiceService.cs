using Almadena.Core.Models;
using Almadena.Core.Enums;

namespace Almadena.Core.Services;

/// <summary>
/// خدمة إدارة الفواتير والمبيعات
/// </summary>
public class InvoiceService
{
    private readonly Data.Repositories.InvoiceRepository _invoiceRepository;
    private readonly Data.Repositories.ProductRepository _productRepository;
    private readonly Data.DatabaseContext _db;

    public InvoiceService(
        Data.Repositories.InvoiceRepository invoiceRepository,
        Data.Repositories.ProductRepository productRepository,
        Data.DatabaseContext db)
    {
        _invoiceRepository = invoiceRepository;
        _productRepository = productRepository;
        _db = db;
    }

    /// <summary>
    /// حفظ فاتورة جديدة (مبيعات أو مشتريات)
    /// </summary>
    public bool SaveInvoice(Invoice invoice, UserSession user)
    {
        using var transaction = _db.BeginTransaction();
        try
        {
            // 1. تعيين بيانات الفاتورة الأساسية
            invoice.UserId = user.UserId;
            invoice.Date = invoice.Date == default ? DateTime.Now : invoice.Date;
            invoice.CreatedAt = DateTime.Now;

            // 2. توليد رقم الفاتورة التلقائي
            if (string.IsNullOrEmpty(invoice.InvoiceNumber))
            {
                var lastNumber = _invoiceRepository.GetLastInvoiceNumber(invoice.InvoiceType);
                var numberPart = string.IsNullOrEmpty(lastNumber) ? 1 : 
                    int.TryParse(lastNumber.Replace("INV-", ""), out var n) ? n + 1 : 1;
                invoice.InvoiceNumber = $"INV-{numberPart:D6}";
            }

            // 3. حساب الإجماليات
            invoice.Subtotal = invoice.Items.Sum(i => i.Total);
            invoice.Total = invoice.Subtotal - invoice.DiscountAmount;
            invoice.Remaining = invoice.Total - invoice.Paid;

            // 4. حفظ رأس الفاتورة
            var invoiceId = _invoiceRepository.Insert(invoice, transaction);

            // 5. حفظ بنود الفاتورة وتحديث المخزون
            foreach (var item in invoice.Items)
            {
                item.InvoiceId = invoiceId;
                
                // الحصول على سعر التكلفة إذا لم يكن موجوداً
                if (item.CostPrice == 0)
                {
                    var product = _productRepository.GetById(item.ProductId);
                    if (product != null)
                        item.CostPrice = product.CostPrice;
                }

                _invoiceRepository.InsertItem(item, transaction);

                // تحديث المخزون حسب نوع الفاتورة
                if (invoice.InvoiceType == InvoiceType.Sale)
                {
                    _productRepository.UpdateStock(item.ProductId, -item.Quantity);
                    CreateStockMovement(item.ProductId, MovementType.Sale, -item.Quantity, 
                        "invoices", invoiceId, user.UserId, transaction);
                }
                else if (invoice.InvoiceType == InvoiceType.Purchase)
                {
                    _productRepository.UpdateStock(item.ProductId, item.Quantity);
                    CreateStockMovement(item.ProductId, MovementType.Purchase, item.Quantity,
                        "invoices", invoiceId, user.UserId, transaction);
                }
            }

            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            throw new Exception($"خطأ في حفظ الفاتورة: {ex.Message}");
        }
    }

    /// <summary>
    /// إنشاء حركة مخزنية
    /// </summary>
    private void CreateStockMovement(int productId, MovementType type, decimal quantity,
        string referenceType, int referenceId, int userId, IDbTransaction transaction)
    {
        var sql = @"
            INSERT INTO stock_movements (product_id, movement_type, quantity,
                                         reference_type, reference_id, user_id,
                                         created_at)
            VALUES (@ProductId, @MovementType, @Quantity, @ReferenceType,
                    @ReferenceId, @UserId, datetime('now'))
        ";

        _db.Connection.Execute(sql, new
        {
            ProductId = productId,
            MovementType = (int)type,
            Quantity = quantity,
            ReferenceType = referenceType,
            ReferenceId = referenceId,
            UserId = userId
        }, transaction);
    }

    /// <summary>
    /// إلغاء فاتورة
    /// </summary>
    public bool CancelInvoice(int invoiceId, UserSession user)
    {
        using var transaction = _db.BeginTransaction();
        try
        {
            var invoice = _invoiceRepository.GetById(invoiceId);
            if (invoice == null || invoice.Status == InvoiceStatus.Cancelled)
                return false;

            // عكس حركات المخزون
            foreach (var item in invoice.Items)
            {
                if (invoice.InvoiceType == InvoiceType.Sale)
                {
                    _productRepository.UpdateStock(item.ProductId, item.Quantity);
                    CreateStockMovement(item.ProductId, MovementType.Return, item.Quantity,
                        "cancelled_invoices", invoiceId, user.UserId, transaction);
                }
                else if (invoice.InvoiceType == InvoiceType.Purchase)
                {
                    _productRepository.UpdateStock(item.ProductId, -item.Quantity);
                }
            }

            _invoiceRepository.Cancel(invoiceId);
            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            return false;
        }
    }

    /// <summary>
    /// تعليق فاتورة
    /// </summary>
    public bool SuspendInvoice(int invoiceId)
    {
        return _invoiceRepository.Suspend(invoiceId);
    }

    /// <summary>
    /// الحصول على إجمالي مبيعات اليوم
    /// </summary>
    public decimal GetTodaySales()
    {
        return _invoiceRepository.GetTodaySales();
    }

    /// <summary>
    /// الحصول على عدد فواتير اليوم
    /// </summary>
    public int GetTodayInvoiceCount()
    {
        return _invoiceRepository.GetTodayInvoiceCount();
    }

    /// <summary>
    /// البحث عن فواتير
    /// </summary>
    public List<Invoice> SearchInvoices(DateTime? startDate = null, DateTime? endDate = null,
        InvoiceType? type = null, int limit = 100)
    {
        if (startDate.HasValue && endDate.HasValue)
        {
            return _invoiceRepository.GetByDateRange(startDate.Value, endDate.Value, type);
        }

        return _invoiceRepository.GetAll(limit);
    }
}
