namespace Almadena.Core.Enums;

/// <summary>
/// أنواع الفواتير
/// </summary>
public enum InvoiceType
{
    Sale = 1,           // فاتورة مبيعات
    Purchase = 2,       // فاتورة مشتريات
    SaleReturn = 3,     // مرتجع مبيعات
    PurchaseReturn = 4  // مرتجع مشتريات
}

/// <summary>
/// طرق الدفع
/// </summary>
public enum PaymentMethod
{
    Cash = 1,      // نقدي
    Credit = 2,    // آجل
    Check = 3,     // شيك
    Mixed = 4      // مختلط
}

/// <summary>
/// حالة الفاتورة
/// </summary>
public enum InvoiceStatus
{
    Active = 1,       // نشطة
    Cancelled = 2,    // ملغاة
    Suspended = 3     // معلقة
}

/// <summary>
/// أنواع الحركات المخزنية
/// </summary>
public enum MovementType
{
    Sale = 1,         // بيع
    Purchase = 2,     // شراء
    Return = 3,       // مرتجع
    Transfer = 4,     // تحويل
    Adjustment = 5    // تسوية
}

/// <summary>
/// أدوار المستخدمين
/// </summary>
public enum UserRole
{
    Cashier = 1,      // كاشير
    Accountant = 2,   // محاسب
    Admin = 3         // مدير
}

/// <summary>
/// أنواع التقارير
/// </summary>
public enum ReportType
{
    DailySales = 1,
    MonthlySales = 2,
    Inventory = 3,
    Customers = 4,
    Suppliers = 5,
    ProfitLoss = 6
}
