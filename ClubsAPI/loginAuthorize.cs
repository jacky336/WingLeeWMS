using ClubsAPI.Controllers;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;


namespace ClubsAPI
{
    public class loginAuthorize : ActionFilterAttribute
    {
        private MemberSevices _member_services = new MemberSevices();
        private string strKeyEnc = ConfigurationManager.AppSettings["enckey"].ToString();
        private DataEncryptionUtil _data_encryption_util = new DataEncryptionUtil();
        public override void OnActionExecuting(HttpActionContext actionContext)
        {

            base.OnActionExecuting(actionContext);

            ResultMsg result = new ResultMsg();


            if (!actionContext.Request.Headers.Contains("access_token") || !actionContext.Request.Headers.Contains("sign"))
            {
                result.StatusCode = 301;
                result.Message = "Invalid token";
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest,
                   result);
            }
            else
            {
                var access_token = actionContext.Request.Headers.GetValues("access_token").FirstOrDefault();
                var sign = actionContext.Request.Headers.GetValues("sign").FirstOrDefault();

                User logged_user = _member_services.GetUserByAccessToken(access_token);

                if(logged_user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest,
                       result);
                    }
                else
                {
                    string check_sign = _data_encryption_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                    if(sign != check_sign)
                    {
                        result.StatusCode = 301;
                        result.Message = "Invalid token";
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest,
                           result);
                    }
                    else
                    {
                        if(logged_user.login_fail_counter > 5)
                        {
                            result.StatusCode = 302;
                            result.Message = "Invalid token";
                            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest,
                               result);
                        }
                        else
                        {
                            var controller = actionContext.ControllerContext.Controller as BaseController;
                            if (controller != null)
                            {
                                //controller.sua_id = logged_user.sua_id;
                            }
                        }
                    }
                }
            }
        }
    }
}