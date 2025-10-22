using BlogDataLibrary.Models;
using System.Collections.Generic;

namespace BlogDataLibrary.Data
{
    public interface ISqlData
    {
        void AddPost(int userId, string title, string body);
        UserModel Authenticate(string username, string password);
        List<ListPostModel> ListPosts();
        void Register(string username, string firstName, string lastName, string password);
        ListPostModel ShowPostDetails(int id);
    }
}