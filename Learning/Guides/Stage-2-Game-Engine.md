# שלב 2 — מנוע המשחק `MemoryGameEngine` ובדיקה ידנית

**ענף Git להשוואה (אחרי שסיימתם לנסות לבד):** `stage-2-game-engine`

## מטרת השלב

- **מה נשיג בסוף השלב:** מחלקת לוגיקה עצמאית בשם `MemoryGameEngine` שמייצרת 8 זוגות (16 קלפים), מערבבת אותם אקראית, בודקת אם שני קלפים מתאימים, ובודקת האם כל הלוח נפתר.
- **מצב התחלתי:** יש לנו תמונות מוכנות ומחלקת `MemoryCard` (משלב 1).
- **למה מפרידים את המנוע מהמסך:** גם כשאנחנו **בלי MVVM**, שמירת חוקי המשחק במחלקה נפרדת הופכת את הקוד לפשוט לקריאה ומאפשרת לבדוק את כל חוקי המשחק בצורה נקייה עוד לפני שבנינו כפתור אחד על המסך.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| תמונות + `MemoryCard` | מימוש `MemoryGameEngine` + בדיקה ידנית | בניית לוח `4×4` והיפוך קלף | `List<T>`, לולאות `for`/`foreach`, ערבוב (`Random`), בדיקת מקרי קצה |

## ארכיטקטורת השלב

![חלוקת האחריות בין MainPage, MemoryGameEngine ו-MemoryCard](../Images/Workflow-block2-architecture.png)

> תמונה זו היא תרשים HTML להדרכה המציג את חלוקת האחריות בפרויקט.

| רכיב | קובץ | תפקיד | איך מוודאים שעובד |
| --- | --- | --- | --- |
| מנוע המשחק | `MemoryGameExample/Game/MemoryGameEngine.cs` | יצירת חפיסה, ערבוב, בדיקת התאמה וניצחון | תסריטי בדיקה ידניים עם `Debug.WriteLine` ו-Breakpoint |

---

## עוגן התחלתי — שדות, פעולות והבנאי של `MemoryGameEngine`

### שדות, קבועים ופעולות ב-`MemoryGameEngine`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `PairCount` | קבוע (`const int = 8`) | מספר הזוגות בלוח `4×4` (8 זוגות = 16 קלפים) |
| `CardBackImage` | קבוע (`const string`) | שם קובץ תמונת הגב (`"card_back.png"`) |
| `_random` | שדה פרטי (`Random`) | מחולל מספרים אקראיים (מוזרק בבנאי כדי לאפשר בדיקות חוזרות) |
| `Cards` | מאפיין (`List<MemoryCard>`) | רשימת 16 הקלפים המעורבבים של המשחק הנוכחי |
| `StartNewGame()` | פעולה (`void`) | בונה 16 קלפים חדשים (8 זוגות) ומערבב אותם |
| `ShuffleCards()` | פעולה פרטית (`void`) | מערבבת את `Cards` במקום בעזרת אלגוריתם Fisher-Yates |
| `IsMatch(...)` | פעולה (`bool`) | בודקת ששני הקלפים מאותו זוג (`PairId`) אך אינם אותו קלף (`Id`) |
| `MarkAsMatched(...)` | פעולה (`void`) | מסמנת את שני הקלפים כפתוחים ומותאמים |
| `AreAllCardsMatched()` | פעולה (`bool`) | מחזירה `true` רק אם החפיסה לא ריקה וכל 16 הקלפים מותאמים |

כדי שהמנוע יהיה קל לבדיקה, אנחנו מעבירים לו אובייקט `Random` אופציונלי בבנאי ושומרים את רשימת הקלפים ב-`List<MemoryCard>`. הנה **השלד והבנאי בלבד** — את הלוגיקה של המשחק תממשו בעצמכם במשימה:

```csharp
using MemoryGameExample.Models;

namespace MemoryGameExample.Game
{
    /// <summary>
    /// מנוע המשחק: אחראי על יצירת חפיסת הקלפים, ערבוב אקראי, בדיקת התאמה ובדיקת ניצחון.
    /// </summary>
    public class MemoryGameEngine
    {
        /// <summary>
        /// מספר הזוגות בלוח 4×4 (8 זוגות = 16 קלפים).
        /// </summary>
        public const int PairCount = 8;

        /// <summary>
        /// שם תמונת הגב של הקלפים.
        /// </summary>
        public const string CardBackImage = "card_back.png";

        private readonly Random _random;

        /// <summary>
        /// רשימת הקלפים הנוכחית על הלוח לפי הסדר המעורבב.
        /// </summary>
        public List<MemoryCard> Cards { get; private set; }

        /// <summary>
        /// יוצר מנוע משחק חדש. ניתן להעביר Random קבוע בבדיקות כדי לקבל תוצאות צפויות.
        /// </summary>
        public MemoryGameEngine(Random? random = null)
        {
            _random = random ?? new Random();
            Cards = new List<MemoryCard>();
        }

        // כאן תממשו בעצמכם את פעולות המשחק לפי הדרישות למטה
    }
}
```

