using Microsoft.AspNetCore.Mvc;

namespace OMSUI.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        //public IActionResult GetDepartmentByIdAndName(int deptId,string deptName)
        //{
        //        return View();
        //}
        public IActionResult GetDepartmentByIdAndName()
        {
            int deptId = int.Parse(Request.Query["deptId"].ToString());
            string deptName = Request.Query["deptName"].ToString();

            string msg = "Record got successfully inserted";
            //ViewData["val"] = msg;
            ViewBag.val = msg;
            TempData["val"] = msg;
            return View();
        }
        //public IActionResult CreateDepartment(int deptId,string deptName)
        //{

        //    return View();
        //}
        public IActionResult CreateDepartment()
        {
                int deptId = int.Parse(Request.Form["deptId"].ToString());
                string deptName = Request.Form["deptName"].ToString();
            string msg = "Record got successfully inserted";
            ViewData["val"] = msg;

            return View();
        }
    }
}
