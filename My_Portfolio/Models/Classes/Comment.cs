using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }
        public string CommentText { get; set; }
        public string FullName { get; set; }
        public string Profession { get; set; }
        public int Rating { get; set; } //En alt kısımda yıldız şeklinde göstermek istediğim için int türünde yaptım. 1-5 arasında değer alacak şekilde düzenleyebilirim.
        public bool IsApproved { get; set; } = false;
    }
}