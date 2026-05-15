using Almadena.Core.Models;
using Almadena.Core.Enums;
using BCrypt.Net;

namespace Almadena.Core.Services;

/// <summary>
/// خدمة إدارة المستخدمين والمصادقة
/// </summary>
public class UserService
{
    private readonly Data.Repositories.UserRepository _userRepository;

    public UserService(Data.Repositories.UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <summary>
    /// تسجيل دخول المستخدم
    /// </summary>
    public UserSession? Login(string username, string password)
    {
        var user = _userRepository.GetByUsername(username);
        if (user == null)
            return null;

        // التحقق من كلمة المرور
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        return new UserSession
        {
            UserId = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Role = (UserRole)user.Role,
            LoginTime = DateTime.Now
        };
    }

    /// <summary>
    /// تسجيل خروج
    /// </summary>
    public void Logout(int userId)
    {
        // يمكن إضافة منطق لتسجيل وقت الخروج
    }

    /// <summary>
    /// إنشاء مستخدم جديد
    /// </summary>
    public bool CreateUser(string username, string password, string fullName, UserRole role)
    {
        // التحقق من وجود المستخدم
        if (_userRepository.GetByUsername(username) != null)
            return false;

        // تشفير كلمة المرور
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        var user = new User
        {
            Username = username,
            PasswordHash = passwordHash,
            FullName = fullName,
            Role = role,
            IsActive = true
        };

        return _userRepository.Insert(user) > 0;
    }

    /// <summary>
    /// تغيير كلمة المرور
    /// </summary>
    public bool ChangePassword(int userId, string oldPassword, string newPassword)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return false;

        // التحقق من كلمة المرور القديمة
        if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
            return false;

        // تشفير كلمة المرور الجديدة
        var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        return _userRepository.ChangePassword(userId, newPasswordHash);
    }

    /// <summary>
    /// تحديث بيانات المستخدم
    /// </summary>
    public bool UpdateUser(User user)
    {
        return _userRepository.Update(user);
    }

    /// <summary>
    /// حذف مستخدم
    /// </summary>
    public bool DeleteUser(int userId)
    {
        return _userRepository.Delete(userId);
    }

    /// <summary>
    /// التحقق من الصلاحيات
    /// </summary>
    public bool HasPermission(UserRole userRole, string permission)
    {
        return userRole switch
        {
            UserRole.Admin => true, // المدير له كل الصلاحيات
            UserRole.Accountant => permission switch
            {
                "view_reports" => true,
                "view_cost" => true,
                "manage_customers" => true,
                "manage_suppliers" => true,
                "manage_cashbox" => true,
                _ => false
            },
            UserRole.Cashier => permission switch
            {
                "create_sale" => true,
                "view_products" => true,
                "suspend_invoice" => true,
                _ => false
            },
            _ => false
        };
    }

    /// <summary>
    │ الحصول على كل المستخدمين
    /// </summary>
    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }
}
