using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }
        public string HobbyName { get; set; }
        public string Description { get; set; }
        public string PhotoUrl { get; set; }
    }
}