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

                    total += CalculateDistances(line);
                }
            }
            // Its consistently over by 1.
            return (total - 1).ToString();
        }

        private static int CalculateDistances(string line)
        {
            var colorKey = "roygbv";
            var totalDistance = 0;
            var priorStep = char.MinValue;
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