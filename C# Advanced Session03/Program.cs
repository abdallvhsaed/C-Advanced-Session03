namespace C__Advanced_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Student Grade Manager
            //List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            //foreach(int grade in grades)
            //{
            //    Console.Write($"{grade}  ");

            //}
            //Console.WriteLine();
            //Console.WriteLine(grades.Count);
            //Console.WriteLine(grades.First());
            //Console.WriteLine(grades.Last());
            //grades.Sort();

            //foreach (int grade in grades)
            //{
            //    Console.Write($"{grade}  ");

            //}
            //Console.WriteLine();
            //int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            //Console.WriteLine(firstAbove90);
            //List<int> allBelow75 = grades.FindAll(g => g < 75);
            //foreach (int grade in allBelow75)
            //{
            //    Console.Write($"{grade}  ");
            //}
            //Console.WriteLine();
            //grades.RemoveAll(g => g < 75);
            //foreach (int grade in grades)
            //{
            //    Console.Write($"{grade}  ");


            //}
            //Console.WriteLine();
            //bool cheak = grades.Contains(100);
            //Console.WriteLine(cheak);
            //List<string> format = grades.Select(g => $"grade {g}").ToList();
            //foreach(string form in format)
            //{
            //    Console.Write($"{form}   ");
            //}

            #endregion
            #region leadBoard
            //SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
            //{
            //    { 500, "Ahmed" },
            //    { 200, "Sara" },
            //    { 800, "Ali" },
            //    { 350, "Mona" }
            //};
            //foreach (var entry in leaderboard)
            //{
            //    Console.WriteLine($"{entry.Key} = {entry.Value}");
            //}
            //var firstEntry = leaderboard.First();
            //Console.WriteLine($"First key{firstEntry.Key}, First Value: {firstEntry.Value}");
            //bool has500 = leaderboard.ContainsKey(500);
            //Console.WriteLine($" Does score 500 exist? {has500}");

            //if (leaderboard.TryGetValue(900, out string player999))
            //{
            //    Console.WriteLine($"Player with score 999: {player999}");
            //}
            //else
            //{
            //    Console.WriteLine("No player found with score 999.");
            //}
            //leaderboard.Remove(200);
            //Console.WriteLine(" Updated Leaderboard (after removing 200):");
            //foreach (var entry in leaderboard)
            //{
            //    Console.WriteLine($"{entry.Key} = {entry.Value}");
            //}
            #endregion
            #region Phone Book
            //Dictionary<string, string> phoneBook = new Dictionary<string, string>
            //{
            //    { "Ahmed", "01011112222" },
            //    { "Sara", "01022223333" },
            //    { "Ali", "01033334444" },
            //    { "Mona", "01044445555" }
            //};


            //phoneBook["Omar"] = "01055556666";
            //Console.WriteLine(" Added/Updated Omar using [] syntax.");

            //try
            //{
            //    phoneBook.Add("Ahmed", "01000000000");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($" Error adding duplicate with .Add(): {ex.Message}");
            //}
            //bool added = phoneBook.TryAdd("Ahmed", "01000000000");
            //Console.WriteLine($" TryAdd duplicate result: {added}");
            //string target = "Ziad";
            //bool exists = phoneBook.ContainsKey(target);
            //Console.WriteLine($" Does '{target}' exist? {exists}");

            //string contactPhone = phoneBook.TryGetValue(target, out string phone) ? phone : "Not Found";
            //Console.WriteLine($" {target}: {contactPhone}");

            //Console.WriteLine(" Keys: " + string.Join(", ", phoneBook.Keys));
            //Console.WriteLine("   Values: " + string.Join(", ", phoneBook.Values));
            #endregion
            #region Unique Email Validator
            //// 1. Create a HashSet<string> with a case-insensitive comparer
            //HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //// 2. Add emails
            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");

            //// 3. Print Count and explain why
            //Console.WriteLine($"3. Stored emails count: {emails.Count}");
            //Console.WriteLine("   Emails: " + string.Join(", ", emails));
            //Console.WriteLine("   Why: HashSet prevents duplicates, and StringComparer.OrdinalIgnoreCase treats uppercase/lowercase versions of the same email as equal.");
            //Console.WriteLine("--------------------------------");

            //// 4. Create two sets: Set A and Set B
            //HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            //HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            //// 5. UnionWith, IntersectWith, ExceptWith (on copies so each operation is clear)
            //HashSet<int> unionSet = new HashSet<int>(setA);
            //unionSet.UnionWith(setB);
            //Console.WriteLine("5. UnionWith (A ∪ B): " + string.Join(", ", unionSet));

            //HashSet<int> intersectSet = new HashSet<int>(setA);
            //intersectSet.IntersectWith(setB);
            //Console.WriteLine("   IntersectWith (A ∩ B): " + string.Join(", ", intersectSet));

            //HashSet<int> exceptSet = new HashSet<int>(setA);
            //exceptSet.ExceptWith(setB);
            //Console.WriteLine("   ExceptWith (A - B): " + string.Join(", ", exceptSet));
            //Console.WriteLine("--------------------------------");

            //// 6. Use IsSubsetOf to check if {1, 2} is a subset of Set A
            //HashSet<int> subSet = new HashSet<int> { 1, 2 };
            //bool isSubset = subSet.IsSubsetOf(setA);
            //Console.WriteLine($"6. Is {{1, 2}} a subset of Set A? {isSubset}");

            #endregion
            #region Print Queue Simulator
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // 1. Print the queue contents and Count
            Console.WriteLine($"1. Queue Count: {printQueue.Count}");
            Console.WriteLine("   Contents: " + string.Join(", ", printQueue));
            Console.WriteLine("--------------------------------");

            // 2. Use Peek to see which document will print next (without removing)
            Console.WriteLine($"2. Next to print (Peek): {printQueue.Peek()}");
            Console.WriteLine($"   Count after Peek: {printQueue.Count}");
            Console.WriteLine("--------------------------------");

            // 3. Process the queue: Dequeue each document and print "Printing: [name]"
            Console.WriteLine("3. Processing queue:");
            while (printQueue.Count > 0)
            {
                string doc = printQueue.Dequeue();
                Console.WriteLine($"   Printing: {doc}");
            }
            Console.WriteLine($"   Count after processing: {printQueue.Count}");
            Console.WriteLine("--------------------------------");

            // 4. Try TryDequeue on the now-empty queue
            bool success = printQueue.TryDequeue(out string? nextDoc);
            Console.WriteLine($"4. TryDequeue succeeded? {success}, Document: {nextDoc ?? "null"}");
            #endregion
        }
    }  
}
