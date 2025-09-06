using GREPO;
using Microsoft.EntityFrameworkCore;

namespace DALMSQLXG
{
    public interface IRepository : IRepository<WSRef, Comment>;
    public class Repository : IRepository
    {
        private readonly MSQLXGContext context;

        public Repository()
        {

            this.context = new MSQLXGContext();
        }

        public static IRepository<WSRef, Comment> Create()
        {
            return new Repository();
        }


        public List<WSRef> getAllWSRef()
        {
            return context.WSRefs.ToList();
        }

        public List<Comment> getAllComment()
        {
            return context.Comments.ToList();
        }

        public Comment? GetCommentById(int Id)
        {
            return context.Comments.Find(Id);
        }

        public bool addWSRef(WSRef wsRef)
        {
            context.WSRefs.Add(wsRef);
            return context.SaveChanges() > 0;
        }

        public bool addComment(Comment comment)
        {
            if (comment.WSrefId <= 0)
            {
                throw new ArgumentException(nameof(comment.WSrefId));
            }
            context.Comments.Add(comment);
            return context.SaveChanges() > 0;
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