### למה מעבירים `Random? random = null` לבנאי?
- במשחק אמיתי קוראים `new MemoryGameEngine()` ומקבלים ערבוב אקראי בכל פעם.
- בבדיקה אוטומטית אפשר לקרוא `new MemoryGameEngine(new Random(42))` כדי לקבל תוצאה צפויה שניתנת לשחזור.

### איך עובד אלגוריתם הערבוב Fisher-Yates? (הסבר ויזואלי לתלמידי י"א)

כשרוצים לערבב חפיסה בצורה הוגנת — כך שלכל קלף יש **סיכוי שווה בדיוק** להגיע לכל מקום בלוח, בלי שיאבד או ישתכפל אף קלף — עוברים מהסוף להתחלה, מגרילים קלף מהחלק שעוד לא ננעל, מחליפים ביניהם ונועלים את המיקום:

![המחשה ויזואלית של אלגוריתם Fisher-Yates על 4 קלפים](../Images/FisherYates-overview.png)

> תרשים HTML להדרכה הממחיש את צעדי הערבוב של Fisher-Yates על 4 קלפים.

**3 כללי אצבע קצרים לפני שמממשים:**
- **למה מהסוף להתחלה (`i` מ-`Cards.Count - 1` עד `1`)?** בכל צעד הקלף שנבחר ננעל בסוף החלק הפתוח, וכך טווח ההגרלה מצטמצם בדיוק ב-1 עד שנשאר קלף אחד.
- **למה `_random.Next(i + 1)`?** כי ב-C# המתודה `Next(max)` מגרילה מ-`0` עד `max - 1` (לא כולל `max`). כדי שגם הקלף שבמקום `i` יוכל להישאר במקומו, חייבים להעביר `i + 1`.
- **בלי שכפולים ובלי איבוד קלפים:** ההחלפה (`Swap`) מתבצעת ישירות בתוך הרשימה בעזרת משתנה עזר `temp`.

---

## משימה לביצוע לתלמיד (שלב 2)

> [!IMPORTANT]
> במשימה זו תכתבו בעצמכם את **כל לוגיקת מנוע המשחק** ותבדקו אותה ידנית באמצעות ה-Debugger וחלון ה-Output של Visual Studio. אין כאן פתרון להעתקה — קראו את הדרישות והנחיות העזר ובנו כל פעולה צעד אחר צעד.

### דרישות המימוש ב-`MemoryGameEngine` (`Game/MemoryGameEngine.cs`)
ממשו במחלקה את הפעולות הבאות:

1. **`StartNewGame()`**
   - מאפסת את רשימת `Cards` לחפיסה חדשה.
   - יוצרת בדיוק `PairCount` זוגות (8 זוגות = 16 קלפים): לכל `pairId` מ-1 עד 8 נוצרים **שני** אובייקטי `MemoryCard` עם אותה תמונה (`card_1.png` .. `card_8.png`) אך עם `Id` ייחודי שונה (1 עד 16).
   - מערבבת את הרשימה בסיום.
2. **`ShuffleCards()` (פעולה פרטית)**
   - מערבבת את סדר האיברים ברשימה `Cards` בעזרת `_random`.
   - **תנאי חשוב:** לאחר הערבוב חייבים להישאר בדיוק אותם 16 קלפים (אף קלף לא נעלם ואף קלף לא משוכפל).
3. **`IsMatch(MemoryCard firstCard, MemoryCard secondCard)`**
   - מחזירה `true` אך ורק אם שני הקלפים שייכים לאותו זוג **ואינם אותו הקלף עצמו**.
4. **`MarkAsMatched(MemoryCard firstCard, MemoryCard secondCard)`**
   - מעדכנת את שני הקלפים כך שיישארו מסומנים כפתוחים וכמותאמים.
5. **`AreAllCardsMatched()`**
   - מחזירה `true` רק אם החפיסה אינה ריקה וכל הקלפים בה כבר הותאמו.

### הנחיות עזר (בלי לגלות את הקוד)
- **מימוש `ShuffleCards()`:** יישמו את אלגוריתם **Fisher-Yates** שמוסבר למעלה (לולאה מ-`Cards.Count - 1` אחורה עד `1`, הגרלת אינדקס עם `_random.Next(i + 1)`, והחלפה בין שני האיברים בעזרת משתנה עזר `temp`).
- **מימוש `AreAllCardsMatched()` (בחירה חופשית — LINQ או לולאה):** אפשר לממש זאת בשורה אחת קריאה באמצעות **LINQ** (למשל `Cards.All(card => ...)` יחד עם בדיקה שהרשימה אינה ריקה — שימו לב ש-`All()` על רשימה ריקה מחזיר `true`!), **או** באמצעות לולאת `foreach` רגילה. בחרו בדרך שנוחה וברורה לכם יותר.
- **תיעוד קוד (`/// <summary>`) ו-`try-catch`:** תעדו כל פעולה במנוע ב-`/// <summary>`. גם כאן **אין צורך ב-`try-catch`** — זו לוגיקה טהורה בזיכרון; עדיף לכתוב תנאי הגנה ברורים (כמו בדיקת `Cards.Count == 0` ו-`firstCard.Id == secondCard.Id`) במקום לבלוע שגיאות.

