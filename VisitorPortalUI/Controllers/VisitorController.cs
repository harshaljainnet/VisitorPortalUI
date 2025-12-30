using Microsoft.AspNetCore.Mvc;
using System.Runtime;
using WebApplication4.Models;
using Host = WebApplication4.Models.Host;

namespace WebApplication4.Controllers
{
    public class VisitorController : Controller
    {

        private static readonly List<Visitor> _visitors = new();

        private static readonly List<VisitorRequest> _visitorRequests = new();


        private static VisitorSettings _settings = new VisitorSettings();

        // Simulated AD Users (master list)
        private static readonly List<Host> _adUsers = new()
    {
        new Host { Id = 1, Name = "Harshal Jain", Email = "Harshal.Jain@example.com", Mobile = "+91-1234567890" },
        new Host { Id = 2, Name = "Neha Patel", Email = "neha.patel@example.com", Mobile = "+91-1234567890" },
        new Host { Id = 3, Name = "Ravi Kumar", Email = "ravi.kumar@example.com", Mobile = "+91-1234567890" },
        new Host { Id = 4, Name = "Rahul Patil", Email = "rahul.patil@example.com", Mobile = "+91-1234567890" },
        new Host { Id = 4, Name = "Venkat C", Email = "venkat.c@example.com", Mobile = "+91-1234567890" }
    };

        // Hosts assigned in the portal
        private static readonly List<Host> _hosts = new();

        //public IActionResult Index()
        //{
        //    return View(); // Views/Visitor/Index.cshtml
        //}

        ////public IActionResult VisitorRegistration()
        ////{
        ////    //return View(); // Views/Visitor/VisitorRegistration.cshtml

        ////    ViewBag.Visitors = _visitors; // to display table if needed
        ////    return View();
        ////}

        //// Handle registration form submission
        //[HttpPost]
        //public IActionResult RegisterVisitor(Visitor visitor)
        //{
        //    if (visitor != null)
        //    {
        //        _visitors.Add(visitor);
        //        TempData["Message"] = "Visitor registered successfully!";
        //    }
        //    return RedirectToAction("VisitorRegistration");
        //}

        //public IActionResult VisitorList()
        //{
        //    return View(); // Views/Visitor/VisitorRegistration.cshtml
        //}

        //public IActionResult CheckIn()
        //{
        //    //return View(); // Views/Visitor/CheckIn.cshtml

        //    // Use the in-memory list from VisitorRegistration
        //    //ViewBag.RegisteredVisitors = _visitors; // _visitors from VisitorRegistration
        //    //return View();

        //    ViewBag.RegisteredVisitors = _visitors;   // master registered visitors
        //    ViewBag.VisitorRequests = _visitorRequests; // approved / checked-in requests

        //    // Pass hosts assigned in the portal
        //    ViewBag.Hosts = _hosts;

        //    return View();

        //}

        //[HttpPost]
        //public IActionResult SubmitRequest(VisitorRequest visitor)
        //{
        //    if (visitor != null)
        //    {
        //        visitor.Id = _visitorRequests.Count + 1;
        //        visitor.Status = "Approved";
        //        visitor.CheckInTime = "";
        //        _visitorRequests.Add(visitor);
        //    }

        //    return RedirectToAction("CheckIn");
        //}

        //[HttpPost]
        //public IActionResult CheckInVisitor(int id)
        //{
        //    var visitor = _visitorRequests.FirstOrDefault(v => v.Id == id);
        //    if (visitor != null && visitor.Status == "Approved")
        //    {
        //        visitor.Status = "CheckedIn";
        //        visitor.CheckInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        //    }
        //    return RedirectToAction("CheckIn");
        //}

        //public IActionResult CheckOut()
        //{
        //    //return View(); // Views/Visitor/CheckOut.cshtml

        //    // Get only visitors who are currently checked in
        //    var checkedInVisitors = _visitorRequests.Where(v => v.Status == "CheckedIn").ToList();
        //    return View(checkedInVisitors); // Pass the list to the view
        //}

        //[HttpPost]
        //public IActionResult CheckOutVisitor(int id)
        //{
        //    //var visitor = _visitorRequests.FirstOrDefault(v => v.Id == id && v.Status == "CheckedIn");
        //    //if (visitor != null)
        //    //{
        //    //    // Remove visitor from the in-memory list on check-out
        //    //    _visitorRequests.Remove(visitor);
        //    //}
        //    //return RedirectToAction("CheckOut");

        //    var visitor = _visitorRequests.FirstOrDefault(v => v.Id == id && v.Status == "CheckedIn");
        //    if (visitor != null)
        //    {
        //        visitor.Status = "CheckedOut";
        //        visitor.CheckOutTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        //    }
        //    return RedirectToAction("CheckOut");
        //}

