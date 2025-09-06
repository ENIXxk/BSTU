using System.Collections.Generic;
using System.Linq;
using GREPO;

namespace DALJSONXG
{
    public interface IRepository : IRepository<WSRef, Comment>;

    public class Repository : IRepository
    {
        private readonly JSONXGContext context;

        public Repository()
        {
            this.context = JSONXGContext.Create("WSRefXG.json");
        }

        public List<WSRef> getAllWSRef()
        {
            return context.WSRefs;
        }

        public List<Comment> getAllComment()
        {
            var result = new List<Comment>();
            foreach (var ws in context.WSRefs)
            {
                result.AddRange(ws.Comments);
            }
            return result;
        }

        public Comment? GetCommentById(int id)
        {
            return getAllComment().FirstOrDefault(c => c.Id == id);
        }

        public bool addWSRef(WSRef wsRef)
        {
            if (context.addWSRef(wsRef))
            {
                return context.SaveChanges() > 0;
            }
            return false;
        }

        public bool addComment(Comment comment)
        {
            if (comment.WSrefId <= 0)
            {
                comment.WSrefId = context.WSRefs[0].Id;
            }

            if (context.addComment(comment))
            {
                return context.SaveChanges() > 0;
            }
            return false;
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
