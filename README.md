# MixPlay בארבע שכבות — פרויקט לדוגמה לכיתה יא

זה פרויקט הדוגמה של כיתה י (`C:\Dev\MixPlay10`), אחרי השדרוג לכיתה יא. הוא עומד בכל הסעיפים של מסמך הדרישות של גיא, כולל בונוס MAUI.

| פרויקט | מה יש בו |
|---|---|
| **Model** | `User` (עם שם מלא ותמונת פרופיל), `Song`, `Comment`, `ArtistStat`: מחלקות עם properties, כי JSON מעביר רק properties ציבוריים. `Validator`: הולידציה המשותפת לדף ול-API |
| **DAL** | `BaseDB`: מחלקת בסיס עם מחרוזת החיבור ו-`OpenConnectionAsync`. `UserDB`, `SongDB`, `CommentDB` יורשות ממנה: כל ה-SQL, אסינכרוני, וכל ערך עובר כפרמטר |
| **MixPlayAPI** | בקרים ל-users, songs ו-comments. בודקים הרשאות לפי הכותרת X-User-Id, וכל גישה למסד עטופה ב-try/catch |
| **MixPlayView** | הדפים. מדברים רק עם ה-API, דרך HttpClient. אין בהם SQL |
| **MixPlayMobile** | בונוס: אפליקציית MAUI (Blazor Hybrid) לאנדרואיד ול-Windows, שמדברת עם אותו API ומשתמשת באותו Model |

## איך מריצים
1. ב-MySQL Workbench: File ← Open SQL Script ← `mixplay11_setup.sql` ← להריץ. הסקריפט יוצר את המסד `mixplay11` עם נתוני דוגמה, כולל תמונות שמורות כ-BLOB.
2. בקובץ `MixPlayAPI/appsettings.json` מעדכנים את הסיסמה במחרוזת החיבור. אפשר גם לשמור אותה ב-User Secrets, כמו אצל גיא, ואז הסיסמה לא עולה ל-GitHub.
3. ב-Visual Studio: קליק ימני על ה-Solution ← Configure Startup Projects ← Multiple. מסמנים Start ל-MixPlayAPI ול-MixPlayView, ולוחצים F5.
   ה-API רץ בכתובת http://localhost:5214 והאתר בכתובת http://localhost:5012, כמו ב-EmetGuard.

| משתמש | שם מלא | סיסמה | תפקיד |
|---|---|---|---|
| admin | Site Admin | admin123 | מנהל |
| noa | Noa Levi | noa2026 | תלמיד |
| dana | Dana Cohen | dana99 | תלמיד |
| tal | Tal Mizrahi | tal2026 | תלמיד |

## בונוס: האפליקציה MixPlayMobile
> ⚠️ **פרויקט MAUI לא נבנה בתיקייה שיש בנתיב שלה עברית**, לא ל-Windows ולא ל-Android. זה נבדק: גם נתיב קצר עם עברית נכשל. בגלל זה הפתרון כולו נמצא ב-`C:\Dev\MixPlay11`, ושם הוא נבנה כמו שהוא (נבדק 1.12.2026: כל חמשת הפרויקטים, 0 שגיאות, כולל APK). בתיקיית הקורס (חלק ב - כיתה יא) יש קיצור דרך לכאן. תלמידים שבונים MAUI צריכים גם הם לשמור את הפתרון בתיקייה באנגלית.

- **הרצה ב-Windows:** מריצים את MixPlayAPI, ואז את MixPlayMobile עם היעד Windows Machine. האפליקציה פונה ל-http://localhost:5214.
- **הרצה באמולטור Android:** האפליקציה פונה ל-http://10.0.2.2:5214, שזו הכתובת של המחשב מתוך האמולטור. בקובץ AndroidManifest כבר מוגדרות ההרשאות usesCleartextTraffic ו-CAMERA.
- **הרצה בטלפון אמיתי:** ב-`MauiProgram.cs` מחליפים את הכתובת ב-IP של המחשב באותה רשת Wi-Fi.
- **קבצים:**
  - `MauiProgram.cs`: הכתובת של ה-API.
  - `Services/MobileSession.cs`: מי מחובר, והכותרת X-User-Id.
  - `Components/Pages`: Home (כניסה), Songs, SongScreen, AddSong.

