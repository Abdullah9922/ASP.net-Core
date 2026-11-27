using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype_Pattern
{
    public class Document
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string Author { get; set; }
        public int Size { get; set; }

        public Document Copy()
        {
            return new Document
            {
                Title = this.Title,
                Content = this.Content,
                CreatedDate = this.CreatedDate,
                ModifiedDate = this.ModifiedDate,
                Author = this.Author,
                Size = this.Size
            };
        }
    }
}
