using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClubsCRM.Utilities
{
    public class StringUtil
    {
        private Regex disallowReg = new Regex("(declare|exec|execute|union|select|drop|delete|cast|truncate)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        public string RandomString(int length)
        {
            char[] chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();

            var stringBuilder = new StringBuilder(length);
            var random = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                stringBuilder.Append(chars[index]);
            }

            return stringBuilder.ToString();
        }


        public string rename(string input)
        {
            MD5 md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int ii = 0; ii < data.Length; ii++)
            {
                sBuilder.Append(data[ii].ToString("x2"));
            }

            return sBuilder.ToString();
        }

        public string MD5String(string input)
        {
            MD5 md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int ii = 0; ii < data.Length; ii++)
            {
                sBuilder.Append(data[ii].ToString("x2"));
            }

            return sBuilder.ToString();
        }

        public string Checktxt(string str_thetxt, bool isEmail = false)
        {
            string str_returnvalue = "";

            if (str_thetxt != null)
            {
                str_thetxt = str_thetxt.Trim();

                if (disallowReg.IsMatch(str_thetxt))
                {
                    str_thetxt = disallowReg.Replace(str_thetxt, " ");
                }
                str_thetxt = str_thetxt.Replace("'", "");
                str_thetxt = str_thetxt.Replace("%3D", "");
                str_thetxt = str_thetxt.Replace("=", "");
                str_thetxt = str_thetxt.Replace("%3C", "");
                str_thetxt = str_thetxt.Replace("<", "");
                str_thetxt = str_thetxt.Replace("%3E", "");
                str_thetxt = str_thetxt.Replace(">", "");
                str_thetxt = str_thetxt.Replace("%2B", "");
                str_thetxt = str_thetxt.Replace("+", "");
                str_thetxt = str_thetxt.Replace("%28", "");
                str_thetxt = str_thetxt.Replace("(", "");
                str_thetxt = str_thetxt.Replace("%29", "");
                str_thetxt = str_thetxt.Replace(")", "");
                str_thetxt = str_thetxt.Replace(" and ", "");
                str_thetxt = str_thetxt.Replace("!", "");

                if (!isEmail)	// for email field, we retain its '@' char
                {
                    str_thetxt = str_thetxt.Replace("@", "");
                }

                str_thetxt = str_thetxt.Replace("#", "");
                str_thetxt = str_thetxt.Replace("$", "");
                str_thetxt = str_thetxt.Replace("%", "");	// url-encoded space (%20) will be disabled 
                str_thetxt = str_thetxt.Replace("^", "");
                str_thetxt = str_thetxt.Replace("&", "");
                str_thetxt = str_thetxt.Replace("*", "");
                str_thetxt = str_thetxt.Replace("|", "");
                str_thetxt = str_thetxt.Replace("?", "");
                //str_thetxt = str_thetxt.Replace("/", "");
                str_thetxt = str_thetxt.Replace("{", "");
                str_thetxt = str_thetxt.Replace("}", "");
                str_thetxt = str_thetxt.Replace("[", "");
                str_thetxt = str_thetxt.Replace("]", "");
                str_thetxt = str_thetxt.Replace("\"", "");
                str_thetxt = str_thetxt.Replace(",", "");

                str_returnvalue = wipeScript(str_thetxt);
            }
            return str_returnvalue;
        }

        private string wipeScript(string html)
        {
            //过滤危险的ASCII((script:)十进制、十六进制
            //html = html.Replace("'", "''");

            html = Regex.Replace(html, @"(<meta(.[^>]*)>)", "", RegexOptions.IgnoreCase);

            Regex script1 = new Regex(@"(&#0*115)|(&#x0*73)|(&#0*83)|(&#x0*53)", RegexOptions.IgnoreCase);
            Regex script2 = new Regex(@"(&#0*99)|(&#x0*63)|(&#0*67)|(&#x0*43)", RegexOptions.IgnoreCase);
            Regex script3 = new Regex(@"(&#0*114)|(&#x0*72)|(&#0*82)|(&#x0*52)", RegexOptions.IgnoreCase);
            Regex script4 = new Regex(@"(&#0*105)|(&#x0*69)|(&#0*73)|(&#x0*49)", RegexOptions.IgnoreCase);
            Regex script5 = new Regex(@"(&#0*112)|(&#x0*70)|(&#0*80)|(&#x0*50)", RegexOptions.IgnoreCase);
            Regex script6 = new Regex(@"(&#0*116)|(&#x0*74)|(&#0*84)|(&#x0*54)", RegexOptions.IgnoreCase);
            Regex script7 = new Regex(@"(&#0*58)|(&#x0*3A)|(&#0*67)|(&#x0*43)", RegexOptions.IgnoreCase);

            html = script1.Replace(html, "s");
            html = script2.Replace(html, "c");
            html = script3.Replace(html, "r");
            html = script4.Replace(html, "i");
            html = script5.Replace(html, "p");
            html = script6.Replace(html, "t");
            html = script7.Replace(html, ":");

            Regex expresstion1 = new Regex(@"(/\*[\s]*.*\*/)|(/\*[\s]*.*-[\s]*.*\*/)", RegexOptions.IgnoreCase);
            Regex expresstion2 = new Regex(@"(&#0*101)|(&#x0*65)|(&#0*69)|(&#x0*45)", RegexOptions.IgnoreCase);
            Regex expresstion3 = new Regex(@"(&#0*111)|(&#x0*6F)|(&#0*79)|(&#x0*4F)", RegexOptions.IgnoreCase);
            Regex expresstion4 = new Regex(@"(&#0*110)|(&#x0*6E)|(&#0*78)|(&#x0*4E)", RegexOptions.IgnoreCase);

            html = expresstion1.Replace(html, "");
            html = expresstion2.Replace(html, "e");
            html = expresstion3.Replace(html, "o");
            html = expresstion4.Replace(html, "n");

            Regex regex1 = new Regex(@"<script[\s\S]+</script *>", RegexOptions.IgnoreCase);
            Regex regex2 = new Regex(@" href *= *[\s\S]*script *:", RegexOptions.IgnoreCase);
            Regex regex3 = new Regex(@" on[\s\S]*?=", RegexOptions.IgnoreCase);
            Regex regex4 = new Regex(@"<iframe[\s\S]+</iframe *>", RegexOptions.IgnoreCase);
            Regex regex5 = new Regex(@"<frameset[\s\S]+</frameset *>", RegexOptions.IgnoreCase);
            Regex regex6 = new Regex(@"<img[\s\S]+.*script:.*>", RegexOptions.IgnoreCase);
            Regex regex7 = new Regex(@" style[\s\S]*=[\s\S]*:e\s*x\s*p\s*r\s*e\s*s\s*s\s*i\s*o\s*n\s*.*>", RegexOptions.IgnoreCase);
            Regex regex8 = new Regex(@"<style[\s\S]+</style *>", RegexOptions.IgnoreCase);

            html = regex1.Replace(html, ""); //过滤<script></script>标记
            html = regex2.Replace(html, ""); //过滤href=javascript: (<A>) 属性
            html = regex3.Replace(html, " _disibledevent="); //过滤其它控件的on...事件
            html = regex4.Replace(html, ""); //过滤iframe
            html = regex5.Replace(html, ""); //过滤frameset
            html = regex6.Replace(html, "");
            html = regex7.Replace(html, "");
            html = regex8.Replace(html, "");

            return html;

        }
    }
}
