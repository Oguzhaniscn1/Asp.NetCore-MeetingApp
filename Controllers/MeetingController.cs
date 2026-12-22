
using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeetingApp.Controllers
{
    public class MeetingController : Controller
    {


        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(UserInfo model)
        {
            if (ModelState.IsValid) { 
                Repository.CreateUser(model);
                ViewBag.UserCount=Repository.Users.Where(i=>i.WillAttend==true).Count();
                return View("Thanks",model);
            }
            else
            {
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult List()
        {
            
            return View(Repository.Users);
        }



        //meeting/detail/1,2
        [HttpGet]
        public IActionResult Details(int id)
        {
            var user = Repository.GetById(id);
            return user == null ? NotFound() : View(user);
        }



    }
}
