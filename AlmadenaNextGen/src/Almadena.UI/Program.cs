using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;
using Almadena.Core.Services;
using Almadena.Data.Repositories;

namespace Almadena.UI;

/// <summary>
/// نقطة الدخول الرئيسية للتطبيق
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(true);
        
        // تعيين خط افتراضي للعربية
        var font = new System.Drawing.Font("Segoe UI", 10F);
        Control.DefaultFont = font;

        try
        {
            // إنشاء قاعدة البيانات
            var db = new Almadena.Data.DatabaseContext();

            // شاشة تسجيل الدخول
            var loginForm = new LoginForm();
            
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                var userService = new UserService(new UserRepository(db));
                var user = userService.Login(loginForm.Username, loginForm.Password);

                if (user != null)
                {
                    var mainForm = new MainForm();
                    mainForm.Login(loginForm.Username, loginForm.Password);
                    Application.Run(mainForm);
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ في تسجيل الدخول",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"حدث خطأ جسيم: {ex.Message}\n\nالرجاء التواصل مع الدعم الفني", 
                "خطأ في التطبيق", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
