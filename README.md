# FitZone - متجر للمنتجات الرياضية

FitZone هو تطبيق ويب لبيع المنتجات الرياضية مبني باستخدام ASP.NET Core MVC و Clean Architecture.

## هيكل المشروع

يتبع المشروع مبادئ Clean Architecture ويتكون من الطبقات التالية:

- **FitZone.Domain**: تحتوي على نماذج المجال والواجهات الأساسية.
- **FitZone.Application**: تحتوي على منطق التطبيق وخدمات التطبيق.
- **FitZone.Infrastructure**: تحتوي على التنفيذ الفعلي للمستودعات وتفاعلات قاعدة البيانات.
- **FitZone.Web**: طبقة واجهة المستخدم المبنية باستخدام ASP.NET Core MVC.

## الميزات الرئيسية

- تسجيل المستخدمين وإدارة الحسابات
- عرض وتصفية المنتجات
- سلة التسوق
- إدارة الطلبات
- معالجة الدفع (باستخدام PayMob)
- تقييمات ومراجعات المنتجات

## متطلبات التشغيل

- .NET 5.0 SDK
- SQL Server (يمكن استخدام LocalDB)
- Visual Studio 2019 أو أحدث

## إعداد المشروع

1. استنساخ المستودع
2. فتح الحل في Visual Studio
3. تحديث سلسلة الاتصال في `appsettings.json` إذا لزم الأمر
4. تنفيذ الأمر التالي في Package Manager Console لإنشاء قاعدة البيانات:
   ```
   Update-Database
   ```
5. تشغيل التطبيق

## تكامل PayMob

لتمكين معالجة الدفع، يجب تحديث إعدادات PayMob في `appsettings.json` بمفاتيح API الخاصة بك:

```json
"PayMob": {
  "ApiKey": "YOUR_PAYMOB_API_KEY",
  "IntegrationId": "YOUR_INTEGRATION_ID",
  "IframeId": "YOUR_IFRAME_ID",
  "HmacSecret": "YOUR_HMAC_SECRET"
}
```

## المساهمة

نرحب بالمساهمات! يرجى إرسال طلب سحب لأي تحسينات أو إصلاحات.

## الترخيص

هذا المشروع مرخص بموجب ترخيص MIT.