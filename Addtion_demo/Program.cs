using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Addtion_demo
{
    public  class Program
    {
        public int Add(int a,int b)
        {
            int c = a + b;
            return c;
        }
        public int Sub(int a, int b)
        {
            int c = a - b;
            return c;
        }
        public int Mul(int a, int b)
        {
            int c = a * b;
            return c;
        }
        public int Div(int a, int b)
        {
            int c = a / b;
            return c;
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Add(10, 20);
            p.Sub(20, 30);
            p.Mul(30, 40);
            p.Div(4,2);
        }
    }
}
