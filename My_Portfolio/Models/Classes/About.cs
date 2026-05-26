using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class About
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Degree { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public string PhotoUrl { get; set; }


    }
}