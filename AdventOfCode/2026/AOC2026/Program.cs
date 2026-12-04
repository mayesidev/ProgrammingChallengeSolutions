namespace AOC2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Day to solve? ");
            var day = int.Parse(Console.ReadLine() ?? "0");
            switch (day)
            {
                case 0:
                    Console.WriteLine(DayZero.Solve());
                    break;
                case 1:
                    Console.WriteLine(DayOne.Solve());
                    break;
                case 2:
                    Console.WriteLine(DayTwo.Solve());
                    break;
                case 3:
                    Console.WriteLine(DayThree.Solve());
                    break;
                case 4:
                    Console.WriteLine(DayFour.Solve());
                    break;
                default:
                    Console.WriteLine("Invalid day specified.");
                    break;
            }
        }
    }
}