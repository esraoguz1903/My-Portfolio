using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Experience
    {
        [Key]
        public int Id { get; set; }
        public string CompanyName { get; set; }   // Şirket adı
        public string JobTitle { get; set; }      // Yazılım Geliştirici / Stajyer
        public string Location { get; set; }      // İstanbul / Remote
        public int StartYear { get; set; }        // 2023
        public int? EndYear { get; set; }         // null = "Hâlâ çalışıyorum"
        public string Description { get; set; }
    }
}