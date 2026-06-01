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
    public class ProductController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            ListProductViewModel model = new ListProductViewModel();
            if (Session["search_product_code"] != null && isBack == 1)
            {
                model.product_code = Session["search_product_code"].ToString();
                model.lst_product = _product_services.SearchProductByProductCode(model.product_code);
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ListProductViewModel model)
        {
            Session["search_product_code"] = model.product_code != null? model.product_code : "";
            model.lst_product = _product_services.SearchProductByProductCode(model.product_code);
            return View("Index", model);
        }


        [CustomAttribte("Create")]
        public ActionResult ProductCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult ProductCreate(Product model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";

            if (!String.IsNullOrEmpty(model.ProductCode))
            {
                Product product = _product_services.GetProductByProductCode(model.ProductCode);
                if (product != null)
                {
                    ModelState.AddModelError("ProductCode", "Unique Product Code is required.");
                }
            }

            model.Cost = model.Cost == null ? 0 : model.Cost;
            model.Price = model.Price == null ? 0 : model.Price;
            model.InboxQty = model.InboxQty == null ? 0 : model.InboxQty;
            model.OutboxQty = model.OutboxQty == null ? 0 : model.OutboxQty;
            model.CartonQty = model.CartonQty == null ? 0 : model.CartonQty; 
            model.PalletQty = model.PalletQty == null ? 0 : model.PalletQty;
            model.SmallestQty = model.SmallestQty == null ? 0 : model.SmallestQty;
            model.UnitLength = model.UnitLength == null ? 0 : model.UnitLength;
            model.UnitWidth = model.UnitWidth == null ? 0 : model.UnitWidth;
            model.UnitHeight = model.UnitHeight == null ? 0 : model.UnitHeight;
            model.OuterLength = model.OuterLength == null ? 0 : model.OuterLength;
            model.OuterWidth = model.OuterWidth == null ? 0 : model.OuterWidth;
            model.OuterHeight = model.OuterHeight == null ? 0 : model.OuterHeight;
            model.NetWeight = model.NetWeight == null ? 0 : model.NetWeight;
            model.GrossWeight = model.GrossWeight == null ? 0 : model.GrossWeight;


            if (ModelState.IsValid)
            {
                model.CreatedBy = _system_user.id;
                model.CreatedDate = DateTime.Now;
                model.isDeleted = 0;
                bool result = _product_services.CreateProduct(model);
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
        public ActionResult ProductUpdate(int id = 0)
        {

            Product product = _product_services.GetProductById(id);

            if (product != null)
            {
                return View(product);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult ProductUpdate(Product model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";


            if (ModelState.IsValid)
            {
                model.UpdatedBy = _system_user.id;
                model.UpdatedDate = DateTime.Now;
                bool result = _product_services.ProductUpdate(model);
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
        public ActionResult ProductDelete (int id)
        {
            Product product = _product_services.GetProductById(id);
            product.isDeleted = 1;
            product.DeletedBy = _system_user.id;
            product.DeletedDate = DateTime.Now;
            bool result = _product_services.ProductDelete(product);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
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

