using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singelton
{
    public class DocumentSaver
    {
        private static DocumentSaver _instance;
        private static readonly object _lock = new object();

        private readonly string _folder;

        private DocumentSaver()
        {
            _folder = "Docs";
            if (!Directory.Exists(_folder))
                Directory.CreateDirectory(_folder);
        }

        public static DocumentSaver Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DocumentSaver();
                    return _instance;
                }
            }
        }

        public void Save( string content)
        {
            string fullPath = Path.Combine(_folder, "default.txt");
            File.WriteAllText(fullPath, content);

            Logger.Instance.Log($"[DocumentSaver] Збережено файл: {fullPath}");
        }
    }
}
