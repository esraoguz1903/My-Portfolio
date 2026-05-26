using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class PortfolioDetail
    {
        // 1'e 1 ilişkilerde tablonun kendi ayrı Id'si olmasına gerek yoktur.
        // Ana tablonun Id'si (PortfolioId) hem Primary Key (Birincil Anahtar) hem de Foreign Key (Yabancı Anahtar) olur.
        [Key, ForeignKey("Portfolio")]
        public int PortfolioId { get; set; }
        
        public virtual Portfolio Portfolio { get; set; }
        public string ClientName { get; set; }
        // Projenin yapıldığı tarih (string veya DateTime olabilir)
        public string ProjectDate { get; set; }
        // Sayfadaki uzun ve detaylı açıklama metni
        public string DetailedDescription { get; set; }

        public ICollection<PortfolioDetailImages> PortfolioDetailImages { get; set; } // Bir projenin birden fazla detay görseli olabilir

    }
}