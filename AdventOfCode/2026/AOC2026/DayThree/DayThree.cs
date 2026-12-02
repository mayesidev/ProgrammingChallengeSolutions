namespace AOC2026
{
    public class DayThree
    {
        public static string Solve()
        {
            var total = "";
            using (StreamReader reader = File.OpenText("./DayThree/input.txt"))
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