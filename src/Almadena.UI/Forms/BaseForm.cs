using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Data;

namespace Almadena.UI.Forms;

/// <summary>
/// الكلاس الأساسي لكل الشاشات في التطبيق
/// يوفر وظائف مشتركة مثل RTL، مفاتيح الاختصار، والصلاحيات
/// </summary>
public abstract class BaseForm : Form
{
    protected DatabaseContext DbContext { get; }
    protected UserSession? CurrentUser { get; set; }

    protected BaseForm(DatabaseContext dbContext, UserSession? currentUser = null)
    {
        DbContext = dbContext;
        CurrentUser = currentUser;
        
        // إعدادات RTL الأساسية
        SetupRTL();
        
        // تحميل الخطوط العربية
        LoadArabicFont();
    }

    /// <summary>
    /// إعداد اتجاه النص من اليمين لليسار
    /// </summary>
    protected virtual void SetupRTL()
    {
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
    }

    /// <summary>
    /// تحميل الخط العربي
    /// </summary>
    protected virtual void LoadArabicFont()
    {
        var font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.Font = font;
    }

    /// <summary>
    /// واجبات يجب تنفيذها في كل شاشة
    /// </summary>
    protected abstract void SetupGrid();
    protected abstract void LoadData();
    protected abstract bool ValidateInput();

    /// <summary>
    /// التحقق من صلاحية المستخدم
    /// </summary>
    protected bool HasPermission(Core.Enums.UserRole requiredRole)
    {
        if (CurrentUser == null) return false;
        
        return CurrentUser.Role switch
        {
            Core.Enums.UserRole.Admin => true,
            Core.Enums.UserRole.Accountant => requiredRole != Core.Enums.UserRole.Admin,
            Core.Enums.UserRole.Cashier => requiredRole == Core.Enums.UserRole.Cashier,
            _ => false
        };
    }

    /// <summary>
    /// عرض رسالة حالة
    /// </summary>
    protected void ShowStatusMessage(string message, MessageType type = MessageType.Info)
    {
        var color = type switch
        {
            MessageType.Success => System.Drawing.Color.Green,
            MessageType.Error => System.Drawing.Color.Red,
            MessageType.Warning => System.Drawing.Color.Orange,
            _ => System.Drawing.Color.Blue
        };
        
        // يمكن إضافة StatusStrip هنا
        MessageBox.Show(this, message, "المدينة NextGen", 
            MessageBoxButtons.OK, type == MessageType.Error ? MessageBoxIcon.Error : MessageBoxIcon.Information);
    }

    /// <summary>
    /// تأكيد قبل الحذف
    /// </summary>
    protected bool ConfirmDelete(string itemName)
    {
        var result = MessageBox.Show(
            this,
            $"هل أنت متأكد من حذف \"{itemName}\"؟\n\nهذا الإجراء لا يمكن التراجع عنه.",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        
        return result == DialogResult.Yes;
    }

    /// <summary>
    /// تسجيل في سجل التدقيق
    /// </summary>
    protected void LogAudit(Core.Enums.AuditAction action, string tableName, int? recordId, 
                           string? oldValue = null, string? newValue = null)
    {
        // سيتم تطبيقه لاحقاً
    }

    /// <summary>
    /// معالجة مفاتيح الاختصار العامة
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F1:
                HandleSave();
                return true;
            case Keys.F2:
                HandleNew();
                return true;
            case Keys.Escape:
                this.Close();
                return true;
        }
        
        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// معالجة F1 - حفظ
    /// </summary>
    protected virtual void HandleSave()
    {
        if (ValidateInput())
        {
            // سيتم التنفيذ في الشاشة الوراثية
        }
    }

    /// <summary>
    /// معالجة F2 - جديد
    /// </summary>
    protected virtual void HandleNew()
    {
        // تفريغ الحقول
    }

    protected enum MessageType
    {
        Info,
        Success,
        Error,
        Warning
    }
}
