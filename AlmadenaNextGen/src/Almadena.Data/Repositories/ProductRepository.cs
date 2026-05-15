using Almadena.Core.Models;
using Dapper;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع المنتجات - إدارة الأصناف
/// </summary>
public class ProductRepository
{
    private readonly DatabaseContext _db;

    public ProductRepository(DatabaseContext db)
    {
        _db = db;
    }

    /// <summary>
    /// الحصول على كل المنتجات
    /// </summary>
    public List<Product> GetAll()
    {
        var sql = @"
            SELECT * FROM products
            WHERE is_active = 1
            ORDER BY name_ar
        ";
        return _db.Connection.Query<Product>(sql).ToList();
    }

    /// <summary>
    /// البحث عن منتج بالباركود
    /// </summary>
    public Product? GetByBarcode(string barcode)
    {
        var sql = @"
            SELECT p.* FROM products p
            WHERE p.barcode = @Barcode OR EXISTS (
                SELECT 1 FROM product_barcodes pb 
                WHERE pb.product_id = p.id AND pb.barcode = @Barcode
            )
            AND p.is_active = 1
        ";
        return _db.Connection.QueryFirstOrDefault<Product>(sql, new { Barcode = barcode });
    }

    /// <summary>
    /// الحصول على منتج بالمعرف
    /// </summary>
    public Product? GetById(int id)
    {
        var sql = "SELECT * FROM products WHERE id = @Id AND is_active = 1";
        return _db.Connection.QueryFirstOrDefault<Product>(sql, new { Id = id });
    }

    /// <summary>
    /// إضافة منتج جديد
    /// </summary>
    public int Insert(Product product)
    {
        var sql = @"
            INSERT INTO products (barcode, name_ar, name_en, cost_price, avg_cost, 
                                  price_retail, price_wholesale, price_vip, 
                                  min_stock, current_stock, expiry_date, is_active, 
                                  created_at, updated_at)
            VALUES (@Barcode, @NameAr, @NameEn, @CostPrice, @AvgCost,
                    @PriceRetail, @PriceWholesale, @PriceVip,
                    @MinStock, @CurrentStock, @ExpiryDate, @IsActive, 
                    datetime('now'), datetime('now'));
            SELECT last_insert_rowid();
        ";
        return _db.Connection.ExecuteScalar<int>(sql, product);
    }

    /// <summary>
    /// تحديث منتج
    /// </summary>
    public bool Update(Product product)
    {
        var sql = @"
            UPDATE products SET
                barcode = @Barcode,
                name_ar = @NameAr,
                name_en = @NameEn,
                cost_price = @CostPrice,
                avg_cost = @AvgCost,
                price_retail = @PriceRetail,
                price_wholesale = @PriceWholesale,
                price_vip = @PriceVip,
                min_stock = @MinStock,
                current_stock = @CurrentStock,
                expiry_date = @ExpiryDate,
                is_active = @IsActive,
                updated_at = datetime('now')
            WHERE id = @Id
        ";
        return _db.Connection.Execute(sql, product) > 0;
    }

    /// <summary>
    /// حذف منتج (تعطيل)
    /// </summary>
    public bool Delete(int id)
    {
        var sql = "UPDATE products SET is_active = 0, updated_at = datetime('now') WHERE id = @Id";
        return _db.Connection.Execute(sql, new { Id = id }) > 0;
    }

    /// <summary>
    /// تحديث رصيد المخزون
    /// </summary>
    public bool UpdateStock(int productId, decimal quantity)
    {
        var sql = @"
            UPDATE products SET current_stock = current_stock + @Quantity,
                                updated_at = datetime('now')
            WHERE id = @ProductId
        ";
        return _db.Connection.Execute(sql, new { ProductId = productId, Quantity = quantity }) > 0;
    }

    /// <summary>
    /// الحصول على المنتجات منخفضة المخزون
    /// </summary>
    public List<Product> GetLowStock()
    {
        var sql = @"
            SELECT * FROM products 
            WHERE current_stock <= min_stock AND is_active = 1
            ORDER BY current_stock ASC
        ";
        return _db.Connection.Query<Product>(sql).ToList();
    }

    /// <summary>
    /// البحث عن منتجات بالاسم
    /// </summary>
    public List<Product> SearchByName(string searchTerm)
    {
        var sql = @"
            SELECT * FROM products 
            WHERE name_ar LIKE @Term OR name_en LIKE @Term
            AND is_active = 1
            ORDER BY name_ar
            LIMIT 50
        ";
        return _db.Connection.Query<Product>(sql, new { Term = $"%{searchTerm}%" }).ToList();
    }
}
