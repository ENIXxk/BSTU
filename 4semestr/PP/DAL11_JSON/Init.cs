using REPO;
namespace DAL11_JSON
{
    public class Init
    {
        public static void Execute()
        {
            using (IRepository repo = Repository.Create())
            {
                if (repo.getAllComment().Count == 0)
                {
                    var ws1 = new WSRef
                    {
                        Description = "Oracle, DMBS, PL/SQL",
                        Url = @"https://www.oracle.com",
                        Minus = 1,
                        Plus = 3,
                        Comments = new List<Comment>()
                    };

                    var ws2 = new WSRef
                    {
                        Description = "Java, Jakarta, Java SE, J2EE",
                        Url = @"https://jakarta.ee/",
                        Minus = 2,
                        Plus = 5,
                        Comments = new List<Comment>()
                    };

                    repo.addWSRef(ws1);
                    repo.addWSRef(ws2);

                    var comment1 = new Comment
                    {
                        WSrefId = ws1.Id,
                        Commtext = "very useful link",
                        Stamp = DateTime.Now
                    };

                    var comment2 = new Comment
                    {
                        WSrefId = ws2.Id,
                        Commtext = "deprecated information",
                        Stamp = DateTime.Now
                    };

                    repo.addComment(comment1);
                    repo.addComment(comment2);
                }
            }
        }
    }
}


