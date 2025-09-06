using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lec04LibN
{   
    public partial class Logger : ILogger
    {
        private static Logger logger;
        private string LogFileName = $"../../../../LOGS/LOG_{DateTime.Now.ToString("yyyyMMdd-hhmm")}.txt";
        private int ID;
        private List<string> NameBuffer = new List<string>();

        private Logger()
        {
            ID = 0;
        }
        public static ILogger Create()
        {
            if (logger is not null)
            {
                return logger;
            }

            logger = new Logger();

            return logger;
        }

        public void Start(string title)
        {
            ID++;

            NameBuffer.Add(title);

            LogFileWrite("START", "");
        }

        public void Stop()
        {
            ID++;

            string removedNameBuffer = string.Empty;

            if (NameBuffer.Count > 0)
            {
                removedNameBuffer = NameBuffer.Last();

                NameBuffer.RemoveAt(NameBuffer.Count - 1);

                LogFileWrite("STOP", "");

                return;
            }

            LogFileWrite("STOP", $"No NameBuffer to remove");
        }

        public void Log(string message)
        {
            ID++;

            LogFileWrite("INFO", message);
        }

        private void LogFileWrite(string logTypeName, string message)
        {
            string logID = ID.ToString();
            string logNamebuf = string.Empty;
            foreach (var namebuf in NameBuffer)
            {
                logNamebuf += $"{namebuf}:";
            }

            string log = $"{logID} - {DateTime.Now} - {logTypeName} {logNamebuf}   {message}";

            if (File.Exists(LogFileName))
            {
                StreamWriter streamA = null;
                try
                {
                    streamA = File.AppendText(LogFileName);
                    streamA.WriteLine(log);
                }
                finally
                {
                    if (streamA != null)
                    {
                        streamA.Dispose();
                    }
                }

                return;
            }

            StreamWriter stream = null;

            try
            {
                stream = File.CreateText(LogFileName);
                stream.WriteLine($"{logID} - {DateTime.Now} - FIRST");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Произошла ошибка при записи в файл: {ex.Message}");
            }
            finally
            {
                if (stream != null)
                {
                    stream.Dispose();
                }
            }

            ID++;

            LogFileWrite(logTypeName, message);
        }
    }
}