using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind1_Taztdinova_v8
{
    internal class Employee
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"{LastName} {FirstName} {Patronymic}, {Gender}, {Age} лет, {Salary} руб.";
        }
    }
}
