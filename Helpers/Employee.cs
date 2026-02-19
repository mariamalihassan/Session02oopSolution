using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
	public class Employee
	{
		private double _salary;
		internal int _id;
		public string _name;

		public Employee(int id, string name , double salary)
		{
			_id = id;//id is internal 
			_name = name;//name public 
			_salary=salary;//salary is private

		}

	}
}
