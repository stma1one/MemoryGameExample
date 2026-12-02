# שלב 3 — בניית לוח `4×4` ואנימציית היפוך קלף

**ענף Git להשוואה (אחרי שסיימתם לנסות לבד):** `stage-3-board-and-flip`

## מטרת השלב

- **מה נשיג בסוף השלב:** מסך `MainPage` מעוצב בעברית (`RightToLeft`) עם כותרת, לוח `4×4` של 16 קלפים המציגים את תמונת הגב, כפתור "התחל מחדש", ואנימציית סיבוב חלקה (`RotateYToAsync`) שחושפת את התמונה בלחיצה על קלף.
- **מצב התחלתי:** יש לנו תמונות, `MemoryCard` ו-`MemoryGameEngine` שעובד ונבדק (שלב 2).
- **למה זה הצעד הבא:** לפני שמוסיפים חוקי זוגות והשהיות, בונים את המסך ומוודאים שלחיצה על כל קלף בלוח הופכת אותו בצורה אמינה.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| מנוע משחק נבדק (`stage-2`) | פריסת `Grid` + בניית 16 קלפים + היפוך | התאמת זוגות, השהיה וניצחון | `Grid` ב-XAML, יצירת פקדים בקוד, `Dictionary`, ו-`async/await` |

## מפת הבלוקים של המסך

![מודל HTML של מסך MainPage המלא](../Images/MainPage-overview.png)

> תמונה זו היא מודל HTML להדרכה. ההתנהגות האמיתית של MAUI נבדקת בבנייה ובהרצה נפרדת.

| בלוק | קובץ | תפקיד | תמונה |
| --- | --- | --- | --- |
| `header` | `MainPage.xaml` (`Grid.Row="0"`) | כותרת והנחיה קצרה למשתמש | `MainPage-block1-header.png` |
| `board` | `MainPage.xaml` + `MainPage.xaml.cs` | לוח `4×4` ויצירת 16 כפתורי `ImageButton` | `MainPage-block2-board.png` |
| `restart` | `MainPage.xaml` (`Grid.Row="2"`) | כפתור "התחל מחדש" | `MainPage-block3-restart.png` |

---

## עוגן התחלתי — שלד המסך ודוגמה לכפתור בודד

### 1. שלד הפריסה ב-`MainPage.xaml`
מחלקים את המסך ל-3 שורות בעזרת `Grid`: כותרת למעלה (`Auto`), לוח המשחק במרכז (`*`), וכפתור "התחל מחדש" למטה (`Auto`):

```xml
<ContentPage ... Title="משחק הזיכרון" FlowDirection="RightToLeft" BackgroundColor="#F8FAFC">
    <Grid RowDefinitions="Auto,*,Auto" Padding="20" RowSpacing="16">
        <!-- Row 0: כותרת והנחיה -->
        <!-- Row 1: BoardGrid עם 4 שורות ו-4 עמודות שוות (*,*,*,*) -->
        <!-- Row 2: כפתור RestartButton -->
    </Grid>
</ContentPage>
```

![בלוק הכותרת של MainPage](../Images/MainPage-block1-header.png)

![בלוק לוח 4×4 במודל HTML](../Images/MainPage-block2-board.png)

![בלוק כפתור התחל מחדש](../Images/MainPage-block3-restart.png)

### 2. דוגמה קטנה: איך יוצרים `ImageButton` אחד בקוד ומוסיפים ל-`Grid`
במקום לכתוב 16 כפתורים ידנית ב-XAML, אפשר ליצור כפתור אחד בקוד ולהוסיף אותו לעמודה ושורה ב-`BoardGrid`:

```csharp
ImageButton cardButton = new ImageButton
{
    Source = MemoryGameEngine.CardBackImage,
    Aspect = Aspect.AspectFit,
    BackgroundColor = Colors.Transparent,
    CornerRadius = 14
};

BoardGrid.Add(cardButton, column, row);
```

---

## משימה לביצוע לתלמיד (שלב 3)

> [!IMPORTANT]
> המשימה הזו היא **בניית המסך, לוח הקלפים והאנימציה במלואם**. השתמשו בעוגן ההתחלתי ובהנחיות למטה כדי לממש את הפעולות בעצמכם.

