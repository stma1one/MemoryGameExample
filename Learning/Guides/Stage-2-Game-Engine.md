# שלב 2 — מנוע המשחק `MemoryGameEngine` ובדיקות יחידה

**ענף Git להשוואה (אחרי שסיימתם לנסות לבד):** `stage-2-game-engine`

## מטרת השלב

- **מה נשיג בסוף השלב:** מחלקת לוגיקה עצמאית בשם `MemoryGameEngine` שמייצרת 8 זוגות (16 קלפים), מערבבת אותם אקראית, בודקת אם שני קלפים מתאימים, ובודקת האם כל הלוח נפתר — יחד עם בדיקות יחידה אוטומטיות (`xUnit`).
- **מצב התחלתי:** יש לנו תמונות ומחלקת `MemoryCard` (משלב 1).
- **למה מפרידים את המנוע מהמסך:** גם כשאנחנו **בלי MVVM**, שמירת חוקי המשחק במחלקה נפרדת הופכת את הקוד לפשוט לקריאה ומאפשרת לבדוק את חוקי המשחק בשנייה אחת עם `dotnet test` בלי להריץ אמולטור.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| תמונות + `MemoryCard` | מימוש `MemoryGameEngine` + בדיקות `xUnit` | בניית לוח `4×4` והיפוך קלף | `List<T>`, לולאות `for`/`foreach`, ערבוב (`Random`), בדיקות יחידה |

## ארכיטקטורת השלב

![חלוקת האחריות בין MainPage, MemoryGameEngine ו-MemoryCard](../Images/Workflow-block2-architecture.png)

> תמונה זו היא תרשים HTML להדרכה המציג את חלוקת האחריות בפרויקט.

| רכיב | קובץ | תפקיד | איך מוודאים שעובד |
| --- | --- | --- | --- |
| מנוע המשחק | `MemoryGameExample/Game/MemoryGameEngine.cs` | יצירת חפיסה, ערבוב, בדיקת התאמה וניצחון | `dotnet test` |
| בדיקות יחידה | `MemoryGameExample.Tests/MemoryGameEngineTests.cs` | בדיקה אוטומטית של כל חוקי המשחק ומקרי הקצה | כל הבדיקות ירוקות (`Passed`) |

---

## עוגן התחלתי — הבנאי והמבנה של `MemoryGameEngine`

כדי שהמנוע יהיה קל לבדיקה, אנחנו מעבירים לו אובייקט `Random` אופציונלי בבנאי ושומרים את רשימת הקלפים ב-`List<MemoryCard>`. הנה **השלד והבנאי בלבד** — את הלוגיקה של המשחק תממשו בעצמכם במשימה:

```csharp
using MemoryGameExample.Models;

namespace MemoryGameExample.Game
{
    public class MemoryGameEngine
    {
        public const int PairCount = 8;
        public const string CardBackImage = "card_back.png";

        private readonly Random _random;

        public List<MemoryCard> Cards { get; private set; }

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

---

## משימה לביצוע לתלמיד (שלב 2)

> [!IMPORTANT]
> במשימה זו תכתבו בעצמכם את **כל לוגיקת מנוע המשחק** ואת **בדיקות היחידה** שמוכיחות שהוא עובד. אין כאן פתרון להעתקה — קראו את הדרישות והנחיות העזר ובנו כל פעולה צעד אחר צעד.

### חלק א' — מימוש הפעולות ב-`MemoryGameEngine` (`Game/MemoryGameEngine.cs`)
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

### חלק ב' — כתיבת בדיקות יחידה (`MemoryGameExample.Tests`)
כתבו לפחות **5 בדיקות יחידה** (`[Fact]` ב-`xUnit`) שמוכיחות את ההתנהגות של המנוע במקרים הבאים:
- משחק חדש מייצר בדיוק 16 קלפים, עם בדיוק 2 קלפים לכל `PairId` מ-1 עד 8.
- כל הקלפים מתחילים סגורים ולא מותאמים.
- `IsMatch` מחזירה `true` עבור שני קלפים שונים מאותו זוג, ו-`false` עבור זוגות שונים.
- **מקרה קצה קריטי:** `IsMatch` מחזירה `false` אם מעבירים לה את **אותו קלף פעמיים**.
- `AreAllCardsMatched` מחזירה `false` כשנשאר לפחות קלף אחד לא מותאם, ו-`true` כשכולם הותאמו.

### הנחיות עזר (בלי לגלות את הקוד)
- **איך מערבבים רשימה בלי באגים?** חשבו על מעבר בלולאה מסוף הרשימה (`Cards.Count - 1`) אחורה עד `1`: בכל צעד בוחרים אינדקס אקראי בין `0` ל-`i` (שימו לב שהפרמטר של `_random.Next(max)` אינו כולל את `max` עצמו!) ומחליפים בין שני האיברים בעזרת משתנה עזר `temp`.
- **בדיקת `AreAllCardsMatched`:** אל תסתבכו עם LINQ — לולאת `foreach` פשוטה שעוצרת ומחזירה `false` ברגע שהיא מוצאת קלף אחד לא מותאם היא ברורה, מהירה ומדויקת.
- **מבנה בדיקה ב-xUnit (Arrange -> Act -> Assert):** מכינים את המנוע (`Arrange`), מפעילים את הפעולה (`Act`), ובודקים עם `Assert.Equal` / `Assert.True` / `Assert.False` (`Assert`).

### איך תבדקו שהצלחתם?
- הריצו `dotnet test` וודאו שכל הבדיקות שכתבתם עוברות (`Failed: 0`).
- הריצו `dotnet build` על פרויקט ה-MAUI וודאו `0 Error(s)` ו-`0 Warning(s)`.
