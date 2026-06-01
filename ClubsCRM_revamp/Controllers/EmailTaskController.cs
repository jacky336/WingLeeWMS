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
//using static WebApplication.Models.FilesModels;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Utilities;
using System.Configuration;
using NPOI.SS.Util;

namespace WebApplication.Controllers
{
    public class EmailTaskController : BaseController
    {
        private EmailTaskServices _email_task_services = new EmailTaskServices();
        private TestingSendListSevices _testing_list_services = new TestingSendListSevices();

        private string file_folder = ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString();


        [CustomAttribte("Read")]
        public ActionResult Index(int nav = 0)
        {

            //SectionListViewModel model = new SectionListViewModel();
            //List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection();
            //model.lstMenuSection = lst_section;
            EmailTaskViewModel model = new EmailTaskViewModel();
            model.email_task_list = _email_task_services.GetTaskList(_system_user.id);
             return View("Index", model);

        }


        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult UploadEmailList(EmailTaskViewModel email_task_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            try
            {
                if (ModelState.IsValid)
                {

                    Guid TaskId = Guid.NewGuid();
                    int InsertRecordCount = 0;

                    if (email_task_model.email_list != null && email_task_model.email_list.ContentLength > 0)
                    {
                        // Verify that the file is an Excel file (optional)
                        if (email_task_model.email_list.FileName.EndsWith(".xls") || email_task_model.email_list.FileName.EndsWith(".xlsx") || email_task_model.email_list.FileName.EndsWith(".csv"))
                        {
                            // Read the Excel file
                            using (var stream = email_task_model.email_list.InputStream)
                            {
                                IWorkbook workbook;
                                if (email_task_model.email_list.FileName.EndsWith(".xls"))
                                {
                                    workbook = new HSSFWorkbook(stream); // For Excel 97-2003 format (.xls)
                                }
                                else
                                {
                                    workbook = new XSSFWorkbook(stream); // For Excel 2007 and above format (.xlsx)
                                }

                                //_services.ClearRSVPExclusiveTable();

                                // Access the worksheet
                                ISheet worksheet = workbook.GetSheetAt(0); // Assuming the first worksheet

                                IRow excelRow = worksheet.GetRow(1);

                                //add workshop


                                //add workshop detail
                                for (int row = 1; row <= worksheet.LastRowNum; row++)
                                {
                                    excelRow = worksheet.GetRow(row);
                                    if (excelRow != null)
                                    {

                                        if (excelRow.GetCell(0) != null)
                                        {
                                            if (!String.IsNullOrEmpty(excelRow.GetCell(0).ToString()))
                                            {
                                                Email_Contacts email_info = new Email_Contacts();
                                                email_info.TId = TaskId.ToString().ToUpper();
                                                email_info.Email = excelRow.GetCell(0) != null ? Enc.Encrypt(excelRow.GetCell(0).ToString(),enc_key) : "";
                                                email_info.Surname = excelRow.GetCell(1) != null ? Enc.Encrypt(excelRow.GetCell(1).ToString(),enc_key) : "";
                                                email_info.Sex = "";
                                                email_info.Code = "";
                                                email_info.Language = excelRow.GetCell(2) != null ? excelRow.GetCell(2).ToString() : "";
                                                email_info.F1 = excelRow.GetCell(3) != null ? excelRow.GetCell(3).ToString() : "";
                                                email_info.F2 = excelRow.GetCell(4) != null ? excelRow.GetCell(4).ToString() : "";
                                                email_info.F3 = excelRow.GetCell(5) != null ? excelRow.GetCell(5).ToString() : "";
                                                email_info.F4 = excelRow.GetCell(6) != null ? excelRow.GetCell(6).ToString() : "";
                                                email_info.F5 = excelRow.GetCell(7) != null ? excelRow.GetCell(7).ToString() : "";
                                                email_info.F6 = excelRow.GetCell(8) != null ? excelRow.GetCell(8).ToString() : "";
                                                email_info.F7 = excelRow.GetCell(9) != null ? excelRow.GetCell(9).ToString() : "";
                                                email_info.F8 = excelRow.GetCell(10) != null ? excelRow.GetCell(10).ToString() : "";
                                                email_info.F9 = excelRow.GetCell(11) != null ? excelRow.GetCell(11).ToString() : "";
                                                email_info.F10 = excelRow.GetCell(12) != null ? excelRow.GetCell(12).ToString() : "";
                                                int email_id = _email_task_services.ImportSendList(email_info);

                                                if(email_id > 0)
                                                {
                                                    InsertRecordCount++;
                                                }
                                            }
                                        }

                                    }
                                }

                            }

                            // Return a success message or redirect to another page
                            ViewBag.Message = "File uploaded successfully.";
                            ViewBag.Error = false;
                        }
                        else
                        {
                            ViewBag.Message = "Invalid file format. Please upload an Excel file.";
                        }
                    }
                    else
                    {
                        ViewBag.Message = "Please select a file to upload.";
                    }



                    string html_tc_name = string.Concat(Guid.NewGuid(), Path.GetExtension(email_task_model.html_tc.FileName));
                    string html_tc_path = Path.Combine(file_folder, html_tc_name);
                    email_task_model.html_tc.SaveAs(html_tc_path);

                    string html_en_name = string.Concat(Guid.NewGuid(), Path.GetExtension(email_task_model.html_en.FileName));
                    string html_en_path = Path.Combine(file_folder, html_en_name);
                    email_task_model.html_en.SaveAs(html_en_path);

                    //string excel_name = string.Concat(Guid.NewGuid(), Path.GetExtension(email_task_model.html_en.FileName));
                    //email_task_model.html_en.SaveAs(Path.Combine(file_folder, excel_name));

                    Email_TaskRecord email_task = new Email_TaskRecord();
                    email_task.id = TaskId;
                    email_task.Title = email_task_model.subject_tc;
                    email_task.Title_eng = email_task_model.subject_en;
                    email_task.HtmlTcName = email_task_model.html_tc.FileName;
                    email_task.Htmlurl = html_tc_path;
                    email_task.HtmlEngName = email_task_model.html_en.FileName;
                    email_task.HtmlEnglurl = html_en_path;
                    email_task.TelCount = InsertRecordCount;
                    email_task.IsSend = 0;
                    email_task.SendIsSuccessCount = 0;
                    email_task.lastModifiedBy = user.id;
                    email_task.ExcelName = email_task_model.email_list.FileName;
                    email_task.ExcelUrl = "";
                    email_task.RecordDatetime = DateTime.Now;
                    string task_id = _email_task_services.AddEmailTask(email_task);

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
            }
            catch(Exception ex)
            {
                ViewBag.Message = ex.Message;
            }

            EmailTaskViewModel model = new EmailTaskViewModel();
            model.email_task_list = _email_task_services.GetTaskList(_system_user.id);
            return View("Index", model);
        }


        [CustomAttribte("Read")]
        public ActionResult ViewEmailContent(string lang, string tid)
        {
            Guid guid = Guid.Parse(tid);
            Email_TaskRecord email_task = _email_task_services.GetEmailTaskById(guid);
            List<Email_Contacts> lst_email = _email_task_services.GetEmailListByType(tid);

            string filePath = email_task.Htmlurl;

            if (lang == "EN")
            {
                filePath = email_task.HtmlEnglurl;
            }
            // Check if the file exists
            if (System.IO.File.Exists(filePath))
            {
                // Read the HTML content from the file
                string htmlContent = System.IO.File.ReadAllText(filePath);
                htmlContent = ReplaceEmailContent(lst_email.FirstOrDefault(), htmlContent);
                return Content(htmlContent, "text/html");
            }
            else
            {
                return Content("File not found.", "text/html");
            }
            //return Content("<html><body><h1>Initial Content</h1><button id='replaceButton'>Replace Content</button><script>document.getElementById('replaceButton').onclick = function() { document.body.innerHTML = '<h1>New Content</h1>'; };</script></body></html>", "text/html");
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult BlastEmail(string tid,string env)
        {
            try
            {
                Guid guid = Guid.Parse(tid);
                Email_TaskRecord email_task = _email_task_services.GetEmailTaskById(guid);
                List<Email_Contacts> lst_email = _email_task_services.GetEmailListByType(tid,0);

                string tcFilePath = email_task.Htmlurl;
                string enFilePath = email_task.HtmlEnglurl;

                if (!System.IO.File.Exists(tcFilePath) || !System.IO.File.Exists(enFilePath))
                {
                    return Json(new { success = false, responseText = "file not found!" }, JsonRequestBehavior.AllowGet);
                    //htmlContent = System.IO.File.ReadAllText(filePath);
                }

                List<Testing_SendList> testing_list = _testing_list_services.GetSendListByType(1);


                foreach (Email_Contacts email_contact in lst_email)
                {
                    string htmlContent = "";
                    string subject = email_task.Title;
                    string filePath = email_task.Htmlurl;
                    bool IsSend = true;

                    if (email_contact.Language == "hk_en")
                    {
                        filePath = email_task.HtmlEnglurl;
                        subject = email_task.Title_eng;
                    }

                    htmlContent = System.IO.File.ReadAllText(filePath);

                    htmlContent = ReplaceEmailContent(email_contact, htmlContent);


                    if (env == "uat")
                    {
                        foreach (Testing_SendList item in testing_list)
                        {
                            if(email_contact.Email != item.contact)
                            {
                                IsSend = false;
                            }
                        }
                    }

                    if (IsSend == true && email_contact.RecordDatetime == null)
                    {
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = Enc.Decrypt(email_contact.Email,enc_key);
                        String to_name = Enc.Decrypt(email_contact.Surname,enc_key);
                        string encodedmessage = HttpUtility.UrlEncode(htmlContent);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                        EmailHelper email = new EmailHelper();
                        email.SendEmail(postString);

                        int send_success = _email_task_services.UpdateEmailRecord(email_contact.Id);
                    }

                }

                int total_send = _email_task_services.GetEmailListByType(tid,1).Count();
                string emailtask_id = _email_task_services.UpdateEmaikTask(new Guid(tid), total_send);

                return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public string ReplaceEmailContent(Email_Contacts email_info,string htmlContent)
        {
            string html = htmlContent;
            html = html.Replace("{{F1}}", email_info.F1);
            html = html.Replace("{{F2}}", email_info.F2);
            html = html.Replace("{{F3}}", email_info.F3);
            html = html.Replace("{{F4}}", email_info.F4);
            html = html.Replace("{{F5}}", email_info.F5);
            html = html.Replace("{{F6}}", email_info.F6);
            html = html.Replace("{{F7}}", email_info.F7);
            html = html.Replace("{{F8}}", email_info.F8);
            html = html.Replace("{{F9}}", email_info.F9);
            html = html.Replace("{{F10}}", email_info.F10);
            return html;
        }


        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DeleteRecord(string Tid)
        {
            bool result = false;
            result = _email_task_services.DeleteEmailTask(Tid);
            string msg_result = "Your message successfuly sent!";
            if (result == false)
            {
                msg_result = "delete record failure !";
            }
            return Json(new { success = result, responseText = msg_result }, JsonRequestBehavior.AllowGet);
        }

    }
}

