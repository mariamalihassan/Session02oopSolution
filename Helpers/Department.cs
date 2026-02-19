using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
	internal class Department
	{
		public void PrintEmployeeData(Employee employee)
		{
			Console.WriteLine(employee._id); //accessiable beacuse it is internal
			Console.WriteLine(employee._name);//accessiable beacuse it is public
			//Console.WriteLine(employee._salary);//invalid beacuse it is private
		}
	}
}
