using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.Abstract_Interface
{
    public class Employee
    {
        public string empName { get; set; }

         
    }


    public interface IEmployee
    {
        public Employee GetEmployeeById(int id);

        public List<Employee> GetEmployees(int id);

        public Employee CreateEmployee(Employee emp);
    }
}
