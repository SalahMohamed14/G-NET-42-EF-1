using G_NET_42_EF_1.Models;

namespace G_NET_42_EF_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ApplicationDbContext();

            context.Database.EnsureCreated();
            Console.WriteLine("Database created successfully!");

            var author = new Author
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Biography = "Distinguished writer",
                DateOfBirth = new DateTime(1980, 5, 10)
            };

            var category = new Category
            {
                Name = "Programming",
                Description = "Programming books",
                IsActive = true
            };

            var book = new Book
            {
                Title = "C# Basics",
                ISBN = "123456789",
                Price = 200,
                NumberOfPages = 350,
                PublishedYear = 2023,
                InStock = true
            };

            context.Books.Add(book);
            context.Authors.Add(author);
            context.Categories.Add(category);
            context.SaveChanges();

            Console.WriteLine("Sample data inserted!");
        }
    }
}
