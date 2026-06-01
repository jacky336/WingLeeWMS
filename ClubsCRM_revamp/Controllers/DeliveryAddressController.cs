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
    public class DeliveryAddressController : BaseController
    {

        private static readonly List<DeliveryAddressOption> Options = new List<DeliveryAddressOption>
        {
            new DeliveryAddressOption { Value = "", Text = "" },
            new DeliveryAddressOption { Value = "WL1|ANY 00", Text = "Anywhere" },
            new DeliveryAddressOption { Value = "WL1|CN 00", Text = "China 中國" },
            new DeliveryAddressOption { Value = "WL1|CNBJ 00", Text = "China - Beijing 中國北京" },
            new DeliveryAddressOption { Value = "WL1|CNDG 01", Text = "China - Dong Guan 中國東莞" },
            new DeliveryAddressOption { Value = "WL1|CNGZ 00", Text = "China - Guangzhou 中國廣州" },
            new DeliveryAddressOption { Value = "WL1|CNQD 01", Text = "China - Qingdao 中國青島" },
            new DeliveryAddressOption { Value = "WL1|CNSZ 01", Text = "China - Shenzhen 中國深圳" },
            new DeliveryAddressOption { Value = "WL1|CNZZ 01", Text = "China - Suzhou 中國蘇州" },
            new DeliveryAddressOption { Value = "WL1|HK 28", Text = "Aberdeen – 香港仔" },
            new DeliveryAddressOption { Value = "WL1|HK 23", Text = "Admiralty – 金鍾" },
            new DeliveryAddressOption { Value = "WL1|HK 14", Text = "Causeway Bay – 銅鑼灣" },
            new DeliveryAddressOption { Value = "WL1|HK 22", Text = "Central – 中環" },
            new DeliveryAddressOption { Value = "WL1|HK 03", Text = "Chai Wan – 柴灣" },
            new DeliveryAddressOption { Value = "WL1|HK 18", Text = "Cheung Chau – 長洲" },
            new DeliveryAddressOption { Value = "WL1|HK 19", Text = "Discovery Bay – 愉景灣" },
            new DeliveryAddressOption { Value = "WL1|HK 10", Text = "Fortress Hill – 炮台山" },
            new DeliveryAddressOption { Value = "WL1|HK 13", Text = "Happy Valley – 快活谷" },
            new DeliveryAddressOption { Value = "WL1|HK 04", Text = "Heng Fa Chuen – 杏花村" },
            new DeliveryAddressOption { Value = "WL1|HK 00", Text = "Hong Kong - 香港" },
            new DeliveryAddressOption { Value = "WL1|HK 24", Text = "Kenny Town – 堅尼地城" },
            new DeliveryAddressOption { Value = "WL1|HK 16", Text = "Lamma Island – 南丫島" },
            new DeliveryAddressOption { Value = "WL1|HK 17", Text = "Lantau Island – 大嶼山" },
            new DeliveryAddressOption { Value = "WL1|HK 25", Text = "Mid Level – 半山" },
            new DeliveryAddressOption { Value = "WL1|HK 09", Text = "North Point – 北角" },
            new DeliveryAddressOption { Value = "WL1|HK 27", Text = "Pok Fu Lam – 薄扶林" },
            new DeliveryAddressOption { Value = "WL1|HK 08", Text = "Quarry Bay–魚涌" },
            new DeliveryAddressOption { Value = "WL1|HK 29", Text = "Repluse Bay – 淺水灣" },
            new DeliveryAddressOption { Value = "WL1|HK 31", Text = "Sai Wan - 西環" },
            new DeliveryAddressOption { Value = "WL1|HK 06", Text = "Sai Wan Ho –西灣河" },
            new DeliveryAddressOption { Value = "WL1|HK 21", Text = "Sai Ying Pun – 西營盤" },
            new DeliveryAddressOption { Value = "WL1|HK 05", Text = "Shau Kei Wan -  筲箕灣" },
            new DeliveryAddressOption { Value = "WL1|HK 01", Text = "Shek O – 石澳" },
            new DeliveryAddressOption { Value = "WL1|HK 32", Text = "Shek Tong Tsui - 石塘咀" },
            new DeliveryAddressOption { Value = "WL1|HK 20", Text = "Sheung Wan – 上環" },
            new DeliveryAddressOption { Value = "WL1|HK 02", Text = "Siu Sai Wan  - 小西灣" },
            new DeliveryAddressOption { Value = "WL1|HK 30", Text = "Stanley – 赤柱" },
            new DeliveryAddressOption { Value = "WL1|HK 12", Text = "Tai Hang – 大坑" },
            new DeliveryAddressOption { Value = "WL1|HK 07", Text = "Tai Koo – 太古" },
            new DeliveryAddressOption { Value = "WL1|HK 26", Text = "The Peak – 山頂" },
            new DeliveryAddressOption { Value = "WL1|HK 11", Text = "Tin Hau – 天后" },
            new DeliveryAddressOption { Value = "WL1|HK 15", Text = "Wan Chai – 灣仔" },
            new DeliveryAddressOption { Value = "WL1|KL 02", Text = "Cheung Sha Wan – 長沙灣" },
            new DeliveryAddressOption { Value = "WL1|KL 25", Text = "Choi Hung – 彩虹" },
            new DeliveryAddressOption { Value = "WL1|KL 32", Text = "Clear Water Bay – 清水灣" },
            new DeliveryAddressOption { Value = "WL1|KL 24", Text = "Diamond Hill – 鑽石山" },
            new DeliveryAddressOption { Value = "WL1|KL 14", Text = "Ho Man Tin – 何文田" },
            new DeliveryAddressOption { Value = "WL1|KL 12", Text = "Hung Hom – 紅磡" },
            new DeliveryAddressOption { Value = "WL1|KL 10", Text = "Jordan – 佐敦" },
            new DeliveryAddressOption { Value = "WL1|KL 23", Text = "Kai Tak – 啟德" },
            new DeliveryAddressOption { Value = "WL1|KL 26", Text = "Kowloon Bay – 九龍灣" },
            new DeliveryAddressOption { Value = "WL1|KL 19", Text = "Kowloon City – 九龍城" },
            new DeliveryAddressOption { Value = "WL1|KL 16", Text = "Kowloon Tong – 九龍塘" },
            new DeliveryAddressOption { Value = "WL1|KL 29", Text = "Kwun Tong  - 官塘" },
            new DeliveryAddressOption { Value = "WL1|KL 03", Text = "Lai Chi Kok – 荔枝角" },
            new DeliveryAddressOption { Value = "WL1|KL 30", Text = "Lam Tin – 籃田" },
            new DeliveryAddressOption { Value = "WL1|KL 18", Text = "Lok Fu – 樂富" },
            new DeliveryAddressOption { Value = "WL1|KL 01", Text = "Mei Foo – 美孚" },
            new DeliveryAddressOption { Value = "WL1|KL 08", Text = "Mong Kok – 旺角" },
            new DeliveryAddressOption { Value = "WL1|KL 28", Text = "Ngau Tau Kok – 牛頭角" },
            new DeliveryAddressOption { Value = "WL1|KL 31", Text = "Pak Sha Wan – 白沙灣" },
            new DeliveryAddressOption { Value = "WL1|KL 06", Text = "Prince Edward – 太子" },
            new DeliveryAddressOption { Value = "WL1|KL 20", Text = "San Po Kong – 新浦崗" },
            new DeliveryAddressOption { Value = "WL1|KL 05", Text = "Sham Shui Po – 深水土步" },
            new DeliveryAddressOption { Value = "WL1|KL 04", Text = "Shek Kip Mei – 石峽尾" },
            new DeliveryAddressOption { Value = "WL1|KL 27", Text = "Shun Lee – 順利" },
            new DeliveryAddressOption { Value = "WL1|KL 07", Text = "Tai Kok Tsui – 大角咀" },
            new DeliveryAddressOption { Value = "WL1|KL 13", Text = "To Kwa Wan – 土瓜灣" },
            new DeliveryAddressOption { Value = "WL1|KL 33", Text = "Tseung Kwan O – 將軍澳" },
            new DeliveryAddressOption { Value = "WL1|KL 11", Text = "Tsim Sha Tsui – 尖沙咀" },
            new DeliveryAddressOption { Value = "WL1|KL 22", Text = "Tsz Wan Shan -慈雲山" },
            new DeliveryAddressOption { Value = "WL1|KL 15", Text = "Wang Tau Hom – 橫頭磡" },
            new DeliveryAddressOption { Value = "WL1|KL 21", Text = "Wong Tai Sin -黃大仙" },
            new DeliveryAddressOption { Value = "WL1|KL 09", Text = "Yau Ma Tei – 油麻地" },
            new DeliveryAddressOption { Value = "WL1|KL 34", Text = "Yau Tong – 油塘" },
            new DeliveryAddressOption { Value = "WL1|KL 17", Text = "Yau Yat Chuen  – 又一村" },
            new DeliveryAddressOption { Value = "WL1|NA 9", Text = "Hong Kong" },
            new DeliveryAddressOption { Value = "WL1|NA 0", Text = "Japan" },
            new DeliveryAddressOption { Value = "WL1|NT 14", Text = "Chep Lap Kok – 赤立角" },
            new DeliveryAddressOption { Value = "WL1|NT 20", Text = "Chinese University – 中文大學" },
            new DeliveryAddressOption { Value = "WL1|NT 11", Text = "Fairview  Park – 錦繡花園" },
            new DeliveryAddressOption { Value = "WL1|NT 22", Text = "Fanling – 粉嶺" },
            new DeliveryAddressOption { Value = "WL1|NT 18", Text = "Fotan – 火炭" },
            new DeliveryAddressOption { Value = "WL1|NT 03", Text = "Kwai Chung – 葵涌" },
            new DeliveryAddressOption { Value = "WL1|NT 04", Text = "Lai King – 荔景" },
            new DeliveryAddressOption { Value = "WL1|NT 24", Text = "Lok Ma Chau – 落馬洲" },
            new DeliveryAddressOption { Value = "WL1|NT 19", Text = "Ma On Shan – 馬鞍山" },
            new DeliveryAddressOption { Value = "WL1|NT 15", Text = "Ma Wan – 馬灣" },
            new DeliveryAddressOption { Value = "WL1|NT 08", Text = "Ping Shan – 屏山" },
            new DeliveryAddressOption { Value = "WL1|NT 25", Text = "Sai Kung – 西貢" },
            new DeliveryAddressOption { Value = "WL1|NT 12", Text = "Sha Tau Kok – 沙頭角" },
            new DeliveryAddressOption { Value = "WL1|NT 05", Text = "Sham Tseng – 深井" },
            new DeliveryAddressOption { Value = "WL1|NT 17", Text = "Shatin – 沙田" },
            new DeliveryAddressOption { Value = "WL1|NT 10", Text = "Shek Kong – 石崗" },
            new DeliveryAddressOption { Value = "WL1|NT 23", Text = "Sheung Shui – 上水" },
            new DeliveryAddressOption { Value = "WL1|NT 06", Text = "Tai Lam Chung – 大欖涌" },
            new DeliveryAddressOption { Value = "WL1|NT 21", Text = "Tai Po – 大埔" },
            new DeliveryAddressOption { Value = "WL1|NT 16", Text = "Tai Wai - 大圍" },
            new DeliveryAddressOption { Value = "WL1|NT 27", Text = "Tin Shui Wai 天水圍" },
            new DeliveryAddressOption { Value = "WL1|NT 02", Text = "Tsing Yi – 青衣" },
            new DeliveryAddressOption { Value = "WL1|NT 01", Text = "Tsuen Wan – 荃灣" },
            new DeliveryAddressOption { Value = "WL1|NT 07", Text = "Tuen Mun – 屯門" },
            new DeliveryAddressOption { Value = "WL1|NT 26", Text = "Tung Chung - 東涌" },
            new DeliveryAddressOption { Value = "WL1|NT 09", Text = "Yuen Long – 元朗" },
            new DeliveryAddressOption { Value = "WL1|PH 00", Text = "Philippines 菲律賓" },
            new DeliveryAddressOption { Value = "WL1|TH NA", Text = "Thailand 泰國" },
            new DeliveryAddressOption { Value = "WL1|TW 01", Text = "Taiwan 台灣" }
        };

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            ListDeliveryAddressViewModel model = new ListDeliveryAddressViewModel();
            if (Session["search_filter_data"] != null && isBack == 1)
            {
                model.filter_data = Session["search_filter_data"].ToString();
                model.lst_address = _delivery_address_services.SearchDeliveryAddress(model.filter_data);
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ListDeliveryAddressViewModel model)
        {
            Session["search_filter_data"] = model.filter_data != null? model.filter_data : "";
            model.lst_address = _delivery_address_services.SearchDeliveryAddress(model.filter_data);
            return View("Index", model);
        }


        [CustomAttribte("Create")]
        public ActionResult DeliveryAddressCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult DeliveryAddressCreate(DeliveryAddress model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";


            if (ModelState.IsValid)
            {
                model.CreatedBy = _system_user.id;
                model.CreatedDate = DateTime.Now;
                model.isDeleted = 0;
                bool result = _delivery_address_services.CreateDeliveryAddress(model);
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



        [CustomAttribte("Read")]
        public ActionResult DeliveryAddressUpdate(int id = 0)
        {

            DeliveryAddress address = _delivery_address_services.GetDeliveryAddressById(id);

            if (address != null)
            {
                return View(address);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult DeliveryAddressUpdate(DeliveryAddress model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";


            if (ModelState.IsValid)
            {
                model.UpdatedBy = _system_user.id;
                model.UpdatedDate = DateTime.Now;
                bool result = _delivery_address_services.DeliveryAddressUpdate(model);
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
        public ActionResult DeliveryAddressDelete (int id)
        {
            DeliveryAddress address = _delivery_address_services.GetDeliveryAddressById(id);
            address.isDeleted = 1;
            address.DeletedBy = _system_user.id;
            address.DeletedDate = DateTime.Now;
            bool result = _delivery_address_services.DeliveryAddressDelete(address);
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
            List<DeliveryAddress> lst_address = _delivery_address_services.SearchDeliveryAddress("");

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);


            headerRow.CreateCell(0).SetCellValue("Company");
            headerRow.CreateCell(1).SetCellValue("Contact Person (Invovice)");
            headerRow.CreateCell(2).SetCellValue("Address (Invovice)");
            headerRow.CreateCell(3).SetCellValue("Telephone (Invovice)");
            headerRow.CreateCell(4).SetCellValue("Fax (Invovice)");
            headerRow.CreateCell(5).SetCellValue("Contact Person (Delivery Address)");
            headerRow.CreateCell(6).SetCellValue("WL1Invoice Region");
            headerRow.CreateCell(7).SetCellValue("Address (Delivery Address)");
            headerRow.CreateCell(8).SetCellValue("Telephone (Delivery Address)");
            headerRow.CreateCell(9).SetCellValue("Fax (Delivery Address)");
            headerRow.CreateCell(10).SetCellValue("WL1Delivery Route");
            headerRow.CreateCell(11).SetCellValue("Remarks");


            if (lst_address != null)
            {
                foreach (var item in lst_address)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.Company);
                    dataRow.CreateCell(1).SetCellValue(item.InvContact);
                    dataRow.CreateCell(2).SetCellValue(item.InvAddress);
                    dataRow.CreateCell(3).SetCellValue(item.InvTelCode + "-" + item.InvTel);
                    dataRow.CreateCell(4).SetCellValue(item.InvFaxCode + "-" + item.InvFax);
                    dataRow.CreateCell(5).SetCellValue(GetTextByValue(item.InvRegion));
                    dataRow.CreateCell(6).SetCellValue(item.DelContact);
                    dataRow.CreateCell(7).SetCellValue(item.DelAddress);
                    dataRow.CreateCell(8).SetCellValue(item.DelTelCode + "-" + item.DelTel);
                    dataRow.CreateCell(9).SetCellValue(item.DelFaxCode + "-" + item.DelFax);
                    dataRow.CreateCell(10).SetCellValue(item.DelRoute);
                    dataRow.CreateCell(11).SetCellValue(item.Remarks);
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "channel.xlsx");
        }



        public static string GetTextByValue(string value)
        {
            // 使用 LINQ 尋找第一個匹配的項目
            var item = Options.FirstOrDefault(o => o.Value == value);

            return item?.Text;
        }


    }
}

