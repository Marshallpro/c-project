namespace EmployeeOOP
{
    public class ContractEmployee : Employee
    {
        public ContractEmployee(string firstName, string lastName, int empId, double salary)
            : base(firstName, lastName, empId, salary)
        {
        }

        public override double CalculateNetSalary()
        {
            // Assuming a flat tax rate of 10% for contract employees
            return Salary ;
        }

        public override void GeneratePaySlip()
        {
            double netSalary = CalculateNetSalary();
            System.Console.WriteLine("Pay Slip for Contract Employee: " + FirstName + " " + LastName);
            System.Console.WriteLine("Employee ID: " + EmployeeId);
            System.Console.WriteLine("Basic Salary: " + Salary);
            System.Console.WriteLine("Net Salary: " + netSalary);
        }
    }
}