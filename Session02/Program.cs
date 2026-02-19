

using Helpers;
using Session02.Encapsulation;

namespace Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
			#region Struct 

			#region Declaring a variable from struct

			//Point P1 = new Point(3,2);
			//Console.WriteLine(P1);
			//Console.WriteLine(P1.DisFromOrigin());
			//Point.GetMessage();

			//Point P2=new Point() { X=5};
			//P2.X = 10;

			//Point P3 = new ();



			#endregion

			#region Value Type Behavior 

			//Point P1 = new Point(3,2);
			//Point P2 = P1;//copy from data x,y
			//Console.WriteLine($"P1={P1}");
			//Console.WriteLine($"P2={P2}");
			//P2.X = 100;
			//Console.WriteLine("after change");
			//Console.WriteLine($"P1={P1}");
			//Console.WriteLine($"P2={P2}");



			#endregion

			#endregion

			#region Class Library 
			//MathHelper.Add(3, 5);



			#endregion

			#region Access Modifiers 

			//Employee emp01= new Employee(10, "mariam", 5000);
			//emp01._name = "ahmed";//valid beacuse it is public
			//					  //emp01._id = 20;//invalid beacuse it is internal and we are in different assembly
			//					  //emp01._salary = 10000;//invalid beacuse it is private

			#endregion
			#region Encapsulation

			#region Without Encapsulation
			//BankAccount account01= new BankAccount();
			//account01.AccountNumber = -10;
			//account01.Balance = -1000;//invalid
			//account01.Name = "mr";
			//account01._balance = -1000;//invalid but we can do it because it is public


			#endregion

			#region With Encapsulation 

			#region Applying Encapsulation Using Getter and Setter Methods

			//account01.SetBalance(-10);
			//Console.WriteLine(account01.GetBalance());



			#endregion

			#region Applying Encapsulation Using Properties
			//account01.Name = "m";
			//Console.WriteLine(account01.Name);



			#endregion

			#endregion

			#endregion

			#region Property 



			#region Read/Write Property



			#endregion

			#region Read-Only Property 
			//account01.AccountNumber = 1000;//invalid
			//Console.WriteLine(account02.AccountNumber);





			#endregion

			#region Write-Only Property 

			//account02.AccountNumber = 5000;//set
			//Console.WriteLine(account02.AccountNumber); //invalid



			#endregion

			#region Property with Private Setter

			BankAccount account02 = new BankAccount("mariam", 1000, 5000)
			{
				Pin = 123
			};

			//account02.Pin = 456;

			//if(account02.HasBalance)
			//	Console.WriteLine("has balance");
		


			#endregion

			#region Computed Property


			#endregion

			#region Init-Only Property


			#endregion

			#endregion

			#region Indexer 

			#region ToDo List Example

			#endregion

			#region Library Example 


			#endregion

			#endregion




		}
	}
}
