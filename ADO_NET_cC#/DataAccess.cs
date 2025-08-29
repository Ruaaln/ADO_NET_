
using System.Data;
using System.Data.Common;
using ADO_NET_cC_.TableList;
using Microsoft.Data.SqlClient;


namespace ADO_NET_cC_;





//Authors
//Books
//Categories


//Ilk olaraq Kategoriyalar gelir.

//Istifadeci her hansi kategoriyani secdikden sonra bu kategoriyada olan Authors-lari ekrana cixartmaq lazimdir.

//Istifadeci Authors-uda secdikden sonra Books acilmalidir.Ancaq Fikir verilmeli hisse odurki kitablar Ilkin olaraq Secilen Kategoriya ya uygun gelmelidir.


//Isitfadeci Sonluqda Kitabi secerek sile biler, hemcinin her hansi 1 deyisiklik ede biler.Edilen deyisiklikler DB-de de eks edilmelidir.






class DataAccess
{
    DbConnection? conn = null;


    public DataAccess()
    {
        string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        conn = new SqlConnection(connectionString);
        conn.Open();
    }

    public List<Categorie> GtetCategorie()
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = $"SELECT Id, Name FROM Categories";
            List<Categorie> TableList = new List<Categorie>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var category = new Categorie
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    };
                    TableList.Add(category);
                }
            }
            return TableList;
        }
    }

    public List<Authors> GetAuthors(int CategoryId)
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = $"SELECT DISTINCT a.Id, a.FirstName FROM Authors a " +
                                  $"JOIN Books b ON a.Id = b.Id_Author " +
                                  $"WHERE b.Id_Category = @CategoryId";
            command.Parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            List<Authors> AuthorsList = new List<Authors>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var author = new Authors
                    {
                        Id = reader.GetInt32(0),
                        FirstName = reader.GetString(1)
                    };
                    AuthorsList.Add(author);
                }
            }
            return AuthorsList;
        }
    }




    public List<Books> GetBooks(int authorId, int CategoryId)
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = $"SELECT b.Id, b.Name, a.FirstName, c.Name FROM Books b " +
                                  $"JOIN Authors a ON b.Id_Author = a.Id " +
                                  $"JOIN Categories c ON b.Id_Category = c.Id " +
                                  $"WHERE a.Id = @AuthorId AND c.Id = @CategoryId";
            
            command.Parameters.Add(new SqlParameter("@AuthorId", authorId));
            command.Parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            List<Books> BooksList = new List<Books>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var book = new Books
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        AuthorName = reader.GetString(2),
                        CategoryName = reader.GetString(3)
                    };
                    BooksList.Add(book);
                }
            }
            return BooksList;
        }
    }


    public Books? GetBookById(int bookId)
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = $"SELECT b.Id, b.Name, a.FirstName, c.Name FROM Books b " +
                                  $"JOIN Authors a ON b.Id_Author = a.Id " +
                                  $"JOIN Categories c ON b.Id_Category = c.Id " +
                                  $"WHERE b.Id = @BookId";
            command.Parameters.Add(new SqlParameter("@BookId", bookId));
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new Books
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        AuthorName = reader.GetString(2),
                        CategoryName = reader.GetString(3)
                    };
                }
            }
            return null;
        }
    }

    public void UpdateBook(int bookId, string newName)
    {
        using (var command = conn.CreateCommand())
        {
            command.CommandText = $"UPDATE Books SET Name = @NewName WHERE Id = @BookId";
            command.Parameters.Add(new SqlParameter("@NewName", newName));
            command.Parameters.Add(new SqlParameter("@BookId", bookId));
            command.ExecuteNonQuery();
        }
    }


}
