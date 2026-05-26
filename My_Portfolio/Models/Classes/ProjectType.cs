using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace My_Portfolio.Models.Classes
{
    public class ProjectType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }

        public ICollection<Portfolio> Portfolios { get; set; }
    }
}