using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week7.LibraryOfBooks
{
    internal class Program
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public int YearPublished { get; set; }
            public int BookID { get; set; }
            public bool IsCheckedOut { get; set; }
            public Book(string title, string author, int year, int bookid)
            {
                Title = title;
                Author = author;
                YearPublished = year;
                BookID = bookid;
                IsCheckedOut = false;
            }
        }
        public static List<Book> books = new List<Book>()
        {
            new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925, 1),
            new Book("To Kill a Mockingbird", "Harper Lee", 1960, 2),
            new Book("1984", "George Orwell", 1949, 3),
            new Book("Pride and Prejudice", "Jane Austen", 1813, 4),
            new Book("The Catcher in the Rye", "J.D. Salinger", 1951, 5),
            new Book("The Hobbit", "J.R.R. Tolkien", 1937, 6),
            new Book("Fahrenheit 451", "Ray Bradbury", 1953, 7),
            new Book("Pride and Prejudice", "Jane Austen", 1813, 8)
        };
        static void Main(string[] args)
        {
            bool usingSystem = true;
            // Loop for system use
            while (usingSystem)
            {
                Console.Clear();
                // Menu-driven interface would go here
                Console.WriteLine("What would you like to do today?\n1. View all books\n2. Donate a book\n3. Checkout a book\n4. Return a Book\n5. Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        // View all books
                        Console.Clear();
                        Console.WriteLine("Here are all the books in the catalog:");
                        foreach (var book in books)
                        {
                            Console.WriteLine($"{book.BookID}: {book.Title} by {book.Author} ({book.YearPublished}) - {(book.IsCheckedOut ? "Checked Out" : "Available")}");
                        }
                        break;
                    case "2":
                        // Donate a book
                        Console.Write("Enter the title of the book: ");
                        string newTitle = Console.ReadLine();
                        Console.Write("Enter the author of the book: ");
                        string newAuthor = Console.ReadLine();
                        Console.Write("Enter the year the book was published: ");
                        int newYear = int.Parse(Console.ReadLine());
                        int newBookID = books.Max(b => b.BookID) + 1;
                        books.Add(new Book(newTitle, newAuthor, newYear, newBookID));
                        break;
                    case "3":
                        // Checkout a book
                        Console.Write("Enter the Book's name to checkout: ");
                        string checkoutTitle = Console.ReadLine();
                        bool exists = books.Any(b => b.Title.Equals(checkoutTitle, StringComparison.OrdinalIgnoreCase) && !b.IsCheckedOut);
                        if (exists)
                        {
                            var bookToCheckout = books.First(b => b.Title.Equals(checkoutTitle, StringComparison.OrdinalIgnoreCase) && !b.IsCheckedOut);
                            bookToCheckout.IsCheckedOut = true;
                            Console.WriteLine($"You have checked out '{bookToCheckout.Title}'.");
                        }
                        else
                        {
                            Console.WriteLine("Sorry, that book is not available for checkout.");
                        }
                        break;
                    case "4":
                        // Return a book
                        Console.Write("Enter the Book's name to return: ");
                        string returnTitle = Console.ReadLine();
                        if (books.Any(b => b.Title.Equals(returnTitle, StringComparison.OrdinalIgnoreCase) && b.IsCheckedOut))
                        {
                            var bookToReturn = books.First(b => b.Title.Equals(returnTitle, StringComparison.OrdinalIgnoreCase) && b.IsCheckedOut);
                            bookToReturn.IsCheckedOut = false;
                            Console.WriteLine($"You have returned '{bookToReturn.Title}'.");
                        }
                        else
                        {
                            Console.WriteLine("That book was not checked out.");
                        }
                        break;
                    case "5":
                        // Exit
                        usingSystem = false;
                        Console.WriteLine("Thank you for using the Library Catalog System. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }

        }
    }
}