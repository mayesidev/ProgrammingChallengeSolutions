namespace AOC2026
{
    public class DayZero
    {
        public static string Solve()
        {
            var total = "";
            using (StreamReader reader = File.OpenText("./DayZero/input.txt"))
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