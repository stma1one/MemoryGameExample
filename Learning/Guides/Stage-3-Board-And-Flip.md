# שלב 3 — בניית לוח `4×4` ואנימציית היפוך קלף

**ענף Git להשוואה:** `stage-3-board-and-flip`

## מטרת השלב

- **מה נשיג בסוף השלב:** מסך `MainPage` מעוצב בעברית (`RightToLeft`) עם כותרת, לוח `4×4` של 16 קלפים המציגים את תמונת הגב, כפתור "התחל מחדש", ואנימציית סיבוב חלקה (`RotateYToAsync`) שחושפת את התמונה בלחיצה על קלף.
- **מצב התחלתי:** יש לנו תמונות, `MemoryCard` ו-`MemoryGameEngine` שעובד ונבדק.
- **למה זה הצעד הבא:** לפני שמוסיפים חוקי זוגות והשהיות, בונים את המסך ומוודאים שלחיצה על כל קלף בלוח הופכת אותו בצורה יפה ואמינה.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| מנוע משחק נבדק (`stage-2`) | פריסת `Grid` + כפתורי קלפים + היפוך | התאמת זוגות, השהיה וניצחון | `Grid` ב-XAML, יצירת פקדים בקוד, `Dictionary`, ו-`async/await` |

## מפת הבלוקים של המסך

![מודל HTML של מסך MainPage המלא](../Images/MainPage-overview.png)

> תמונה זו היא מודל HTML להדרכה. ההתנהגות האמיתית של MAUI נבדקת בבנייה ובהרצה נפרדת.

| בלוק | קובץ | תפקיד | תמונה |
| --- | --- | --- | --- |
| `header` | `MainPage.xaml` (`Grid.Row="0"`) | כותרת והנחיה קצרה למשתמש | `MainPage-block1-header.png` |
| `board` | `MainPage.xaml` + `MainPage.xaml.cs` | לוח `4×4` ויצירת 16 כפתורי `ImageButton` | `MainPage-block2-board.png` |
| `restart` | `MainPage.xaml` (`Grid.Row="2"`) | כפתור "התחל מחדש" | `MainPage-block3-restart.png` |

---

## בלוק 1 — שלד המסך ב-`MainPage.xaml`

### מה משתנה
אנחנו מחלקים את המסך ל-3 שורות בעזרת `Grid`: כותרת למעלה (`Auto`), לוח המשחק במרכז (`*`), וכפתור "התחל מחדש" למטה (`Auto`).

### איפה זה נמצא ולמה
`MemoryGameExample/MainPage.xaml` — קובץ ה-XAML אחראי על המבנה הוויזואלי והפריסה של המסך.

### קטע הקוד

```xml
<ContentPage ... Title="משחק הזיכרון" FlowDirection="RightToLeft" BackgroundColor="#F8FAFC">
    <Grid RowDefinitions="Auto,*,Auto" Padding="20" RowSpacing="16">

        <VerticalStackLayout Grid.Row="0" Spacing="4" HorizontalOptions="Center">
            <Label Text="משחק הזיכרון" FontSize="28" FontAttributes="Bold" />
            <Label Text="לחצו על קלף כדי להפוך אותו ולמצוא את כל 8 הזוגות" FontSize="14" />
        </VerticalStackLayout>

        <Grid x:Name="BoardGrid"
              Grid.Row="1"
              RowDefinitions="*,*,*,*"
              ColumnDefinitions="*,*,*,*"
              RowSpacing="10"
              ColumnSpacing="10"
              MaximumWidthRequest="420"
              MaximumHeightRequest="420" />

        <Button x:Name="RestartButton"
                Grid.Row="2"
                Text="התחל מחדש"
                Clicked="OnRestartClicked" />
    </Grid>
</ContentPage>
```

![בלוק הכותרת של MainPage](../Images/MainPage-block1-header.png)

![בלוק כפתור התחל מחדש](../Images/MainPage-block3-restart.png)

### למה זה עובד
- `FlowDirection="RightToLeft"` מתאים את המסך לעברית.
- `RowDefinitions="*,*,*,*"` ו-`ColumnDefinitions="*,*,*,*"` מחלקים את `BoardGrid` ל-16 משבצות שוות בגודלן.
- השם `x:Name="BoardGrid"` מאפשר לנו לגשת ללוח ישירות מתוך `MainPage.xaml.cs` ולהוסיף אליו כפתורים בלולאה.

---

## בלוק 2 — יצירת 16 הקלפים בקוד (`BuildBoard`)

