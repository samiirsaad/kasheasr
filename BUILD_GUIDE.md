# 🏪 المدينة NextGen - دليل البناء السريع

## ✅ ما تم إنجازه حتى الآن

### هيكل المشروع
```
AlmadenaNextGen/
├── src/
│   ├── Almadena.UI/              # واجهة المستخدم (Windows Forms)
│   │   ├── Forms/
│   │   │   ├── BaseForm.cs       # الكلاس الأساسي للشاشات
│   │   │   └── Sales/
│   │   │       └── SalesInvoiceForm.cs  # شاشة المبيعات
│   │   ├── MainForm.cs           # الشاشة الرئيسية
│   │   └── Almadena.UI.csproj
│   │
│   ├── Almadena.Core/            # منطق الأعمال
│   │   ├── Models/
│   │   │   └── Models.cs         # كلاسات البيانات
│   │   ├── Enums/
│   │   │   └── Enums.cs          # التعدادات
│   │   └── Almadena.Core.csproj
│   │
│   └── Almadena.Data/            # طبقة البيانات
│       ├── Repositories/
│       │   ├── ProductRepository.cs
│       │   ├── InvoiceRepository.cs
│       │   └── UserRepository.cs
│       ├── DatabaseContext.cs    # إدارة قاعدة البيانات
│       └── Almadena.Data.csproj
│
├── database/
│   └── schema.sql                # هيكل قاعدة البيانات
│
├── docs/                         # الوثائق
├── resources/                    # الموارد (أيقونات، خطوط)
└── installer/                    # ملفات التثبيت
```

### الميزات المكتملة

#### ✅ قاعدة البيانات (SQLite)
- جداول: المستخدمين، المنتجات، الفواتير، بنود الفواتير، حركات المخزون، العملاء، الموردين، سجل التدقيق
- فهارس سرعة للبحث
- بيانات افتراضية (مدير النظام)
- إنشاء تلقائي عند أول تشغيل

#### ✅ نماذج البيانات (Models)
- Product, ProductBarcode
- Invoice, InvoiceItem
- Customer, Supplier
- StockMovement, AuditLog
- User, UserSession

#### ✅ التعدادات (Enums)
- InvoiceType (Sale, Purchase, SaleReturn, PurchaseReturn)
- PaymentMethod (Cash, Credit, Check, Mixed)
- InvoiceStatus (Active, Cancelled, Suspended)
- StockMovementType
- UserRole (Cashier, Accountant, Admin)
- AuditAction

#### ✅ مستودعات البيانات (Repositories)
- **ProductRepository**: بحث بالباركود، إضافة، تحديث، حذف، تحديث المخزون
- **InvoiceRepository**: إنشاء فواتير، أرقام تلقائية، حفظ بنود، تحديث حالة
- **UserRepository**: تسجيل دخول، تشفير SHA256، إدارة المستخدمين

#### ✅ الواجهات (Forms)
- **MainForm**: الشاشة الرئيسية مع قوائم RTL كاملة
- **BaseForm**: كلاس أساسي بـ RTL، مفاتيح اختصار (F1, F2, Esc)، صلاحيات
- **SalesInvoiceForm**: 
  - مسح باركود مباشر
  - إضافة أصناف للفاتورة
  - حساب إجماليات تلقائي
  - حفظ في Transaction
  - تحديث المخزون

### 🔧 كيفية التشغيل (على Windows)

#### المتطلبات
- Windows 7/8/10/11
- .NET 8.0 SDK (أو أحدث)
- Visual Studio 2022 (اختياري)

#### خطوات البناء والتشغيل

```bash
# 1. استنسخ المشروع
cd /workspace

# 2. استعادة الحزم
dotnet restore

# 3. بناء المشروع
dotnet build --configuration Release

# 4. تشغيل التطبيق
dotnet run --project src/Almadena.UI/Almadena.UI.csproj
```

#### أو إنشاء ملف executable

```bash
# نشر كتطبيق مستقل (Windows x64)
dotnet publish src/Almadena.UI/Almadena.UI.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -o ./publish

# الملف الناتج: publish/AlmadenaNextGen.exe
```

### 👤 بيانات الدخول الافتراضية

```
المستخدم: admin
كلمة المرور: 1234
```

> ⚠️ **مهم:** غيّر كلمة المرور فوراً من الإعدادات!

### 🎯 الخطوات التالية (قيد التطوير)

#### المرحلة الثانية - Core
- [ ] فاتورة المشتريات الكاملة
- [ ] إدارة العملاء والموردين
- [ ] المبيعات الآجلة والتحصيلات
- [ ] الصندوق والخزينة
- [ ] إدارة الشيكات

#### المرحلة الثالثة - Advanced
- [ ] الحسابات العامة والقيود التلقائية
- [ ] الجرد الفعلي مع التسوية
- [ ] القوائم المالية
- [ ] تتبع التشغيلة (Batch Tracking)
- [ ] تصدير Excel/PDF

#### المرحلة الرابعة - Polish & Launch
- [ ] Installer احترافي (Inno Setup)
- [ ] دليل المستخدم بالفيديو
- [ ] موقع المنتج
- [ ] حملة الإطلاق

### 📝 ملاحظات للتطوير

#### قواعد الكود
- ✅ Parameterized Queries فقط (منع SQL Injection)
- ✅ كل النصوص في ملفات Resources (لدعم تعدد اللغات)
- ✅ تعليقات بالعربي
- ✅ Transactions لكل عملية حفظ
- ✅ Audit Log لكل إجراء

#### مفاتيح الاختصار المعتمدة
| المفتاح | الوظيفة |
|---------|---------|
| F1 | حفظ |
| F2 | جديد |
| F3 | بحث |
| F8 | تعليق فاتورة |
| F12 | طباعة |
| Esc | إلغاء/إغلاق |

### 📞 الدعم

للمساهمة في التطوير أو الإبلاغ عن مشاكل:
- افتح [Issue](https://github.com/almadena-nextgen/issues)
- أرسل [Pull Request](https://github.com/almadena-nextgen/pulls)

---

<div align="center">

**🏆 صُنع في مصر — للسوق المصري**

بيانات محلك على جهازك بس • لا إنترنت مطلوب • دفعة واحدة مدى الحياة

</div>
