namespace CSharpBasics;
// About Booleans - true or false values
// A boolean is a data type that can only have two values: true or false. It is often used to represent the truth value of a statement or condition.
// !(NOT)- The NOT operator negates the value of a boolean expression. If the expression is true, applying NOT will make it false, and vice versa. For example, if we have a boolean variable isRaining that is true, then !isRaining would be false.
// &&(AND)- The AND operator returns true if both operands are true; otherwise, it returns false. For example, if we have two boolean variables isSunny and isWarm, then isSunny && isWarm would be true only if both isSunny and isWarm are true.
// ||(OR)- The OR operator returns true if at least one of the operands is true; otherwise, it returns false. For example, if we have two boolean variables isSunny and isWarm, then isSunny || isWarm would be true if either isSunny or isWarm (or both) are true.


public class Lesson3
{
    public static void Run()
    {
        bool[] states = [false, true];

        Console.WriteLine("Knight | Archer | Prisoner | Dog   || FastAtk | Spy   | Signal | Free");
        Console.WriteLine("----------------------------------------------------------------------");

        foreach (bool knight in states)
        {
            foreach (bool archer in states)
            {
                foreach (bool prisoner in states)
                {
                    foreach (bool dog in states)
                    {
                        bool fastAttack = QuestLogic.CanFastAttack(knight);
                        bool spy = QuestLogic.CanSpy(knight, archer, prisoner);
                        bool signal = QuestLogic.CanSignalPrisoner(archer, prisoner);
                        bool free = QuestLogic.CanFreePrisoner(knight, archer, prisoner, dog);

                        Console.WriteLine($"{knight,-6} | {archer,-6} | {prisoner,-8} | {dog,-5} || {fastAttack,-7} | {spy,-5} | {signal,-6} | {free}");
                    }
                }
            }
        }
    }


    static class QuestLogic
    {
        public static bool CanFastAttack(bool knightIsAwake)
        {
            return !knightIsAwake;
        }
        //or public static bool CanFastAttack(bool knightIsAwake) => !!knightIsAwake;
        public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)
        {
            return knightIsAwake || archerIsAwake || prisonerIsAwake;
        }
        public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)
        {
            return prisonerIsAwake && !archerIsAwake;
        }
        public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
        {
            return
            petDogIsPresent && !archerIsAwake ||
            !petDogIsPresent && prisonerIsAwake && !knightIsAwake && !archerIsAwake;
        }
        public static bool CannotFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
        {
            return
            !CanFreePrisoner(knightIsAwake, archerIsAwake, prisonerIsAwake, petDogIsPresent);
        }
    }
}
