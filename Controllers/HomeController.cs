using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace WebApplication9.Controllers
{
    public class HomeController : Controller
    {
       

     

       
        public ActionResult CISF()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Access_Card_Collection()
        {
          

            return View();
        }

        public ActionResult GP_Suspension()
        {
         

            return View();
        }
        public ActionResult EIC_GP_Request()
        {

            return View();
        }

        public ActionResult Welder_Qualification_Test()
        {

            return View();
        }

        public ActionResult Workers_Vertigo_Details()
        {

            return View();
        }
        public ActionResult Authorization_Entry()
        {

            return View();
        }
        public ActionResult Departmental_Authorization_Entry()
        {

            return View();
        }
        public ActionResult List_of_PO()
        {

            return View();
        }
        public ActionResult List_of_Pending_PO()
        {

            return View();
        }
        public ActionResult PO_Pending_for_Vertigo_Test()
        {

            return View();
        }
        
    }
}