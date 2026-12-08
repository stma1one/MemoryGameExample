# שלב 4 — בדיקת זוגות, המתנה באי-התאמה והודעת סיום

**ענף Git להשוואה (אחרי שסיימתם לנסות לבד):** `stage-4-matching-and-win`

## מטרת השלב

- **מה נשיג בסוף השלב:** משחק זיכרון שלם ושחיק! פתיחת שני קלפים בודקת התאמה: זוג תואם נשאר פתוח, זוג לא תואם ממתין 800 אלפיות שנייה (תוך נעילת לחיצות) ומתהפך חזרה לגב, ובפתיחת כל 8 הזוגות מוצגת הודעת סיום.
- **מצב התחלתי:** יש לנו לוח `4×4` שבו כל קלף מתהפך בלחיצה וכפתור "התחל מחדש" עובד (שלב 3).
- **למה זה השלב האחרון:** עכשיו מחברים את מנוע המשחק (`MemoryGameEngine`) ללחיצות במסך (`MainPage.xaml.cs`) וסוגרים את לולאת המשחק המלאה.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| לוח `4×4` והיפוך בודד (`stage-3`) | מימוש לוגיקת התור, הנעילה והניצחון | הרחבות עצמאיות של התלמיד | ניהול מצב תור (`_firstCard`), נעילת קלט (`bool`), `Task.Delay`, `Task.WhenAll`, `DisplayAlertAsync` |

## זרימת תור במשחק (צעד אחר צעד) והתוצר החי

![תרשים זרימה שלב 4 — לחיצה במסך ← מנהל התור והנעילה ← מנוע המשחק וחזרה](../Images/Stage-4-Turn-Sequence-Flow-overview.png)

![צילום מסך חי של המשחק בפעולה באמולטור Android](../Images/MainPage-playing-live.png)

![תרשים זרימת תור במשחק OnCardClicked](../Images/Workflow-block3-turn-flow.png)

| מצב בתור | מה צריך לקרות בלוגיקה | מה המשתמש רואה |
| --- | --- | --- |
| פתיחת קלף ראשון | נשמר ב-`_firstCard` ו-`_firstButton` | הקלף מתהפך ונשאר פתוח |
| פתיחת קלף שני — התאמה | `MarkAsMatched` + בדיקת `AreAllCardsMatched` | שני הקלפים נשארים פתוחים; אם זה הזוג ה-8 קופצת הודעת ניצחון |
| פתיחת קלף שני — אין התאמה | נעילת לחיצות -> המתנה `800ms` -> היפוך שניהם חזרה לגב -> שחרור נעילה | אי אפשר ללחוץ על קלף שלישי, ואחרי רגע שני הקלפים נסגרים יחד |

---

## עוגן התחלתי — שדות מצב התור ותוספות שלב 4 ב-`MainPage.xaml.cs`

### שדות מצב ופעולות מעודכנות ב-`MainPage.xaml.cs` (תוספות שלב 4)

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `_firstButton` | שדה (`ImageButton?`) | שומר את כפתור הקלף הראשון שנפתח בתור הנוכחי (או `null`) |
| `_firstCard` | שדה (`MemoryCard?`) | שומר את אובייקט הקלף הראשון שנפתח בתור הנוכחי (או `null`) |
| `_isWaitingForMismatch` | שדה (`bool`) | נועל את הלוח ללחיצות בזמן בדיקת זוג ו-`Task.Delay(800)` |
| `StartNewGame()` | פעולה מעודכנת | מאפסת את שלושת שדות התור לפני הפעלת המנוע ובניית הלוח |
| `OnCardClicked(...)` | אירוע מעודכן (`async void`) | מממש את מחזור התור המלא (`IsMatch`, `Delay`, `WhenAll`, `finally`) |
| `OnRestartClicked(...)` | אירוע מעודכן | חוסם אתחול בזמן `_isWaitingForMismatch == true` |

כדי לזכור מה קורה באמצע תור (האם זה הקלף הראשון או השני? האם אנחנו באמצע המתנה?), מוסיפים ל-`MainPage.xaml.cs` שלושה שדות פשוטים ומאפסים אותם בכל משחק חדש (התוספות לשלב 4 מסומנות במרקר):

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>// ... הושמט לצורך בהירות (_engine ו-_cardLookup משלב 3)

<mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">private ImageButton? _firstButton;
private MemoryCard? _firstCard;
private bool _isWaitingForMismatch;</mark>

