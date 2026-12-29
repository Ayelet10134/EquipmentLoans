# מערכת השאלת ציוד – EquipmentLoans

מערכת Full Stack לניהול ציוד והשאלות: רשימת פריטים, הוספה, עריכה ומחיקה, והשאלת ציוד למשאילים לפי כללים עסקיים.

**טכנולוגיות:** Angular · ASP.NET Core Web API (C#, .NET 8) · Entity Framework Core (Database First) · SQL Server

---

## ארכיטקטורה

צד השרת בנוי בארבע שכבות, כל אחת בפרויקט נפרד:

```
Angular (EquipmentLoansClient)
        │  HTTP / JSON
        ▼
EquipmentLoans.API   ← Controllers: מקבלים בקשות ומחזירים קודי HTTP
        ▼
EquipmentLoans.BLL   ← Services: חוקים עסקיים והמרה בין Entity ל-DTO
        ▼
EquipmentLoans.DAL   ← Repositories + EF Core: גישה למסד הנתונים
        ▼
SQL Server

EquipmentLoans.DTO   ← המחלקות שעוברות בין השרת ל-Angular
```

- הזרקת תלויות (Dependency Injection) לכל השכבות, ב-`Program.cs`.
- כל הגישה למסד אסינכרונית (`ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`).
- ה-Entities לא יוצאים מהשרת. ל-Angular מוחזרים רק DTO.

## מבנה המאגר

```
Database/                 סקריפט יצירת מסד הנתונים + נתוני דוגמה
EquipmentLoans.API/       Controllers, Program.cs, appsettings.json
EquipmentLoans.BLL/       Services, BusinessException
EquipmentLoans.DAL/       Models (Entities), Data (DbContext), Repositories
EquipmentLoans.DTO/       DTOs
EquipmentLoansClient/     פרויקט Angular
EquipmentLoans.sln
```

## מסד הנתונים

| טבלה | תיאור |
| --- | --- |
| Categories | סוגי ציוד |
| Items | הציוד עצמו (הישות המרכזית, CRUD מלא) |
| Members | המשאילים |
| Loans | השאלות: מי השאיל איזה פריט ומתי. `ReturnDate = NULL` פירושו השאלה פתוחה |

## הכלל העסקי המרכזי: יצירת השאלה

`LoanService.CreateLoanAsync` יוצרת `Loan`, אבל לפני השמירה בודקת כמה ישויות:

1. המשאיל קיים
2. הפריט קיים
3. הסטטוס של הפריט הוא `Available` (לא בתיקון ולא יצא משימוש)
4. הפריט לא מושאל כרגע
5. למשאיל יש פחות מ-3 השאלות פתוחות
6. למשאיל אין השאלה באיחור
7. תאריך ההחזרה בין מחר לעוד 14 יום

רק אם כל הבדיקות עוברות, ההשאלה נשמרת. אינדקס ייחודי מסונן ב-SQL (`UX_Loans_OneOpenLoanPerItem`) מבטיח שלפריט תהיה רק השאלה פתוחה אחת, גם כששתי בקשות מגיעות באותו רגע.

## Lazy Loading מול Include

- `ItemRepository.GetAllAsync` משתמש ב-`Include(i => i.Category)`: שאילתה אחת עם JOIN לכל הרשימה.
- `ItemRepository.GetByIdAsync` בלי Include: הקטגוריה נטענת ב-Lazy Loading כש-`ItemService.ToDto` ניגש ל-`item.Category.Name`.

שאילתות ה-SQL מודפסות בחלון השרת, כך שאפשר לראות את ההבדל.

## API

| בקשה | כתובת | תיאור |
| --- | --- | --- |
| GET | `/api/items` | כל הפריטים |
| GET | `/api/items/{id}` | פריט אחד |
| POST | `/api/items` | הוספת פריט |
| PUT | `/api/items/{id}` | עדכון פריט |
| DELETE | `/api/items/{id}` | מחיקת פריט (נחסמת אם יש לו השאלות) |
| GET | `/api/categories` | כל הקטגוריות |
| GET | `/api/members` | כל המשאילים |
| GET | `/api/loans` | כל ההשאלות |
| POST | `/api/loans` | יצירת השאלה (הכלל העסקי) |
| PUT | `/api/loans/{id}/return` | החזרת פריט |

כל ה-Endpoints זמינים לבדיקה ב-Swagger.

## מסכי Angular

| כתובת | מסך |
| --- | --- |
| `/` | דף הבית: סיכום הציוד |
| `/items` | רשימת ציוד: חיפוש, סינון לפי קטגוריה, מחיקה |
| `/items/:id` | פרטי פריט |
| `/items/new`, `/items/:id/edit` | טופס הוספה ועריכה (Reactive Form) |
| `/loans` | השאלות: יצירת השאלה והחזרת פריט |
| כל כתובת אחרת | עמוד 404 |

---

## הרצת הפרויקט

### דרישות מוקדמות
- .NET 8 SDK ו-Visual Studio 2022
- SQL Server ו-SQL Server Management Studio (SSMS)
- Node.js ו-Angular CLI (`npm install -g @angular/cli`)

### 1. מסד הנתונים
ב-SSMS, פותחים את `Database/EquipmentLoans_DB.sql` ומריצים אותו (Execute). הסקריפט יוצר את המסד `EquipmentLoans`, את הטבלאות ונתוני דוגמה.

### 2. השרת
1. ב-`EquipmentLoans.API/appsettings.json` משנים את `Server=` לשם של SQL Server במחשב שלכם (מופיע בשורה העליונה של Object Explorer ב-SSMS).
2. פותחים את `EquipmentLoans.sln` ב-Visual Studio.
3. מגדירים את `EquipmentLoans.API` כ-Startup Project ולוחצים F5.
4. ה-Swagger נפתח בכתובת `https://localhost:7179/swagger`.

### 3. Angular
```
cd EquipmentLoansClient
npm install
ng serve
```
האתר נפתח בכתובת `http://localhost:4200`.

אם השרת רץ על פורט אחר, מעדכנים את הכתובת ב-`EquipmentLoansClient/src/app/api.config.ts`.
