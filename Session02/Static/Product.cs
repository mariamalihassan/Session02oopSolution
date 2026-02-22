using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Static
{
	internal class Product
	{

		public int Id { get; set; }
		public string Name { get; set; }
		public decimal Price { get; set; }

		public static int TotalProducts;


		//static constructor
		// cant take paramter
		//cant call directly 
		//call once per application lifetime
		//before creating any object ,access staic  member

		static Product()
		{
			Console.WriteLine("Product static constructor");
			TotalProducts = 0;
		}

		public Product(string name , decimal price)
		{

			Name = name;
			Price = price;
			TotalProducts++;
			Id = TotalProducts;
		}

		public override string ToString()
		{
			return $"{Id}: {Name} - ${Price}";
		}
	}
}
