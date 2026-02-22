using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Indexer
{
	internal class Library
	{
		//name 
		public string Name { get; set; }

		//Collection books
		private List<Book> _books= new List<Book>();

		public int BookCount => _books.Count;
		public Library(string name)
		{
			Name = name;

		}

		public void AddNewBook(Book book)
		{
			_books.Add(book);
		}

		//return book by index

		public Book? this[int index]
		{
			get
			{
				if (index >= 0 && index < _books.Count)
					return _books[index];
				return null;
			}
		}

		//return book by isbn

		public Book? this[string isbn]
		{
			get
			{
				foreach (var book in _books)
				{
					if(book.ISBN==isbn)
						return book;
				}
				return null;
			}
		}
	}
}
