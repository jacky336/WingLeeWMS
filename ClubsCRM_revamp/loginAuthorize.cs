using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication
{
    public class loginAuthorize : ActionFilterAttribute
    {
        public bool Disable { get; set; }
        private systemMenuSevices _system_menu_services = new systemMenuSevices();
        private systemUserSevices _system_user_services = new systemUserSevices();
        private LogUtil _log_util = new LogUtil();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Perform your custom logic here
            systemUser user = (systemUser)HttpContext.Current.Session["User"];

            systemUserRole user_role = new systemUserRole();

            if (user != null)
            {
                user_role = _system_user_services.GetRoleByUserId(user.id);
            }

            List<systemAccessMenu> lst_system_menu = new List<systemAccessMenu>();
            if (user != null)
            {
                lst_system_menu = _system_menu_services.GetSystemMenuByRole(user.id);
            }

            if (Disable == true)
            {
                return;
            }


            // Get the action descriptor
            var actionDescriptor = filterContext.ActionDescriptor;

            // Get the controller type
            var controllerType = filterContext.Controller.GetType();
            string prefix = controllerType.Name.Replace("Controller", "");
            string controllerAction = actionDescriptor.ActionName;


            systemAccessMenu accessRight = new systemAccessMenu();
            //if (HttpContext.Current.Session["accessRight"] != null)
            //{
            //    accessRight = (systemAccessMenu)HttpContext.Current.Session["accessRight"];
            //}
            //else
            //{
                accessRight = lst_system_menu.Where(s => s.controller_prefix == prefix).FirstOrDefault();
                //HttpContext.Current.Session["accessRight"] = accessRight;
            //}

            // Get the parameter types for the action
            var parameterTypes = actionDescriptor.GetParameters()
                                                 .Select(p => p.ParameterType)
                                                 .ToArray();

            var Action = actionDescriptor.GetCustomAttributes(typeof(CustomAttribte), false).FirstOrDefault() as CustomAttribte;
            bool isAccess = false;

            filterContext.Controller.ViewBag.Create = 0;
            filterContext.Controller.ViewBag.Update = 0;
            filterContext.Controller.ViewBag.Delete = 0;

            if (Action != null)
            {
                string CustomAttribute = Action.GroupName;

                if (Action.GroupName != "Menu" && Action.GroupName != "Error")
                {

                    if (user_role.role_id == 2)
                    {
                        filterContext.Controller.ViewBag.Create = 1;
                        filterContext.Controller.ViewBag.Update = 1;
                        filterContext.Controller.ViewBag.Delete = 1;
                        isAccess = true;
                    }
                    else
                    {

                        if (Action != null && lst_system_menu.Count > 0)
                        {
                            if ((accessRight.access_type & 2) == 2)
                            {
                                filterContext.Controller.ViewBag.Create = 1;
                            }

                            if ((accessRight.access_type & 4) == 4)
                            {
                                filterContext.Controller.ViewBag.Update = 1;
                            }

                            if ((accessRight.access_type & 8) == 8)
                            {
                                filterContext.Controller.ViewBag.Delete = 1;
                            }


                            if (CustomAttribute == "Read")
                            {
                                if ((accessRight.access_type & 1) == 1)
                                {
                                    isAccess = true;
                                }
                            }
                            else if (CustomAttribute == "Create")
                            {
                                if ((accessRight.access_type & 2) == 2)
                                {
                                    isAccess = true;

                                }
                            }
                            else if (CustomAttribute == "Update")
                            {
                                if ((accessRight.access_type & 4) == 4)
                                {
                                    isAccess = true;
                                }
                            }
                            else if (CustomAttribute == "Delete")
                            {
                                if ((accessRight.access_type & 8) == 8)
                                {
                                    isAccess = true;
                                }
                            }
                            else
                            {
                                isAccess = false;
                            }
                        }
                    }

                }
            }

            string username = user != null ? user.username : "";
            string log_content = "";

            if (!isAccess)
            {
                var routeValues = new RouteValueDictionary(new
                {
                    controller = "Home",
                    action = "ForbiddenPage"
                });
                filterContext.Result = new RedirectToRouteResult(routeValues);

            }
            //MethodInfo methodInfo;


            //// Retrieve the specific method based on whether there are parameters
            //if (parameterTypes.Length > 0)
            //{
            //    // If there are parameters, get the method with the specific parameter types
            //    //methodInfo = controllerType.GetMethod(actionDescriptor.ActionName, parameterTypes);
            //    methodInfo = controllerType.GetMethod("CRMWorkshopCreate", parameterTypes);
            //}
            //else
            //{
            //    // If there are no parameters, get the method by name only
            //    methodInfo = controllerType.GetMethod("CRMWorkshopCreate", parameterTypes);
            //}

            //if (methodInfo != null)
            //{
            //    // Retrieve the ApiGroupAttribute if it exists
            //    var groupAttribute = methodInfo.GetCustomAttributes(typeof(CustomAttribte), false)
            //                                   .FirstOrDefault() as CustomAttribte;

            //    if (groupAttribute != null)
            //    {
            //        // Log or perform actions based on the group name
            //        string hello = groupAttribute.GroupName;
            //    }
            //}


            if (HttpContext.Current.Session["User"] == null)
            {
                var routeValues = new RouteValueDictionary(new
                {
                    controller = "Account",
                    action = "Login"
                });
                filterContext.Result = new RedirectToRouteResult(routeValues);

            }

            log_content = "Time:" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", Access Module:" + controllerType.Name + "/" + controllerAction + ", User:" + username + ", IP:" + filterContext.HttpContext.Request.UserHostAddress + ",Remark: access success";
            _log_util.WriteLog("ClubsCMSLog", log_content);

            base.OnActionExecuting(filterContext);

        }
    }
}