using System; // Allows us to use Console methods

namespace EmployeeComparison
{
    class Program
    {
        // Main method: entry point of the console application
        static void Main(string[] args)
        {
            // Create the first Employee object
            Employee employee1 = new Employee();
            employee1.Id = 1;
            employee1.FirstName = "John";
            employee1.LastName = "Smith";

            // Create the second Employee object
            Employee employee2 = new Employee();
            employee2.Id = 1; // Same ID as employee1
            employee2.FirstName = "Jane";
            employee2.LastName = "Doe";

            // Compare the two Employee objects using the overloaded == operator
            bool areEqual = employee1 == employee2;

            // Display the result in the console
            Console.WriteLine("Are the two employees equal? " + areEqual);

            // Keep the console window open
            Console.ReadLine();
        }
    }
}
