namespace AOC2026
{
    public class DayOne
    {
        public static string Solve()
        {
            var total = "";
            using (StreamReader reader = File.OpenText("./DayOne/input.txt"))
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