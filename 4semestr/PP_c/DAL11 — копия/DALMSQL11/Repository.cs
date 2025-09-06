using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALMSQL11;
using REPO;

namespace DALMSQL11
{
    public class Repository : IRepository
    {
        Context context;
        private Repository()
        {
            this.context = new Context();
        }
        public static IRepository Create() { return new Repository(); }
        public List<Comment> getAllComment()
        {
            /*List<Comment> rc = new List<Comment>();
            if (this.context.Comments != null)
            {
                rc.AddRange(this.context.Comments);
            }*/
            return this.context.Comments.ToList<Comment>();
        }
        public List<WSRef> getAllWSRef()
        {
            /*List<WSRef> rc = new List<WSRef>();
            if (this.context.WSRefs != null)
            {
                rc.AddRange(this.context.WSRefs);
            }*/
            return this.context.WSRefs.ToList<WSRef>();
        }
        public bool addWSRef(WSRef wsref)
        {
            bool rc = false;
            if (this.context.WSRefs != null)
            {
                context.Database.BeginTransaction();
                context.WSRefs.Add(wsref);
                rc = (context.SaveChanges() > 0);
                //WSRef x = context.WSRefs.OrderByDescending(e => e.Id).First();
                context.Database.CommitTransaction();
            }
            return rc;
            /*try
            {
                using var context = new Context();
                context.Add(wsref);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex}");
                return false;
            }*/
        }
        //public List<WSRef> getWSRefByDescription(string text)
        //{
        //    List<WSRef> rc = new List<WSRef>();
        //    if (this.context.WSRefs != null)
        //    {
        //        rc.AddRange(this.context.WSRefs.Select(wsRef =>  (wsRef.Description != null)? wsRef.Description.Contains(text):false));


        //       // rc.AddRange(this.context.WSRefs.Find()
        //    }
        //    return rc;
        //}

        public void Dispose()
        {
            this.context.Dispose();
        }

        public bool addComment(Comment comment)
        {
            this.context.Comments.Add(comment);
            return (this.context.SaveChanges() > 0);
        }

    }
}