        //public IActionResult PreApproved()
        //{
        //    return View(); // Views/Visitor/PreApprovedVisitors.cshtml
        //}

        //public IActionResult VisitorLogs()
        //{
        //    //return View(); // Views/Visitor/VisitorLogs.cshtml

        //    // Return all visitor requests (both checked-in and checked-out)
        //    //var allVisitors = _visitorRequests.Select(v => new
        //    //{
        //    //    v.Id,
        //    //    v.Name,
        //    //    v.Company,
        //    //    v.Type,
        //    //    v.Host,
        //    //    v.Purpose,
        //    //    CheckIn = v.CheckInTime,
        //    //    CheckOut = v.Status == "CheckedIn" ? "" : DateTime.Now.ToString("yyyy-MM-dd HH:mm") // optional placeholder
        //    //}).ToList();

        //    //ViewBag.VisitorLogs = allVisitors;
        //    //return View();

        //    var allVisitors = _visitorRequests.Select(v => new
        //    {
        //        v.Id,
        //        v.Name,
        //        v.Company,
        //        v.Type,
        //        v.Host,
        //        v.Purpose,
        //        CheckIn = v.CheckInTime,
        //        CheckOut = v.CheckOutTime ?? "" // show actual check-out if done
        //    }).ToList();

        //    ViewBag.VisitorLogs = allVisitors;
        //    return View();
        //}

        ////public IActionResult Settings()
        ////{
        ////    return View(_settings);
        ////}

        //[HttpPost]
        //public IActionResult SaveNotification(VisitorSettings model)
        //{
        //    _settings.EnableEmail = model.EnableEmail;
        //    _settings.EnableSMS = model.EnableSMS;
        //    _settings.NotifyEmail = model.NotifyEmail;
        //    _settings.NotifySMS = model.NotifySMS;

        //    TempData["Message"] = "Notification settings saved!";
        //    return RedirectToAction("Settings");
        //}

        //[HttpPost]
        //public IActionResult SaveLimits(VisitorSettings model)
        //{
        //    _settings.MaxVisitors = model.MaxVisitors;
        //    _settings.AllowedTypes = model.AllowedTypes ?? new List<string>();
        //    _settings.VisitHours = model.VisitHours;

        //    TempData["Message"] = "Visitor limits saved!";
        //    return RedirectToAction("Settings");
        //}

        //[HttpPost]
        //public IActionResult SaveMisc(VisitorSettings model)
        //{
        //    _settings.BadgeTemplate = model.BadgeTemplate;
        //    _settings.MaxVisitDuration = model.MaxVisitDuration;

        //    TempData["Message"] = "Miscellaneous settings saved!";
        //    return RedirectToAction("Settings");
        //}

        //public IActionResult UserManagement()
        //{
        //    ViewBag.ADUsers = _adUsers;  // for dropdown
        //    return View("UserManagement", _hosts);
        //    //return View();
        //}

        //// Add / Assign host
        //[HttpPost]
        //public IActionResult AddHost(int userId, string role, bool? isActive)
        //{
        //    if (_hosts.Any(h => h.Id == userId))
        //    {
        //        TempData["Error"] = "This user is already assigned as host.";
        //        return RedirectToAction("UserManagement");
        //    }

        //    var adUser = _adUsers.FirstOrDefault(u => u.Id == userId);
        //    if (adUser == null)
        //    {
        //        TempData["Error"] = "Invalid user selection.";
        //        return RedirectToAction("UserManagement");
        //    }

        //    var newHost = new Host
        //    {
        //        Id = adUser.Id,
        //        Name = adUser.Name,
        //        Email = adUser.Email,
        //        Mobile = adUser.Mobile,
        //        Role = role,
        //        IsActive = isActive == true  // <--- important
        //    };

        //    _hosts.Add(newHost);

        //    return RedirectToAction("UserManagement");
        //}

        //// Toggle Active
        //[HttpPost]
        //public IActionResult ToggleActive(int id, bool? isActive)
        //{
        //    var host = _hosts.FirstOrDefault(h => h.Id == id);
        //    if (host != null)
        //    {
        //        host.IsActive = isActive == true; // <--- important
        //    }
        //    return RedirectToAction("UserManagement");
        //}


        //public IActionResult HostApproval()
        //{
        //    return View(); // Views/Visitor/HostApproval.cshtml
        //}

        //public IActionResult SecurityDashboard()
        //{
        //    return View(); // Views/Visitor/SecurityDashboard.cshtml
        //}

        //public IActionResult EmergencyEvacuationList()
        //{
        //    return View(); // Views/Visitor/EmergencyEvacuationList.cshtml
        //}

        //public IActionResult Reports()
        //{
        //    return View(); // Views/Visitor/Reports.cshtml
        //}
    }
}
