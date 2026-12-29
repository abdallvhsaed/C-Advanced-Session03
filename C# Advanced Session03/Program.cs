namespace C__Advanced_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Student Grade Manager
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            foreach(int grade in grades)
            {
                Console.Write($"{grade}  ");

            }
            Console.WriteLine();
            Console.WriteLine(grades.Count);
            Console.WriteLine(grades.First());
            Console.WriteLine(grades.Last());
            grades.Sort();

            foreach (int grade in grades)
            {
                Console.Write($"{grade}  ");

            }
            Console.WriteLine();
            int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            Console.WriteLine(firstAbove90);
            List<int> allBelow75 = grades.FindAll(g => g < 75);
            foreach (int grade in allBelow75)
            {
                Console.Write($"{grade}  ");
            }
            Console.WriteLine();
            grades.RemoveAll(g => g < 75);
            foreach (int grade in grades)
            {
                Console.Write($"{grade}  ");


            }
            Console.WriteLine();
            bool cheak = grades.Contains(100);
            Console.WriteLine(cheak);
            List<string> format = grades.Select(g => $"grade {g}").ToList();
            foreach(string form in format)
            {
                Console.Write($"{form}   ");
            }

            #endregion
            
        }
    }
}
