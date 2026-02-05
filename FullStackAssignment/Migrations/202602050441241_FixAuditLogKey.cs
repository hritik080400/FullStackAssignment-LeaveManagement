namespace FullStackAssignment.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixAuditLogKey : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AuditLogs",
                c => new
                    {
                        AuditId = c.Int(nullable: false, identity: true),
                        Entity = c.String(),
                        EntityId = c.Int(nullable: false),
                        Action = c.String(),
                        PerformedBy = c.Int(nullable: false),
                        PerformedOn = c.DateTime(nullable: false),
                        Details = c.String(),
                    })
                .PrimaryKey(t => t.AuditId);
            
            CreateTable(
                "dbo.LeaveBalances",
                c => new
                    {
                        LeaveBalanceId = c.Int(nullable: false, identity: true),
                        EmployeeId = c.Int(nullable: false),
                        LeaveTypeId = c.Int(nullable: false),
                        Year = c.Int(nullable: false),
                        EntitlementDays = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UsedDays = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.LeaveBalanceId)
                .Index(t => new { t.EmployeeId, t.LeaveTypeId, t.Year }, unique: true);
            
            CreateTable(
                "dbo.LeaveRequests",
                c => new
                    {
                        LeaveRequestId = c.Int(nullable: false, identity: true),
                        EmployeeId = c.Int(nullable: false),
                        LeaveTypeId = c.Int(nullable: false),
                        FromDate = c.DateTime(nullable: false),
                        ToDate = c.DateTime(nullable: false),
                        Days = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Reason = c.String(),
                        Status = c.String(),
                        ManagerId = c.Int(),
                        ManagerComment = c.String(),
                        SubmittedOn = c.DateTime(nullable: false),
                        LastModifiedOn = c.DateTime(nullable: false),
                        Employee_UserId = c.Int(),
                    })
                .PrimaryKey(t => t.LeaveRequestId)
                .ForeignKey("dbo.Users", t => t.Employee_UserId)
                .ForeignKey("dbo.LeaveTypes", t => t.LeaveTypeId, cascadeDelete: true)
                .Index(t => t.LeaveTypeId)
                .Index(t => t.Employee_UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false),
                        PasswordHash = c.String(nullable: false),
                        FullName = c.String(),
                        Role = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreatedOn = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.UserId);
            
            CreateTable(
                "dbo.LeaveTypes",
                c => new
                    {
                        LeaveTypeId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        DefaultEntitlementDaysPerYear = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LeaveTypeId);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        NotificationId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Message = c.String(),
                        IsRead = c.Boolean(nullable: false),
                        CreatedOn = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.NotificationId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LeaveRequests", "LeaveTypeId", "dbo.LeaveTypes");
            DropForeignKey("dbo.LeaveRequests", "Employee_UserId", "dbo.Users");
            DropIndex("dbo.LeaveRequests", new[] { "Employee_UserId" });
            DropIndex("dbo.LeaveRequests", new[] { "LeaveTypeId" });
            DropIndex("dbo.LeaveBalances", new[] { "EmployeeId", "LeaveTypeId", "Year" });
            DropTable("dbo.Notifications");
            DropTable("dbo.LeaveTypes");
            DropTable("dbo.Users");
            DropTable("dbo.LeaveRequests");
            DropTable("dbo.LeaveBalances");
            DropTable("dbo.AuditLogs");
        }
    }
}
