using Microsoft.AspNetCore.Mvc;
using ControllersExample.Models;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace ControllersExample.Controllers
{
    [Controller]

    public class HomeController : Controller
    {
        [Route("/home")]
        [Route("/")]

        public ContentResult Index()
        {
            //return Content("Hello from Index", "text/plain"); 
            //new ContentResult()
            //{
            //    Content = "Hello from Index",
            //    ContentType = "text/plain"
            //};

            return Content("<h1>Welcome</h1> <h2>Hello from Index</h2>", "text/html");
        }
        [Route("/person")]
        public JsonResult Person()
        {
            Person person = new Person()
            {
                Id = new Guid(),
                FirstName = "James",
                LastName = "Harden",
                Age = 25
            };

            return Json(person);
        }
        [Route("/file-download")]
        public VirtualFileResult FileDownload()
        {
            return new VirtualFileResult("/Heidelberg.pdf", "application/pdf");
        }
        [Route("/file-download2")]
        public PhysicalFileResult FileDownload2()
        {
            return new PhysicalFileResult(@"C:\Users\User\Desktop\Heidelberg.pdf", "application/pdf");
        }
        [Route("file-download3")]
        public FileContentResult FileDownload3()
        {
            byte[] bytes = System.IO.File.ReadAllBytes(@"C:\Users\User\Desktop\Heidelberg.pdf");
            return File(bytes, "application/pdf");
        }

    }  
}
