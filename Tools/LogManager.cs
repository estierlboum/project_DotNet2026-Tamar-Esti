using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Tools
{
    /// <summary>
    /// מחלקה סטטית לניהול קובצי תיעוד של פעולות ושגיאות במערכת.
    /// אחראית ליצירת תיקיות וקבצים, כתיבה ללוג ומחיקת תיעוד ישן.
    /// </summary>
    public static class LogManager
    {
        // נתיב יחסי לתיקיית הלוג הראשית
        private const string LogPath = "Log";

        /// <summary>
        /// מחזירה את הנתיב לתיקיית הלוג של החודש הנוכחי.
        /// </summary>
        /// <returns>נתיב התיקייה לפי החודש והשנה הנוכחיים</returns>
        private static string GetCurrentDirectory()
        {
            DateTime now = DateTime.Now;
            return $"{LogPath}/{now.Month:D2}-{now.Year}";
        }

        /// <summary>
        /// מחזירה את הנתיב לקובץ הלוג של היום הנוכחי.
        /// </summary>
        /// <returns>נתיב הקובץ לפי היום, החודש והשנה</returns>
        private static string GetCurrentFile()
        {
            DateTime now = DateTime.Now;

            return GetCurrentDirectory() +
                $"/{now.Day:D2}-{now.Month:D2}-{now.Year}.txt";
        }

        /// <summary>
        /// מוסיפה הודעת תיעוד לקובץ הלוג היומי.
        /// במידת הצורך יוצרת תיקייה וקובץ חדשים.
        /// </summary>
        /// <param name="project">שם הפרויקט</param>
        /// <param name="funcName">שם הפונקציה</param>
        /// <param name="message">הודעת התיעוד</param>
        public static void WriteToLog(string project, string funcName, string message)
        {
            // יצירת הודעת תיעוד הכוללת תאריך, שעה ופרטי הפעולה
            string logMessage = $"{DateTime.Now}\t{project}.{funcName}:\t{message}";

            // בדיקה האם תיקיית החודש הנוכחי קיימת
            if (!Directory.Exists(GetCurrentDirectory()))
            {
                // יצירת התיקייה במקרה שאינה קיימת
                Directory.CreateDirectory(GetCurrentDirectory());
            }

            // הוספת ההודעה לסוף הקובץ היומי וירידת שורה
            // אם הקובץ אינו קיים, הוא ייווצר באופן אוטומטי
            File.AppendAllText(GetCurrentFile(), logMessage + Environment.NewLine);
        }

        /// <summary>
        /// מנקה את תיקיית הלוג מתיקיות תיעוד ישנות,
        /// תוך שמירה על החודש הנוכחי והחודש הקודם.
        /// הפונקציה מניחה שכל התיקיות הן תיקיות תיעוד חודשיות
        /// מהעבר או מהחודש הנוכחי.
        /// </summary>
        public static void CleanLog()
        {
            // קבלת התאריך הנוכחי
            DateTime now = DateTime.Now;

            // חישוב התאריך של החודש הקודם
            DateTime previous = now.AddMonths(-1);

            // יצירת שמות התיקיות שיש לשמור
            string previousMonth = $"{previous.Month:D2}-{previous.Year}";
            string currentMonth = $"{now.Month:D2}-{now.Year}";

            // בדיקה האם תיקיית הלוג הראשית קיימת
            if (Directory.Exists(LogPath))
            {
                // מעבר על כל התיקיות שבתיקיית הלוג
                foreach (var item in Directory.GetDirectories(LogPath))
                {
                    // חילוץ שם התיקייה מתוך הנתיב
                    string folderName = Path.GetFileName(item);

                    // בדיקה האם התיקייה שונה משתי התיקיות שיש לשמור
                    if (folderName != currentMonth && folderName != previousMonth)
                    {
                        // מחיקת התיקייה וכל הקבצים שבתוכה
                        Directory.Delete(item, true);
                    }
                }
            }
        }
    }
}