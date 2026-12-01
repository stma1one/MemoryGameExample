# שלב 4 — בדיקת זוגות, המתנה באי-התאמה והודעת סיום

**ענף Git להשוואה:** `stage-4-matching-and-win`

## מטרת השלב

- **מה נשיג בסוף השלב:** משחק זיכרון שלם ושחיק! פתיחת שני קלפים בודקת התאמה: זוג תואם נשאר פתוח, זוג לא תואם ממתין 800 אלפיות שנייה (תוך נעילת לחיצות) ומתהפך חזרה לגב, ובפתיחת כל 8 הזוגות מוצגת הודעת סיום.
- **מצב התחלתי:** יש לנו לוח `4×4` שבו כל קלף מתהפך בלחיצה (שלב 3).
- **למה זה השלב האחרון:** עכשיו מחברים את מנוע המשחק (`MemoryGameEngine`) ללחיצות במסך (`MainPage.xaml.cs`) וסוגרים את לולאת המשחק המלאה.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| לוח `4×4` והיפוך בודד (`stage-3`) | לוגיקת תור מלאה, נעילה, וניצחון | הרחבות עצמאיות של התלמיד | ניהול מצב תור (`_firstCard`), נעילת קלט (`bool`), `Task.Delay`, `Task.WhenAll`, `DisplayAlertAsync` |

## זרימת תור במשחק (Workflow)

![תרשים זרימת תור במשחק OnCardClicked](../Images/Workflow-block3-turn-flow.png)

> תמונה זו היא תרשים HTML להדרכה הממחיש את ארבעת המצבים של תור במשחק.

| מצב בתור | מה קורה בקוד | מה המשתמש רואה |
| --- | --- | --- |
| פתיחת קלף ראשון | נשמר ב-`_firstCard` ו-`_firstButton` | הקלף מתהפך ונשאר פתוח |
| פתיחת קלף שני — התאמה | `MarkAsMatched` + בדיקת `AreAllCardsMatched` | שני הקלפים נשארים פתוחים; אם זה הזוג ה-8 קופצת הודעת ניצחון |
| פתיחת קלף שני — אין התאמה | `_isWaitingForMismatch = true` -> `Task.Delay(800)` -> היפוך חזרה | אי אפשר ללחוץ על קלף שלישי, ואחרי רגע שני הקלפים נסגרים יחד |

---

## בלוק 1 — שמירת מצב התור ונעילת לחיצות

### מה משתנה
אנחנו מוסיפים ל-`MainPage.xaml.cs` שלושה שדות פשוטים שזוכרים מה קורה בתור הנוכחי: הקלף הראשון שנפתח (`_firstCard`), הכפתור שלו (`_firstButton`), ודגל נעילה (`_isWaitingForMismatch`).

### איפה זה נמצא ולמה
`MemoryGameExample/MainPage.xaml.cs` — אלה משתני מצב זמניים של התור הנוכחי על המסך, והם מתאפסים בכל קריאה ל-`StartNewGame()`.

### קטע הקוד

```csharp
private ImageButton? _firstButton;
private MemoryCard? _firstCard;
private bool _isWaitingForMismatch;

private void StartNewGame()
{
    _firstButton = null;
    _firstCard = null;
    _isWaitingForMismatch = false;

    _engine.StartNewGame();
    BuildBoard();
}
```

### למה זה עובד
- הסימן `?` (`MemoryCard?`) מציין שהשדה יכול להיות `null` — וזה בדיוק המצב בתחילת תור כשעוד לא נבחר קלף ראשון.
- הדגל `_isWaitingForMismatch` מונע באג קלאסי במשחקי זיכרון: לחיצה מהירה על קלף שלישי בזמן ששני קלפים לא תואמים עדיין פתוחים.

---

## בלוק 2 — הלוגיקה המלאה של `OnCardClicked`

### מה משתנה
לחיצה על קלף בודקת קודם כל שלא נמצאים בזמן המתנה ושהקלף לא כבר פתוח/מותאם, ואז מטפלת בקלף ראשון, בהתאמה, או בהמתנה והיפוך חזרה.

