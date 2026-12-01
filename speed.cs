using System;

class Program
{
    static void Main()
    {
        string sentence = "Germany 2031";

        Console.WriteLine("write");
        Console.WriteLine(sentence);

        DateTime start = DateTime.Now;
        string input = Console.ReadLine();
        DateTime end = DateTime.Now;

        double seconds = (end - start).TotalSeconds;

        if (input == sentence)
            Console.WriteLine("time " + seconds + " seconds ");
        else
            Console.WriteLine("You typed it incorrectly ");
    }
}
