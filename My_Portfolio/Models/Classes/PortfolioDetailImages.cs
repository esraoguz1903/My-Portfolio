using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class PortfolioDetailImages
    {
        // Hangi projenin detay görseli olduğunu bilmek için Portfolio tablosu ile ilişki (Foreign Key)
        [Key]
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public int PortfolioId { get; set; }
        public virtual Portfolio Portfolio { get; set; }
        
    }
}