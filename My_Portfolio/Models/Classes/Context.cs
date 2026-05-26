using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace My_Portfolio.Models.Classes
{
    public class Context : DbContext
    {
        public DbSet<About> Abouts { get; set; }
        public DbSet<Certificate> Certificates{ get; set; }
        public DbSet<Comment> Comments{ get; set; }
        public DbSet<Contact> Contacts{ get; set; }
        public DbSet<ContactInfo> ContactInfoes{ get; set; }
        public DbSet<Education> Educations{ get; set; }
        public DbSet<Experience> Experiences{ get; set; }
        public DbSet<Hobby> Hobbies{ get; set; }
        public DbSet<Home> Homes{ get; set; }
        public DbSet<Portfolio> Portfolios{ get; set; }
        public DbSet<ProjectType> ProjectTypes{ get; set; }
        public DbSet<Service> Services{ get; set; }
        public DbSet<Skill> Skills{ get; set; }
        public DbSet<PortfolioDetail> PortfolioDetails { get; set; }
        public DbSet<PortfolioDetailImages> PortfolioDetailImages { get; set; }
        
    }
}