### חלק א' — עיצוב `MainPage.xaml`
1. הגדירו בדף `FlowDirection="RightToLeft"` ו-`Grid` ראשי בן 3 שורות (`Auto,*,Auto`).
2. הוסיפו ב-`Grid.Row="0"` כותרת והסבר קצר למשחק.
3. הוסיפו ב-`Grid.Row="1"` את `BoardGrid` (`x:Name="BoardGrid"`) עם 4 שורות ו-4 עמודות שוות (`*,*,*,*`), מרווחים בין הקלפים, ורוחב/גובה מרביים כדי שהלוח יישאר ריבועי ונעים לעין גם במסך רחב.
4. הוסיפו ב-`Grid.Row="2"` כפתור "התחל מחדש" שמחובר לאירוע `Clicked="OnRestartClicked"`.

### חלק ב' — בניית הלוח בקוד (`BuildBoard` ב-`MainPage.xaml.cs`)
1. החזיקו בדף מופע של `MemoryGameEngine` ומילון (`Dictionary<ImageButton, MemoryCard>`) שמקשר בין כל כפתור על המסך לאובייקט הקלף שלו.
2. ממשו את `BuildBoard()` כך ש:
   - מנקה את הילדים הקודמים של `BoardGrid` ואת המילון (כדי ש"התחל מחדש" לא ידביק כפתורים חדשים על ישנים!).
   - עוברת בלולאה על כל 16 הקלפים של `_engine.Cards`, יוצרת לכל קלף `ImageButton` עם תמונת הגב, מחברת אותו ל-`OnCardClicked`, שומרת אותו במילון, ומוסיפה אותו למשבצת המתאימה ב-`4×4`.

### חלק ג' — אנימציית היפוך קלף (`FlipCardAsync` ו-`OnCardClicked`)
1. ממשו פעולה אסינכרונית `FlipCardAsync(ImageButton cardButton, string newImageSource)` שמחזירה `Task`:
   - מסובבת את הכפתור סביב ציר Y ל-`90` מעלות (`RotateYToAsync`).
   - מחליפה את `cardButton.Source` לתמונה החדשה בדיוק כשהקלף "על הצד".
   - מסובבת את הכפתור חזרה ל-`0` מעלות.
2. ב-`OnCardClicked`: אתרו את ה-`ImageButton` שנלחץ ואת ה-`MemoryCard` שלו מתוך המילון. אם הקלף כבר פתוח — התעלמו מהלחיצה; אחרת סמנו אותו כפתוח והפעילו את `FlipCardAsync`.
3. חברו את `OnRestartClicked` כך שיתחיל משחק חדש ויבנה את הלוח מחדש.

### הנחיות עזר (בלי לגלות את הקוד)
- **איך ממירים אינדקס חד-ממדי (`0..15`) לשורה ועמודה בלוח `4×4`?**
  בדקו עם דוגמאות: עבור `index = 0` צריך `(row=0, col=0)`, עבור `index = 3` צריך `(0, 3)`, עבור `index = 4` צריך `(1, 0)`, ועבור `index = 15` צריך `(3, 3)`. אילו שתי פעולות חשבון שלמות (`/` ו-`%`) נותנות בדיוק את זה?
- **שימו לב ל-`BoardGrid.Add(view, column, row)`:** ב-.NET MAUI הפרמטר הראשון אחרי הפקד הוא **העמודה (`column`)** ורק אחריו **השורה (`row`)**.
- **למה `await` קריטי ב-`FlipCardAsync`?** בלי `await` לפני החלפת התמונה, הסיבוב והחלפת התמונה יקרו בו-זמנית והשחקן יראה את התמונה מתחלפת מוקדם מדי.
- **מתי כן חובה להשתמש ב-`try-catch`?** שימו לב ש-`OnCardClicked` מוגדר כ-**`async void`** (כי כך דורש אירוע `Clicked`). ב-C#, חריגה שלא נתפסת בתוך `async void` עלולה **להקריס את כל האפליקציה** — לכן עוטפים את גוף `OnCardClicked` ב-`try-catch` (ובנוסף משתמשים ב-`_cardLookup.TryGetValue(...)` במקום גישה ישירה שעלולה לזרוק `KeyNotFoundException`). תעדו גם את הפעולות ב-`/// <summary>`.

### איך תבדקו שהצלחתם?
- הריצו את האפליקציה (ובדקו `dotnet build` עם `0 Warning(s)` ו-`0 Error(s)`).
- ודאו שמופיעים בדיוק 16 קלפים ב-4 שורות ו-4 עמודות, כולם מציגים תמונת גב.
- לחצו על כמה קלפים שונים וודאו שכל קלף מסתובב חלק ומגלה את התמונה שלו, ושלחיצה חוזרת על קלף שכבר פתוח לא עושה כלום.
- לחצו על "התחל מחדש" וודאו שכל הקלפים מתהפכים חזרה לגב ובסדר מעורבב חדש.
