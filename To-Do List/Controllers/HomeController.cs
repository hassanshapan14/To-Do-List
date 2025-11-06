using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using To_Do_List.Data;
using To_Do_List.Models;


namespace To_Do_List.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext dbContext = new ApplicationDbContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult CreateName()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateName(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                ViewBag.Error = "Please Enter Your Name!";
                return View();
            }

            /*save name for one day*/
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(1),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict
            };
            Response.Cookies.Append("UserName", userName, options);

            return RedirectToAction("CreateTask");
        }


        [HttpGet]
        public IActionResult CreateTask()
        {
            string? userName = Request.Cookies["UserName"];

            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction(nameof(CreateName));
            }

            ViewBag.UserName = userName;
            return View(new ToDoList());
        }

        [HttpPost]
        public IActionResult CreateTask(ToDoList newTask)
        {
            if (!ModelState.IsValid)
            {
                string? userName = Request.Cookies["UserName"];
                ViewBag.UserName = userName;
                return View(newTask);
            }

            dbContext.to_Do_Lists.Add(newTask);
            dbContext.SaveChanges();

            ViewBag.Message = "Task Created Successfully";
            return RedirectToAction(nameof(TaskPage));
        }

        public IActionResult TaskPage()
        {
            var result = dbContext.to_Do_Lists.AsNoTracking().AsQueryable();

            return View(result.AsEnumerable());
        }

        [HttpGet]
        public IActionResult Edit([FromRoute] int id)
        {
     
            var toDoList = dbContext.to_Do_Lists.FirstOrDefault(e => e.Id == id);
            if (toDoList == null)
                return NotFound();

            return View(toDoList);
        }

        [HttpPost]
        public IActionResult Edit(ToDoList toDoList)
        {

            if (!ModelState.IsValid)
            {
                return View(toDoList);
            }
            dbContext.to_Do_Lists.Update(toDoList);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(TaskPage));

        }


        public IActionResult Delete(int id)
        {
            var category = dbContext.to_Do_Lists.FirstOrDefault(e => e.Id == id);
            if (category is null)
                return NotFound();

            dbContext.to_Do_Lists.Remove(category);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(TaskPage));

        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
