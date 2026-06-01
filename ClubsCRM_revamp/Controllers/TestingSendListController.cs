using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication.Models;
using ClubsCRM.Model.Model;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;



namespace WebApplication.Controllers
{
    public class TestingSendListController : Controller

    {
        private TestingSendListSevices _testingSendListSevices = new TestingSendListSevices();

 
        public ActionResult List(int nav = 0)
        {
            TestingSendListViewModel model = new TestingSendListViewModel();
            List<Testing_SendList> lst_sendList = _testingSendListSevices.GetSendList();
            model.sendViewModels = lst_sendList;

            if (Session["search_sendList_name"] != null)
            {
                model.name = Session["search_sendList_name"].ToString();
                model.contact = Session["search_sendList_contact"].ToString();
                model.type = (int)Session["search_sendList_type"];
                List<Testing_SendList> sendLists = _testingSendListSevices.SearchSendList(model.name, model.contact, model.type);
                model.sendViewModels = sendLists;
            }

            return View("TestingSendList", model);
        }

        [HttpPost]
        public ActionResult List(TestingSendListViewModel vm)
        {
            List<Testing_SendList> sendList = _testingSendListSevices.SearchSendList(vm.name, vm.contact, vm.type);
            Session["search_sendList_name"] = vm.name != null ? vm.name : "";
            Session["search_sendList_contact"] = vm.contact != null ? vm.contact : "";
            Session["search_sendList_type"] = vm.type != null ? vm.type : 100;
            vm.sendViewModels = sendList;

            return View("TestingSendList", vm);
        }

        [CustomAttribte("Update")]
        public ActionResult SendListCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult SendListCreate(TestingSendViewModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (ModelState.IsValid)
            {
                Testing_SendList sendList = new Testing_SendList
                {
                    id = model.id,
                    name = model.name,
                    contact = model.contact,
                    type = model.type
                };

                ViewBag.Error = false;
                int id = _testingSendListSevices.SendListCreate(sendList);

                ViewBag.Message = "Record created";
                ModelState.Clear();
            }
            else
            {
                var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .ToList();
                foreach (var errorMessage in errorMessages)
                {
                    ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
                }

            }
            return View();
        }

        public ActionResult SendListUpdate(int id)
        {
            Testing_SendList sendList = _testingSendListSevices.GetSendListById(id);
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (sendList != null)
            {
                TestingSendViewModel model = new TestingSendViewModel
                {
                    name = sendList.name,
                    contact = sendList.contact,
                    type = sendList.type,
                    id = sendList.id
                };

                return View(model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public ActionResult SendListUpdate(TestingSendViewModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (ModelState.IsValid)
            {
                ViewBag.Error = false;

                Testing_SendList sendList = new Testing_SendList
                {
                    id = model.id,
                    name = model.name,
                    contact = model.contact,
                    type = model.type
                };

                Testing_SendList result = _testingSendListSevices.UpdateContactById(sendList);
                ViewBag.Message = "Record updated";
                ModelState.Clear();

            }
            else
            {
                var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .ToList();
                foreach (var errorMessage in errorMessages)
                {
                    ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
                }

            }

            return View(model);

        }

        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult DeleteSendList(int id)
        {
            bool result = false;
            result = _testingSendListSevices.DeleteSendListById(id);
            string msg_result = "Your message successfuly sent!";
            if (result == false)
            {
                msg_result = "delete record failure !";
            }
            return Json(new { success = result, responseText = msg_result }, JsonRequestBehavior.AllowGet);
        }


    }
}