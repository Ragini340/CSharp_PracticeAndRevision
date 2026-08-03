using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Library_Management_System
{
    public class Library
    {
        private readonly List<Book> books = new();

        public void AddBook()
        {
            books.Add(new Book
            {
                Title = "C# Programming"
            });

            Console.WriteLine("Book Added");
        }

        public void DisplayBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book.Title);
            }
        }
    }
}