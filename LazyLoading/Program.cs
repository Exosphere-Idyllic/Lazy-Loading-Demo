using System; 
using System.Linq; 
class Program 
{ 
static void Main(string[] args) 
{ 
using (var context = new AppDbContext()) 
{ 
            // Crear la base de datos y agregar datos de ejemplo 
context.Database.EnsureCreated(); 
var author = new Author { Name = "J.K. Rowling" }; 

author.Books = new List<Book> 

{ 

new Book { Title = "Harry Potter y la Piedra Filosofal" }, 

new Book { Title = "Harry Potter y la Cámara Secreta" } 
}; 

context.Authors.Add(author); 
context.SaveChanges(); 

Console.WriteLine("Datos agregados a la base de datos.\n"); 

            // Lazy loading en acción 

var loadedAuthor = context.Authors.First(); // Carga solo el autor (no los libros aún) 

Console.WriteLine($"Autor cargado: {loadedAuthor.Name}"); 


            // Acceder a Books dispara el lazy loading (consulta a la DB) 

Console.WriteLine("Libros del autor (lazy loading):"); 

if (loadedAuthor.Books != null) 

{ 

foreach (var book in loadedAuthor.Books) 

{ 
Console.WriteLine($"- {book.Title}"); 

} 

} 

else 
{ 
Console.WriteLine("No hay libros asociados."); 

} 

} 

} 

} 
