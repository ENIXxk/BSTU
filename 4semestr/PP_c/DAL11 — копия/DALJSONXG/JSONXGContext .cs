using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

namespace DALJSONXG
{
    public class JSONXGContext : IDisposable
    {
        private FileStream fs;
        public List<WSRef> WSRefs { get; set; } = new List<WSRef>();
        private JSONXGContext(string fileName)
        {
            if (!File.Exists(fileName))
            {
                this.fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                JsonSerializer.SerializeAsync(this.fs, WSRefs).Wait();
            }
            else
            {
                this.fs = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite);
                WSRefs = Load();
            }
        }

        public static JSONXGContext Create(string fileName)
        {
            return new JSONXGContext(fileName);
        }

        private List<WSRef> Load()
        {
            this.fs.Seek(0, SeekOrigin.Begin);
            var data = JsonSerializer.DeserializeAsync<List<WSRef>>(this.fs).Result;
            return data ?? new List<WSRef>();
        }

        public int SaveChanges()
        {
            fs.SetLength(0);               
            fs.Seek(0, SeekOrigin.Begin);      
            JsonSerializer.SerializeAsync(this.fs, WSRefs).Wait();
            return 1;
        }

        public bool addWSRef(WSRef wsRef)
        {
            wsRef.Id = GetNextWsRefId();
            WSRefs.Add(wsRef);
            return true;
        }

        private int GetNextWsRefId()
        {
            if (WSRefs.Count == 0) return 1;
            return WSRefs.Max(r => r.Id) + 1;
        }

        public bool addComment(Comment comment)
        {
            var ws = WSRefs.FirstOrDefault(w => w.Id == comment.WSrefId);
            if (ws == null) return false;

            comment.Id = GetNextCommentId();
            ws.Comments.Add(comment);
            return true;
        }

        private int GetNextCommentId()
        {
            int maxId = 0;
            foreach (var ws in WSRefs)
            {
                if (ws.Comments != null && ws.Comments.Count > 0)
                {
                    int nextMax = ws.Comments.Max(c => c.Id);
                    if (nextMax > maxId) maxId = nextMax;
                }
            }
            return maxId + 1;
        }

        public void Dispose()
        {
            fs.Dispose();
        }
    }
}
