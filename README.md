
# 🛒 Simple E-Commerce API

مشروع **Web API** بسيط للتجارة الإلكترونية باستخدام **ASP.NET Core**، يتيح إدارة المستخدمين، المنتجات، والطلبات،
مع إمكانية ربط بوابة الدفع عبر **Stripe** أو **PayPal** (وضع Sandbox).

---

## 🚀 المميزات
- تسجيل ودخول المستخدمين باستخدام **JWT Authentication**.
- إدارة المنتجات (إضافة، تعديل، حذف، عرض).
- إنشاء الطلبات وتتبعها.
- تكامل مع بوابة الدفع **Stripe** أو **PayPal**.
- توثيق كامل باستخدام **Swagger UI**.

---

## 🛠️ المتطلبات
قبل تشغيل المشروع، تأكد من تثبيت البرامج التالية:
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- SQL Server أو PostgreSQL
- [Visual Studio](https://visualstudio.microsoft.com/) أو [VS Code](https://code.visualstudio.com/)
- حساب Sandbox على [Stripe](https://stripe.com/) أو [PayPal](https://developer.paypal.com/)
- [Git](https://git-scm.com/)
- [Postman](https://www.postman.com/) (اختياري لاختبار الـ API)

---

## ⚙️ خطوات التشغيل

### 1. اعمل Clone للمشروع
```bash
git clone https://github.com/username/ecommerce-api.git
```

### 2. ادخل إلى مجلد المشروع
```bash
cd ecommerce-api
```

### 3. عدّل ملف الإعدادات (appsettings.json)
قم بتحديث:
- **Connection String** لقاعدة البيانات.
- مفاتيح Stripe أو PayPal.

مثال:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=EcommerceDb;Trusted_Connection=True;"
  },
  "JWT": {
    "Key": "YourSuperSecretKey",
    "Issuer": "EcommerceAPI",
    "Audience": "EcommerceAPIUsers"
  },
  "Stripe": {
    "PublishableKey": "pk_test_xxxxxxxxxxxxxx",
    "SecretKey": "sk_test_xxxxxxxxxxxxxx"
  }
}
```

### 4. إنشاء قاعدة البيانات عبر Migrations
```bash
dotnet ef database update
```

### 5. تشغيل المشروع
```bash
dotnet run
```

### 6. فتح Swagger لتجربة الـ API
افتح المتصفح على الرابط:  
[http://localhost:5000/swagger](http://localhost:5000/swagger)

---

## 💳 إعداد مفاتيح Stripe/PayPal

### Stripe
1. ادخل على [Stripe Dashboard](https://dashboard.stripe.com/).
2. فعل وضع الـ **Test Mode**.
3. انسخ مفاتيح:
   - **Publishable Key**
   - **Secret Key**
4. ضعها داخل `appsettings.json` في جزء الـ Stripe.

### PayPal
1. ادخل على [PayPal Developer](https://developer.paypal.com/).
2. أنشئ حساب **Sandbox Business** و **Sandbox Personal**.
3. انسخ:
   - **Client ID**
   - **Secret Key**
4. ضعهم في `appsettings.json` تحت قسم PayPal.

---

## 🔗 أمثلة الـ Endpoints

### 1. Authentication
- **تسجيل حساب جديد**
```
POST /api/auth/register
Body:
{
  "username": "ahmed",
  "email": "ahmed@example.com",
  "password": "123456"
}
```

- **تسجيل الدخول**
```
POST /api/auth/login
Body:
{
  "email": "ahmed@example.com",
  "password": "123456"
}
```

---

### 2. Products
- **عرض كل المنتجات**
```
GET /api/products
```

- **إضافة منتج جديد (Admin فقط)**
```
POST /api/products
Body:
{
  "name": "Laptop",
  "description": "Gaming Laptop",
  "price": 1500,
  "stockQuantity": 10
}
```

- **تعديل منتج**
```
PUT /api/products/1
Body:
{
  "name": "Laptop Pro",
  "description": "High-end Gaming Laptop",
  "price": 2000,
  "stockQuantity": 8
}
```

- **حذف منتج**
```
DELETE /api/products/1
```

---

### 3. Orders
- **إنشاء طلب**
```
POST /api/orders
Body:
{
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 3, "quantity": 1 }
  ]
}
```

- **عرض طلبات المستخدم**
```
GET /api/orders
```

---

### 4. Payments (Stripe)
- **إنشاء جلسة دفع**
```
POST /api/payments/create
Body:
{
  "orderId": 5
}
```

- **Webhook لتأكيد الدفع**
```
POST /api/payments/webhook
```

---

## 🗂️ هيكل المشروع
```
EcommerceApi/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   ├── OrdersController.cs
│   └── PaymentsController.cs
│
├── Services/
│   ├── AuthService.cs
│   ├── ProductService.cs
│   └── OrderService.cs
│
├── Models/
│   ├── Product.cs
│   ├── Order.cs
│   └── User.cs
│
├── appsettings.json
└── README.md
```

---

## 📜 الترخيص
هذا المشروع مرخص تحت **MIT License**.
