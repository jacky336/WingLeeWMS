using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class HomeController : Controller
    {
        //private systemUserSevices _system_user_services;
        //private systemMenuSevices _system_menu_services = new systemMenuSevices();
        private systemMenuSevices _system_menu_services = new systemMenuSevices();
        private string _alias = ConfigurationManager.AppSettings["alias"].ToString();
        public ActionResult DashboardV1()
        {
            return View();
        }
        public ActionResult DashboardV2()
        {
            return View();
        }


        [loginAuthorize(Disable = true)]
        public ActionResult ForbiddenPage()
        {
            return View();
        }


        [loginAuthorize(Disable = true)]
        public ActionResult Index()
        {
            return View();
        }



        [loginAuthorize(Disable = true)]
        public ActionResult NavigationMenu()
        {
            try
            {
                List<NavigationSection> lst_system_section = new List<NavigationSection>();

                if (Session["NavigationMenu"] == null)
                {
                    systemUser user = (systemUser)HttpContext.Session["User"];

                    List<systemAccessMenu> lst_system_menu = _system_menu_services.GetSystemMenuByRole(user.id);

                    foreach (string section_name in lst_system_menu.Select(x => x.section_name).Distinct())
                    {
                        NavigationSection section = new NavigationSection();
                        section.section = section_name;

                        List<systemAccessMenu> lst_module_by_section = lst_system_menu.Where(x => x.section_name == section_name).ToList();

                        List<NavigationModule> lst_system_module = new List<NavigationModule>();

                        foreach (systemAccessMenu item in lst_module_by_section)
                        {
                            NavigationModule system_module = new NavigationModule();
                            system_module.module = item.module_name;
                            system_module.url = _alias + "/" + item.controller_prefix + "/" + item.url;
                            lst_system_module.Add(system_module);
                        }

                        section.lst_module = lst_system_module;
                        lst_system_section.Add(section);
                    }

                    Session["NavigationMenu"] = lst_system_section;
                }
                else
                {
                    lst_system_section = (List<NavigationSection>)Session["NavigationMenu"];
                }

                NavigationMenuViewModel menu = new NavigationMenuViewModel();
                menu.lst_menu = lst_system_section;

                return PartialView("_NavigationMenu", menu);
            }
            catch(Exception ex)
            {
                return null;
            }
        }
    }
}