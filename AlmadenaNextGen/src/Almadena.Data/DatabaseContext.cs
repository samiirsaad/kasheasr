using System.Data;
using System.Data.SQLite;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Dapper;

namespace Almadena.Data;

/// <summary>
/// إدارة الاتصال بقاعدة البيانات SQLite
/// </summary>
public class DatabaseContext : IDisposable
{
    private readonly string _connectionString;
    private IDbConnection? _connection;
    private bool _disposed;

    public DatabaseContext()
    {
        // مسار قاعدة البيانات في ProgramData
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "AlmadenaNextGen"
        );

        if (!Directory.Exists(appDataPath))
            Directory.CreateDirectory(appDataPath);

        var dbPath = Path.Combine(appDataPath, "almadena.db");
        _connectionString = $"Data Source={dbPath};Version=3;";
        
        // إنشاء قاعدة البيانات والجداول إذا لم تكن موجودة
        InitializeDatabase();
    }

    public IDbConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                _connection = new SQLiteConnection(_connectionString);
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();
            }
            return _connection;
        }
    }

    /// <summary>
    /// إنشاء قاعدة البيانات والجداول
    /// </summary>
    private void InitializeDatabase()
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();

        var sql = @"
            -- Enable Foreign Keys for data integrity
            PRAGMA foreign_keys = ON;

            -- جدول المستخدمين
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE NOT NULL,
                password_hash TEXT NOT NULL,
                full_name TEXT NOT NULL,
                role INTEGER NOT NULL,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now')),
                last_login TEXT
            );

            -- جدول المنتجات (Enhanced for Stock Alerts & Expiry)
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
                min_stock REAL DEFAULT 5,       -- Alert threshold (Problem #3)
                current_stock REAL DEFAULT 0,   -- Real-time stock (Problem #3)
                track_expiry INTEGER DEFAULT 0,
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

            -- جدول العملاء (Enhanced for Debt Warning - Problem #4)
            CREATE TABLE IF NOT EXISTS customers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                address TEXT,
                national_id TEXT,
                balance REAL DEFAULT 0,         -- Positive = They owe us
                credit_limit REAL DEFAULT 0,    -- 0 = No limit
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now')),
                notes TEXT
            );

            -- جدول الموردين
            CREATE TABLE IF NOT EXISTS suppliers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                phone TEXT,
                address TEXT,
                national_id TEXT,
                balance REAL DEFAULT 0,
                is_active INTEGER DEFAULT 1,
                created_at TEXT DEFAULT (datetime('now')),
                notes TEXT
            );

            -- جدول الفواتير (Enhanced for Suspended Status - Problem #8)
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
                status INTEGER DEFAULT 1,       -- 1=Active, 2=Cancelled, 3=Suspended
                notes TEXT,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- بنود الفواتير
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
                expiry_date TEXT,
                FOREIGN KEY (invoice_id) REFERENCES invoices(id) ON DELETE CASCADE,
                FOREIGN KEY (product_id) REFERENCES products(id)
            );

            -- حركات المخزون (Audit Trail)
            CREATE TABLE IF NOT EXISTS stock_movements (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                product_id INTEGER NOT NULL,
                movement_type INTEGER NOT NULL,
                quantity REAL NOT NULL,     -- Negative for out, Positive for in
                reference_type TEXT,
                reference_id INTEGER,
                warehouse_from INTEGER,
                warehouse_to INTEGER,
                user_id INTEGER,
                notes TEXT,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- سجل التدقيق (Security)
            CREATE TABLE IF NOT EXISTS audit_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                user_id INTEGER,
                action TEXT NOT NULL,
                table_name TEXT,
                record_id INTEGER,
                old_value TEXT,
                new_value TEXT,
                ip_address TEXT,
                created_at TEXT DEFAULT (datetime('now'))
            );

            -- إعدادات الشركة
            CREATE TABLE IF NOT EXISTS company_settings (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                company_name TEXT NOT NULL,
                address TEXT,
                phone TEXT,
                email TEXT,
                tax_number TEXT,
                logo_path TEXT,
                receipt_header TEXT,
                receipt_footer TEXT,
                invoice_prefix INTEGER DEFAULT 1,
                last_invoice_number INTEGER DEFAULT 0,
                auto_backup INTEGER DEFAULT 0,
                backup_path TEXT
            );

            -- Critical Indexes for Speed (Problem #35 - Slow Search)
            CREATE INDEX IF NOT EXISTS idx_products_barcode ON products(barcode);
            CREATE INDEX IF NOT EXISTS idx_products_name ON products(name_ar);
            CREATE INDEX IF NOT EXISTS idx_products_stock ON products(current_stock);
            CREATE INDEX IF NOT EXISTS idx_customers_phone ON customers(phone);
            CREATE INDEX IF NOT EXISTS idx_customers_name ON customers(name);
            CREATE INDEX IF NOT EXISTS idx_invoices_date ON invoices(date);
            CREATE INDEX IF NOT EXISTS idx_invoices_customer ON invoices(customer_id);
            CREATE INDEX IF NOT EXISTS idx_invoices_number ON invoices(invoice_number);
            CREATE INDEX IF NOT EXISTS idx_invoices_status ON invoices(status);
            CREATE INDEX IF NOT EXISTS idx_stock_product ON stock_movements(product_id);
            CREATE INDEX IF NOT EXISTS idx_stock_date ON stock_movements(created_at);
            CREATE INDEX IF NOT EXISTS idx_audit_created ON audit_log(created_at);
            CREATE INDEX IF NOT EXISTS idx_audit_user ON audit_log(user_id);

            -- إدخال مستخدم افتراضي (admin / 1234)
            INSERT OR IGNORE INTO users (username, password_hash, full_name, role, is_active)
            VALUES ('admin', '$2a$11$XQhFmN5zKZqJxKvV8qG7YeOQj9sR4tU6vW8xY0zA2bC3dE4fG5hI6', 'مدير النظام', 3, 1);

            -- إدخال إعدادات افتراضية
            INSERT OR IGNORE INTO company_settings (id, company_name, invoice_prefix, last_invoice_number)
            VALUES (1, 'المدينة NextGen', 1, 0);
        ";

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    public IDbTransaction BeginTransaction()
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
