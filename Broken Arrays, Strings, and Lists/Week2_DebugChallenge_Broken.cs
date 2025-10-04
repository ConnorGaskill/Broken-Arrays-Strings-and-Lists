using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

class Program
{
    static void Main()
    {
        // --- Section A: Arrays ---
        int[] ids = new int[5] { 101, 102, 103, 104, 105 };
        Console.WriteLine("A1) Original IDs: " + string.Join(", ", ids));

        // Insert new ID 999 at index 2 (intended), but code overwrites last element instead of shifting correctly
        int insertIndex = 2;
        Array.Resize<int>(ref ids, 6);

        for (int i = ids.Length -1; i > insertIndex -1; i--)
        {
            ids[i] = ids[i - 1]; // BUG: this shifts left, not right; also loses data
        }
        ids[insertIndex] = 999;
        Console.WriteLine("A2) After insert: " + string.Join(", ", ids));

        // Delete index 3 (intended), but loop overruns and leaves stale value at the end
        int deleteIndex = 3;
        for (int i = deleteIndex; i < ids.Length-1; i++)
        {
            ids[i] = ids[i + 1]; // BUG: i+1 out of range on last iteration
        }
        Array.Resize<int>(ref ids, 5);
        Console.WriteLine("A3) After delete: " + string.Join(", ", ids));

        // --- Section B: Strings ---
        string roster = "Alice";
        var sb = new StringBuilder();

        sb.Append(roster);

        for (int i = 0; i < 5000; i++)
        {
            sb.Append(", student").Append(i); // PERF BUG: repeated concatenation (string immutability)
        }

        roster = sb.ToString();

        Console.WriteLine("B1) Roster length: " + roster.Length);

        // Capitalize first letter of each name (intended), but split is wrong and join loses commas
        string[] parts = roster.Split(", "); // BUG: should split on commas, not spaces
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
            {
                parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1);
            }
        }
        roster = string.Join(", ", parts); // BUG: rejoins without delimiter, corrupting data
        Console.WriteLine("B2) Roster sample: " + roster.Substring(0, Math.Min(80, roster.Length)));

        // --- Section C: Lists ---
        var names = new List<string> { "alice", "bob", "carla"};
        Console.WriteLine("C1) Original names: " + string.Join(", ", names));

        // Insert "zoe" at index 5 (intended append), but out-of-range
        names.Add("zoe"); // BUG: invalid index for current list size

        // Remove all names starting with 'b' (intended), but modifies list during foreach
        for (int i =0; i < names.Count; i++)
        {
            if (names[i].StartsWith("b"))
            {
                names.RemoveAt(i);
                i--;
            }
                
        }

        // Measure cost of inserting at head for large N
        var big = new List<int>();
        for (int i = 0; i < 100000; i++) big.Add(i);
        var sw = new Stopwatch();
        sw.Start();
        for (int i = 0; i < 10000; i++)
        {
            big.Insert(0, -1); // PERF: O(n) per insert (very slow)
        }
        sw.Stop();
        Console.WriteLine($"C2) Insert-at-head x10,000 took {sw.ElapsedMilliseconds} ms");

        var big2 = new LinkedList<int>();
        for (int i = 0; i < 100000; i++) big2.AddLast(i);
        sw.Restart();
        for (int i = 0; i < 10000; i++)
        {
            big2.AddFirst(-1); // Fixed for comparison
        }
        sw.Stop();
        Console.WriteLine($"C2*) Insert-at-head x10,000 took {sw.ElapsedMilliseconds} ms");

    }
}
