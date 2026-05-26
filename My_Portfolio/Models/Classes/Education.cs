using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Education
    {
        [Key]
        public int Id { get; set; }
        public string SchoolName { get; set; }
        public string Department { get; set; }
        public int StartYear { get; set; }
        public int? EndYear { get; set; }
        public double? Gpa { get; set; }

    }
}