using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singelton
{
    public class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();

        public static event Action<string> OnLog;


        private readonly string _file;

        private Logger()
        {
            _file = "log.txt";
        }

        public static Logger Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new Logger();
                    return _instance;
                }
            }
        }

        public void Log(string msg)
        {
            string line = $"{DateTime.Now:HH:mm:ss} {msg}";
            File.AppendAllText(_file, line + Environment.NewLine);
        }
    }
}
