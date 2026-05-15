namespace Almadena.Core.Models;

/// <summary>
/// بيانات المستخدم
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLogin { get; set; }
}

/// <summary>
/// جلسة المستخدم الحالي
/// </summary>
public class UserSession
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime LoginTime { get; set; }
}

/// <summary>
/// بيانات المنتج/الصنف
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitId { get; set; }
    public decimal CostPrice { get; set; }
    public decimal AvgCost { get; set; }
    public decimal PriceRetail { get; set; }
    public decimal PriceWholesale { get; set; }
    public decimal PriceVip { get; set; }
    public decimal MinStock { get; set; }
    public decimal CurrentStock { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int? WarehouseId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    // خصائص إضافية
    public string? CategoryName { get; set; }
    public string? UnitName { get; set; }
}

/// <summary>
/// باركودات إضافية للمنتج
/// </summary>
public class ProductBarcode
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal UnitFactor { get; set; } = 1;
    
    public Product? Product { get; set; }
}

/// <summary>
/// بيانات العميل
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? NationalId { get; set; }
    public decimal Balance { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
}

/// <summary>
/// بيانات المورد
/// </summary>
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? NationalId { get; set; }
    public decimal Balance { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
}

/// <summary>
/// رأس الفاتورة
/// </summary>
public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public InvoiceType InvoiceType { get; set; }
    public int? CustomerId { get; set; }
    public int? SupplierId { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public decimal Paid { get; set; }
    public decimal Remaining { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public InvoiceStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    // خصائص للتنقل
    public Customer? Customer { get; set; }
    public Supplier? Supplier { get; set; }
    public User? User { get; set; }
    public List<InvoiceItem> Items { get; set; } = new();
}

/// <summary>
/// بنود الفاتورة
/// </summary>
public class InvoiceItem
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    public Product? Product { get; set; }
    public Invoice? Invoice { get; set; }
}

/// <summary>
/// حركة مخزنية
/// </summary>
public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public MovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public int? WarehouseFrom { get; set; }
    public int? WarehouseTo { get; set; }
    public int? UserId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public Product? Product { get; set; }
}

/// <summary>
/// سجل التدقيق
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? TableName { get; set; }
    public int? RecordId { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// إعدادات الشركة
/// </summary>
public class CompanySettings
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? TaxNumber { get; set; }
    public string? LogoPath { get; set; }
    public string? ReceiptHeader { get; set; }
    public string? ReceiptFooter { get; set; }
    public int InvoicePrefix { get; set; }
    public int LastInvoiceNumber { get; set; }
    public bool AutoBackup { get; set; }
    public string? BackupPath { get; set; }
}
