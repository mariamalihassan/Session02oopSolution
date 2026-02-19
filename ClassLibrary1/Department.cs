using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
	internal class Department
	{
		public void PrintEmp(Employee employee)
		{

			Console.WriteLine(employee.id);
			Console.WriteLine(employee.name);

		}
	}
}
