using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Account acc = new Account(1, "Tanvir", 10000);
            Employee emp = new Employee();
            Employee emp1 = new Employee(2, "Ananna", 50000, "Emp");

            Customer cus = new Customer(012, 5, "Anvir", 6000, "Eo");
            cus.detailse();
            Employee.Cobnvert(5000000);




            emp1.detailse();
            emp1.Salary = (20);
            Console.WriteLine(emp1.Salary);
            acc.setId (2);
            acc.showinfo();

            acc.Balance = (15000);

            Console.WriteLine(acc.Balance);
            acc.Name = ("Hassan");

            Console.WriteLine(acc.getId());
            Console.WriteLine(acc.Name);
            acc.showinfo();
            
         
        }
    }
}
