using System;
using System.Collections.Generic;
using System.Text;

namespace LabQuiz1
{
    internal class Employee
    {
        public class AverageTwoNumber
        {
            private int num1 {  get; set; }
            public double Num2 { get; private set; }

            public int employeeId
            {
                get { return employeeId; }
                set
                {
                    if (value > 0)
                        employeeId = value;
                    else
                        employeeId = 1;
                }
            }

            public void GetAverage()
            {
                Num2 = 20;
                avg = (num1 + Num2) / 2;
            }

            public void ShowAverage()
            {
                Console.WriteLine("Average of two number is: " + avg);
            }
        }

    }
}
