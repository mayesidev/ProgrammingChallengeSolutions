namespace AOC2026
{
    public class DayOne
    {
        public static string Solve()
        {
            var skus = new Dictionary<int, int>();
            using (StreamReader reader = File.OpenText("./DayOne/input.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    var id = int.Parse(line);
                    if (skus.TryGetValue(id, out int value))
                    {
                        skus[id] = ++value;
                    }
                    else
                    {
                        skus[id] = 1;
                    }
                }
            }
            return skus.OrderByDescending(sku => sku.Value).Select(sku => sku.Key).Take(3).Aggregate(1, (acc, sku) => acc * sku).ToString();
        }
    }
}