using bhatti2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace bhatti2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public CustomerContext CC;
        

        public HomeController(ILogger<HomeController> logger, CustomerContext CC)
        {
            _logger = logger;
            this.CC = CC;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Customer cr)
        {
            CC.Customers.Add(cr);
            CC.SaveChanges();
            ViewData["x"] = "Register Successfull";
            return RedirectToAction("Index");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Customer ck)
        {
            var k = CC.Customers.Where(x => x.cname == ck.cname && x.cpass == ck.cpass).SingleOrDefault();
            if (k == null)
            {
                ViewData["x"] = "Login Fail";
            }
            else
            {
                HttpContext.Session.SetInt32("cid", k.cid);
                ViewData["y"] = "Login Successfull";
                return RedirectToAction("Order");
            }
            return View();
        }


        public IActionResult Order()
        {
            return View();
        }
        public IActionResult Bread()
        {
           
            return View();
        }

        [HttpPost]
        public IActionResult Bread(Bread b1)
        {
            int? cid = HttpContext.Session.GetInt32("cid");

            if (cid == null)
            {
                // If user not logged in, redirect to login
                return RedirectToAction("Login");
            }

            // ✅ Assign the logged-in customer's ID
            b1.cid = cid;

            b1.Breadamount = b1.Breadquantity * b1.Breadrate;
            CC.Breads.Add(b1);
            CC.SaveChanges();

            ViewData["b"] = b1.Breadamount;
            ViewData["success"] = "Your Order is Placed";
            return View(b1);
        }


        public IActionResult Thokla()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Thokla(Thokla t1)
        {
            int? cid = HttpContext.Session.GetInt32("cid");

            if (cid == null)
            {
                return RedirectToAction("Login");
            }

            // ✅ Assign the logged-in customer's ID
            t1.cid = cid;

            t1.Thoklaamount = t1.Thoklaquantity * t1.Thoklarate;
            CC.Thoklas.Add(t1);
            CC.SaveChanges();

            ViewData["b"] = t1.Thoklaamount;
            ViewData["success"] = "Your Order is Placed";
            return View(t1);

        }

      


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
