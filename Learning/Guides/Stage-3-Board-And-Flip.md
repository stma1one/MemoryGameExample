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

## מה המשתמש מקבל בסוף השלב? ומפת הבלוקים של המסך

![צילום מסך חי של מסך MainPage באמולטור Android](../Images/MainPage-live.png)

![מודל HTML של מסך MainPage המלא](../Images/MainPage-overview.png)

> הצילום הראשון הוא צילום מסך חי של האפליקציה על אמולטור Android; תרשים ה-HTML שמתחתיו מפרק את המסך לבלוקים להדרכה.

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

### 2. שדות ופעולות ב-`MainPage.xaml.cs` (שלב 3)

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `_engine` | שדה (`MemoryGameEngine`) | מחזיק את חפיסת הקלפים המעורבבת וחוקי המשחק |
| `_cardLookup` | שדה (`Dictionary<ImageButton, MemoryCard>`) | ממפה כל כפתור על המסך לאובייקט ה-`MemoryCard` שלו |
| `StartNewGame()` | פעולה (`void`) | מאתחלת חפיסה חדשה במנוע ובונה את הלוח מחדש |
| `BuildBoard()` | פעולה (`void`) | מנקה את `BoardGrid`, יוצרת 16 `ImageButton` ומוסיפה למשבצות `4×4` |
| `FlipCardAsync(...)` | פעולה (`Task`) | מסובבת כפתור ל-`90°`, מחליפה תמונה ומחזירה ל-`0°` |
| `OnCardClicked(...)` | אירוע (`async void`) | מאתר את הקלף שנלחץ והופך אותו (בתוך `try-catch`) |
| `OnRestartClicked(...)` | אירוע (`void`) | מתחיל משחק חדש ובונה את הלוח מחדש |

### 3. דוגמה קטנה: איך יוצרים `ImageButton` אחד בקוד ומוסיפים ל-`Grid`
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

### חלק ב' — בניית הלוח בקוד (`StartNewGame` ו-`BuildBoard` ב-`MainPage.xaml.cs`)
1. החזיקו בדף מופע של `MemoryGameEngine` ומילון (`Dictionary<ImageButton, MemoryCard>`) שמקשר בין כל כפתור על המסך לאובייקט הקלף שלו.
2. ממשו את **`StartNewGame()`** שמאתחלת משחק חדש במנוע (`_engine.StartNewGame()`) וקוראת ל-`BuildBoard()`.
3. ממשו את **`BuildBoard()`** כך ש:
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

### איך מריצים ובודקים את שלב 3 ב-Visual Studio (הוראות שלב-אחר-שלב)

1. **בחירת יעד והרצה:** בסרגל העליון של Visual Studio ודאו שנבחר **`Windows Machine`** (או אמולטור Android פעיל) ולחצו **`F5`** להרצה.
2. **מה בודקים על המסך:** עברו לפי הסדר על כל 6 התסריטים בטבלה למטה (מראה הלוח, היפוך, לחיצה חוזרת, "התחל מחדש" ושינוי גודל חלון).
3. **איך מדבגים אם משהו לא עובד?**
   - **הלוח ריק או תמונות לא מופיעות:** פתחו את **`MainPage.xaml`** וודאו שללוח יש `x:Name="BoardGrid"` ו-`RowDefinitions="*,*,*,*"` / `ColumnDefinitions="*,*,*,*"`. לאחר מכן פתחו את **`MainPage.xaml.cs`**, הציבו **Breakpoint (`F9`)** בתחילת **`BuildBoard()`** ועברו שורה-שורה עם **`F10`** כדי לוודא ש-`_engine.Cards.Count == 16` וש-`BoardGrid.Add(cardButton, column, row)` רץ 16 פעמים.
   - **לחיצה על קלף לא הופכת אותו:** הציבו Breakpoint בתחילת **`OnCardClicked`** וודאו ש-`_cardLookup.TryGetValue(...)` מוצא את הקלף.
   - **התמונה מתחלפת לפני שהקלף מסתובב:** פתחו את **`FlipCardAsync`** וודאו שיש `await` לפני `RotateYToAsync(90, 120)` ושהשורה `cardButton.Source = newImageSource;` נמצאת **אחריו**.
   - **שגיאות זמן ריצה:** פתחו **`View -> Output`** ובחרו **`Show output from: Debug`** כדי לוודא שלא הודפסו הודעות שגיאה מתוך ה-`catch`.

### תסריטי בדיקה ידניים (בהרצת האפליקציה ב-Windows או באמולטור)

| # | תסריט בדיקה | פעולה לביצוע | תוצאה מצופה |
| --- | --- | --- | --- |
| 1 | פריסת המסך הראשונית | הפעילו את האפליקציה ב-Visual Studio (`F5`) | הכותרת וההנחיה מיושרות לימין (`RightToLeft`), במרכז מופיע לוח `4×4` של 16 קלפים עם תמונת גב (`?`), ולמטה כפתור "התחל מחדש" |
| 2 | אנימציית היפוך קלף | לחצו על קלף סגור אחד | הקלף מסתובב ל-90°, התמונה מתחלפת **בדיוק בחצי הסיבוב** (לא לפני!), ואז הוא משלים סיבוב חזרה ל-0° ומציג את תמונת הקלף |
| 3 | לחיצה חוזרת על קלף פתוח | לחצו שוב על אותו קלף שכבר פתוח | לא קורה כלום — הקלף אינו מסתובב שוב והאפליקציה אינה קורסת |
| 4 | בדיקת כל 16 הקלפים | לחצו בהדרגה על כל 16 הקלפים על הלוח | כל 16 התמונות נטענות כראוי (8 זוגות שונים, אין תמונה ריקה או שבורה) |
| 5 | כפתור "התחל מחדש" | לחצו על "התחל מחדש" אחרי שפתחתם כמה קלפים | כל 16 הקלפים חוזרים להציג תמונת גב, אין כפילות של כפתורים על הלוח, ובפתיחה מחדש הסדר של התמונות מעורבב מחדש |
| 6 | התאמת גודל חלון | שנו את גודל החלון ב-Windows (רחב / צר) | הלוח נשאר ממורכז ופרופורציונלי ולא חותך את הכותרת או את כפתור "התחל מחדש" |

---

## קריאה נוספת ושאלות בקרה

> **קריאה נוספת (Microsoft Learn):**
> - [פריסת `Grid` ב-.NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/layouts/grid?view=net-maui-10.0)
> - [פקד `ImageButton` ב-.NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/imagebutton?view=net-maui-10.0)
> - [אנימציות בסיסיות (`RotateYToAsync`) ב-.NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/animation/basic?view=net-maui-10.0)

**שאלות בקרה:**
1. למה `BuildBoard()` חייבת לנקות גם את `BoardGrid.Children` וגם את `_cardLookup` לפני יצירת 16 הכפתורים?
2. איך מחשבים `row` ו-`column` מתוך אינדקס `i` (`0..15`) בלוח `4×4`, ולמה צריך לשים לב לסדר הפרמטרים ב-`BoardGrid.Add`?
3. למה חובה לעטוף את גוף `OnCardClicked` ב-`try-catch` דווקא בגלל החתימה `async void`?
