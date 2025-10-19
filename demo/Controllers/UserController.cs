using demo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;


namespace demo.Controllers
{
    public class UserController : Controller //Controler kế thừa từ Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly DbConfigContext _context;

        public UserController(DbConfigContext context)
        {
            _context = context;
        }


      // trả danh sách User cho View (Views/User/Index.cshtml)
       public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(user);
        }

    }
}