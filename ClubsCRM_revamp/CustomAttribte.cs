using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication
{
    [AttributeUsage(AttributeTargets.Method)]
    public class CustomAttribte : Attribute
    {
        public string GroupName { get; }

        public CustomAttribte(string groupName)
        {
            GroupName = groupName;
        }
    }
}