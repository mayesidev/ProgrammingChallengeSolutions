namespace AOC2026
{
    public class DayTwo
    {
        public static string Solve()
        {
            var total = 0;
            using (StreamReader reader = File.OpenText("./DayTwo/input.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    line = SortLine(line);
                    total += CalculateDistances(line);
                }
            }

            return total.ToString();
        }

        private static readonly string colorKey = "roygbv";

        private static string SortLine(string line)
        {
            // Started calculating out the distances, but decided to just shortcut it and hardcode, since it was a simple, consistent order.

            // string uniqueColors = "oygbv";
            // var sortOrder = new List<char>('r');
            // while (uniqueColors.Length > 0)
            // {
            //     if(uniqueColors.Length==1)
            //     {
            //         sortOrder.Add(uniqueColors[0]);
            //         break;
            //     }

            //     var distances = new Dictionary<char, int>();
            //     foreach (char uniqueColor in uniqueColors)
            //     {
            //         distances[uniqueColor] = CalculateDistances($"{uniqueColor}");
            //     }
            //     char maxDistanceColor = distances.MaxBy(kvp => kvp.Value).Key;
            //     sortOrder.Add(maxDistanceColor);
            //     uniqueColors = new(uniqueColors.Where(c => c != maxDistanceColor).ToArray());
            // }
            
            return new(line.OrderBy(c => "rvbgyo".IndexOf(c)).ToArray());
        }

        private static int CalculateDistances(string line)
        {
            var totalDistance = 0;
            var priorStep = 'r';
            foreach (char step in line)
            {
                var stepIndex = colorKey.IndexOf(step) + 1;
                if (priorStep != char.MinValue)
                {
                    var priorStepIndex = colorKey.IndexOf(priorStep) + 1;
                    if (stepIndex <= priorStepIndex)
                    {
                        totalDistance += colorKey.Length - priorStepIndex + stepIndex;
                    }
                    else
                    {
                        totalDistance += stepIndex - priorStepIndex;
                    }
                }
                else
                {
                    totalDistance += stepIndex;
                }

                priorStep = step;
            }

            return totalDistance;
        }
    }
}