## מסמך הדרישות של גיא — איפה כל סעיף
| דרישה | איפה |
|---|---|
| ארבע שכבות, כל שכבה פרויקט נפרד | Model, DAL, MixPlayAPI, MixPlayView |
| שלוש טבלאות מקושרות לפחות | חמש טבלאות: Roles ← Users; Songs; Likes (Users↔Songs); Comments (Users, Songs). מחיקה מוחקת גם את מה שקשור (CASCADE) |
| עשר שאילתות עם פרמטרים | Q1–Q10 בהערות ב-DAL (טבלה למטה) |
| הרשמה עם בדיקות קלט ומניעת כפילות | `Validator` בדף ושוב ב-API, `ExistsAsync`, ו-UNIQUE בטבלה |
| כניסה, SessionStorage, דפים מוגנים, Logout | `Services/UserSession.cs` שומר ב-ProtectedSessionStorage ומשחזר אחרי F5 דרך `api/users/{id}`. דפי הניהול בודקים אחרי השחזור. **בדוגמה של גיא (EmetGuard v6–v12) המשתמש נשמר רק בזיכרון, ו-F5 מנתק — כאן זה פתור** |
| תמונות BLOB דרך כל השכבות | עטיפות שירים: `AdminSongs` (InputFile) ← JSON ← `SongsController` (בדיקת סוג וגודל) ← `SongDB` (MEDIUMBLOB) ← חזרה לדף כ-data URL (`Services/Images.cs`). תמונת פרופיל: `Register` ו-`Profile` ← `UsersController` ← `UserDB` (MEDIUMBLOB), באותה דרך |
| חמישה דפים לפחות, עם חיפוש, מיון ו-CRUD | Home, Catalog (חיפוש תוך כדי הקלדה ומיון), Song (לייק ותגובות), Stats, Login, Register (עם תמונה), My profile (שם מלא ותמונה, רק של עצמך), AdminSongs (CRUD ותמונה), AdminUsers |
| ניהול לפי הרשאות | קישורים למנהל בלבד; הדפים בודקים IsAdmin; ה-API מחזיר 403 למי שאינו מנהל; מנהל לא יכול למחוק את עצמו או לשנות לעצמו תפקיד |
| async, try/catch | DAL אסינכרוני, בקרים עם try/catch (שגיאה 500 עם הודעה), ודפים שמציגים "The API is not running" |
| בונוס MAUI | `MixPlayMobile`: מסך כניסה; רשימת שירים עם תמונות וחיפוש; מסך שיר עם לייק ותגובות; ולמנהל — הוספת שיר עם תמונה מהמצלמה או מהגלריה, שנשלחת ל-API ונשמרת כ-BLOB |

## עשר השאילתות
| # | איפה | מה מיוחד |
|---|---|---|
| Q1 | `UserDB.LoginAsync` | JOIN עם Roles |
| Q2 | `UserDB.ExistsAsync` | COUNT, ושם העמודה מרשימה סגורה |
| Q3 | `UserDB.AddAsync` | תת-שאילתה: התפקיד Student. תמונת הפרופיל נכנסת כ-BLOB, או NULL |
| Q4 | `SongDB.GetSongsAsync` | LEFT JOIN, GROUP BY, LIKE ו-ORDER BY לפי עמודה מרשימה סגורה |
| Q5 | `SongDB.GetByIdAsync` | שיר אחד עם מספר הלייקים |
| Q6 | `SongDB.AddAsync` | INSERT עם BLOB |
| Q7 | `SongDB.UpdateAsync` | UPDATE שמשאיר את התמונה הקיימת אם לא נשלחה חדשה |
| Q8 | `SongDB.ToggleLikeAsync` | DELETE, ואם לא נמחקה שורה — INSERT |
| Q9 | `SongDB.GetArtistStatsAsync` | GROUP BY ו-HAVING |
| Q10 | `SongDB.GetAboveAverageAsync` | תת-שאילתה עם AVG, וסינון לפי ז'אנר |

