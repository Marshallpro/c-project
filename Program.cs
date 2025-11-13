namespace EmployeeOOP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<IEmployee> employees = new List<IEmployee>();
            // Example usage
            FullTimeEmployee fullTimeEmp = new FullTimeEmployee("John", "Doe", 101, 60000);
            ContractEmployee contractEmp = new ContractEmployee("Jane", "Smith", 102, 40000);
            employees.Add(fullTimeEmp);
            employees.Add(contractEmp);



            foreach (var emp in employees)
            {
                emp.GeneratePaySlip();
                System.Console.WriteLine();
            }

            Console.WriteLine("\nProcessing complete. Press any key to exit.");
            Console.ReadKey();


           // fullTimeEmp.GeneratePaySlip();
            //System.Console.WriteLine();
            //contractEmp.GeneratePaySlip();
        }
    }
}