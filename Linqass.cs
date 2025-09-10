using System.ComponentModel;
using System.Linq;
using static ConsoleApp36.LibraryData;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ConsoleApp36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //Write a LINQ query to find all books that are currently available.
            var library = new LibraryData();

            library.Books.Add(new LibraryData.Book { Title = "Book 1", IsAvailable = true });
            library.Books.Add(new LibraryData.Book { Title = "Book 2", IsAvailable = false });
            var availableBooks = library.Books
                .Where(book => book.IsAvailable)
                .Select(book => book.Title);
            //Write a LINQ query to get a list of all book titles.
            var listbooks = library.Books
                .Select(book => book.Title).ToList();
            //Write a LINQ query to find all books in the "Programming" genre.
            var genreBooks = library.Books
               .Where(book => book.Genre == "Programming").ToList();
            //Write a LINQ query to sort all books alphabetically by title.
            var sortBooks = library.Books
             .OrderBy(book => book.Title).ToList();
            //Write a LINQ query to find all books that cost more than $30.

            var costBooks = library.Books
            .Where(book => book.Price>30).ToList();
            //Write a LINQ query to get a list of all unique genres in the library.
            var uniquegenreBooks = library.Books
             .Select(book => book.Genre ).Distinct();
            //Write a LINQ query to count how many books are in each genre.
            var countbooks = library.Books
             .Select(book => book.Genre).Count();
            //Write a LINQ query to find all books published after 2010.
            var yearbook = library.Books
         .Where(book => book.PublishedYear>2010).ToList();
            //Write a LINQ query to get the first 5 books from the collection.
            var firstbooks = library.Books
      .OrderBy(book => book.Title ).ToList();
            //Write a LINQ query to check if there are any books priced over $50.
            var booksprice = library.Books
     .Where(book => book.Price>50).ToList();
            //Write a LINQ query to join books with their authors and return book title, author name, and genre.

            var bookWithAuthors = library.Books
    .Join(library.authors,
          book => book.AuthorId,
          author => author.Id,
          (book, author) => new
          {
              Title = book.Title,
              AuthorName = author.Name,
              Genre = book.Genre
          })
    .ToList();
            //Write a LINQ query to calculate the average price of books for each genre.
            var avgbook = library.Books
                .Average(book => book.Price).ToString();

           // Write a LINQ query to find the most expensive book in the library.

            var exebooks = library.Books
              .OrderByDescending(book => book.Price).ToString();
            //Write a LINQ query to group books by the decade they were published (1990s, 2000s, 2010s, etc.).

            var booksByDecade = library.Books
    .GroupBy(book => (book.PublishedYear / 10) * 10);

            //Write a LINQ query to find all members who have active loans (books not yet returned).

            var membersWithActiveLoans = (from member in library.members
                                          join loan in library.loans
                                          on member.Id equals loan.MemberId
                                          where loan.ReturnDate == null
                                          select member)
                                          .Distinct()
                                          .ToList();
            //Write a LINQ query to find books that have been borrowed more than once.

            var booksBorrowedMoreThanOnce = library.loans
           .GroupBy(l => l.BookId)
           .Where(g => g.Count() > 1)
           .Join(library.Books, g => g.Key, b => b.Id, (g, b) => b)
           .ToList();
            //Write a LINQ query to find all overdue books (books with due dates in the past that haven't been returned).


            var overdueBooks = library.loans
    .Where(loan => loan.ReturnDate == null && loan.DueDate < DateTime.Now)
    .Join(library.Books, loan => loan.BookId, book => book.Id, (loan, book) => book)
    .ToList();
            










        }
    }
}
