using System;
using System.Collections.Generic;
using System.Text;

namespace EF1a
{
    public class Book
    {
        public int Id { get; set; }                       // PK by convention
        public string Title { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public double Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }

        public int AuthorId { get; set; }                 // FK by convention
        public Author ? Author { get; set; }

        public int CategoryId { get; set; }               // FK by convention
        public Category ? Category { get; set; } 
    }
}
