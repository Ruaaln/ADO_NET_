using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using ADO_NET_cC_;
using ADO_NET_cC_.TableList;
using Microsoft.Data.SqlClient;


namespace ADO.NET_Connected_Mode;




class Program
{
    static void Main(string[] args)
    {
        ShowCategorie();
    }



    static void ShowCategorie()
    {
        var app = new DataAccess();

        List<Categorie> BooksList = app.GtetCategorie();
        int SelectIndec = 0;

        bool AppRunning = true;
        while (AppRunning)
        {

            Console.Clear();
            Console.WriteLine("------------------<< Book Categories >>------------------");
            ConsolHelper.WriteColor("[esc] Back\n\n", ConsoleColor.Red);


            for (int i = 0; i < BooksList.Count; i++)
            {
                if (i == SelectIndec)
                {
                    ConsolHelper.WriteColor($"> {BooksList[i].Name}", ConsoleColor.Blue);
                }
                else
                {
                    Console.WriteLine($"{BooksList[i].Name}");
                }
            }

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    SelectIndec = (SelectIndec == 0) ? BooksList.Count - 1 : SelectIndec - 1;
                    break;
                case ConsoleKey.DownArrow:
                    SelectIndec = (SelectIndec + 1) % BooksList.Count;
                    break;
                case ConsoleKey.Enter:
                    ShowAuthors(BooksList[SelectIndec].Id);
                    break;
                case ConsoleKey.Escape:
                    AppRunning = false;
                    break;
            }

        }
    }

    static void ShowAuthors(int CategoryId)
    {

        var App = new DataAccess();
        List<Authors> AuthorsList = new List<Authors>();
        AuthorsList = App.GetAuthors(CategoryId);
        int SelectIndec = 0;
        bool AppRunning = true;
        while (AppRunning)
        {

            Console.Clear();
            Console.WriteLine("------------------<< Authors >>------------------");
            ConsolHelper.WriteColor("[esc] Back\n\n", ConsoleColor.Red);
            for (int i = 0; i < AuthorsList.Count; i++)
            {
                if (i == SelectIndec)
                {
                    ConsolHelper.WriteColor($"> {AuthorsList[i].FirstName}", ConsoleColor.Blue);
                }
                else
                {
                    Console.WriteLine($"{AuthorsList[i].FirstName}");
                }
            }
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    SelectIndec = (SelectIndec == 0) ? AuthorsList.Count - 1 : SelectIndec - 1;
                    break;
                case ConsoleKey.DownArrow:
                    SelectIndec = (SelectIndec + 1) % AuthorsList.Count;
                    break;
                case ConsoleKey.Enter:
                    ShowBooks(AuthorsList[SelectIndec].Id, CategoryId);
                    break;
                case ConsoleKey.Escape:
                    AppRunning = false;
                    break;
            }
        }
    }

    static void ShowBooks(int AuthorId, int CategoryId)
    {
       
        var app = new DataAccess();
        List<Books> BooksList = new List<Books>();
        BooksList = app.GetBooks(AuthorId, CategoryId);

        //secim Yapma ok tuslari

        int SelectIndec = 0;
        bool AppRunning = true;
        while (AppRunning)
        {
            Console.Clear();
            Console.WriteLine("------------------<< Books >>------------------");
            ConsolHelper.WriteColor("[esc] Back\n\n", ConsoleColor.Red);
            for (int i = 0; i < BooksList.Count; i++)
            {
                string MSG = $"Book name: {BooksList[i].Name}\n\tId: {BooksList[i].Id} \n\tAuthor: {BooksList[i].AuthorName} \n\tCategory: {BooksList[i].CategoryName}";
                if (i == SelectIndec)
                {
            
                    ConsolHelper.WriteColor($">{MSG}", ConsoleColor.Blue);
                }
                else
                {
                    Console.WriteLine($"Book name: {BooksList[i].Name}");
                }
            }
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    SelectIndec = (SelectIndec == 0) ? BooksList.Count - 1 : SelectIndec - 1;
                    break;
                case ConsoleKey.DownArrow:
                    SelectIndec = (SelectIndec + 1) % BooksList.Count;
                    break;
                case ConsoleKey.Enter:
                    EditBook(BooksList[SelectIndec].Id);
                    break;

                case ConsoleKey.Escape:
                    AppRunning = false;
                    break;
            }
        }

    }
     
    static void EditBook(int BookId)
    {
        var app = new DataAccess();
        Books book = app.GetBookById(BookId);
        Console.Clear();
        Console.WriteLine("------------------<< Edit Book >>------------------\n");
        Console.WriteLine($"Current Book Name: {book.Name}");
        Console.Write("Enter new book name (or press Enter to keep current): ");
        string newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
        {
            book.Name = newName;
            app.UpdateBook(BookId, newName);
            ConsolHelper.WriteColor("Book updated successfully!", ConsoleColor.Green);
        }
        else
        {
            ConsolHelper.WriteColor("No changes made.", ConsoleColor.Yellow);
        }
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
    }
}

