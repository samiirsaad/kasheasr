using Almadena.Core.Models;
using Dapper;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع المستخدمين - إدارة صلاحيات الدخول
/// </summary>
public class UserRepository
{
    private readonly DatabaseContext _db;

    public UserRepository(DatabaseContext db)
    {
        _db = db;
    }

    /// <summary>
    /// التحقق من صحة المستخدم
    /// </summary>
    public User? Authenticate(string username, string passwordHash)
    {
        var sql = @"
            SELECT * FROM users 
            WHERE username = @Username AND password_hash = @PasswordHash 
            AND is_active = 1
        ";
        var user = _db.Connection.QueryFirstOrDefault<User>(sql, new { Username = username, PasswordHash = passwordHash });
        
        if (user != null)
        {
            // تحديث آخر دخول
            var updateSql = "UPDATE users SET last_login = datetime('now') WHERE id = @Id";
            _db.Connection.Execute(updateSql, new { Id = user.Id });
        }
        
        return user;
    }

    /// <summary>
    /// الحصول على مستخدم بالمعرف
    /// </summary>
    public User? GetById(int id)
    {
        var sql = "SELECT * FROM users WHERE id = @Id";
        return _db.Connection.QueryFirstOrDefault<User>(sql, new { Id = id });
    }

    /// <summary>
    /// الحصول على مستخدم بالاسم
    /// </summary>
    public User? GetByUsername(string username)
    {
        var sql = "SELECT * FROM users WHERE username = @Username";
        return _db.Connection.QueryFirstOrDefault<User>(sql, new { Username = username });
    }

    /// <summary>
    /// الحصول على كل المستخدمين
    /// </summary>
    public List<User> GetAll()
    {
        var sql = "SELECT * FROM users ORDER BY full_name";
        return _db.Connection.Query<User>(sql).ToList();
    }

    /// <summary>
    /// إضافة مستخدم جديد
    /// </summary>
    public int Insert(User user)
    {
        var sql = @"
            INSERT INTO users (username, password_hash, full_name, role, is_active, created_at)
            VALUES (@Username, @PasswordHash, @FullName, @Role, @IsActive, datetime('now'));
            SELECT last_insert_rowid();
        ";
        return _db.Connection.ExecuteScalar<int>(sql, user);
    }

    /// <summary>
    /// تحديث مستخدم
    /// </summary>
    public bool Update(User user)
    {
        var sql = @"
            UPDATE users SET
                username = @Username,
                password_hash = @PasswordHash,
                full_name = @FullName,
                role = @Role,
                is_active = @IsActive
            WHERE id = @Id
        ";
        return _db.Connection.Execute(sql, user) > 0;
    }

    /// <summary>
    /// حذف مستخدم (تعطيل)
    /// </summary>
    public bool Delete(int id)
    {
        var sql = "UPDATE users SET is_active = 0 WHERE id = @Id";
        return _db.Connection.Execute(sql, new { Id = id }) > 0;
    }

    /// <summary>
    /// تغيير كلمة المرور
    /// </summary>
    public bool ChangePassword(int userId, string newPasswordHash)
    {
        var sql = "UPDATE users SET password_hash = @PasswordHash WHERE id = @Id";
        return _db.Connection.Execute(sql, new { Id = userId, PasswordHash = newPasswordHash }) > 0;
    }

    /// <summary>
    /// الحصول على عدد المستخدمين النشطين
    /// </summary>
    public int GetActiveUserCount()
    {
        var sql = "SELECT COUNT(*) FROM users WHERE is_active = 1";
        return _db.Connection.ExecuteScalar<int>(sql);
    }
}
