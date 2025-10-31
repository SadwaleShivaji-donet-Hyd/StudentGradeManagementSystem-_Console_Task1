using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeManagementSystem__Console_Task1
{
    internal class Student
    {
       public int Id {  get; set; }
        public string Name { get; set; }
        public Dictionary<string, int> Grades { get;set; }

        public double CalculateAverage()
        {
            double sum = 0;
            int count = 0;
            foreach (var item in Grades)
            {
                count++;
                sum += item.Value;
            }
            return Math.Round(sum/count,2); 
        }
    }
}
