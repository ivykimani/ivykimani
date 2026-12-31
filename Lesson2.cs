namespace CSharpBasics;
public class Lesson2
{
    public static void Run()
    {
       //Definition of the 'ExpectedMinutesInOven()' method
       var lasagna = new Lasagna(); //the class keyword is used to define a class and objects/instances are creates by using the new keyword.
       Console.WriteLine($"Expected minutes in oven: {lasagna.ExpectedMinutesInOven()}");
       Console.WriteLine($"Preparation time in minutes: {lasagna.PreparationTimeInMinutes(2)}");
       Console.WriteLine($"Remaining minutes in oven: {lasagna.RemainingMinutesInOven(30)}");
       Console.WriteLine($"Elapsed time in minutes: {lasagna.ElapsedTimeInMinutes(3, 20)}");
    }
}

public class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    public int RemainingMinutesInOven(int actualMinutesInOven)
    {
        return ExpectedMinutesInOven() - actualMinutesInOven;
    }

    public int PreparationTimeInMinutes(int numberOfLayers)
    {
        return numberOfLayers * 2;
    }

    public int ElapsedTimeInMinutes(int numberOfLayers, int TimeSpentInOven)
    {
        return PreparationTimeInMinutes(numberOfLayers) + TimeSpentInOven;
    }
}

