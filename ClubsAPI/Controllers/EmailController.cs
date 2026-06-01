using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using ClubsAPI.Common;
using ClubsAPI.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class EmailController : ApiController
    {
        HTTPRequest http_request = new HTTPRequest();
        private string gems_url = ConfigurationManager.AppSettings["gems_url"].ToString();
        // GET: Email
        [HttpPost]
        [ActionName("SendEmailByGems")]
        public ResultMsg SendEmailByGems([FromBody] Email post_messsage)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                string response = http_request.posturl(gems_url, post_messsage.message);
                result.StatusCode = 200;
                result.Message = response;

            }
            catch(Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        [HttpGet]
        [ActionName("test_email")]
        public ResultMsg test_email()
        {
            ResultMsg result = new ResultMsg();

            try
            {
                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                message.From = new MailAddress("dmg2.bitly@cheilpengtai.com");
                message.To.Add(new MailAddress("jackylee336@yahoo.com"));
                message.Subject = "test";
                message.IsBodyHtml = true; //to make message body as html  
                message.Body = "test";
                smtp.Port = 587;
                smtp.Host = "email-smtp.ap-southeast-2.amazonaws.com"; //for gmail host  
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("AKIA5KF6IB4JVUCT4O5I", "BK5v/AvQ7LAGmXze0wUeXh0NjtmnG6ii+ccewYWDJzHm");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

                result.StatusCode = 200;
                result.Message = "Success";
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }

        //[HttpPost]
        //[ActionName("SendEmailByGems")]
        //public ResultMsg SendEmailByGems([FromBody] Email post_messsage,bool isUAT)
        //{
        //    ResultMsg result = new ResultMsg();
        //    try
        //    {
        //        var parameters = new Dictionary<string, string>();
        //        var pairs = post_messsage.message.Split('&');


        //        foreach (var pair in pairs)
        //        {
        //            var keyValue = pair.Split('=');
        //            if (keyValue.Length == 2)
        //            {
        //                parameters[keyValue[0]] = Uri.UnescapeDataString(keyValue[1]);
        //            }
        //        }

        //        string mail = parameters.ContainsKey("to_mail") ? parameters["to_mail"] : null;
        //        if (isUAT == true)
        //        {

        //        }
        //        http_request.posturl(gems_url, post_messsage.message);
        //        result.StatusCode = 200;
        //        result.Message = "success";

        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //    }

        //    return result;
        //}

    }
}