using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Domain.DTOs
{
    public class StudentDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
    }
}
