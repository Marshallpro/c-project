namespace EmployeeOOP
{
    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string firstName, string lastName, int empId, double salary)
            : base(firstName, lastName, empId, salary)
        {
        }

        public override double CalculateNetSalary()
        {
            // Assuming a flat tax rate of 20% for full-time employees
            double taxRate = 0.20;
            return Salary * (1 - taxRate);
        }
    }
}