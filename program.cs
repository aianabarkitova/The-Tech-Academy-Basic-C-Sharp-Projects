using System;

class RateChecker
{
    static void Main()
    {
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Ask the user for the item’s mass
        Console.WriteLine("Please enter the package weight:");
        if (!double.TryParse(Console.ReadLine(), out double loadMass))
        {
            Console.WriteLine("Error: Input must be a number.");
            return;
        }

        // Enforce the upper weight restriction
        if (loadMass > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Request the measurement from one side
        Console.WriteLine("Please enter the package width:");
        if (!double.TryParse(Console.ReadLine(), out double spanA))
        {
            Console.WriteLine("Error: Input must be a number.");
            return;
        }

        // Request the vertical measurement
        Console.WriteLine("Please enter the package height:");
        if (!double.TryParse(Console.ReadLine(), out double spanB))
        {
            Console.WriteLine("Error: Input must be a number.");
            return;
        }

        // Request the third measurement
        Console.WriteLine("Please enter the package length:");
        if (!double.TryParse(Console.ReadLine(), out double spanC))
        {
            Console.WriteLine("Error: Input must be a number.");
            return;
        }

        // Calculate total linear size
        double overallSize = spanA + spanB + spanC;

        // Reject if size exceeds allowed maximum
        if (overallSize > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Determine pricing using formula based on size and weight
        double totalCost = (spanA * spanB * spanC * loadMass) / 100;

        // Show result to the user in currency format
        Console.WriteLine("Your estimated total for shipping this package is: ${0:0.00}", totalCost);
        Console.WriteLine("Thank you!");
    }
}
