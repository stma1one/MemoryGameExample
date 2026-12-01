# שלב 2 — מנוע המשחק `MemoryGameEngine` ובדיקות יחידה

**ענף Git להשוואה:** `stage-2-game-engine`

## מטרת השלב

- **מה נשיג בסוף השלב:** מחלקת לוגיקה עצמאית בשם `MemoryGameEngine` שמייצרת 8 זוגות (16 קלפים), מערבבת אותם אקראית, בודקת אם שני קלפים מתאימים, ובודקת האם כל הלוח נפתר — יחד עם בדיקות יחידה אוטומטיות (`xUnit`).
- **מצב התחלתי:** יש לנו תמונות ומחלקת `MemoryCard` (משלב 1).
- **למה מפרידים את המנוע מהמסך:** גם כשאנחנו **בלי MVVM**, שמירת חוקי המשחק במחלקה נפרדת הופכת את הקוד לפשוט לקריאה ומאפשרת לבדוק את חוקי המשחק בשנייה אחת עם `dotnet test` בלי להריץ אמולטור.

## מפת הדרך

| מצב נוכחי | השלב הזה | השלב הבא | מושג מרכזי |
| --- | --- | --- | --- |
| תמונות + `MemoryCard` | `MemoryGameEngine` + בדיקות `xUnit` | בניית לוח `4×4` והיפוך קלף | `List<T>`, לולאות `for`/`foreach`, ערבוב (`Random`), בדיקות יחידה |

## ארכיטקטורת השלב

![חלוקת האחריות בין MainPage, MemoryGameEngine ו-MemoryCard](../Images/Workflow-block2-architecture.png)

> תמונה זו היא תרשים HTML להדרכה המציג את חלוקת האחריות בפרויקט.

| בלוק | קובץ | תפקיד | איך מוודאים שעובד |
| --- | --- | --- | --- |
| יצירת חפיסה וערבוב | `MemoryGameExample/Game/MemoryGameEngine.cs` | יצירת 16 קלפים ב-8 זוגות וערבוב אקראי | בדיקת `StartNewGame_CreatesSixteenCardsInEightPairs` |
| חוקי התאמה וניצחון | `MemoryGameExample/Game/MemoryGameEngine.cs` | `IsMatch`, `MarkAsMatched`, `AreAllCardsMatched` | 6 בדיקות יחידה ב-`MemoryGameEngineTests.cs` |

---

## בלוק 1 — יצירת 8 זוגות וערבוב החפיסה (`StartNewGame` ו-`ShuffleCards`)

### מה משתנה
המנוע יוצר רשימה של 16 אובייקטי `MemoryCard` (שני קלפים לכל `PairId` מ-1 עד 8) ואז מערבב אותם בסדר אקראי.

### איפה זה נמצא ולמה
`MemoryGameExample/Game/MemoryGameEngine.cs` — מחלקה בתיקיית `Game` שאחראית על כל חוקי המשחק והנתונים שלו, בלי שום תלות בפקדי מסך של MAUI.

### קטע הקוד

```csharp
public void StartNewGame()
{
    Cards = new List<MemoryCard>();
    int nextId = 1;

    for (int pairId = 1; pairId <= PairCount; pairId++)
    {
        string imageName = $"card_{pairId}.png";

        MemoryCard firstCard = new MemoryCard(nextId, pairId, imageName);
        nextId++;

        MemoryCard secondCard = new MemoryCard(nextId, pairId, imageName);
        nextId++;

        Cards.Add(firstCard);
        Cards.Add(secondCard);
    }

    ShuffleCards();
}

private void ShuffleCards()
{
    for (int i = Cards.Count - 1; i > 0; i--)
    {
        int randomIndex = _random.Next(i + 1);

        MemoryCard temp = Cards[i];
        Cards[i] = Cards[randomIndex];
        Cards[randomIndex] = temp;
    }
}
```

### למה זה עובד
- בכל סיבוב של הלולאה נוצרים **שני קלפים** עם אותו `pairId` ואותה תמונה, אבל עם `Id` שונה (`nextId`).
- באלגוריתם הערבוב (Fisher-Yates), בכל צעד בוחרים אינדקס אקראי ומחליפים בין שני קלפים בעזרת משתנה עזר `temp` — בדיוק כמו שלומדים בשנה א' ב-C#.

---

## בלוק 2 — בדיקת התאמה, סימון זוג ובדיקת ניצחון

### מה משתנה
אנחנו מוסיפים שלוש פעולות קצרות וברורות שמנהלות את חוקי המשחק: `IsMatch`, `MarkAsMatched`, ו-`AreAllCardsMatched`.

### איפה זה נמצא ולמה
`MemoryGameExample/Game/MemoryGameEngine.cs` — שמירת החוקים כאן מונעת שכפול קוד ומאפשרת לבדוק כל מקרה קצה בנפרד.

### קטע הקוד

```csharp
public bool IsMatch(MemoryCard firstCard, MemoryCard secondCard)
{
    if (firstCard.Id == secondCard.Id)
    {
        return false;
    }

    return firstCard.PairId == secondCard.PairId;
}

public void MarkAsMatched(MemoryCard firstCard, MemoryCard secondCard)
{
    firstCard.IsMatched = true;
    firstCard.IsFlipped = true;
    secondCard.IsMatched = true;
    secondCard.IsFlipped = true;
}

public bool AreAllCardsMatched()
{
    if (Cards.Count == 0)
    {
        return false;
    }

    foreach (MemoryCard card in Cards)
    {
        if (!card.IsMatched)
        {
            return false;
        }
    }

    return true;
}
```

### למה זה עובד
- התנאי `firstCard.Id == secondCard.Id` מגן מפני באג נפוץ: אם מישהו לוחץ פעמיים על **אותו קלף**, הוא לא יכול להתאים לעצמו.
- לולאת ה-`foreach` ב-`AreAllCardsMatched` עוצרת מיד ברגע שהיא מוצאת קלף אחד שעדיין לא הותאם — ורק אם כל 16 הקלפים מותאמים היא מחזירה `true`.

### אימות השלב
- הריצו `dotnet test MemoryGameExample.Tests/MemoryGameExample.Tests.csproj` וודאו שכל 6 הבדיקות עוברות (`Passed: 6, Failed: 0`).

---

## משימה פתוחה לתלמיד (שלב 2)

> [!IMPORTANT]
> המשימה הבאה מגדירה **מה** המנוע צריך לתמוך בו, ללא הפתרון. יישמו אותה בקוד והוסיפו בדיקות מתאימות.

1. הרחיבו את `MemoryGameEngine` כך שניתן יהיה להתחיל משחק בגדלים שונים של זוגות (ולא רק 8 זוגות קבועים), למשל 4 זוגות ללוח קטן או 8 זוגות ללוח מלא — תוך הגנה מפני ערכים לא תקינים (כגון 0, מספר שלילי, או מספר גדול ממספר התמונות הקיימות).
2. הוסיפו למנוע יכולת לספור כמה זוגות כבר נמצאו וכמה זוגות עוד נשארו למצוא.
3. כתבו לפחות **שתי בדיקות יחידה חדשות** בפרויקט `MemoryGameExample.Tests` שמוכיחות שהספירה וההגנה מפני קלט לא תקין עובדות כמצופה.
4. **איך תבדקו שהצלחתם:** פקודת `dotnet test` מריצה את כל הבדיקות (הישנות והחדשות) וכולן עוברות בהצלחה.
