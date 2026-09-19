using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.mul_inherit
{
    public interface ICar
    {
        void Run();
    }


    public class Car : ICar
    {
        public void Run()
        {
            Console.WriteLine("Car is running");
        }
    }
}
