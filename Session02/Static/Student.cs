using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Static
{
	internal class Student
	{
		public int Id { get; set; }

		public string Name { get; set; }

		public static int TotalStudent = 0; //static

		public Student(string name)
		{
			Name = name;
			TotalStudent++;
			Id=TotalStudent;

		}
	}
}