private void StartNewGame()
{
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">_firstButton = null;
    _firstCard = null;
    _isWaitingForMismatch = false;</mark>

    _engine.StartNewGame();
    BuildBoard();
}</code></pre>

- הסימן `?` (`MemoryCard?`) מציין שהשדה יכול להיות `null` — וזה המצב בתחילת כל תור לפני שנבחר הקלף הראשון.
- הדגל `_isWaitingForMismatch` מונע באג קלאסי: לחיצה מהירה על קלף שלישי בזמן ששני קלפים לא תואמים עדיין פתוחים.

---

## משימה לביצוע לתלמיד (שלב 4)

> [!IMPORTANT]
> המשימה הזו היא **מימוש כל לוגיקת המשחק ב-`OnCardClicked` וב-`OnRestartClicked`**. השתמשו בתרשים הזרימה למעלה ובהנחיות העזר כדי לכתוב את הלוגיקה בעצמכם.

### דרישות המימוש ב-`MainPage.xaml.cs`
1. **תנאי סף בתחילת `OnCardClicked`:**
   - אם `_isWaitingForMismatch` הוא `true` — התעלמו מהלחיצה מיד.
   - אם הקלף שנלחץ כבר פתוח (`IsFlipped`) או כבר הותאם (`IsMatched`) — התעלמו מהלחיצה.
2. **פתיחת הקלף והבחנה בין קלף ראשון לשני:**
   - סמנו את הקלף כפתוח והפכו אותו עם `FlipCardAsync`.
   - אם עדיין אין קלף ראשון פתוח (`_firstCard == null`) — שמרו את הקלף ואת הכפתור שלו כראשון וסיימו את הפונקציה.
3. **טיפול בקלף שני — כאשר יש התאמה (`_engine.IsMatch`):**
   - נעלו קלט לרגע הבדיקה, סמנו את הזוג כמותאם בעזרת `_engine.MarkAsMatched`, אפסו את `_firstCard` ו-`_firstButton`, ושחררו את הנעילה.
   - בדקו עם `_engine.AreAllCardsMatched()`: אם כל 8 הזוגות נמצאו, הציגו הודעת ניצחון למשתמש בעזרת `await DisplayAlertAsync(...)`.
4. **טיפול בקלף שני — כאשר אין התאמה:**
   - ודאו שהלוח נעול ללחיצות נוספות (`_isWaitingForMismatch = true`).
   - המתינו כ-800 אלפיות שנייה (`await Task.Delay(800)`).
   - אפסו את `IsFlipped = false` על שני הקלפים והפכו את שני הכפתורים חזרה לתמונת הגב (`MemoryGameEngine.CardBackImage`).
   - אפסו את `_firstCard`, `_firstButton`, ושחררו את `_isWaitingForMismatch = false`.
5. **הגנה על כפתור "התחל מחדש" (`OnRestartClicked`):**
   - מנעו אתחול של הלוח באמצע המתנה לאי-התאמה כדי למנוע התנגשות עם אנימציה שרצה ברקע.

### הנחיות עזר (בלי לגלות את הקוד)
- **סגירת שני קלפים במקביל:** במקום לחכות שקלף אחד ייסגר לגמרי ורק אז השני יתחיל להיסגר, בדקו איך `await Task.WhenAll(task1, task2)` מאפשר להריץ שתי קריאות ל-`FlipCardAsync` באותו זמן בדיוק.
- **ב-.NET 10 MAUI:** השתמשו ב-`DisplayAlertAsync` (ולא ב-`DisplayAlert` הישנה שכבר מסומנת כ-Obsolete).
- **למה חשוב `try-catch-finally` ב-`OnCardClicked`?** מכיוון ש-`OnCardClicked` הוא `async void` שנועל את הלוח עם `_isWaitingForMismatch = true` לפני פעולות `await` (`Task.Delay`, `FlipCardAsync`, `DisplayAlertAsync`), חייבים לעטוף אותו ב-**`try-catch-finally`** ולוודא שבבלוק **`finally`** הנעילה תמיד משתחררת (`_isWaitingForMismatch = false`) — כך שהלוח לעולם לא יישאר קפוא לצמיתות גם במקרה של חריגה. תעדו כל פעולה ב-`/// <summary>`.

### איך מריצים ובודקים את שלב 4 ב-Visual Studio (הוראות שלב-אחר-שלב)

