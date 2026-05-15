using System.Data.SQLite;
using Almadena.Core.Models;

namespace Almadena.Data;

/// <summary>
/// إدارة الاتصال بقاعدة البيانات SQLite
/// </summary>
public class DatabaseContext : IDisposable
{
    private readonly string _connectionString;
    private SQLiteConnection? _connection;
    private bool _disposed;

    public DatabaseContext()
    {
        // المسار الافتراضي لقاعدة البيانات
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "AlmadenaNextGen"
        );
        
        if (!Directory.Exists(appDataPath))
        {
            Directory.CreateDirectory(appDataPath);
        }
        
        var dbPath = Path.Combine(appDataPath, "almadena.db");
        _connectionString = $"Data Source={dbPath};Version=3;";
        
        // إنشاء قاعدة البيانات إذا لم تكن موجودة
        InitializeDatabase();
    }

    /// <summary>
    /// للتطوير - استخدام مسار مخصص
    /// </summary>
    public DatabaseContext(string dbPath)
    {
        _connectionString = $"Data Source={dbPath};Version=3;";
        InitializeDatabase();
    }

    public SQLiteConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                _connection = new SQLiteConnection(_connectionString);
                _connection.Open();
            }
            else if (_connection.State != System.Data.ConnectionState.Open)
            {
                _connection.Open();
            }
            return _connection;
        }
    }

    private void InitializeDatabase()
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        
        // إنشاء الجداول الأساسية
        var sql = GetCreateTablesSql();
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    private string GetCreateTablesSql()
    {
        return @"
            -- جدول المستخدمين
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE NOT NULL,
                password_hash TEXT NOT NULL,
                full_name TEXT NOT NULL,
                role INTEGER DEFAULT 1,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now')),
                last_login TEXT
            );

            -- جدول المنتجات
            CREATE TABLE IF NOT EXISTS products (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                barcode TEXT UNIQUE NOT NULL,
                name_ar TEXT NOT NULL,
                name_en TEXT,
                category_id INTEGER,
                unit_id INTEGER,
                cost_price REAL DEFAULT 0,
                avg_cost REAL DEFAULT 0,
                price_retail REAL DEFAULT 0,
                price_wholesale REAL DEFAULT 0,
                price_vip REAL DEFAULT 0,
                min_stock REAL DEFAULT 0,
                current_stock REAL DEFAULT 0,
                expiry_date TEXT,
                warehouse_id INTEGER,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now')),
                updated_at TEXT DEFAULT (datetime('now'))
            );

            -- باركودات إضافية
            CREATE TABLE IF NOT EXISTS product_barcodes (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                product_id INTEGER NOT NULL,
                barcode TEXT NOT NULL UNIQUE,
                unit_factor REAL DEFAULT 1
            );

            -- جدول الفواتير
            CREATE TABLE IF NOT EXISTS invoices (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                invoice_number TEXT UNIQUE NOT NULL,
                invoice_type INTEGER NOT NULL,
                customer_id INTEGER,
                supplier_id INTEGER,
                user_id INTEGER NOT NULL,
                date TEXT NOT NULL,
                subtotal REAL DEFAULT 0,
                discount_amount REAL DEFAULT 0,
                total REAL DEFAULT 0,
                paid REAL DEFAULT 0,
                remaining REAL DEFAULT 0,
                payment_method INTEGER DEFAULT 1,
                notes TEXT,
                status INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- بنود الفاتورة
            CREATE TABLE IF NOT EXISTS invoice_items (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                invoice_id INTEGER NOT NULL,
                product_id INTEGER NOT NULL,
                barcode TEXT,
                quantity REAL NOT NULL,
                unit_price REAL NOT NULL,
                cost_price REAL DEFAULT 0,
                discount_percent REAL DEFAULT 0,
                discount_amount REAL DEFAULT 0,
                total REAL NOT NULL,
                batch_number TEXT,
                expiry_date TEXT
            );

            -- حركات المخزون
            CREATE TABLE IF NOT EXISTS stock_movements (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                product_id INTEGER NOT NULL,
                movement_type INTEGER NOT NULL,
                quantity REAL NOT NULL,
                reference_type TEXT,
                reference_id INTEGER,
                warehouse_from INTEGER,
                warehouse_to INTEGER,
                user_id INTEGER,
                notes TEXT,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- العملاء
            CREATE TABLE IF NOT EXISTS customers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                address TEXT,
                national_id TEXT,
                balance REAL DEFAULT 0,
                credit_limit REAL DEFAULT 0,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- الموردين
            CREATE TABLE IF NOT EXISTS suppliers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                address TEXT,
                national_id TEXT,
                balance REAL DEFAULT 0,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- سجل التدقيق
            CREATE TABLE IF NOT EXISTS audit_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                user_id INTEGER,
                action INTEGER NOT NULL,
                table_name TEXT,
                record_id INTEGER,
                old_value TEXT,
                new_value TEXT,
                ip_address TEXT,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- فهارس السرعة
            CREATE INDEX IF NOT EXISTS idx_products_barcode ON products(barcode);
            CREATE INDEX IF NOT EXISTS idx_products_name ON products(name_ar);
            CREATE INDEX IF NOT EXISTS idx_invoices_date ON invoices(date);
            CREATE INDEX IF NOT EXISTS idx_invoices_customer ON invoices(customer_id);
            CREATE INDEX IF NOT EXISTS idx_invoices_number ON invoices(invoice_number);
            CREATE INDEX IF NOT EXISTS idx_stock_product ON stock_movements(product_id);
            CREATE INDEX IF NOT EXISTS idx_audit_user ON audit_log(user_id);
            CREATE INDEX IF NOT EXISTS idx_audit_created ON audit_log(created_at);

            -- بيانات افتراضية - مدير النظام
            INSERT OR IGNORE INTO users (username, password_hash, full_name, role, is_active)
            VALUES ('admin', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'مدير النظام', 3, 1);
        ";
    }

    public SQLiteTransaction BeginTransaction()
    {
        return Connection.BeginTransaction();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _connection?.Dispose();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}
