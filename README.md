# MemoryGameExample — משחק הזיכרון ב-.NET MAUI (ללא MVVM)

פרויקט לימודי שלב-אחר-שלב לבניית משחק זיכרון `4×4` (8 זוגות = 16 קלפים) ב-**.NET 10 MAUI** עם **Code-Behind** נקי (ללא MVVM), המותאם לתלמידי תיכון שזהו אחד הפרויקטים הראשונים שלהם ב-MAUI.

---

## איך בנויים ענפי ה-Git בפרויקט?

ענף **`main`** הוא נקודת ההתחלה הנקייה (מסך פתיחה עם איור מוח ו-9 תמונות קלפים מוכנות מראש ב-`Resources/Images/`), וכולל את כל מסמכי ההדרכה וה-PDFים.
לכל שלב יש ענף Git משלו להשוואה ולבדיקה:

| ענף Git | מה כולל הענף |
| --- | --- |
| `main` | פרויקט MAUI נקי (מסך פתיחה + 9 תמונות קלפים מוכנות) + כל ה-PDFים ב-`MemoryGameExample/Docs/` |
| `stage-1-assets-and-model` | מחלקת המודל `MemoryCard` (`Models/MemoryCard.cs`) עם תיעוד קוד |
| `stage-2-game-engine` | מנוע המשחק `MemoryGameEngine` (`Game/MemoryGameEngine.cs`: יצירת 8 זוגות, ערבוב Fisher-Yates, התאמה וניצחון) |
| `stage-3-board-and-flip` | פריסת לוח `4×4` בעברית ב-`MainPage.xaml`, בניית 16 כפתורי `ImageButton`, ואנימציית היפוך (`RotateYToAsync`) |
| `stage-4-matching-and-win` | המשחק המלא: בדיקת זוגות, המתנה 800ms עם נעילת לחיצות (`try-catch-finally`), הודעת סיום (`DisplayAlertAsync`) וכפתור "התחל מחדש" |

---

## מסמכי ההדרכה והתרשימים (`MemoryGameExample/Docs/`)

בתיקיית **`MemoryGameExample/Docs/`** (שמופיעה ישירות ב-Solution Explorer ב-Visual Studio) נמצאים כל המדריכים והתרשימים בפורמט PDF:

- **`MAUI-Learning-Book.pdf`** — ספר הלמידה המלא והמאוחד לכל 4 השלבים.
- **`Stage-1-Assets-And-Model.pdf`** — שלב 1: משאבי התמונות ומחלקת `MemoryCard` (כולל דיון שיקולי עיצוב ומשימה לתלמיד).
- **`Stage-2-Game-Engine.pdf`** — שלב 2: מנוע המשחק `MemoryGameEngine` (כולל איור ויזואלי של אלגוריתם Fisher-Yates ובחירה פתוחה בין LINQ ללולאה).
- **`Stage-3-Board-And-Flip.pdf`** — שלב 3: בניית לוח `4×4` ואנימציית היפוך אסינכרונית (`async/await`).
- **`Stage-4-Matching-And-Win.pdf`** — שלב 4: לוגיקת זוגות, נעילת קלט עם `try-catch-finally` והודעת סיום.
- **`Workflow-Diagram.pdf`** — מפת העבודה, חלוקת האחריות וזרימת התור.
- **`MainPage-Visual-Model.pdf`** — מודל ויזואלי של מסך המשחק.
- **`CardDeck-Visual-Model.pdf`** — סט 9 התמונות ומאפייני `MemoryCard`.
- **`FisherYates-Diagram.pdf`** — תרשים צעד-אחר-צעד של אלגוריתם הערבוב Fisher-Yates.

*(קבצי המקור ב-Markdown וב-HTML נמצאים בתיקיית `Learning/`.)*

---

## איך עובדים נכון כתלמיד?

1. **פתחו את הפרויקט ב-Visual Studio** (`MemoryGameExample.slnx`) וודאו שאתם על ענף **`main`**.
2. **צרו לעצמכם ענף עבודה חדש** מתוך `main` (למשל `MyGame`) דרך `Git -> New Branch...` או בטרמינל:
   ```powershell
   git checkout -b MyGame
   ```
3. **עבדו שלב אחר שלב:** פתחו את `Stage-1-Assets-And-Model.pdf`, קראו את ההסבר, בצעו את המשימה הפתוחה, והריצו את תסריטי הבדיקה הידניים ב-Visual Studio (באמצעות Breakpoints, `Locals` ו-`Output -> Debug`).
4. **השוו רק אחרי שניסיתם לבד:** כדי להציץ בפתרון של שלב מסוים, אפשר לעבור לענף שלו (למשל `git checkout stage-1-assets-and-model`) ולחזור לענף שלכם (`git checkout MyGame`).

---

## דרישות מערכת והרצה

- **Visual Studio 2022 / 2026** עם **.NET 10 SDK** ו-Workload של **.NET Multi-platform App UI development (MAUI)**.
- **הרצה מהירה:** פתחו את `MemoryGameExample.slnx`, בחרו למעלה **`Windows Machine`** (או אמולטור Android), ולחצו **`F5`**.

