using System;
using System.Windows.Forms;
using Almadena.Core.Models;
using Almadena.Core.Enums;

namespace Almadena.UI.Forms;

/// <summary>
/// الكلاس الأساسي لكل الشاشات - يدعم RTL ومفاتيح الاختصار
/// </summary>
public abstract class BaseForm : Form
{
    protected Almadena.Data.DatabaseContext? DbContext { get; private set; }
    protected UserSession? CurrentUser { get; private set; }

    public BaseForm()
    {
        // إعدادات Right-to-Left للعربية
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
        
        // خط افتراضي
        this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        
        // لون خلفية موحد
        this.BackColor = Color.FromArgb(245, 245, 245);
    }

    /// <summary>
    /// تهيئة الشاشة بالاعتماد على قاعدة البيانات والمستخدم الحالي
    /// </summary>
    public virtual void Initialize(Almadena.Data.DatabaseContext dbContext, UserSession user)
    {
        DbContext = dbContext;
        CurrentUser = user;
        
        SetupGrid();
        LoadData();
        SetupKeyboardShortcuts();
    }

    /// <summary>
    /// إعداد الشبكة (DataGridView)
    /// </summary>
    protected abstract void SetupGrid();

    /// <summary>
    /// تحميل البيانات
    /// </summary>
    protected abstract void LoadData();

    /// <summary>
    /// التحقق من صحة المدخلات قبل الحفظ
    /// </summary>
    protected abstract bool ValidateInput();

    /// <summary>
    /// إعداد مفاتيح الاختصار
    /// </summary>
    protected void SetupKeyboardShortcuts()
    {
        this.KeyPreview = true;
        this.KeyDown += BaseForm_KeyDown;
    }

    /// <summary>
    /// معالجة مفاتيح الاختصار
    /// </summary>
    private void BaseForm_KeyDown(object? sender, KeyEventArgs e)
    {
        // F1: حفظ
        if (e.KeyCode == Keys.F1)
        {
            e.SuppressKeyPress = true;
            OnSave();
        }
        // F2: جديد
        else if (e.KeyCode == Keys.F2)
        {
            e.SuppressKeyPress = true;
            OnNew();
        }
        // F3: بحث
        else if (e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            OnSearch();
        }
        // F4: حذف
        else if (e.KeyCode == Keys.F4)
        {
            e.SuppressKeyPress = true;
            OnDelete();
        }
        // Escape: إغلاق
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            this.Close();
        }
    }

    /// <summary>
    /// حدث الحفظ (F1)
    /// </summary>
    protected virtual void OnSave() { }

    /// <summary>
    /// حدث جديد (F2)
    /// </summary>
    protected virtual void OnNew() { }

    /// <summary>
    /// حدث بحث (F3)
    /// </summary>
    protected virtual void OnSearch() { }

    /// <summary>
    /// حدث حذف (F4)
    /// </summary>
    protected virtual void OnDelete() { }

    /// <summary>
    /// عرض رسالة حالة
    /// </summary>
    protected void ShowStatusMessage(string message, MessageType type = MessageType.Info)
    {
        var color = type switch
        {
            MessageType.Success => Color.Green,
            MessageType.Error => Color.Red,
            MessageType.Warning => Color.Orange,
            _ => Color.Blue
        };

        MessageBox.Show(this, message, "المدينة NextGen", 
            MessageBoxButtons.OK, 
            type == MessageType.Error ? MessageBoxIcon.Error : MessageBoxIcon.Information);
    }

    /// <summary>
    /// تأكيد عملية حذف
    /// </summary>
    protected bool ConfirmDelete(string itemName)
    {
        var result = MessageBox.Show(this, 
            $"هل أنت متأكد من حذف \"{itemName}\"؟\n\nلا يمكن التراجع عن هذا الإجراء.",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        return result == DialogResult.Yes;
    }

    /// <summary>
    /// تسجيل في سجل التدقيق
    /// </summary>
    protected void LogAudit(string action, string tableName, int recordId, 
        string? oldValue = null, string? newValue = null)
    {
        if (DbContext == null || CurrentUser == null)
            return;

        try
        {
            var sql = @"
                INSERT INTO audit_log (user_id, action, table_name, record_id, 
                                       old_value, new_value, ip_address, created_at)
                VALUES (@UserId, @Action, @TableName, @RecordId, 
                        @OldValue, @NewValue, @IpAddress, datetime('now'))
            ";

            DbContext.Connection.Execute(sql, new
            {
                UserId = CurrentUser.UserId,
                Action = action,
                TableName = tableName,
                RecordId = recordId,
                OldValue = oldValue ?? (object?)null,
                NewValue = newValue ?? (object?)null,
                IpAddress = "127.0.0.1"
            });
        }
        catch
        {
            // لا نوقف العملية إذا فشل التسجيل في Audit
        }
    }
}

/// <summary>
/// أنواع رسائل الحالة
/// </summary>
public enum MessageType
{
    Info,
    Success,
    Warning,
    Error
}
