using CodeFirstEFinAsp.netcoredemo.Models;

namespace CodeFirstEFinAsp.netcoredemo.Repositories
{
    public interface IPost
    {
        List<Post> GetPosts();

        Post GetPostByID(int postid);

        void InsertPost(Post post);

        void DeletePost(int postid);

        void UpdatePost(Post post);

         void save();
    }
}
