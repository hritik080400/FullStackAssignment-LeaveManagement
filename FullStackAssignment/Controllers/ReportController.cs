using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using FullStackAssignment.Models;

namespace FullStackAssignment.Controllers
{
    public class ReportController : Controller
    {
        private Data.AppDbContext db = new Data.AppDbContext();

        public ActionResult Index(int? employeeId)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            int currentUserId = (int)Session["UserId"];
            string userRole = Session["UserRole"].ToString();

            // If manager, allow selecting employee; otherwise, show self.
            int targetId = (userRole == "Manager" && employeeId.HasValue) ? employeeId.Value : currentUserId;

            var user = db.Users.Find(targetId);
            if (user == null) return RedirectToAction("Index");

            var balances = db.LeaveBalances
                .Include(x => x.LeaveType)
                .Where(x => x.EmployeeId == targetId && x.Year == DateTime.Today.Year)
                .ToList();

            ViewBag.EmployeeName = user.FullName;
            ViewBag.SelectedEmployeeId = targetId;

            if (userRole == "Manager")
            {
                ViewBag.Employees = new SelectList(db.Users.Where(u => u.IsActive), "UserId", "FullName", targetId);
            }

            return View(balances);
        }

        public ActionResult ExportCsv(DateTime? fromDate, DateTime? toDate)
        {
            var query = db.LeaveRequests.Include(u => u.Employee).Include(l => l.LeaveType).AsQueryable();

            if (fromDate.HasValue) query = query.Where(x => x.FromDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(x => x.ToDate <= toDate.Value);

            var data = query.ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("RequestID,Employee,LeaveType,From,To,Days,Status,Reason,SubmittedOn");

            foreach (var item in data)
            {
                csv.AppendLine($"{item.LeaveRequestId},{item.Employee.FullName},{item.LeaveType.Name},{item.FromDate:yyyy-MM-dd},{item.ToDate:yyyy-MM-dd},{item.Days},{item.Status},\"{item.Reason.Replace("\"", "'")}\",{item.SubmittedOn:g}");
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"LeaveRequests_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}