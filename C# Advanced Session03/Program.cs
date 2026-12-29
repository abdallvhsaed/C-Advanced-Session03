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
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"{entry.Key} = {entry.Value}");
            }
            var firstEntry = leaderboard.First();
            Console.WriteLine($"First key{firstEntry.Key}, First Value: {firstEntry.Value}");
            bool has500 = leaderboard.ContainsKey(500);
            Console.WriteLine($" Does score 500 exist? {has500}");

            if (leaderboard.TryGetValue(900, out string player999))
            {
                Console.WriteLine($"Player with score 999: {player999}");
            }
            else
            {
                Console.WriteLine("No player found with score 999.");
            }
            leaderboard.Remove(200);
            Console.WriteLine(" Updated Leaderboard (after removing 200):");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"{entry.Key} = {entry.Value}");
            }
            #endregion
        }
    }
}
