using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ClubsCRM.Utilities
{
    public class FileUtil
    {

        public string domian_name = ConfigurationManager.AppSettings["domain_name"].ToString();
        public string upload_file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString();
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


        public string HttpPostedFileConvertFileBase64(HttpPostedFile file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file), "File cannot be null.");
            }

            using (var memoryStream = new MemoryStream())
            {
                // Copy the file stream to the memory stream
                file.InputStream.CopyTo(memoryStream);

                // Convert the memory stream to a byte array
                byte[] fileBytes = memoryStream.ToArray();

                // Convert byte array to Base64 string
                string base64String = Convert.ToBase64String(fileBytes);
                return base64String;
            }
        }

        public string UploadFiletoPublic(HttpPostedFileBase file, string file_path)
        {
            if (file != null)
            {
                StringUtil _string_util = new StringUtil();
                //string img_src = _string_util.RandomString(20);
                //var strToken = DateTime.Now.ToString("yyyyMMddHHmmss") + img_src;
                string img_src = System.Guid.NewGuid().ToString();
                var strToken = img_src;
                string[] f = file.FileName.ToLower().Split('.');
                img_src = strToken + "." + f[f.Length - 1];
                // Specify the directory where you want to save the file
                string uploadDirectory = upload_file_path + file_path;

                // Create a unique file name to avoid overwriting
                string filePath = Path.Combine(uploadDirectory, img_src);
                // Save the file
                file.SaveAs(filePath);

                return domian_name + @"\Media" + file_path + img_src;
            }
            else
            {
                return null;
            }
        }

    }
}
