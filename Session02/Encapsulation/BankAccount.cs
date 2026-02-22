using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Encapsulation
{
	internal class BankAccount
	{
		private  int totalaccount = 0;
		private decimal totalbalance = 0;
		private int _accountNumber;
		private decimal _balance;
		private string _name;

		public static int ToalAccount { get; private set; }

		public BankAccount(string name,int accountnumber, decimal balance )
		{
			_name = name;
			_accountNumber = accountnumber;
			_balance = balance;

			//TotalAccount++;
			//TotalBalance += balance;


		}

		#region  aplly getter setter
		//getter
		public decimal GetBalance()
		{
			return _balance;
		}
		//setter 
		public void SetBalance(decimal value)
		{
			if (value < 0)
			{
				//validation
				Console.WriteLine("Balance cant be  negative");
				return;
			}
			_balance = value;

		}
		#endregion

		#region Apply Encapsulation using Prop
		public string Name
		{
			get
			{
				return _name;
			}

			set
			{
				if (string.IsNullOrEmpty(value) || value.Length < 3)
				{
					Console.WriteLine("Name cant be empty or less than 3 char");
					return;
				}
				_name = value;
			}
		}

		#endregion

		#region Property
		//read/write property
		//public int AccountNumber
		//{
		//	get { return _accountNumber; }
		//	set { _accountNumber = value; }


		//}

		//Read only prop
		//public int AccountNumber
		//{
		//	get { return _accountNumber; }
		//}


		//Write only prop
		//public int AccountNumber
		//{
		//	set { _accountNumber =value; }
		//}

		//automatic prop
		//public string Test01 { get; set; }

		//Private setter 

		//public int Pin { get; private set; }

		//Computed proop
		//public bool HasBalance
		//{
		//	get { return _balance > 0; }
		//}

		//
		//public bool HasBalance => _balance > 0; //expression body syntax

		//public int? Pin { get; init; }

		//public void ResetPassword()
		//{
		//	Pin = 123;
		//} 
		#endregion


	}
}
