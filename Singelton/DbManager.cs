using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singelton
{
    public class DbManager
    {
        private static DbManager _instance;
        private static readonly object _lock = new object();

        public string ConnectionString { get; set; } = "ExampleConection";

        private DbManager() { }

        public static DbManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DbManager();
                    return _instance;
                }
            }
        }

        public void Connect()
        {
            Logger.Instance.Log("[DbManager] Підключення до БД: " + ConnectionString);
        }

        public void Execute(string query)
        {
            Logger.Instance.Log("[DbManager] Виконую запит: " + query);
            DocumentSaver.Instance.Save(query);
        }
    }

}
