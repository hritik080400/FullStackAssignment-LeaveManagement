namespace FullStackAssignment.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<FullStackAssignment.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(FullStackAssignment.Data.AppDbContext context)
        {
            // 1. Seed LeaveTypes
            context.LeaveTypes.AddOrUpdate(
                lt => lt.Name,
                new Models.LeaveType { Name = "Annual", DefaultEntitlementDaysPerYear = 18 },
                new Models.LeaveType { Name = "Sick", DefaultEntitlementDaysPerYear = 12 },
                new Models.LeaveType { Name = "Unpaid", DefaultEntitlementDaysPerYear = 0 }
            );

            // 2. Seed Users
            context.Users.AddOrUpdate(
                u => u.Email,
                new Models.User { FullName = "Alice Gupta", Email = "alice@example.com", PasswordHash = "Alice123", Role = "Employee", IsActive = true, CreatedOn = DateTime.Now },
                new Models.User { FullName = "Bob Singh", Email = "bob.manager@example.com", PasswordHash = "Bob123", Role = "Manager", IsActive = true, CreatedOn = DateTime.Now }
            );

            context.SaveChanges();

            // 3. Get generated IDs
            var annualType = context.LeaveTypes.First(t => t.Name == "Annual");
            var alice = context.Users.First(u => u.Email == "alice@example.com");
            var bob = context.Users.First(u => u.Email == "bob.manager@example.com");

            // 4. Seed LeaveBalances
            context.LeaveBalances.AddOrUpdate(
                lb => new { lb.EmployeeId, lb.LeaveTypeId, lb.Year },
                new Models.LeaveBalance { EmployeeId = alice.UserId, LeaveTypeId = annualType.LeaveTypeId, Year = 2025, EntitlementDays = 18, UsedDays = 2 }
            );

            // 5. Seed LeaveRequests
            context.LeaveRequests.AddOrUpdate(
                lr => lr.Reason, // Using Reason as a simple unique check for seed data
                new Models.LeaveRequest
                {
                    EmployeeId = alice.UserId,
                    LeaveTypeId = annualType.LeaveTypeId,
                    FromDate = new DateTime(2025, 2, 10),
                    ToDate = new DateTime(2025, 2, 12),
                    Days = 3,
                    Reason = "Medical appointment and rest.",
                    Status = "Pending",
                    SubmittedOn = DateTime.Now,
                    LastModifiedOn = DateTime.Now
                },
                new Models.LeaveRequest
                {
                    EmployeeId = alice.UserId,
                    LeaveTypeId = annualType.LeaveTypeId,
                    FromDate = new DateTime(2025, 1, 15),
                    ToDate = new DateTime(2025, 1, 16),
                    Days = 2,
                    Reason = "Personal work.",
                    Status = "Approved",
                    ManagerId = bob.UserId,
                    ManagerComment = "Approved.",
                    SubmittedOn = new DateTime(2025, 1, 10),
                    LastModifiedOn = new DateTime(2025, 1, 12)
                }
            );
        }
    }
}
