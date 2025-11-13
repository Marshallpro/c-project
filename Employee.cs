namespace EmployeeOOP
{
    public abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int EmployeeId { get; set; }
        private double _Salary { get; set; }
        public Address HomeAddress { get; set; }
        public double Salary
        {
            get { return _Salary; }
            set
            {
                if (value < 0)
                {
                    throw new System.ArgumentException("Salary cannot be negative");
                }
                _Salary = value;
            }
        }

        public Employee(string firstName, string lastName, int empId, double salary)
        {
            FirstName = firstName;
            LastName = lastName;
            EmployeeId = employeeId;
            Salary = salary;
        }
        public abstract double CalculateNetSalary();

        public void GeneratePaySlip()
        {
            double netSalary = CalculateNetSalary();
            System.Console.WriteLine("Pay Slip for Employee: " + Name);
            System.Console.WriteLine("Employee ID: " + Id);
            System.Console.WriteLine("Basic Salary: " + BasicSalary);
            System.Console.WriteLine("Net Salary: " + netSalary);
        }
    }
}