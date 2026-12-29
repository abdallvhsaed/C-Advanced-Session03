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
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01011112222" },
                { "Sara", "01022223333" },
                { "Ali", "01033334444" },
                { "Mona", "01044445555" }
            };

            
            phoneBook["Omar"] = "01055556666";
            Console.WriteLine(" Added/Updated Omar using [] syntax.");

            try
            {
                phoneBook.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($" Error adding duplicate with .Add(): {ex.Message}");
            }
            bool added = phoneBook.TryAdd("Ahmed", "01000000000");
            Console.WriteLine($" TryAdd duplicate result: {added}");
            string target = "Ziad";
            bool exists = phoneBook.ContainsKey(target);
            Console.WriteLine($" Does '{target}' exist? {exists}");

            string contactPhone = phoneBook.TryGetValue(target, out string phone) ? phone : "Not Found";
            Console.WriteLine($" {target}: {contactPhone}");

            Console.WriteLine(" Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("   Values: " + string.Join(", ", phoneBook.Values));
            #endregion
        }
    }
    
    
}
