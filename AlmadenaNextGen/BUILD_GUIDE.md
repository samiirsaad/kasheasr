# 🏪 المدينة NextGen - دليل البناء السريع

## ✅ تم إنجاز المرحلة الأولى (MVP)

### الميزات المكتملة:
- ✅ قاعدة بيانات SQLite مع 8 جداول رئيسية
- ✅ نظام المستخدمين والصلاحيات (3 أدوار)
- ✅ تشفير كلمات المرور BCrypt
- ✅ شاشة تسجيل دخول احترافية
- ✅ الشاشة الرئيسية مع القوائم العربية RTL
- ✅ فاتورة مبيعات كاملة مع مسح باركود
- ✅ حفظ الفواتير في Transaction
- ✅ تحديث المخزون التلقائي
- ✅ سجل التدقيق Audit Log
- ✅ تنبيهات المخزون المنخفض
- ✅ تقارير مبيعات اليوم

### هيكل المشروع:
```
AlmadenaNextGen/
├── src/
│   ├── Almadena.UI/           # واجهة المستخدم
│   │   ├── Forms/
│   │   │   ├── BaseForm.cs
│   │   │   └── Sales/
│   │   │       └── SalesInvoiceForm.cs
│   │   ├── MainForm.cs
│   │   ├── LoginForm.cs
│   │   ├── Program.cs
│   │   └── Almadena.UI.csproj
│   │
│   ├── Almadena.Core/         # منطق الأعمال
│   │   ├── Models/Models.cs
│   │   ├── Enums/Enums.cs
│   │   ├── Services/
│   │   │   ├── UserService.cs
│   │   │   └── InvoiceService.cs
│   │   └── Almadena.Core.csproj
│   │
│   └── Almadena.Data/         # طبقة البيانات
│       ├── Repositories/
│       │   ├── ProductRepository.cs
│       │   ├── InvoiceRepository.cs
│       │   └── UserRepository.cs
│       ├── DatabaseContext.cs
│       └── Almadena.Data.csproj
```

## 🚀 التشغيل على Windows

### المتطلبات:
1. Windows 7 أو أحدث
2. .NET 8 SDK (تحميل من microsoft.com)
3. Visual Studio 2022 (اختياري)

### خطوات التشغيل:

```bash
# 1. فتح Command Prompt أو PowerShell
cd AlmadenaNextGen

# 2. استعادة الحزم
dotnet restore

# 3. بناء المشروع
dotnet build --configuration Release

# 4. تشغيل التطبيق
dotnet run --project src/Almadena.UI/Almadena.UI.csproj
```

### بيانات الدخول الافتراضية:
- **اسم المستخدم:** `admin`
- **كلمة المرور:** `1234`

> ⚠️ **مهم:** غيّر كلمة المرور فوراً من أول تشغيل!

## 📊 قاعدة البيانات

الموقع الافتراضي لقاعدة البيانات:
```
C:\ProgramData\AlmadenaNextGen\almadena.db
```

الجداول المنشأة تلقائياً:
- users (المستخدمين)
- products (الأصناف)
- product_barcodes (الباركودات الإضافية)
- customers (العملاء)
- suppliers (الموردين)
- invoices (الفواتير)
- invoice_items (بنود الفواتير)
- stock_movements (حركات المخزون)
- audit_log (سجل التدقيق)
- company_settings (إعدادات الشركة)

## 🎯 كيفية الاستخدام

### 1. إضافة أصناف جديدة
```
من القائمة الرئيسية ← المخازن ← حركة الأصناف
(قيد التطوير)
```

### 2. إنشاء فاتورة مبيعات
```
1. اضغط F3 أو Enter في حقل الباركود
2. امسح باركود الصنف أو اكتبه يدوياً
3. سيظهر الصنف تلقائياً في الفاتورة
4. كرر العملية لكل الأصناف
5. أدخل المبلغ المدفوع
6. اضغط F1 للحفظ أو F12 للطباعة
```

### 3. عرض تقارير المبيعات
```
من القائمة ← التقارير ← مبيعات اليوم
```

### 4. تنبيهات المخزون
```
من القائمة ← المخازن ← تنبيهات المخزون
```

## 🔧 مفاتيح الاختصار

| المفتاح | الوظيفة |
|---------|---------|
| F1 | حفظ الفاتورة |
| F2 | فاتورة جديدة |
| F3 | بحث / مسح باركود |
| F8 | تعليق الفاتورة |
| F12 | طباعة |
| Esc | إلغاء / خروج |
| Ctrl+S | فاتورة مبيعات جديدة |

## 📦 النشر والتوزيع

### إنشاء ملف تنفيذي واحد (.exe):

```bash
dotnet publish src/Almadena.UI/Almadena.UI.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o ./publish
```

الملف الناتج سيكون في مجلد `publish` ويمكن توزيعه مباشرة.

### إنشاء Installer احترافي:

استخدم Inno Setup لإنشاء ملف تثبيت:

```iss
[Setup]
AppName=المدينة NextGen
AppVersion=1.0.0
DefaultDirName={pf}\AlmadenaNextGen
OutputBaseFilename=AlmadenaNextGen-Setup-v1.0

[Files]
Source: "publish\*"; DestDir: "{app}"

[Icons]
Name: "{group}\المدينة NextGen"; Filename: "{app}\AlmadenaNextGen.exe"
```

## 💰 خطة البيع

### الباقة الأساسية (500-800 جنيه):
- ✅ فاتورة مبيعات كاملة
- ✅ إدارة المنتجات والباركود
- ✅ تقارير المبيعات اليومية
- ✅ تنبيهات المخزون
- ✅ نظام المستخدمين
- ✅ نسخ احتياطي يدوي

### ما سيتم إضافته في المرحلة الثانية:
- فاتورة المشتريات
- إدارة العملاء والموردين
- الصندوق والخزينة
- تقارير متقدمة
- الطباعة الحرارية ESC/POS

## 🛠️ الدعم الفني

لأي مشكلة أو استفسار:
1. راجع هذا الدليل
2. تحقق من ملف السجلات (Logs)
3. تأكد من صلاحيات الكتابة في ProgramData

## 📝 ملاحظات مهمة

1. **النسخ الاحتياطي:** انسخ ملف `almadena.db` دورياً
2. **الأمان:** غيّر كلمة مرور admin فوراً
3. **الأداء:** البرنامج يعمل Offline 100%
4. **اللغة:** الواجهة عربية بالكامل RTL

---

**© 2025 المدينة NextGen - جميع الحقوق محفوظة**