## מה בכוונה פשוט (ומה בכיתה יב)
- **הסיסמאות נשמרות במסד כמו שהן.** גיבוב סיסמאות (BCrypt, כמו ב-EmetGuard v7) נלמד בכיתה יב.
- **ההרשאה נבדקת לפי הכותרת X-User-Id**, וכותרת אפשר לזייף. אימות אמיתי, עם טוקנים, נלמד בכיתה יב.
- **כיוון המיון בקטלוג נשמר כמחרוזת** ("asc" או "desc"), ולא כ-bool. בבדיקה, `@bind` של select למשתנה bool לא שינה את הכיוון, ועם מחרוזת זה עובד בפשטות.

## מה נבדק (1.12.2026, ועדכון 11.12.2026)
- **11.12.2026 — שם מלא, תמונת פרופיל ו-BaseDB:** הורץ מול MySQL.
  - הרשמה עם תמונה ובלי תמונה. שם מלא קצר מדי מחזיר 400.
  - `GET api/users/{id}/profile`: המשתמש עצמו ומנהל מקבלים 200, ומשתמש אחר מקבל 403.
  - `PUT`: שינוי של השם בלבד משאיר את התמונה במסד. משתמש אחר מקבל 403.
  - בדפדפן: /profile בלי כניסה מעביר ל-login. אחרי כניסה מוצגת תמונת ברירת המחדל, ואחרי העלאה ו-F5 מוצגות התמונה החדשה והשם החדש. AdminUsers מציג עמודת Full name.
  - `dotnet build` של כל הפתרון: 0 אזהרות, 0 שגיאות. ב-MixPlayMobile נוספה הפניה ל-Microsoft.Extensions.Validation 10.0.16, כי הגרסה 10.0.0 שמגיעה עם MAUI מסומנת כפגיעה (NU1903).
- **MixPlayMobile:** נבנה ל-Windows ול-Android בלי אזהרות ובלי שגיאות, ונוצר APK. ב-Windows הוא הורץ מול ה-API.
  - כניסה עם סיסמה שגויה ועם סיסמה נכונה.
  - רשימה עם תמונות וחיפוש.
  - לייק, תגובה ריקה שנחסמת, ותגובה תקינה.
  - לשונית "Add song" שמופיעה רק למנהל.
  - הוספת שיר עם ולידציה. השיר הופיע ב-API.
  - **לא נבדק אוטומטית:** הצילום עצמו ובחירה מהגלריה, כי אלה חלונות של מערכת ההפעלה, וגם הרצה באמולטור. מבנה התמונה זהה לזה שבאתר, ושם ההעלאה נבדקה.
- `dotnet build`: 0 אזהרות, 0 שגיאות (net10, MySql.Data 26.10.0).
- **ה-API:** כל עשר השאילתות מחזירות את מה שצפוי, למשל HAVING מחזיר את Coldplay עם 2 שירים ו-3 לייקים, ותת-השאילתה מחזירה את Halo, את Yellow ואת Shallow.
  - ניסיון הזרקה דרך עמודת המיון נחסם.
  - מי שאינו מנהל מקבל 403.
  - הולידציה ב-API עובדת גם בלי הדף.
  - הסיסמה אף פעם לא חוזרת מה-API.
- **הדפדפן, 14 תרחישים:**
  - קטלוג: חיפוש ומיון לשני הכיוונים.
  - הרשמה עם קלט שגוי ועם קלט תקין.
  - **F5 שומר על המשתמש מחובר**, גם בדף שיר וגם בדפי הניהול.
  - לייק וביטול לייק. תגובה ריקה נחסמת.
  - משתמש רגיל שמקליד כתובת של דף ניהול מועבר לדף הכניסה.
  - מנהל:
    - הוספת שיר עם העלאת תמונה, ועריכה שמשאירה את התמונה.
    - מחיקה עם אישור.
    - שינוי תפקיד של משתמש.
    - ניסיון למחוק את עצמו נחסם.
    - מחיקת משתמש מוחקת גם את הלייקים והתגובות שלו.
    - מחיקת תגובה של משתמש אחר.
  - דף הסטטיסטיקה.
  - אין שגיאות JavaScript, ואין חריגות בלוגים של שני השרתים.
