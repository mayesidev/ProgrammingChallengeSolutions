namespace AOC2026
{
    public class DayThree
    {
        public static string Solve()
        {
            var map = new List<List<char>>();
            using (StreamReader reader = File.OpenText("./DayThree/input.txt"))
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    map.Add(new List<char>(line.ToCharArray()));
                }
            }

            return FindSquares(map).ToString();
        }

        private static int FindSquares(List<List<char>> map)
        {
            var totalSquares = 0;
            var currentLine = 0;
            foreach (var mapLine in map)
            {
                // if we're at the last line, we can't find any more squares
                if (currentLine >= map.Count - 1)
                {
                    break;
                }

                // indices of all trees in line
                var treeIndices = GetTreeIndices(mapLine);

                // must be at least two tress in a line to have a square
                if (treeIndices.Count < 2)
                {
                    continue;
                }

                // get tuples of tree indices
                var treeCorners = treeIndices.SelectMany((value, index) => treeIndices.Skip(index + 1), (first, second) => (first, second)); // check this AI autocomplete

                // foreach tuple, get the line the same difference away
                foreach (var treePair in treeCorners)
                {
                    var distance = treePair.second - treePair.first;
                    // confirm we're not moving off the map
                    if (currentLine + distance >= map.Count)
                    {
                        continue;
                    }

                    // get the line, and its tree indices
                    var otherLine = map[currentLine + distance];
                    var otherLineTreeIndices = GetTreeIndices(otherLine);
                    // check if the other line has the same tree indices
                    if (otherLineTreeIndices.Contains(treePair.first) && otherLineTreeIndices.Contains(treePair.second))
                    {
                        // we found a square
                        totalSquares++;
                    }
                }

                currentLine++;
            }

            return totalSquares;
        }

        private static List<int> GetTreeIndices(List<char> mapLine)
        {
            var treeIndices = new List<int>();
            var firstTreeIndex = mapLine.IndexOf('#');
            if (firstTreeIndex >= 0)
            {
                for (int i = firstTreeIndex; i < mapLine.Count; i++)
                {
                    if (mapLine[i] == '#')
                    {
                        treeIndices.Add(i);
                    }
                }
            }
            return treeIndices;
        }
    }
}