### איפה זה נמצא ולמה
`MemoryGameExample/MainPage.xaml.cs` — הפונקציה מקשרת בין אירוע הלחיצה (UI) לבין החלטות המנוע (`_engine.IsMatch`, `_engine.MarkAsMatched`, `_engine.AreAllCardsMatched`).

### קטע הקוד

```csharp
private async void OnCardClicked(object? sender, EventArgs e)
{
    if (_isWaitingForMismatch)
        return;

    if (sender is not ImageButton clickedButton)
        return;

    MemoryCard clickedCard = _cardLookup[clickedButton];

    if (clickedCard.IsFlipped || clickedCard.IsMatched)
        return;

    clickedCard.IsFlipped = true;
    await FlipCardAsync(clickedButton, clickedCard.ImageFileName);

    if (_firstCard == null || _firstButton == null)
    {
        _firstCard = clickedCard;
        _firstButton = clickedButton;
        return;
    }

    _isWaitingForMismatch = true;

    if (_engine.IsMatch(_firstCard, clickedCard))
    {
        _engine.MarkAsMatched(_firstCard, clickedCard);
        _firstCard = null;
        _firstButton = null;
        _isWaitingForMismatch = false;

        if (_engine.AreAllCardsMatched())
        {
            await DisplayAlertAsync("כל הכבוד!", "מצאתם את כל 8 הזוגות!", "אישור");
        }

        return;
    }

    await Task.Delay(800);

    _firstCard.IsFlipped = false;
    clickedCard.IsFlipped = false;

    await Task.WhenAll(
        FlipCardAsync(_firstButton, MemoryGameEngine.CardBackImage),
        FlipCardAsync(clickedButton, MemoryGameEngine.CardBackImage));

    _firstCard = null;
    _firstButton = null;
    _isWaitingForMismatch = false;
}
```

### למה זה עובד
- **`await Task.Delay(800)`** נותן לשחקן 0.8 שנייה לזכור מה היה על הקלפים לפני שהם נסגרים.
- **`await Task.WhenAll(...)`** מריץ את שתי אנימציות ההיפוך **במקביל**, כך ששני הקלפים נסגרים חזרה באותו רגע בדיוק.
- **`await DisplayAlertAsync(...)`** הוא ה-API העדכני ב-.NET 10 MAUI להצגת חלון הודעת סיום למשתמש.

### אימות השלב
- `dotnet build` עובר עם `0 Error(s)` ו-`0 Warning(s)`.
- `dotnet test` עובר (`6/6 Passed`).
- כל סקריפטי הבדיקה (`Validate-Maui-Version`, `Validate-Maui-ObsoleteApis`, `Validate-Maui-XamlResources`, `Audit-DI`) עוברים ב-`PASS`.

---

## משימה פתוחה לתלמיד (שלב 4)

> [!IMPORTANT]
> המשימה הבאה מגדירה **מה** המשחק צריך לעשות בסיום ובמהלך התור, אך אינה מספקת פתרון. יישמו את מה שלמדתם בעצמכם.

1. שדרגו את **הודעת הסיום** כך שתציע לשחקן בחירה ישירה בין **"שחק שוב"** לבין **"סגור"**: אם השחקן בוחר "שחק שוב", המשחק מתחיל מחדש אוטומטית בלי שיידרש ללחוץ על כפתור "התחל מחדש".
2. הוסיפו **הגנה מפני לחיצה כפולה במהלך אנימציית פתיחת הקלף הראשון** — בדקו מה עלול לקרות אם משתמש לוחץ מהר מאוד על שני קלפים בזמן שהקלף הראשון עדיין באמצע סיבוב, וודאו שהמשחק נשאר יציב תמיד.
3. הוסיפו חיווי ויזואלי ברור (למשל שקיפות קלה או מסגרת ירוקה) לקלפים שכבר נמצא להם זוג, כך שהשחקן יבדיל מיד בין זוגות שכבר נפתרו לבין קלפים שנפתחו בתור הנוכחי.
4. **איך תבדקו שהצלחתם:** סיימו משחק מלא, ודאו שבחירת "שחק שוב" מערבבת ומתחילה משחק חדש, נסו ללחוץ במהירות על כמה קלפים ברצף וודאו שאין "קלף תקוע", וודאו שזוגות מותאמים נראים שונים מקלף בודד פתוח.
