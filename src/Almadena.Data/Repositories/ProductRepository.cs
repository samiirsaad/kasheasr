using Almadena.Core.Models;
using System.Data.SQLite;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع بيانات المنتجات
/// </summary>
public class ProductRepository
{
    private readonly DatabaseContext _dbContext;

    public ProductRepository(DatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// الحصول على جميع المنتجات النشطة
    /// </summary>
    public List<Product> GetAll()
    {
        var products = new List<Product>();
        var sql = "SELECT * FROM products WHERE is_active = 1 ORDER BY name_ar";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            products.Add(MapToProduct(reader));
        }
        
        return products;
    }

    /// <summary>
    /// البحث عن منتج بالباركود
    /// </summary>
    public Product? GetByBarcode(string barcode)
    {
        var sql = @"
            SELECT p.* FROM products p
            WHERE p.barcode = @barcode OR EXISTS (
                SELECT 1 FROM product_barcodes pb 
                WHERE pb.product_id = p.id AND pb.barcode = @barcode
            )";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@barcode", barcode);
        
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return MapToProduct(reader);
        }
        
        return null;
    }

    /// <summary>
    /// الحصول على منتج بالمعرف
    /// </summary>
    public Product? GetById(int id)
    {
        var sql = "SELECT * FROM products WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@id", id);
        
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return MapToProduct(reader);
        }
        
        return null;
    }

    /// <summary>
    /// إضافة منتج جديد
    /// </summary>
    public int Insert(Product product)
    {
        var sql = @"
            INSERT INTO products (barcode, name_ar, name_en, cost_price, price_retail, 
                                  price_wholesale, price_vip, min_stock, current_stock, 
                                  is_active, created_at, updated_at)
            VALUES (@barcode, @name_ar, @name_en, @cost_price, @price_retail,
                    @price_wholesale, @price_vip, @min_stock, @current_stock,
                    @is_active, datetime('now'), datetime('now'));
            SELECT last_insert_rowid();";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        AddProductParameters(cmd, product);
        
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// تحديث منتج موجود
    /// </summary>
    public void Update(Product product)
    {
        var sql = @"
            UPDATE products 
            SET barcode = @barcode, name_ar = @name_ar, name_en = @name_en,
                cost_price = @cost_price, price_retail = @price_retail,
                price_wholesale = @price_wholesale, price_vip = @price_vip,
                min_stock = @min_stock, current_stock = @current_stock,
                is_active = @is_active, updated_at = datetime('now')
            WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        AddProductParameters(cmd, product);
        cmd.Parameters.AddWithValue("@id", product.Id);
        
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// حذف منتج (تعطيل فقط)
    /// </summary>
    public void Delete(int id)
    {
        var sql = "UPDATE products SET is_active = 0, updated_at = datetime('now') WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// تحديث رصيد المخزون
    /// </summary>
    public void UpdateStock(int productId, decimal quantity)
    {
        var sql = @"
            UPDATE products 
            SET current_stock = current_stock + @quantity, 
                updated_at = datetime('now')
            WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@quantity", quantity);
        cmd.Parameters.AddWithValue("@id", productId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// البحث عن منتجات بالاسم
    /// </summary>
    public List<Product> SearchByName(string searchTerm)
    {
        var products = new List<Product>();
        var sql = "SELECT * FROM products WHERE name_ar LIKE @term AND is_active = 1 LIMIT 50";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@term", $"%{searchTerm}%");
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            products.Add(MapToProduct(reader));
        }
        
        return products;
    }

    private Product MapToProduct(SQLiteDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt32(0),
            Barcode = reader.GetString(1),
            NameAr = reader.GetString(2),
            NameEn = reader.IsDBNull(3) ? null : reader.GetString(3),
            CategoryId = reader.IsDBNull(4) ? null : reader.GetInt32?(4),
            UnitId = reader.IsDBNull(5) ? null : reader.GetInt32?(5),
            CostPrice = reader.GetDecimal(6),
            AvgCost = reader.GetDecimal(7),
            PriceRetail = reader.GetDecimal(8),
            PriceWholesale = reader.GetDecimal(9),
            PriceVip = reader.GetDecimal(10),
            MinStock = reader.GetDecimal(11),
            CurrentStock = reader.GetDecimal(12),
            ExpiryDate = reader.IsDBNull(13) ? null : reader.GetDateTime?(13),
            WarehouseId = reader.IsDBNull(14) ? null : reader.GetInt32?(14),
            IsActive = reader.GetInt32(15) == 1,
            CreatedAt = reader.GetDateTime(16),
            UpdatedAt = reader.GetDateTime(17)
        };
    }

    private void AddProductParameters(SQLiteCommand cmd, Product product)
    {
        cmd.Parameters.AddWithValue("@barcode", product.Barcode);
        cmd.Parameters.AddWithValue("@name_ar", product.NameAr);
        cmd.Parameters.AddWithValue("@name_en", (object?)product.NameEn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cost_price", product.CostPrice);
        cmd.Parameters.AddWithValue("@price_retail", product.PriceRetail);
        cmd.Parameters.AddWithValue("@price_wholesale", product.PriceWholesale);
        cmd.Parameters.AddWithValue("@price_vip", product.PriceVip);
        cmd.Parameters.AddWithValue("@min_stock", product.MinStock);
        cmd.Parameters.AddWithValue("@current_stock", product.CurrentStock);
        cmd.Parameters.AddWithValue("@is_active", product.IsActive ? 1 : 0);
    }
}
