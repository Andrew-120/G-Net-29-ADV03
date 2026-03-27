using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        
        #region Student Grade Manager
        // 1. Create collection
        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        // 2. Print collection, Count, first and last
        Console.WriteLine("All Collection: " + string.Join(", ", grades));
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First: " + grades.First());
        Console.WriteLine("Last: " + grades.Last());

        // 3. Sort ascending
        var sortedGrades = grades.OrderBy(g => g).ToList();
        Console.WriteLine("\nSorted Grades: " + string.Join(", ", sortedGrades));

        // 4. First grade above 90
        var firstAbove90 = grades.FirstOrDefault(g => g > 90);
        Console.WriteLine("\nFirst grade > 90: " + (firstAbove90 != 0 ? firstAbove90 : "Not found"));

        // 5. Grades below 75
        var failingGrades = grades.Where(g => g < 75).ToList();
        Console.WriteLine("\nFailing Grades (<75): " + string.Join(", ", failingGrades));

        // 6. Remove failing grades
        grades.RemoveAll(g => g < 75);
        Console.WriteLine("\nAfter Removing Failing Grades: " + string.Join(", ", grades));

        // 7. Check if any grade equals 100
        bool has100 = grades.Any(g => g == 100);
        Console.WriteLine("\nContains 100? " + has100);

        // 8. Convert to List<string>
        List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
        Console.WriteLine("\nString List:");
        gradeStrings.ForEach(g => Console.WriteLine(g));
        #endregion
        

        #region Leaderboard
        // 1. Create and Add entries
        SortedList<int, string> leaderboard = new SortedList<int, string>();

        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");

        // 2. Print all entries (Automatically sorted by score)
        Console.WriteLine("--- Full Leaderboard ---");
        foreach (KeyValuePair<int, string> entry in leaderboard)
        {
            Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
        }

        // 3. Access the first key and first value 
        int firstKey = leaderboard.Keys[0];
        string firstValue = leaderboard.Values[0];
        Console.WriteLine($"\nFirst Entry: {firstKey} ({firstValue})");

        // 4. Check if score 500 exists
        bool exists = leaderboard.ContainsKey(500);
        Console.WriteLine($"Does score 500 exist? {exists}");

        // 5. Safely get the player with score 999
        if (leaderboard.TryGetValue(999, out string player))
        {
            Console.WriteLine($"Player with score 999: {player}");
        }
        else
        {
            Console.WriteLine("Score 999 not found.");
        }

        // 6. Remove player with score 200 and print updated list
        leaderboard.Remove(200);

        Console.WriteLine("\n--- Updated Leaderboard (Score 200 removed) ---");
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
        }
        #endregion
        

        #region Phone Book
        // 1. Create a Collection with 4 contacts
        Dictionary<string, string> phoneBook = new Dictionary<string, string>()
        {
            { "Andrew", "123456" },
            { "Alfred", "234567" },
            { "Chris", "345678" },
            { "Baby", "456789" }
        };

        // 2. Add a new contact using [] syntax (Add or Update)
        phoneBook["Edward"] = "567890";

        // 3. Try adding a duplicate using .Add() — catch the exception
        try
        {
            phoneBook.Add("Andrew", "000000");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error using .Add(): {ex.Message}");
        }

        // 4. Try adding a duplicate using .TryAdd() — print whether it succeeded
        bool added = phoneBook.TryAdd("Andrew", "999999");
        Console.WriteLine($"Did .TryAdd() succeed for 'Andrew'? {added}");

        // 5. Search for a contact that doesn't exist
        string searchName = "Zane";
        bool exists = phoneBook.ContainsKey(searchName);
        Console.WriteLine($"Does {searchName} exist in phone book? {exists}");

        // 6. Get a contact with a fallback of "Not Found"
        string contactToFind = "Zane";
        string result = phoneBook.GetValueOrDefault(contactToFind, "Not Found");
        Console.WriteLine($"Result for '{contactToFind}': {result}");

        // 7. Print all Keys on one line, then all Values on another
        Console.WriteLine("\nKeys: " + string.Join(", ", phoneBook.Keys));
        Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
        #endregion
    

        #region Unique Email Validator
        // 1. Create a HashSet with a case-insensitive comparer
        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 2. Add emails (including duplicates with different casing)
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");

        // 3. Print Count and Explain
        Console.WriteLine($"Total emails stored: {emails.Count}");
         //Explanation: Only 2 emails are stored because the HashSet uses OrdinalIgnoreCase. 
         //It treats "ahmed@test.com" and "AHMED@test.com" as the same key, and since HashSets only store unique values, the duplicates are ignored.
        

        // 4. Create two sets
        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        // 5. Set Operations
        // UnionWith
        var union = new HashSet<int>(setA);
        union.UnionWith(setB);
        Console.WriteLine("\nUnionWith: " + string.Join(", ", union)); 

        // IntersectWith
        var intersect = new HashSet<int>(setA);
        intersect.IntersectWith(setB);
        Console.WriteLine("IntersectWith: " + string.Join(", ", intersect)); 

        // ExceptWith
        var except = new HashSet<int>(setA);
        except.ExceptWith(setB);
        Console.WriteLine("ExceptWith: " + string.Join(", ", except)); 

        // 6. Use IsSubsetOf
        HashSet<int> smallSet = new HashSet<int> { 1, 2 };
        bool isSubset = smallSet.IsSubsetOf(setA);
        Console.WriteLine($"\nIs {{1, 2}} a subset of Set A? {isSubset}");
        #endregion
        

        #region Print Queue Simulator
        // 1. Create a Queue and enqueue 5 documents
        Queue<string> printQueue = new Queue<string>();

        printQueue.Enqueue("Report.pdf");
        printQueue.Enqueue("Invoice.pdf");
        printQueue.Enqueue("Letter.docx");
        printQueue.Enqueue("Resume.pdf");
        printQueue.Enqueue("Photo.jpg");

        // Print queue contents and Count
        Console.WriteLine($"Queue Count: {printQueue.Count}");
        Console.WriteLine("Current Queue: " + string.Join(", ", printQueue));

        // 2. Use Peek to see what's next (without removing)
        string nextToPrint = printQueue.Peek();
        Console.WriteLine($"\nNext in line (Peek): {nextToPrint}");
        Console.WriteLine($"Count after Peek: {printQueue.Count}");

        // 3. Process the queue using Dequeue
        Console.WriteLine("\n--- Processing Queue ---");
        while (printQueue.Count > 0)
        {
            string document = printQueue.Dequeue();
            Console.WriteLine($"Printing: [{document}]");
        }

        // 4. Try TryDequeue on the now-empty queue
        bool success = printQueue.TryDequeue(out string result);

        Console.WriteLine($"\nQueue is empty. TryDequeue success? {success}");
        Console.WriteLine($"Result value: \"{result}\" (null/empty)");
        #endregion
        

        #region Browser History (Undo)
        // 1. Create a Stack and Push 5 URLs
        Stack<string> history = new Stack<string>();

        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        // 2. Use Peek to see the current page 
        Console.WriteLine($"Current Page (Peek): {history.Peek()}");

        // 3. Press "back" 3 times using Pop
        Console.WriteLine("\n--- Pressing 'Back' 3 times ---");
        for (int i = 1; i < 4; i++)
        {
            string leftPage = history.Pop();
            Console.WriteLine($"Leaving: {leftPage}");
        }

        // 4. Print the current page after going back
        Console.WriteLine($"\nNew Current Page: {history.Peek()}");

        // 5. Try TryPop on an empty stack
        // Clear the rest
        //history.Pop(); // github.com
        //history.Pop(); // google.com
        history.Clear();

        bool success = history.TryPop(out string result);

        Console.WriteLine($"\nStack is empty. TryPop success? {success}");
        Console.WriteLine($"Result value: \"{result}\" (null)");
        #endregion
    }
}