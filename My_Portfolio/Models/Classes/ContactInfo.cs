using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class ContactInfo
    {
        [Key]
        public int Id { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

    }
}