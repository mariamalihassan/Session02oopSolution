using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Indexer
{
	internal class ToDoList
	{
		private string[] _tasks;
		private int _count;
		public ToDoList( int capacty)
		{
			_tasks = new string[capacty];

			
		}

		public int Count { get { return _count; } }

		//indexer
		public string this[int index]
		{
			get
			{
				if( index >=0 && index<_tasks.Length)
					return _tasks[index];
				return "No Found Task";
			}
			set
			{
				if (index >= 0 && index < _tasks.Length)
				{
					if (_tasks[index] ==null)
						_count++;
					_tasks[index] = value;
				}
			}
		}

	}
}
