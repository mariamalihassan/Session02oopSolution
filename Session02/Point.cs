using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02
{
	internal struct Point
	{
		public int X { get; set; }
		public int Y { get; set; }

		//constructor
		public Point(int x, int y)
		{
			X = x;
			Y = y;

		}
		public Point()
		{
			
		}
		public Point(int x)
		{
			X = x;
			
		}
		public double DisFromOrigin()
		{
			return Math.Sqrt(X * X + Y * Y);
		}
		public static void GetMessage()
		{
			Console.WriteLine("Struct point");
		}
		public override string ToString()
		{
			return $"({X} , {Y})";
		}
	}
}