### מה משתנה
במקום לכתוב 16 כפתורים ידנית ב-XAML, לולאה אחת ב-`MainPage.xaml.cs` יוצרת 16 פקדי `ImageButton`, מחברת כל אחד לאירוע `Clicked`, וממקמת אותם בשורה ובעמודה המתאימות.

### איפה זה נמצא ולמה
`MemoryGameExample/MainPage.xaml.cs` — Code-Behind של המסך, שבו אנו מקשרים בין הכפתורים שעל המסך לבין אובייקטי `MemoryCard` במנוע.

### קטע הקוד

```csharp
private readonly Dictionary<ImageButton, MemoryCard> _cardLookup = new Dictionary<ImageButton, MemoryCard>();

private void BuildBoard()
{
    BoardGrid.Children.Clear();
    _cardLookup.Clear();

    for (int index = 0; index < _engine.Cards.Count; index++)
    {
        MemoryCard card = _engine.Cards[index];

        ImageButton cardButton = new ImageButton
        {
            Source = MemoryGameEngine.CardBackImage,
            Aspect = Aspect.AspectFit,
            BackgroundColor = Colors.Transparent,
            CornerRadius = 14,
            Padding = 2
        };

        cardButton.Clicked += OnCardClicked;
        _cardLookup[cardButton] = card;

        int row = index / 4;
        int column = index % 4;
        BoardGrid.Add(cardButton, column, row);
    }
}
```

![בלוק לוח 4×4 במודל HTML](../Images/MainPage-block2-board.png)

### למה זה עובד
- **`index / 4`** (חילוק שלם) מחשב את מספר השורה (0 עד 3), ו-**`index % 4`** (שארית) מחשב את מספר העמודה (0 עד 3).
- **`Dictionary<ImageButton, MemoryCard>`** שומר קשר ישיר בין כל כפתור על המסך לבין הקלף שלו, כך שברגע הלחיצה אנחנו יודעים מיד איזה `MemoryCard` נלחץ.

---

## בלוק 3 — אנימציית סיבוב הקלף (`FlipCardAsync`)

### מה משתנה
כאשר לוחצים על קלף סגור, הוא מסתובב ל-90 מעלות, מחליף את התמונה שלו בזמן שהוא "על הצד", ואז חוזר ל-0 מעלות.

### איפה זה נמצא ולמה
`MemoryGameExample/MainPage.xaml.cs` — אנימציה היא פעולה ויזואלית של ה-UI ולכן שייכת לדף.

### קטע הקוד

```csharp
private async Task FlipCardAsync(ImageButton cardButton, string newImageSource)
{
    await cardButton.RotateYToAsync(90, 120);
    cardButton.Source = newImageSource;
    await cardButton.RotateYToAsync(0, 120);
}
```

### למה זה עובד
- המילה **`await`** עוצרת את המשך הפונקציה (בלי להקפיא את האפליקציה!) עד שחצי הסיבוב הראשון מסתיים.
- רק כשהקלף ב-`90°` התמונה מתחלפת, ואז מתחיל החצי השני חזרה ל-`0°` — וכך נוצרת אשליה אמיתית של היפוך קלף.

### אימות השלב
- הריצו את האפליקציה (או `dotnet build`): כל 16 הקלפים מופיעים עם תמונת גב, לחיצה על קלף הופכת אותו באנימציה, ולחיצה על "התחל מחדש" מאפסת ומערבבת מחדש.

---

## משימה פתוחה לתלמיד (שלב 3)

> [!IMPORTANT]
> המשימה הבאה מגדירה **מה** צריך להתווסף למסך ולאנימציה, ללא קוד פתרון. יישמו את מה שלמדתם בשלב זה.

1. שפרו את תחושת הלחיצה על הקלף כך שבזמן ההיפוך הקלף גם יקבל אפקט ויזואלי קטן נוסף (למשל שינוי גודל עדין או הדגשת מסגרת כשהוא פתוח) ויחזור למצב רגיל כשהוא נסגר.
2. הוסיפו למסך `MainPage` אזור טקסט קצר שמציג למשתמש הודעת מצב כללית (למשל `"בחרו קלף ראשון"` בתחילת המשחק), שמתעדכנת מחדש כאשר לוחצים על "התחל מחדש".
3. **איך תבדקו שהצלחתם:** הפרויקט נבנה ללא שגיאות, בלחיצה על קלף רואים גם את הסיבוב וגם את האפקט שהוספתם, ולחיצה על "התחל מחדש" מחזירה גם את הלוח וגם את הודעת המצב להתחלה.
