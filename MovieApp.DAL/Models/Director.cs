using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MovieApp.DAL.Models
{
    //[Table("Directors")]
    public class Director:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? City { get; set; }
        public int Age { get; set; }
    }
}
