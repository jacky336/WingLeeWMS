using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    [Serializable]
    public class NavigationMenuViewModel
    {
        public List<NavigationSection> lst_menu { get; set; }
    }


    [Serializable]
    public class NavigationSection
    {
        public string section { set; get; }
        public List<NavigationModule> lst_module { get; set; }
    }

    [Serializable]
    public class NavigationModule
    {
        public string module { set; get; }
        public string url { get; set; }
    }
}