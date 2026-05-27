namespace My_Portfolio.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addIsAproveColumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Comments", "IsApproved", c => c.Boolean(nullable: false, defaultValue: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Comments", "IsApproved");
        }
    }
}
