namespace AOC2026
{
    public class DayFour
    {
        public static string Solve()
        {
            var total = "";
            using (StreamReader reader = File.OpenText("./DayFour/input.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    total += $"{line} ";
                }
            }
            return total.ToString().TrimEnd();
        }
    }
}