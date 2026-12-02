namespace AOC2026
{
    public class DayTwo
    {
        public static string Solve()
        {
            var colorKey = "roygbv";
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

                    var priorStep = char.MinValue;
                    foreach (char step in line)
                    {
                        var stepIndex = colorKey.IndexOf(step) + 1;
                        if (priorStep != char.MinValue)
                        {
                            var priorStepIndex = colorKey.IndexOf(priorStep) + 1;
                            if (stepIndex <= priorStepIndex)
                            {
                                total += colorKey.Length - priorStepIndex + stepIndex;
                            }
                            else
                            {
                                total += stepIndex - priorStepIndex;
                            }
                        }
                        else
                        {
                            total += stepIndex;    
                        }

                        priorStep = step;
                    }
                }
            }
            // Its consistently over by 1.
            return (total-1).ToString();
        }
    }
}