### איך מריצים ובודקים את שלב 2 ב-Visual Studio (הוראות שלב-אחר-שלב)

כדי לבדוק את המנוע עוד לפני שציירנו את הלוח על המסך:

1. **פתיחת הקובץ:** פתחו ב-Solution Explorer את **`MemoryGameExample/MainPage.xaml.cs`** ואתרו את הבנאי **`public MainPage()`**, מיד אחרי `InitializeComponent();`.
2. **הוספת קוד בדיקה זמני:** הוסיפו בראש הקובץ `using System.Diagnostics;` ו-`using MemoryGameExample.Game;`. בתוך `MainPage()`, צרו `MemoryGameEngine engine = new MemoryGameEngine();`, קראו ל-`engine.StartNewGame();`, והריצו את הבדיקות מהטבלה למטה עם `Debug.WriteLine(...)`.
3. **בדיקת רשימת 16 הקלפים ב-Debugger:**
   - הציבו **Breakpoint (`F9`)** מיד אחרי `engine.StartNewGame();` והריצו עם **`F5`**.
   - פתחו את חלון **`Locals`** (`Debug -> Windows -> Locals`), הרחיבו את `engine` -> `Cards` ובדקו בעין שיש 16 איברים (`[0]` עד `[15]`), שכל `PairId` מופיע פעמיים, ושהסדר מעורבב.
   - המשיכו ריצה (`F5`) ובדקו את כל ההדפסות בחלון **`View -> Output`** (כשלמעלה נבחר **`Show output from: Debug`**).
4. **ניקוי בסיום:** לאחר שכל 8 התסריטים עברו בהצלחה, **מחקו** את שורות הבדיקה הזמניות מתוך `MainPage()` לפני המעבר לשלב 3.

### תסריטי בדיקה ידניים (לביצוע ב-Visual Studio)

| # | תסריט בדיקה | פעולה לביצוע | תוצאה מצופה |
| --- | --- | --- | --- |
| 1 | כמות וזוגות | קראו ל-`engine.StartNewGame()` ובדקו את `engine.Cards` | יש בדיוק `16` קלפים; כל `PairId` (מ-1 עד 8) מופיע בדיוק פעמיים, וכל `Id` (מ-1 עד 16) ייחודי |
| 2 | מצב התחלתי | עברו על כל 16 הקלפים ב-Debugger | לכל קלף `IsFlipped == false` ו-`IsMatched == false` |
| 3 | הערבוב באמת עובד | הדפיסו את סדר ה-`PairId` פעמיים אחרי שתי קריאות ל-`StartNewGame()` | הסדר של הקלפים משתנה בין ריצה לריצה ואינו נשאר `1,1,2,2,...` |
| 4 | זוג תואם | קראו ל-`IsMatch` עם שני קלפים שונים מאותו זוג | מחזיר `true` |
| 5 | זוג לא תואם | קראו ל-`IsMatch` עם שני קלפים מזוגות שונים | מחזיר `false` |
| 6 | לחיצה כפולה על אותו קלף | קראו ל-`IsMatch(card, card)` עם **אותו אובייקט פעמיים** | מחזיר `false` (הגנה מפני זוג עצמי) |
| 7 | סימון התאמה | קראו ל-`MarkAsMatched(cardA, cardB)` | לשני הקלפים `IsMatched == true` ו-`IsFlipped == true` |
| 8 | בדיקת ניצחון | בדקו `AreAllCardsMatched()` לפני `StartNewGame()`, אחרי 15 קלפים מותאמים, ואחרי כל 16 הקלפים | `false` על חפיסה ריקה, `false` ב-15 קלפים, ו-`true` רק כשכל 16 הקלפים מותאמים |

---

## קריאה נוספת ושאלות בקרה

> **קריאה נוספת (Microsoft Learn):**
> - [המחלקה `List<T>` ב-.NET](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1)
> - [המחלקה `Random` ומתודת `Next(int)`](https://learn.microsoft.com/en-us/dotnet/api/system.random.next)
> - [מתודת LINQ `Enumerable.All`](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.all)

**שאלות בקרה:**
1. למה מעבירים `Random? random = null` לבנאי של `MemoryGameEngine` במקום ליצור תמיד `new Random()` בפנים?
2. ב-Fisher-Yates, מה היה קורה אם היינו כותבים `_random.Next(i)` במקום `_random.Next(i + 1)`?
3. למה `AreAllCardsMatched()` חייבת לבדוק שהרשימה אינה ריקה לפני קריאה ל-`Cards.All(...)`?
