using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Drawing;
using System.Drawing.Imaging;

namespace WebApplication.Common
{
    public class FilesHelper
    {
        public string ConvertToBase64(HttpPostedFileBase file)
        {
            byte[] fileBytes;
            using (var ms = new MemoryStream())
            {
                file.InputStream.CopyTo(ms);
                fileBytes = ms.ToArray();
            }

            return Convert.ToBase64String(fileBytes);

        }


        public string BitmapToBase64String(Bitmap bitmap)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                bitmap.Save(memoryStream, ImageFormat.Png);
                byte[] imageBytes = memoryStream.ToArray();
                return Convert.ToBase64String(imageBytes);

            }
        }


        public void ExportHTML(string filename, string title, string description, string url, string image, string redirectPage,string keywords)
        {
            string text = @"<html lang='zh-HK' itemscope='' itemtype='https://schema.org/WebPage'>";
            text += @"<head>";
            text += @"<meta charset='utf-8'>";

            text += @"<meta http-equiv='X-UA-Compatible' content='IE=edge'>
                        <meta http-equiv='content-type' content='text/html; charset=UTF-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'><title>";
            text += title + @"</title>";

            text += @"<meta name='country' content='Hong Kong'>
                        <meta name='city' content='Hong Kong'>
                        <meta name='robots' content='index,follow'>
                        <meta name='copyright' content='Samsung HK'>
                        <meta name='author' content='Samsung HK'>
                        <link rel='icon' href='https://hkclubs.samsung.com/membership/assets/images/favicon.png' type='image/x-icon'/>
                        <link rel='shortcut icon' href='https://hkclubs.samsung.com/membership/assets/images/favicon.png' type='image/x-icon'>
                        <meta name='keywords' content='" + keywords+ "'>";


            text += @"<meta name='description' content='";
            text += description + @"'>";

            text += @"<meta property='og:url' content='" + url + @"'>";

            text += @"<meta property='og:type' content='website'><meta property='og:locale' content='zh-HK'>";
            text += @"<meta property='og:title' content='" + title + @"'>";

            text += @"<meta property='og:description' content='" + description + @"'>";

            //text += @"<meta property='og:image' content='" + image + @"'>";

            text += @"<meta name='twitter:card' content='Summary'>
                    <meta name='twitter:site' content='https://hkclubs.samsung.com/membership/'>";

            text += @"<meta name='twitter:url' content='" + url + @"'>";

            text += @"<meta name='twitter:title' content='" + title + @"'>";
            text += @"<meta name='twitter:description' content='" + description + @"'>";

            //text += @"<meta name='twitter:image' content='" + image + @"'>";

            text += @"<script async src='https://www.googletagmanager.com/gtag/js?id=G-80KXLHSE2D'></script> <script> window.dataLayer = window.dataLayer || []; function gtag(){dataLayer.push(arguments);} gtag('js', new Date()); gtag('config', 'G-80KXLHSE2D'); </script>";


            text += @"</head>
                    <body>  
                    <script>window.location.replace('" + redirectPage + @"');";
            text += @"</script></body>";

            text += @"</html>";


            writeHTML(text, filename);
        }



        public void writeHTML(string objItem, string filename)
        {
            //compressed
            //JavaScriptSerializer jss = new JavaScriptSerializer();
            //string output = jss.Serialize(lstSideButton);

            //formatted
            //string output = JsonConvert.SerializeObject(objItem, Formatting.Indented);

            using (System.IO.FileStream fs = System.IO.File.Create(filename))
            {
                using (var sw = new StreamWriter(fs))
                {
                    sw.WriteLine(objItem);
                }
            }
        }
    }
}