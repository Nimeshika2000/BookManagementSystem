using Microsoft.AspNetCore.Mvc;
using BookManagementAPI.Models;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        
        private static List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "Sample Book", Author = "Author Name", ISBN = "12345", PublicationDate = DateTime.Now }
        };

        
        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(books);
        }

       
        [HttpPost]
        public ActionResult<Book> PostBook(Book book)
        {
            book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
            return CreatedAtAction(nameof(GetBooks), new { id = book.Id }, book);
        }

        
        [HttpPut("{id}")]
        public IActionResult PutBook(int id, Book book)
        {
            var existingBook = books.Find(b => b.Id == id);
            if (existingBook == null) return NotFound();

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.PublicationDate = book.PublicationDate;

            return NoContent();
        }

        
        [HttpDelete(using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace BookManagementAPI.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class BooksController : ControllerBase
        {
            
            private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Sample Book", Author = "Author Name", Isbn = "12345", PublicationDate = System.DateTime.Now }
        };

           
            [HttpGet]
            public ActionResult<IEnumerable<Book>> GetBooks()
            {
                return Ok(_books);
            }

            
            [HttpGet("{id}")]
            public ActionResult<Book> GetBook(int id)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null) return NotFound();
                return Ok(book);
            }

           
            [HttpPost]
            public ActionResult<Book> PostBook(Book book)
            {
                book.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
                _books.Add(book);
                return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
            }

            
            [HttpPut("{id}")]
            public IActionResult PutBook(int id, Book book)
            {
                var existingBook = _books.FirstOrDefault(b => b.Id == id);
                if (existingBook == null) return NotFound();

                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.Isbn = book.Isbn;
                existingBook.PublicationDate = book.PublicationDate;

                return NoContent();
            }

            
            [HttpDelete("{id}")]
            public IActionResult DeleteBook(int id)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null) return NotFound();

                _books.Remove(book);
                return NoContent();
            }
        }

       
        public class Book
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public string Isbn { get; set; }
            public System.DateTime PublicationDate { get; set; }
        }
    }"{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.Find(b => b.Id == id);
            if (book == null) return NotFound();

            books.Remove(book);
            return NoContent();
        }
    }
}