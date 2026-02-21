using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Employee
    {
        int id;
        string name;
        double salary;
        string department;
        
        public Employee()
        {

        }
        public Employee (int id, string name, double salary,string department)
        {
            this.id = id;
            this.name = name;
            this.salary = salary;
            this.department = department; 
        }

        public void detailse()
        {
            Console.WriteLine(this.id);
            Console.WriteLine(this.name);
            Console.WriteLine(this.salary);
            Console.WriteLine(this.department);
        }

        public int Age
        {
            get; set;
        }
        public double Salary
        {
            get
            {
                return salary;
            }
            set
            {
                if (value < 500)
                {
                    Console.WriteLine("Invalied");
                        return;
                }
                salary = value;
            }

                

        }

        public static void Cobnvert (double taka)
        {
            Console.WriteLine(taka / 122);
        }
    }
}