1. **הרצה במצב Debug:** פתחו את הפרויקט ב-Visual Studio, בחרו **`Windows Machine`** (או אמולטור) ולחצו **`F5`**.
2. **מעקב אחרי מצב התור במקרה של באג:**
   - פתחו את **`MemoryGameExample/MainPage.xaml.cs`** ואתרו את הפעולה **`OnCardClicked`**.
   - אם זוג תואם לא נשאר פתוח או שהלוח נתקע — הציבו **Breakpoint (`F9`)** בשורה `if (_engine.IsMatch(...))` ו-Breakpoint נוסף בתוך בלוק **`finally`**.
   - בחלון **`Locals`** בדקו את 3 שדות המצב: `_firstCard`, `_firstButton`, ו-`_isWaitingForMismatch`. בסיום כל תור (התאמה או אי-התאמה), `_firstCard` ו-`_firstButton` חייבים לחזור ל-`null` ו-`_isWaitingForMismatch` חייב לחזור ל-`false`.
   - פתחו **`View -> Output`** -> **`Show output from: Debug`** וודאו שאין הודעות שגיאה מתוך ה-`catch`.
3. **בדיקה מלאה:** עברו לפי הסדר על כל 7 התסריטים בטבלה למטה (כולל לחיצות מהירות בזמן המתנה ומשחק שלם עד הזוג ה-8).

### תסריטי בדיקה ידניים (משחק מלא ומקרי קצה)

הריצו את האפליקציה ב-Visual Studio (`F5`) ובצעו את כל 7 התסריטים הבאים אחד אחרי השני:

| # | תסריט בדיקה | פעולה לביצוע | תוצאה מצופה |
| --- | --- | --- | --- |
| 1 | פתיחת קלף ראשון | לחצו על קלף סגור אחד | הקלף מתהפך ונשאר פתוח; הלוח מוכן לקלף השני |
| 2 | לחיצה כפולה על אותו קלף | לחצו שוב מיד על הקלף הראשון שפתחתם | הלחיצה מתעלמת — הקלף לא נספר כזוג ולא נסגר |
| 3 | זוג תואם | פתחו שני קלפים עם אותה תמונה | שני הקלפים נשארים פתוחים; לחיצה חוזרת עליהם אינה משנה אותם, ואפשר מיד לבחור קלף חדש |
| 4 | זוג לא תואם | פתחו שני קלפים עם תמונות שונות | שני הקלפים נשארים גלויים כ-0.8 שנייה, ואז שניהם מתהפכים חזרה לתמונת הגב **במקביל** |
| 5 | נעילת לחיצות (לחיצה על קלף שלישי) | פתחו שני קלפים לא תואמים ולחצו מיד (בזמן ההמתנה) על קלף שלישי ורביעי | הלחיצות הנוספות נחסמות לחלוטין; אחרי שהזוג נסגר, הלוח משתחרר ואפשר להמשיך לשחק בלי "קלף תקוע" |
| 6 | לחיצה על "התחל מחדש" בזמן המתנה | פתחו זוג לא תואם ולחצו מיד על "התחל מחדש" במהלך 0.8 השנייה | האפליקציה אינה קורסת והלוח אינו מתבלבל (הלחיצה נחסמת בזמן ההמתנה, ואחריה "התחל מחדש" עובד כרגיל) |
| 7 | סיום משחק ומשחק חוזר | מצאו את כל 8 הזוגות על הלוח | בפתיחת הזוג ה-8 קופצת הודעת סיום ("כל הכבוד!"); אחרי אישור ולחיצה על "התחל מחדש" מתחיל משחק חדש ומעורבב |

---

## קריאה נוספת ושאלות בקרה

> **קריאה נוספת (Microsoft Learn):**
> - [הצגת הודעות קופצות (`DisplayAlertAsync`) ב-.NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/pop-ups?view=net-maui-10.0)
> - [המתנה אסינכרונית (`Task.Delay`) ב-.NET](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay)
> - [הרצת משימות במקביל (`Task.WhenAll`) ב-.NET](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenall)

**שאלות בקרה:**
1. איזה באג יקרה במשחק אם נוותר על הדגל `_isWaitingForMismatch`?
2. למה חשוב לשחרר את `_isWaitingForMismatch = false` דווקא בתוך בלוק `finally` ולא רק בסוף ה-`try`?
3. מה ההבדל הוויזואלי למשתמש בין סגירת שני קלפים עם `await Flip1; await Flip2;` לבין `await Task.WhenAll(Flip1, Flip2);`?
