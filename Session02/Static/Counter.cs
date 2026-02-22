using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Static
{
	//static class 
	//cant create objecte from static class
	//all member inside class are static
	//cant be inherted from another class
	internal static class Counter
	{
		private static int _count = 0;

		//public int x;
		//public int Age { get; set; } //invalid

		static Counter()
		{
			Console.WriteLine("Counter static constructor");
			_count = 0;
		}
		//public Counter()
		//{
			
		//}

		public static void Increment()=> _count++;

		public static void Decrement()=> _count--;

		public static void Reset() => _count = 0;

		public static int GetCount() => _count;
	}
}
