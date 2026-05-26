using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class Portfolio
    {
        [Key]
        public int Id { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string ProgrammingLang { get; set; }
        public int ProjectTypeId { get; set; }
        public ProjectType ProjectType { get; set; }
        public string ImageUrl { get; set; }
        public string GithubUrl { get; set; }
        public string LiveUrl { get; set; }
        
        public virtual PortfolioDetail PortfolioDetail { get; set; }

    }
}