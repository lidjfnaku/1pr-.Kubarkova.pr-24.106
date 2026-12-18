using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<int> best = new List<int>();
    static int[] nums;
    static Dictionary<int, List<int>> groups = new Dictionary<int, List<int>>();

    static void Dfs(List<int> path, HashSet<int> used)
    {
        if (path.Count > best.Count)
            best = new List<int>(path);

        int last = nums[path[path.Count - 1]];
        int key = (last / 10) * (last % 10);

        if (!groups.ContainsKey(key)) return;

        foreach (int nxt in groups[key])
        {
            if (!used.Contains(nxt))
            {
                used.Add(nxt);
                path.Add(nxt);
                Dfs(path, used);
                path.RemoveAt(path.Count - 1);
                used.Remove(nxt);
            }
        }
    }

    static void Main()
    {
        nums = Console.ReadLine()
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        for (int i = 0; i < nums.Length; i++)
        {
            int key = (nums[i] / 10) * (nums[i] % 10);
            if (!groups.ContainsKey(key))
                groups[key] = new List<int>();
            groups[key].Add(i);
        }

        for (int i = 0; i < nums.Length; i++)
        {
            var path = new List<int> { i };
            var used = new HashSet<int> { i };
            Dfs(path, used);
        }

        Console.Write(best.Count);
        foreach (int idx in best)
            Console.Write(" " + nums[idx]);
    }
}