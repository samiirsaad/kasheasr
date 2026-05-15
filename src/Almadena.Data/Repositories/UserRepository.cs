using System.Security.Cryptography;
using System.Text;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using System.Data.SQLite;

namespace Almadena.Data.Repositories;

/// <summary>
/// مستودع بيانات المستخدمين
/// </summary>
public class UserRepository
{
    private readonly DatabaseContext _dbContext;

    public UserRepository(DatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// تسجيل دخول المستخدم
    /// </summary>
    public User? Authenticate(string username, string password)
    {
        var passwordHash = HashPassword(password);
        
        var sql = "SELECT * FROM users WHERE username = @username AND password_hash = @password_hash AND is_active = 1";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@password_hash", passwordHash);
        
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var user = MapToUser(reader);
            
            // تحديث آخر تسجيل دخول
            UpdateLastLogin(user.Id);
            
            return user;
        }
        
        return null;
    }

    /// <summary>
    /// الحصول على جميع المستخدمين
    /// </summary>
    public List<User> GetAll()
    {
        var users = new List<User>();
        var sql = "SELECT * FROM users ORDER BY full_name";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            users.Add(MapToUser(reader));
        }
        
        return users;
    }

    /// <summary>
    /// إضافة مستخدم جديد
    /// </summary>
    public int Insert(User user, string password)
    {
        var sql = @"
            INSERT INTO users (username, password_hash, full_name, role, is_active, created_at)
            VALUES (@username, @password_hash, @full_name, @role, @is_active, datetime('now'));
            SELECT last_insert_rowid();";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@username", user.Username);
        cmd.Parameters.AddWithValue("@password_hash", HashPassword(password));
        cmd.Parameters.AddWithValue("@full_name", user.FullName);
        cmd.Parameters.AddWithValue("@role", (int)user.Role);
        cmd.Parameters.AddWithValue("@is_active", user.IsActive ? 1 : 0);
        
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// تحديث مستخدم
    /// </summary>
    public void Update(User user)
    {
        var sql = @"
            UPDATE users 
            SET username = @username, full_name = @full_name,
                role = @role, is_active = @is_active
            WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@username", user.Username);
        cmd.Parameters.AddWithValue("@full_name", user.FullName);
        cmd.Parameters.AddWithValue("@role", (int)user.Role);
        cmd.Parameters.AddWithValue("@is_active", user.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", user.Id);
        
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// تغيير كلمة المرور
    /// </summary>
    public void ChangePassword(int userId, string newPassword)
    {
        var sql = "UPDATE users SET password_hash = @password_hash WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@password_hash", HashPassword(newPassword));
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// تعطيل مستخدم
    /// </summary>
    public void Delete(int id)
    {
        var sql = "UPDATE users SET is_active = 0 WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// تحديث آخر تسجيل دخول
    /// </summary>
    private void UpdateLastLogin(int userId)
    {
        var sql = "UPDATE users SET last_login = datetime('now') WHERE id = @id";
        
        using var cmd = new SQLiteCommand(sql, _dbContext.Connection);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// تشفير كلمة المرور - SHA256
    /// </summary>
    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }

    private User MapToUser(SQLiteDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            FullName = reader.GetString(3),
            Role = (UserRole)reader.GetInt32(4),
            IsActive = reader.GetInt32(5) == 1,
            CreatedAt = reader.GetDateTime(6),
            LastLogin = reader.IsDBNull(7) ? null : reader.GetDateTime?(7)
        };
    }
}
