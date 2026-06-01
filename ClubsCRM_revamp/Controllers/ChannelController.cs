using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using ClubsCRM.Services;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.SessionState;
using WebApplication.Common;
using System.Drawing;
using NPOI.HSSF.UserModel;
using System.Globalization;
using ClubsCRM.Model.Model.Table;
using WebApplication.Models;
using System.Net.Http;
using ClubsAPI.Common;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Utilities;
using System.Configuration;
using NPOI.SS.Util;

namespace WebApplication.Controllers
{
    public class ChannelController : BaseController
    {
        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100" },
            new SelectListItem { Text = "Enable", Value = "1" },
            new SelectListItem { Text = "Disable", Value = "0" },
        };


        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            ListChannelViewModel model = new ListChannelViewModel();
            model.status = 100;
            if (Session["search_status"] != null && isBack == 1)
            {

                model.title = Session["search_title"].ToString();
                model.status = Convert.ToInt16(Session["search_status"]);
                model.lst_channel = ConvertToViewModel(_channel_services.SearchChannel(model.title, model.status));
            }

            model.lst_status = lstStatus;

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ListChannelViewModel model)
        {

            Session["search_title"] = model.title != null? model.title : "";
            Session["search_status"] = model.status != 0 ? model.status : 100;
            model.lst_channel = ConvertToViewModel(_channel_services.SearchChannel(model.title, model.status));
            model.lst_status = lstStatus;
            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult ChannelCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult ChannelCreate(Channel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";

            if (ModelState.IsValid)
            {
                model.channel_type = "type_a";
                model.lastModifiedBy = _system_user.id;
                model.lastModifiedTime = DateTime.Now;
                int location_id = _channel_services.ChannelCreate(model);
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
                return View();
            }
            else
            {
                return View(model);
            }

        }


        public List<ChannelViewModel> ConvertToViewModel(List<Channel> lst_channel)
        {
            List<ChannelViewModel> lst_view_model = new List<ChannelViewModel>();
            for(int iCounter = 0; iCounter < lst_channel.Count; iCounter ++)
            {
                ChannelViewModel channel = new ChannelViewModel()
                {
                    id = lst_channel[iCounter].id,
                    title_tc = lst_channel[iCounter].title_tc,
                    title_eng = lst_channel[iCounter].title_eng,
                    channel_type = lst_channel[iCounter].channel_type,
                    description_tc = lst_channel[iCounter].description_tc,
                    description_eng = lst_channel[iCounter].description_eng,
                    status = lst_channel[iCounter].status,
                    sort_order = lst_channel[iCounter].sort_order,
                    lastModifiedBy = lst_channel[iCounter].lastModifiedBy,
                    lastModifiedTime = lst_channel[iCounter].lastModifiedTime,
                    district = lst_channel[iCounter].district
                };

                if (lst_channel[iCounter].status == 1)
                {
                    if (iCounter > 0)
                    {
                        channel.pre_id = lst_channel[iCounter - 1].id;
                    }

                    if (iCounter < lst_channel.Count - 1)
                    {
                        channel.next_id = lst_channel[iCounter + 1].id;
                    }
                }
                lst_view_model.Add(channel);
            }
            return lst_view_model;
        }


        [CustomAttribte("Read")]
        public ActionResult ChannelUpdate(int id = 0)
        {

            Channel channel = _channel_services.GetChannelById(id);

            if (channel != null)
            {
                return View(channel);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult ChannelUpdate(Channel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";

       
            if (ModelState.IsValid)
            {
                model.lastModifiedBy = _system_user.id;
                model.lastModifiedTime = DateTime.Now;
                bool result = _channel_services.UpdateChannelById(model);
                if (result)
                {
                    ViewBag.Error = false;
                    ViewBag.Message = "Record Updated";
                    ModelState.Clear();
                }
            }

            return View(model);
        }



        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DeleteChannel (int id)
        {
            Channel channel = _channel_services.GetChannelById(id);
            channel.status = 0;
            channel.lastModifiedBy = _system_user.id;
            channel.lastModifiedTime = DateTime.Now;
            bool result = _channel_services.ChannelDelete(channel);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult UpdateDisplayOrder(SwapDisplayOder model)
        {
            Channel org_record = _channel_services.GetChannelById(model.org_id);
            Channel swap_record = _channel_services.GetChannelById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.sort_order;
                org_record.sort_order = swap_record.sort_order;
                swap_record.sort_order = org_sort_order;
                _channel_services.UpdateChannelById(org_record);
                _channel_services.UpdateChannelById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Read")]
        public ActionResult ExportToExcel()
        {
            List<Channel> lst_channel = _channel_services.GetAllChannelList();

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);


            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Title (TC)");
            headerRow.CreateCell(2).SetCellValue("Title (EN)");
            headerRow.CreateCell(3).SetCellValue("Description (TC)");
            headerRow.CreateCell(4).SetCellValue("Description (EN)");
            headerRow.CreateCell(5).SetCellValue("District");
            headerRow.CreateCell(6).SetCellValue("Sort Order");
            headerRow.CreateCell(7).SetCellValue("Status");


      

            if (lst_channel != null)
            {
                foreach (var item in lst_channel)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.title_tc);
                    dataRow.CreateCell(2).SetCellValue(item.title_eng);
                    dataRow.CreateCell(3).SetCellValue(item.description_tc);
                    dataRow.CreateCell(4).SetCellValue(item.description_eng);
                    dataRow.CreateCell(5).SetCellValue(item.district);
                    dataRow.CreateCell(6).SetCellValue(item.sort_order);
                    dataRow.CreateCell(7).SetCellValue(item.status.ToString());
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "channel.xlsx");
        }


    }
}

