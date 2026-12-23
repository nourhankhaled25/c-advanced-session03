using System;
using System.Collections.Generic;
using System.Linq;

namespace assignment_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

           
            Console.WriteLine($"Count: {grades.Count}, First: {grades[0]}, Last: {grades[grades.Count - 1]}");

            grades.Sort();
            Console.WriteLine("Sorted Ascending: " + string.Join(", ", grades));

            int firstAbove90 = grades.Find(g => g > 90);

            List<int> failingGrades = grades.FindAll(g => g < 75);

            grades.RemoveAll(g => g < 75);
           

            bool highestScore = grades.Contains(100);
           

            List<string> formattedGrades = new List<string>();
            foreach (int g in grades)
            {
                formattedGrades.Add($"Grade: {g}");
            }
            Console.WriteLine(string.Join(" , ", formattedGrades));
            #endregion

            Console.WriteLine("\n----------------------------------\n");

            #region Exercise 2
            
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };

            Console.WriteLine("Sorted leaderboard:");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"{entry.Key} -> {entry.Value}");
            }

            var firstEntry = leaderboard.First();
            Console.WriteLine($"First Key: {firstEntry.Key}, First Value: {firstEntry.Value}");

            Console.WriteLine($"Score 500 exists? {leaderboard.ContainsKey(500)}");

            if (leaderboard.TryGetValue(999, out string player999))
                Console.WriteLine($"Player with 999: {player999}");
            else
                Console.WriteLine("No player with score 999");

            leaderboard.Remove(200);
            Console.WriteLine("After removing score 200:");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"{entry.Key} -> {entry.Value}");
            }
            #endregion

            Console.WriteLine("\n----------------------------------\n");

            #region Exercise 3
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01011112222" },
                { "Sara", "01033334444" },
                { "Omar", "01055556666" },
                { "Mona", "01077778888" }
            };

            
            phoneBook["Nour"] = "01099990000";

            try
            {
                phoneBook.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Add failed: {ex.Message}");
            }

            bool addedWithTryAdd = phoneBook.TryAdd("Ahmed", "01000000000");
            Console.WriteLine($"TryAdd duplicate succeeded? {addedWithTryAdd}");

            Console.WriteLine($"Contains 'Ziad'? {phoneBook.ContainsKey("Ziad")}");

            string contact = phoneBook.TryGetValue("Ziad", out string foundPhone) ? foundPhone : "Not Found";
            Console.WriteLine($"Ziad -> {contact}");

            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
            #endregion

            Console.WriteLine("\n----------------------------------\n");

            #region Exercise 4
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // Count is 2 because OrdinalIgnoreCase treats casing differences as duplicates
            Console.WriteLine($"Unique emails count: {emails.Count}");

            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            setA.UnionWith(setB);
            Console.WriteLine("UnionWith: " + string.Join(", ", setA));

            setA.IntersectWith(setB);
            Console.WriteLine("IntersectWith: " + string.Join(", ", setA));

           
            setA.ExceptWith(setB);
            Console.WriteLine("ExceptWith: " + string.Join(", ", setA));

            HashSet<int> subsetCheck = new HashSet<int> { 1, 2 };
            Console.WriteLine($"Is {{1, 2}} a subset of Set A? {subsetCheck.IsSubsetOf(setA)}");
            #endregion

            Console.WriteLine("\n----------------------------------\n");

            #region Exercise 5
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            Console.WriteLine($"Queue ({printQueue.Count}): " + string.Join(", ", printQueue));
            Console.WriteLine($"Next to print (Peek): {printQueue.Peek()}");

            while (printQueue.Count > 0)
            {
                string doc = printQueue.Dequeue();
                Console.WriteLine($"Printing: {doc}");
            }

            // Returns false and sets out value to default (null) without throwing
            bool dequeuedEmpty = printQueue.TryDequeue(out string nextDoc);
            
            #endregion

            Console.WriteLine("\n----------------------------------\n");

            #region Exercise 6

            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine($"Current page (Peek): {history.Peek()}");

            for (int i = 0; i < 3; i++)
            {
                string leftPage = history.Pop();
                Console.WriteLine($"Leaving: {leftPage}");
            }

            Console.WriteLine($"Current page after going back: {history.Peek()}");

            history.Clear();

            // Returns false and sets out value to default (null) without throwing
            bool poppedEmpty = history.TryPop(out string lastPage);
            #endregion
        }
    }
}

