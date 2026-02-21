using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Account
    {
         private int id;
         private string name;
         private double balance;

        public Account ()
        { }

        public Account(int id,string name,double balance)
        {
            this.id = id;
            this.name = name;
            this.balance = balance;
        }
        public void showinfo()
        {
            Console.WriteLine(this.id);
            Console.WriteLine(this.name);
            Console.WriteLine(this.balance);

        }
        public int getId()
        {
            return id;

        }
       public void setId (int id)
        {
            this.id = id;
        }

        public double Balance
        {
            get
            {
                return balance;
            }
            set
            {
                balance = value;
            }

        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;           
            }
        }
    }
}
