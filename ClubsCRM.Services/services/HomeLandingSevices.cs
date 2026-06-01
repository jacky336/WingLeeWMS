using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class HomeLandingSevices
    {
        private HomeLandingRepository _repository;

        public HomeLandingSevices()
        {
            this._repository = new HomeLandingRepository();
        }

        public List<HomeLanding> GetLandingList()
        {          
            try
            {
                List<HomeLanding> lst_landing = _repository.GetLandingList();
                return lst_landing;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public HomeLanding GetHomKVById(int kv_id)
        {
            try
            {
                HomeLanding home_kv = _repository.GetHomeKVById(kv_id);
                return home_kv;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<VideoLanding> GetVideoList(bool isLogin)
        {
            try
            {
                List<VideoLanding> lst_video = new List<VideoLanding>();
                if (isLogin == true)
                {
                    lst_video = _repository.GetVideoList().Where(v => v.type == 1 || v.type == 3).ToList();
                }
                else
                {
                    lst_video = _repository.GetVideoList().Where(v => v.type == 1).ToList();
                }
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
                List<BlogLanding> lst_blog = _repository.GetBlogList();
                return lst_blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public BlogLanding GetBlogById(int blog_id)
        {
            try
            {
                BlogLanding blog = _repository.GetBlogById(blog_id);
                return blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public BlogLanding GetAllBlogById(int blog_id)
        {
            try
            {
                BlogLanding blog = _repository.GetAllBlogById(blog_id);
                return blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public VideoLanding GetVideoById(int video_id)
        {
            try
            {
                VideoLanding video = _repository.GetVideoById(video_id);
                return video;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<VideoLanding> GetRelatedVideoList(string[] hashtag_list,bool isLogin)
        {
            try
            {
                List<VideoLanding> lst_video = new List<VideoLanding>();

                if (isLogin == true)
                {
                    lst_video = _repository.GetRelatedVideoList(hashtag_list).Where(v => v.type == 1 || v.type == 3).ToList();
                }
                else
                {
                    lst_video = _repository.GetRelatedVideoList(hashtag_list).Where(v => v.type == 1).ToList();
                }

                return lst_video;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<BlogLanding> GetRelatedBlogList(string[] hashtag_list)
        {
            try
            {
                List<BlogLanding> lst_blog = _repository.GetRelatedBlogList(hashtag_list);
                return lst_blog;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool AddArticleView(int record_id, string type)
        {
            bool result = false;
            try
            {
                if(type == "blog")
                {
                    result = _repository.AddBlogView(record_id);
                    result = true;
                }
                else if(type == "video")
                {
                    result = _repository.AddVideoView(record_id);
                    result = true;
                }
                return result;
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
                List<VideoLanding> lst_video = _repository.SearchVideo(title, status, type);
                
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
                List<BlogLanding> lst_blog = _repository.SearchBlog(title, status);
                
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
                List<HomeLanding> lst_home_kv = _repository.SearchHomeKV(title, status);

                return lst_home_kv;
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
                int id = _repository.CreateHomeKV(home_kv);
                home_kv.display_order = id;
                UpdateHomeKVById(home_kv);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public HomeLanding UpdateHomeKVById(HomeLanding home_kv)
        {
            try
            {
                HomeLanding result = _repository.UpdateHomeKVById(home_kv);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool DeletHomeKvById(HomeLanding kv)
        {
            try
            {
                bool result = _repository.DeleteHomeKVById(kv);
                return result;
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
                int id = _repository.AddVideo(video);
                video.display_order = id;
                UpdateVideoById(video);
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
                int id = _repository.AddBlog(blog);
                blog.display_order = id;
                UpdateBlogById(blog);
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
                VideoLanding result = _repository.UpdateVideoById(video);
                return result;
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
                BlogLanding result = _repository.UpdateBlogById(blog);
                return result;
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
                bool result = _repository.DeleteVideoById(video);
                return result;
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
                bool result = _repository.DeleteBlogById(blog);
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }




    }

}
