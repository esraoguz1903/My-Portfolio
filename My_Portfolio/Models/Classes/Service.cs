using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Service
    {
        [Key]
        public int Id { get; set; }
        public string IconClass { get; set; } //Icon class yaptık çünkü iconlar fontawesome'dan gelecek ve class'larıyla tanımlanacaklar
        public string Title { get; set; }
        public string Description { get; set; }
    }
}