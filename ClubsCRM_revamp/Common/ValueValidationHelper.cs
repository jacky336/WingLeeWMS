using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace WebApplication.Common
{
    public class ValueValidationHelper
    {
        public bool ValidatePassword(string input)
        {
            // Check the length
            if (input.Length != 8)
            {
                return false;
            }

            // Check for at least one uppercase letter
            if (!Regex.IsMatch(input, @"[A-Z]"))
            {
                return false;
            }

            // Check for at least one special character
            if (!Regex.IsMatch(input, @"[^a-zA-Z0-9]"))
            {
                return false;
            }

            return true;
        }
    }
}