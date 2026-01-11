using System; // Gives access to basic system functionality

// This namespace groups related classes together
namespace EmployeeComparison
{
    // This class represents an Employee
    class Employee
    {
        // Property to store the employee's ID number
        public int Id { get; set; }

        // Property to store the employee's first name
        public string FirstName { get; set; }

        // Property to store the employee's last name
        public string LastName { get; set; }

        // Overload the == operator to compare two Employee objects
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both objects reference the same memory location, they are equal
            if (ReferenceEquals(emp1, emp2))
                return true;

            // If either object is null, they are not equal
            if (emp1 is null || emp2 is null)
                return false;

            // Compare the Id properties of both employees
            return emp1.Id == emp2.Id;
        }

        // Overload the != operator (must be paired with ==)
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Return the opposite result of the == operator
            return !(emp1 == emp2);
        }

        // Override Equals() to match == behavior
        public override bool Equals(object obj)
        {
            // Convert the object to an Employee
            Employee other = obj as Employee;

            // If conversion fails, return false
            if (other is null)
                return false;

            // Compare employee IDs
            return this.Id == other.Id;
        }

        // Override GetHashCode() whenever Equals() is overridden
        public override int GetHashCode()
        {
            // Return the hash code of the Id
            return Id.GetHashCode();
        }
    }
}
