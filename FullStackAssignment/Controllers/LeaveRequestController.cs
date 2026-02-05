using FullStackAssignment.Data;
using FullStackAssignment.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

public class LeaveRequestController : Controller
{
    AppDbContext db = new AppDbContext();

    // ================= DASHBOARD =================

    public ActionResult Index(string status, string search, DateTime? fromDate, DateTime? toDate, int page = 1)
    {
        int pageSize = 10;

        var query = db.LeaveRequests
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .AsQueryable();

        // Filters
        if (!string.IsNullOrEmpty(status) && status != "All")
            query = query.Where(x => x.Status == status);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.Employee.FullName.Contains(search) || x.LeaveRequestId.ToString() == search);

        if (fromDate.HasValue)
            query = query.Where(x => x.FromDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.ToDate <= toDate.Value);

        int totalCount = query.Count();

        var data = query
            .OrderByDescending(x => x.SubmittedOn)
            .ThenByDescending(x => x.FromDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        ViewBag.Page = page;
        ViewBag.Status = status;
        ViewBag.Search = search;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

        return View(data);
    }

    // ================= CREATE =================

    public ActionResult Create()
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        LoadDropdowns();
        var model = new LeaveRequest
        {
            FromDate = DateTime.Today,
            ToDate = DateTime.Today,
            EmployeeId = (int)Session["UserId"]
        };
        return View(model);
    }

    [HttpPost]
    public ActionResult Create(LeaveRequest model)
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        LoadDropdowns();

        if (model.ToDate < model.FromDate)
            ModelState.AddModelError("ToDate", "To Date must be greater than or equal to From Date.");

        if (model.FromDate < DateTime.Today)
            ModelState.AddModelError("FromDate", "Dates must not be in the past.");

        if (string.IsNullOrEmpty(model.Reason) || model.Reason.Length < 10)
            ModelState.AddModelError("Reason", "Reason is required and must be at least 10 characters.");

        // Overlap validation
        bool overlap = db.LeaveRequests.Any(l =>
            l.EmployeeId == model.EmployeeId &&
            (l.Status == "Approved" || l.Status == "Pending") &&
            l.FromDate <= model.ToDate &&
            l.ToDate >= model.FromDate);

        if (overlap)
            ModelState.AddModelError("", "Overlapping leave request exists (Pending/Approved).");

        if (!ModelState.IsValid)
            return View(model);

        model.Status = "Pending";
        model.SubmittedOn = DateTime.Now;
        model.LastModifiedOn = DateTime.Now;

        db.LeaveRequests.Add(model);
        db.SaveChanges();

        TempData["msg"] = "Leave request submitted successfully!";
        return RedirectToAction("Index");
    }

    // ================= EDIT =================

    public ActionResult Edit(int id)
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        var req = db.LeaveRequests.Include(x => x.Employee).FirstOrDefault(x => x.LeaveRequestId == id);
        if (req == null || req.Status != "Pending" || (req.EmployeeId != (int)Session["UserId"] && Session["UserRole"].ToString() != "Manager"))
            return RedirectToAction("Index");

        LoadDropdowns();
        return View(req);
    }

    [HttpPost]
    public ActionResult Edit(LeaveRequest model)
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        var existing = db.LeaveRequests.Find(model.LeaveRequestId);
        if (existing == null || existing.Status != "Pending")
            return RedirectToAction("Index");

        LoadDropdowns();

        if (model.ToDate < model.FromDate)
            ModelState.AddModelError("ToDate", "To Date must be >= From Date.");

        if (!ModelState.IsValid)
        {
            model.Employee = db.Users.Find(model.EmployeeId);
            return View(model);
        }

        existing.LeaveTypeId = model.LeaveTypeId;
        existing.FromDate = model.FromDate;
        existing.ToDate = model.ToDate;
        existing.Days = model.Days;
        existing.Reason = model.Reason;
        existing.LastModifiedOn = DateTime.Now;

        db.SaveChanges();
        TempData["msg"] = "Leave request updated!";
        return RedirectToAction("Index");
    }

    // ================= WITHDRAW =================

    public ActionResult Withdraw(int id)
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        var req = db.LeaveRequests.Find(id);
        if (req != null && req.EmployeeId == (int)Session["UserId"] && req.Status == "Pending")
        {
            req.Status = "Withdrawn";
            req.LastModifiedOn = DateTime.Now;
            db.SaveChanges();
            TempData["msg"] = "Request withdrawn.";
        }
        return RedirectToAction("Index");
    }

    // ================= DETAILS =================

    public ActionResult Details(int id)
    {
        if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
        var req = db.LeaveRequests.Include(x => x.Employee).Include(x => x.LeaveType).FirstOrDefault(x => x.LeaveRequestId == id);
        if (req == null) return RedirectToAction("Index");
        return View(req);
    }

    // ================= APPROVAL =================

    public ActionResult Approval(int id)
    {
        if (Session["UserRole"]?.ToString() != "Manager") return RedirectToAction("Index");
        var req = db.LeaveRequests.Include(x => x.Employee).Include(x => x.LeaveType).FirstOrDefault(x => x.LeaveRequestId == id);
        if (req == null || req.Status != "Pending") return RedirectToAction("Index");
        return View(req);
    }

    [HttpPost]
    public ActionResult Approval(int id, string status, string comment)
    {
        if (Session["UserRole"]?.ToString() != "Manager") return RedirectToAction("Index");

        using (var tran = db.Database.BeginTransaction())
        {
            try
            {
                var req = db.LeaveRequests.Find(id);
                if (req == null || req.Status != "Pending") return RedirectToAction("Index");

                if (string.IsNullOrEmpty(comment))
                {
                    ModelState.AddModelError("comment", "Comment is required for approval/decline.");
                    return View(db.LeaveRequests.Include(x => x.Employee).Include(x => x.LeaveType).FirstOrDefault(x => x.LeaveRequestId == id));
                }

                req.Status = status;
                req.ManagerId = (int)Session["UserId"];
                req.ManagerComment = comment;
                req.LastModifiedOn = DateTime.Now;

                if (status == "Approved")
                {
                    var balance = db.LeaveBalances.FirstOrDefault(b =>
                        b.EmployeeId == req.EmployeeId &&
                        b.LeaveTypeId == req.LeaveTypeId &&
                        b.Year == req.FromDate.Year);

                    if (balance != null)
                        balance.UsedDays += req.Days;
                    else
                    {
                        // Create balance record if not exists? Usually seeded.
                    }
                }

                db.Notifications.Add(new Notification
                {
                    UserId = req.EmployeeId,
                    Message = $"Your leave request #{req.LeaveRequestId} has been {status}.",
                    IsRead = false,
                    CreatedOn = DateTime.Now
                });

                db.SaveChanges();
                tran.Commit();
                TempData["msg"] = $"Request {status.ToLower()} successfully.";
            }
            catch (Exception)
            {
                tran.Rollback();
                TempData["msg"] = "Error processing request.";
            }
        }
        return RedirectToAction("Index");
    }

    // ================= HELPER =================

    private void LoadDropdowns()
    {
        ViewBag.LeaveTypes = new SelectList(db.LeaveTypes, "LeaveTypeId", "Name");
        ViewBag.Users = new SelectList(db.Users, "UserId", "FullName");
    }
}
