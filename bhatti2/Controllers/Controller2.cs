using bhatti2.Models;
using Microsoft.AspNetCore.Mvc;

namespace bhatti2.Controllers
{
    public class Controller2 : HomeController
    {
        private readonly ILogger<Controller2> _logger;
        private readonly CustomerContext _context;

        // ✅ Pass dependencies to base class constructor
        public Controller2(ILogger<Controller2> logger, CustomerContext CC)
            : base(logger, CC)
        {
            _logger = logger;
           this. CC = CC;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RegisterOwner()
        {

            return View();
        }

        [HttpPost]
        public IActionResult RegisterOwner(Owner os)
        {
            CC.Owners.Add(os);
            CC.SaveChanges();
            ViewData["x"] = "Registered Successfully";

            return View();
        }
    
        public IActionResult LoginOwner()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginOwner(Owner or)
        {
            var l = CC.Owners.Where(x => x.oname == or.oname && x.opass == or.opass).SingleOrDefault();

            if(l == null)
            {
                ViewData["x"] = "Login Failed";
            }
            else
            {
                HttpContext.Session.SetInt32("cid", l.oid);
                ViewData["y"] = "Login Successfull";
                return RedirectToAction("OwnerDashboard");
            }

                return View();
        }

        public IActionResult OwnerDashboard()
        {
            return View();
        }
        public IActionResult BreadOrder()
        {
            var x = CC.Breads.ToList();

            return View(x);

        }
        public IActionResult ThoklaOrder()
        {
            var y = CC.Thoklas.ToList();

            return View(y);

        }

        public IActionResult ShowThokla()
         {
            var y = CC.Thoklas.ToList();

            return View(y);
        }

        public IActionResult ShowBread()
        {
            var x = CC.Breads.ToList();

            return View(x);
        }
        public IActionResult ShowCustomer()
        {
            var z = CC.Customers.ToList();
            return View(z);
        }
    }
}
