using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class EdmContentController : BaseController
    {
        private EdmContentServices _services = new EdmContentServices();
        HTTPRequest http_request = new HTTPRequest();

        private WriteLog _writelog = new WriteLog();
        private EmailHelper _email = new EmailHelper();


        [HttpPost]
        [ActionName("EdmContentCreate")]
        public ResultMsg EdmContentCreate(EdmContent edm_model)
        {
            ResultMsg result = new ResultMsg();
            try
            {

                if (edm_model != null)
                {
                    edm_model.id = Guid.NewGuid().ToString();
                    edm_model.created_datetime = DateTime.Now;
                    edm_model.is_deleted = 0;

                    string id = _services.EdmContentCreate(edm_model);

                    if(!String.IsNullOrEmpty(id))
                    {

                        EdmContentModel edm_content = new EdmContentModel()
                        {
                            projectName = edm_model.projectName,
                            imageFolder = edm_model.imageFolder,
                            created_by = edm_model.created_by,
                            token = "l1XhJoZ3mg2TQarBZCZAFlixOOf4wEemfWFKGc7xwS2GAzBDZQK8C06fsu1TjzDcjYKqw8902SYOPhmQF6F01z4MJfFMQ4JhZAMP"
                        };

                        //string url = "https://localhost:44326/api/EdmContent/EdmCreateFolder";
                        //string url = "https://hkclubs.local.opentide.com.cn/ClubsAPI/api/EdmContent/EdmCreateFolder";
                        string url = "https://hkclubs.samsung.com/ClubsAPI/api/EdmContent/EdmCreateFolder";
                        string jsonString = JsonConvert.SerializeObject(edm_content);
                        string copy_response = http_request.posturl_with_response(url, jsonString);
                        ResultMsg json_response = JsonConvert.DeserializeObject<ResultMsg>(copy_response);


                        result.StatusCode = 200;
                        result.Message = "success";
                        result.Data = new { id = id};
                    }
                    else
                    {
                        result.StatusCode = 500;
                        result.Message = "create failed";
                    }
                }
                else
                {
                    result.StatusCode = 500;
                    result.Message = "no content";
                }
                

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [ActionName("EdmCreateFolder")]
        public ResultMsg EdmCreateFolder(EdmContentModel edm_model)
        {
            ResultMsg result = new ResultMsg();

            if (edm_model.token != "l1XhJoZ3mg2TQarBZCZAFlixOOf4wEemfWFKGc7xwS2GAzBDZQK8C06fsu1TjzDcjYKqw8902SYOPhmQF6F01z4MJfFMQ4JhZAMP")
            {
                result.StatusCode = 502;
                result.Message = "api is not authorized";
                return result;
            }

            try
            {
                if (edm_model != null)
                {

                    string targetDir = edm_folder + edm_model.imageFolder;

                    System.IO.Directory.CreateDirectory(targetDir);

                    EdmCampaign edm_campaign = new EdmCampaign()
                    {
                        Title = edm_model.projectName,
                        Device = "mobile",
                        Type = 6,
                        Lang = "en",
                        FolderName = edm_model.imageFolder,
                        CreatedBy = edm_model.created_by,
                        CreatedDate = DateTime.Now,
                        IsDeleted = 0
                    };


                    int campaign_id = _services.EdmCampaignCreate(edm_campaign);


                    result.StatusCode = 200;
                    result.Message = "create folder success";

                }
                else
                {
                    result.StatusCode = 500;
                    result.Message = "create folder fail";
                }


            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }



        [HttpPost]
        [ActionName("EdmCopyFile")]
        public ResultMsg EdmCopyFile(EdmContentModel edm_model)
        {
            ResultMsg result = new ResultMsg();

            if (edm_model.token != "l1XhJoZ3mg2TQarBZCZAFlixOOf4wEemfWFKGc7xwS2GAzBDZQK8C06fsu1TjzDcjYKqw8902SYOPhmQF6F01z4MJfFMQ4JhZAMP")
            {
                result.StatusCode = 502;
                result.Message = "api is not authorized";
                return result;
            }

            try
            {

                if (edm_model != null)
                {
                    //EdmContent edm_record = _services.GetEdmContentById(edm_model.ID.ToUpper());

                    string sourceDir = edm_folder + edm_model.imageFolder;
                    string targetDir = edm_folder + edm_model.dest_folder;

                    System.IO.Directory.CreateDirectory(targetDir);
                    
                    string[] files = Directory.GetFiles(sourceDir);

                    EdmCampaign edm_campaign = _services.GetEdmCampaignByFolderName(edm_model.imageFolder);
                    edm_campaign.Title = edm_model.dest_folder;
                    edm_campaign.FolderName = edm_model.dest_folder;
                    edm_campaign.CreatedBy = edm_model.created_by;
                    edm_campaign.CreatedDate = DateTime.Now;


                    int campaign_id = _services.EdmCampaignCreate(edm_campaign);


                    foreach (string file in files)
                    {

                        // Extract just the name (e.g., "data.txt") to build the new path
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(targetDir, fileName);

                        // Copy the file (true allows overwriting)
                        File.Copy(file, destFile, true);

                        FileInfo fileInfo = new FileInfo(file);
                        long bytes = fileInfo.Length;
                        double mb = bytes / 1024.0 / 1024.0;

                        // 2. Get Dimensions
                        using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                        {
                            using (Image img = Image.FromStream(fs, false, false))
                            {
                                int width = img.Width;
                                int height = img.Height;

                                EdmFile edm_file = new EdmFile()
                                {
                                    EdmCampaignId = campaign_id,
                                    FIleName = fileName,
                                    Dimensions = width + "x" + height,
                                    Size = Math.Round(mb, 2).ToString(),
                                    Type = Path.GetExtension(file),
                                    UploadedBy = edm_model.created_by,
                                    UploadedDate = DateTime.Now,
                                    IsDeleted = 0
                                };

                                _services.EdmFileCreate(edm_file);
                            }
                        }
                    }


                    result.StatusCode = 200;
                    result.Message = "copy success";

                }
                else
                {
                    result.StatusCode = 500;
                    result.Message = "copy fail";
                }


            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }



        [HttpPost]
        [ActionName("EdmContentClone")]
        public ResultMsg EdmContentClone(EdmContentModel edm_model)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                if (edm_model != null)
                {
                    EdmContent edm_content = new EdmContent()
                    {
                        id = Guid.NewGuid().ToString(),
                        projectName = edm_model.projectName,
                        data = edm_model.data,
                        created_by = edm_model.created_by,
                        created_datetime = DateTime.Now,
                        status = 0,
                        is_deleted = 0,
                    };

                    EdmContent edm_record = _services.GetEdmContentById(edm_model.ID.ToUpper());


                    edm_model.token = "l1XhJoZ3mg2TQarBZCZAFlixOOf4wEemfWFKGc7xwS2GAzBDZQK8C06fsu1TjzDcjYKqw8902SYOPhmQF6F01z4MJfFMQ4JhZAMP";
                    edm_model.imageFolder = edm_record.imageFolder;

                    string id = _services.EdmContentCreate(edm_content);

                    if (!String.IsNullOrEmpty(id))
                    {
                        //string url = "https://localhost:44326/api/EdmContent/EdmCopyFile";
                        //string url = "https://hkclubs.local.opentide.com.cn/ClubsAPI/api/EdmContent/EdmCopyFile";
                        string url = "https://hkclubs.samsung.com/ClubsAPI/api/EdmContent/EdmCopyFile";
                        string jsonString = JsonConvert.SerializeObject(edm_model);
                        string copy_response = http_request.posturl_with_response(url, jsonString);
                        ResultMsg json_response = JsonConvert.DeserializeObject<ResultMsg>(copy_response);

                        if (json_response.StatusCode == 200)
                        {
                            result.StatusCode = 200;
                            result.Message = "clone success";
                        }
                        else
                        {
                            result.StatusCode = json_response.StatusCode;
                            result.Message = json_response.Message;
                        }
                    }
                    else
                    {
                        result.StatusCode = 500;
                        result.Message = "clone failed";
                    }
                }
                else
                {
                    result.StatusCode = 500;
                    result.Message = "clone failed";
                }


            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [ActionName("GetEdmContentById")]
        public ResultMsg GetEdmContentById(EdmContent edm_content)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                if (!String.IsNullOrEmpty(edm_content.id))
                {
                    EdmContent edm_record = _services.GetEdmContentById(edm_content.id.ToUpper());
                    result.StatusCode = 200;
                    result.Message = "success";
                    result.Data = edm_record;
                }
                else
                {
                    result.StatusCode = 200;
                    result.Message = "success";
                }

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }



        [HttpPost]
        [ActionName("GetEdmContentList")]
        public ResultMsg GetEdmContentList(EdmContent edm_content)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                List<EdmContent> lst_edm = _services.GetEdmContentList(edm_content.projectName);
                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_edm;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [ActionName("EdmContentUpdate")]
        public ResultMsg EdmContentUpdate(EdmContent edm_content)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                if (edm_content != null)
                {
                    edm_content.updated_datetime = DateTime.Now;
                    edm_content.is_deleted = 0;

                    bool update_result = _services.EdmContentUpdate(edm_content);

                    if (update_result)
                    {
                        result.StatusCode = 200;
                        result.Message = "success";

                    }
                    else
                    {
                        result.StatusCode = 500;
                        result.Message = "updated failed";
                    }
                }

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

    }
}