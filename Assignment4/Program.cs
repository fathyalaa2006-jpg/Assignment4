using Assignment4;
using Assignment4.Enums;

class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();


        // Console.WriteLine(book.Password);
        // Error: password is inaccessible because it is private.
        // Private fields can only be accessed inside their own class.

        Console.WriteLine(book.CopiesInStock);
        // Internal members can be accessed
        // from anywhere within the same assembly.

        book.title= "my book";

        Console.WriteLine(book.title);

        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        int genreNumber = 1;

        Genre genre = (Genre)genreNumber;

        Console.WriteLine(genre);


        Genre genre1 = Genre.Fiction;

        string genreName = genre1.ToString();

        Console.WriteLine(genreName);


        string genreName1 = "Science";

        Genre genreValue = Enum.Parse<Genre>(genreName1);

        Console.WriteLine(genreValue);


        string genreName2 = "Mystery";

        if (Enum.TryParse<Genre>(genreName2, out Genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }










    }
}
