using ClubsCRM.Model.Model.Table;
using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class HomeLandingRepository
    {

        protected readonly dbContext c;
        private StringUtil _string_util = new StringUtil();
        public HomeLandingRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<HomeLanding> GetLandingList()
        {
            try
            {
                List<HomeLanding> lst_landing = c.HomeLanding.Where(l => l.status == 1 && l.is_deleted == 0).OrderByDescending(l => l.display_order).ToList();
                return lst_landing;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public HomeLanding GetHomeKVById(int id)
        {
            try
            {
                HomeLanding home_kv = c.HomeLanding.Where(l => l.is_deleted == 0 && l.id == id).FirstOrDefault();
                return home_kv;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<VideoLanding> GetVideoList()
        {
            try
            {
                List<VideoLanding> lst_video = c.VideoLanding.Where(l => l.status == 1 && l.is_deleted == 0).OrderByDescending(l => l.id).ToList();
                return lst_video;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<BlogLanding> GetBlogList()
        {
            try
            {
                List<BlogLanding> lst_blog = c.BlogLanding.Where(l => l.status == 1 && l.is_deleted == 0).OrderByDescending(l => l.id).ToList();
                return lst_blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public BlogLanding GetBlogById(int id)
        {
            try
            {
                BlogLanding blog = c.BlogLanding.Where(l => l.status == 1 && l.is_deleted == 0 && l.id == id).FirstOrDefault();
                return blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public BlogLanding GetAllBlogById(int id)
        {
            try
            {
                BlogLanding blog = c.BlogLanding.Where(l => l.is_deleted == 0 && l.id == id).FirstOrDefault();
                return blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public VideoLanding GetVideoById(int id)
        {
            try
            {
                VideoLanding video = c.VideoLanding.Where(l => l.is_deleted == 0 && l.id == id).FirstOrDefault();
                return video;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<VideoLanding> GetRelatedVideoList(string[] hashtag_list)
        {
            try
            {
                string where_sql = " AND (";
                int iCounter = 0;
                foreach(string item in hashtag_list)
                {
                    if (iCounter == 0)
                    {
                        where_sql = where_sql + " hashtag LIKE '%" + _string_util.Checktxt(item) + "%'";
                    }
                    else
                    {
                        where_sql = where_sql + " OR hashtag LIKE '%" + _string_util.Checktxt(item) + "%'";
                    }
                    iCounter++;

                }
                //List<VideoLanding> lst_video = c.VideoLanding.Where(l => hashtag_list.Any(hashtag =>
                //(l.desc_hk != null && l.desc_hk.ToLower().Contains(hashtag.ToLower())) || (l.desc_hk_en != null && l.desc_hk_en.ToLower().Contains(hashtag.ToLower())) || 
                //(l.html_hk != null  && l.html_hk.Contains(hashtag)) || (l.html_hk_en != null && l.html_hk_en.Contains(hashtag)) || 
                //(l.title_hk != null && l.title_hk.ToLower().Contains(hashtag.ToLower())) || (l.title_hk_en != null && l.title_hk_en.ToLower().Contains(hashtag.ToLower()))
                //))
                //.Where(l => l.status == 1 && l.is_deleted == 0) .OrderByDescending(l => l.id).ToList();

                List<VideoLanding> lst_video = new List<VideoLanding>();

                string sql = "select * from VideoLanding where status = 1 and is_deleted = 0" + where_sql + ")";

                lst_video = c.Database.SqlQuery<VideoLanding>(sql).ToList();
                //List<VideoLanding> lst_video = c.VideoLanding.Where(l => hashtag_list.Any(hashtag =>
                //(l.hashtag == hashtag)
                //))
                //.Where(l => l.status == 1 && l.is_deleted == 0).OrderByDescending(l => l.id).ToList();

                return lst_video;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException);
                return null;
            }
        }

        public List<BlogLanding> GetRelatedBlogList(string[] hashtag_list)
        {
            try
            {
                string where_sql = " AND (";
                int iCounter = 0;
                foreach (string item in hashtag_list)
                {
                    if (iCounter == 0)
                    {
                        where_sql = where_sql + " hashtag LIKE '%" + _string_util.Checktxt(item) + "%'";
                    }
                    else
                    {
                        where_sql = where_sql + " OR hashtag LIKE '%" + _string_util.Checktxt(item) + "%'";
                    }
                    iCounter++;

                }
                //List<VideoLanding> lst_video = c.VideoLanding.Where(l => hashtag_list.Any(hashtag =>
                //(l.desc_hk != null && l.desc_hk.ToLower().Contains(hashtag.ToLower())) || (l.desc_hk_en != null && l.desc_hk_en.ToLower().Contains(hashtag.ToLower())) || 
                //(l.html_hk != null  && l.html_hk.Contains(hashtag)) || (l.html_hk_en != null && l.html_hk_en.Contains(hashtag)) || 
                //(l.title_hk != null && l.title_hk.ToLower().Contains(hashtag.ToLower())) || (l.title_hk_en != null && l.title_hk_en.ToLower().Contains(hashtag.ToLower()))
                //))
                //.Where(l => l.status == 1 && l.is_deleted == 0) .OrderByDescending(l => l.id).ToList();

                List<BlogLanding> lst_blog = new List<BlogLanding>();

                string sql = "select * from BlogLanding where status = 1 and is_deleted = 0" + where_sql + ")";

                lst_blog = c.Database.SqlQuery<BlogLanding>(sql).ToList();
                //List<VideoLanding> lst_video = c.VideoLanding.Where(l => hashtag_list.Any(hashtag =>
                //(l.hashtag == hashtag)
                //))
                //.Where(l => l.status == 1 && l.is_deleted == 0).OrderByDescending(l => l.id).ToList();

                return lst_blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool AddVideoView(int video_id)
        {
            try
            {
                VideoLanding update_record = c.VideoLanding.Find(video_id);
                if (update_record != null)
                {
                    update_record.view_no = update_record.view_no + 1;
                    c.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool AddBlogView(int blog_id)
        {
            try
            {
                BlogLanding update_record = c.BlogLanding.Find(blog_id);
                if (update_record != null)
                {
                    update_record.view_no = update_record.view_no + 1;
                    c.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<VideoLanding> SearchVideo(string title, string status, int type)
        {
            try
            {
                List<VideoLanding> lst_video = c.VideoLanding.Where(l => l.is_deleted == 0).OrderByDescending(l => l.id).ToList();

                if (status != "100")
                {
                    lst_video = lst_video.Where(l => l.status == short.Parse(status)).ToList();
                }

                if (type != 100)
                {
                    lst_video = lst_video.Where(l => l.type == type).ToList();
                }

                if (!String.IsNullOrEmpty(title))
                {
                    lst_video = lst_video.Where(l => l.title_hk.ToLower().Contains(title.ToLower()) || l.title_hk_en.ToLower().Contains(title.ToLower())).ToList();
                }

                return lst_video;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<BlogLanding> SearchBlog(string title, string status)
        {
            try
            {
                List<BlogLanding> lst_blog = c.BlogLanding.Where(l => l.is_deleted == 0).OrderByDescending(l => l.id).ToList();

                if (status != "100")
                {
                    lst_blog = lst_blog.Where(l => l.status == short.Parse(status)).ToList();
                }

                if (!String.IsNullOrEmpty(title))
                {
                    lst_blog = lst_blog.Where(l => l.title_hk.ToLower().Contains(title.ToLower()) || l.title_hk_en.ToLower().Contains(title.ToLower())).ToList();
                }

                return lst_blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<HomeLanding> SearchHomeKV(string title, string status)
        {
            try
            {
                List<HomeLanding> lst_home_kv = c.HomeLanding.Where(l => l.is_deleted == 0).OrderByDescending(l => l.display_order).ToList();


                if (status != "100")
                {
                    lst_home_kv = lst_home_kv.Where(l => l.status == short.Parse(status)).ToList();
                }

                if (!String.IsNullOrEmpty(title))
                {
                    lst_home_kv = lst_home_kv.Where(l => l.desc_hk.ToLower().Contains(title.ToLower()) || l.desc_hk_en.ToLower().Contains(title.ToLower())).ToList();
                }

                return lst_home_kv;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public HomeLanding UpdateHomeKVById(HomeLanding home_kv)
        {
            try
            {
                HomeLanding update_record = GetHomeKVById(home_kv.id);
                update_record.desc_hk = home_kv.desc_hk;
                update_record.desc_hk_en = home_kv.desc_hk_en;
                update_record.url_hk = home_kv.url_hk;
                update_record.url_hk_en = home_kv.url_hk_en;
                update_record.desktop_img_hk = home_kv.desktop_img_hk;
                update_record.desktop_img_hk_en = home_kv.desktop_img_hk_en;
                update_record.mobile_hk = home_kv.mobile_hk;
                update_record.mobile_hk_en = home_kv.mobile_hk_en;
                update_record.display_order = home_kv.display_order != 0 ? home_kv.display_order : update_record.display_order;
                update_record.status = home_kv.status;
                update_record.created_by = home_kv.created_by;
                update_record.created_datetime = home_kv.created_datetime;
                update_record.updated_by = home_kv.updated_by;
                update_record.updated_datetime = home_kv.updated_datetime;
                c.SaveChanges();
                return update_record;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int CreateHomeKV(HomeLanding home_kv)
        {
            try
            {
                c.HomeLanding.Add(home_kv);
                c.SaveChanges();
                int id = home_kv.id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool DeleteHomeKVById(HomeLanding kv)
        {
            try
            {
                HomeLanding update_record = GetHomeKVById(kv.id);
                update_record.is_deleted = kv.is_deleted;
                update_record.deleted_by = kv.deleted_by;
                update_record.deleted_datetime = kv.deleted_datetime;

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int AddVideo(VideoLanding video)
        {
            try
            {
                c.VideoLanding.Add(video);
                c.SaveChanges();
                int id = video.id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int AddBlog(BlogLanding blog)
        {
            try
            {
                c.BlogLanding.Add(blog);
                c.SaveChanges();
                int id = blog.id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public VideoLanding UpdateVideoById(VideoLanding video)
        {
            try
            {
                VideoLanding update_record = GetVideoById(video.id);
                update_record.thumbnail_hk = video.thumbnail_hk;
                update_record.thumbnail_hk_en = video.thumbnail_hk_en;
                update_record.url_hk = video.url_hk;
                update_record.url_hk_en = video.url_hk_en;
                update_record.desc_hk = video.desc_hk;
                update_record.desc_hk_en = video.desc_hk_en;
                update_record.theme = video.theme;
                update_record.product = video.product;
                update_record.display_order = video.display_order != 0 ? video.display_order : update_record.display_order;
                update_record.status = video.status;
                update_record.created_by = video.created_by;
                update_record.created_datetime = video.created_datetime;
                update_record.hashtag = video.hashtag;
                update_record.updated_by = video.updated_by;
                update_record.updated_datetime = video.updated_datetime;
                update_record.title_hk = video.title_hk;
                update_record.title_hk_en = video.title_hk_en;
                update_record.type = video.type;
                c.SaveChanges();
                return update_record;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public BlogLanding UpdateBlogById(BlogLanding blog)
        {
            try
            {
                BlogLanding update_record = GetAllBlogById(blog.id);
                update_record.thumbnail_hk = blog.thumbnail_hk;
                update_record.thumbnail_hk_en = blog.thumbnail_hk_en;
                update_record.kv_hk = blog.kv_hk;
                update_record.kv_hk_en = blog.kv_hk_en;
                update_record.desc_hk = blog.desc_hk;
                update_record.desc_hk_en = blog.desc_hk_en;
                update_record.html_hk = blog.html_hk;
                update_record.html_hk_en = blog.html_hk_en;
                update_record.theme = blog.theme;
                update_record.product = blog.product;
                update_record.display_order = blog.display_order != 0 ? blog.display_order : update_record.display_order;
                update_record.status = blog.status;
                update_record.created_by = blog.created_by;
                update_record.created_datetime = blog.created_datetime;
                update_record.hashtag = blog.hashtag;
                update_record.updated_by = blog.updated_by;
                update_record.updated_datetime = blog.updated_datetime;
                update_record.title_hk = blog.title_hk;
                update_record.title_hk_en = blog.title_hk_en;
                update_record.trainer_id = blog.trainer_id;
                update_record.keywords_tc = blog.keywords_tc;
                update_record.keywords_en = blog.keywords_en;
                c.SaveChanges();
                return update_record;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public bool DeleteVideoById(VideoLanding video)
        {
            try
            {
                VideoLanding update_record = GetVideoById(video.id);
                update_record.is_deleted = video.is_deleted;
                update_record.deleted_by = video.deleted_by;
                update_record.deleted_datetime = video.deleted_datetime;

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteBlogById(BlogLanding blog)
        {
            try
            {
                BlogLanding update_record = GetAllBlogById(blog.id);
                update_record.is_deleted = blog.is_deleted;
                update_record.deleted_by = blog.deleted_by;
                update_record.deleted_datetime = blog.deleted_datetime;

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


    }
}
