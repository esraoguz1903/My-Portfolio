using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }
        public string SkillName { get; set; }     // C#, ASP.NET MVC, SQL...
        public string iconClass { get; set; }
    }
}