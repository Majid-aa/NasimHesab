# نسیم حساب - نرم‌افزار حسابداری جامع

## نصب و راه‌اندازی

### پیش‌نیازها:
- .NET 8 SDK
- SQL Server 2022
- Visual Studio 2022 (17.8+)

### راه‌اندازی:
1. Clone repository
2. باز کردن `NasimHesab.sln` در Visual Studio
3. Restore NuGet packages
4. Update-Database در Package Manager Console
5. اجرای پروژه WebAPI و Web

## ساختار Solution

- **Domain**: Entities و Business Logic
- **Application**: CQRS, Commands, Queries
- **Infrastructure**: Database, Services
- **WebAPI**: RESTful API
- **Web**: Blazor UI
- **Mobile**: MAUI App

## لایسنس: MIT
