using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
	internal class Employee
	{
		private double salary;
		internal int id;
		public string name;

		public Employee(int id, string name, double salary)
		{
			this.id = id;
			this.name = name;
			this.salary = salary;

		}


	}
}
