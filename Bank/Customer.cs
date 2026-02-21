using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Customer : Employee
    {
        private int number;

        public int Number
        {
            get { return number; }
            set { number = value; }
        }
        public Customer()
        {

        }

        public Customer(int number,int id,string name,double salary,string depertment) : base (id,name,salary,depertment )
            {
            this. number = number ;
            }
    }
}
