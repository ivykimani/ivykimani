//These are examples from the video lessons on Microsoft learn C#
using System.Globalization;
//The wrapper (namespace and class) allows us to have multiple files of C# and won't run theis file immediately as a startup script
namespace CSharpBasics;

public class Lesson1
{
    public static void Run()
    {
        Console.WriteLine("Hello World! This is Lesson 1.");

        //Console.WriteLine("Hello, World!");

        string firstFriend = "Maria";
        string secondFriend = "Scott";
        string friends = $"My friends are {firstFriend} and {secondFriend}";
        Console.WriteLine("friends");
        Console.WriteLine(friends.Replace("Scott", "Allister"));
        Console.WriteLine("friends");

        int a = 18;
        int b = 6;
        int c = a + b;
        Console.WriteLine(c);

        double d = 18.65;
        double e = 6.78;
        float g = 13.2F;
        double f = d + e + g;
        Console.WriteLine($"The answer is {f}");

        //if statements

        int x = 5;
        int y = 7;
        //if either number changes such that the result is greater than 10 then the first part of the if statement is displayed otherwise the second is displayed.

        int z = x + y;

        bool myTest = z > 10; //will be true or false

        if (myTest)//is true
        {
            Console.WriteLine("The answer is greater than 10.");
        }// otherwise 
        else
        {
            Console.WriteLine("The answer is less than 10");
        }

        if ((x + y > 10) && (x == y))
        {
            Console.WriteLine("The answer is greater than 10");
            Console.WriteLine("And the first number is equal to the second");
        }
        else
        {
            Console.WriteLine("The answer is not greater than 10");
            Console.WriteLine("Or the first number is not equal to the second");
        }

        if ((x + y > 10) || (x == y))
        {
            Console.WriteLine("The answer is greater than 10");
            Console.WriteLine("Or the first number is not equal to the second");
        }
        else
        {
            Console.WriteLine("The answer is not greater than 10");
            Console.WriteLine("And the first number is equal to the second");
        }

        //while loops
        /*int counter = 0;

        counter = counter + 1; 
        Console.WriteLine(counter);
        counter = counter + 1;
        Console.WriteLine(counter);
        counter = counter + 1;
        Console.WriteLine(counter);
        counter++; // you can also use counter++ which is same as counter + 1
        Console.WriteLine(counter);
        */

        /*
        //but for better work we can opt for while 
        int counter = 0;
        //while (true) //problem with this is that it does not end
        while (counter < 5)
        {   
            //counter++; // adds 1 before printing -> prints 1 to 5
            Console.WriteLine(counter);
            counter++; // adds 1 after printing -> prints 0 to 4t
        }
        */

        /*
        //do while loops 
        int counter = 0;
        do
        {
            Console.WriteLine(counter);
            counter++;
        }
        while (counter < 5);
        */

        //for loop
        for
           (int i = 0; //setup/initializer (start)
             i < 5; //conditional
             i++) //iteration (incremental)
        {
            //do the thing   
            Console.WriteLine(i);
        }

        for (int i = 0; i < 5; i++)
        {
            if (i == 3)
            {
                Console.WriteLine(i);
            }
        }

        //Below is a nested for loop that generates every coordinate in a 10X10 grid - luke a spreadsheet or a chessboard
        for (int row = 1; row < 11; row++)
        {
            for (char column = 'a'; column < 'k'; column++)
            {
                Console.WriteLine($"The cell is ({row}, {column})");
            }
        }


        //managing data collection using list of T (List<T>)
        var names = new List<string> { "Scott", "Allison", "Stiles" };

        names.Add("Lydia");
        names.Add("Malia");
        names.Add("Kira");
        names.Sort();

        foreach (var name in names) //for each name in the names array
        {

            Console.WriteLine($"Hello {name.ToUpper()}!"); //print Hello 'name'! but the name in uppercase
        }

        Console.WriteLine(names[0]);
        Console.WriteLine(names[4]);
        Console.WriteLine(names[^1]);//the ^ means start counting from the back
        Console.WriteLine(names[^2]);

        //sorting
        var numbers = new List<int> { 45, 56, 78, 67, 86, 66, 99 };
        numbers.Sort();

        Console.WriteLine($"I found 99 at index {numbers.IndexOf(99)}");
        Console.WriteLine($"I found 67 at index {numbers.IndexOf(67)}");

        //Specity the data source
        List<int> scores = [97, 92, 87, 81, 75, 68];

        /* for (int i =0; i < scores.Count; i++)
        {
            if(scores[i] > 80)
            {
                Console.WriteLine($"Found a score over 80 {scores[i]}");
            }
        }

        return; */

        //Define the query expressio -> Language Integrated Query
        /* IEnumerable<string> scoreQuery = 
            from score in scores 
            where score > 80
            orderby score descending
            select $"The score is {score} ."; 
        */
        var scoreQuery = scores.Where(s => s > 80).OrderByDescending(s => s);

        List<int> myScores = scoreQuery.ToList();

        //Execute the query
        /* foreach (string s in scoreQuery)
        {
            Console.Write(s);
        } */

        foreach (var score in myScores)
        {
            Console.WriteLine(score);
        }
    }
}



