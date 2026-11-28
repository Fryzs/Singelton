namespace Singelton
{
    /// <summary>Одинак для збереження документів у папку Docs поруч із програмою.</summary>
    public sealed class DocumentSaver
    {
        private static readonly Lazy<DocumentSaver> _instance = new(() => new DocumentSaver());

        private const string FileName = "default.txt";
        private readonly string _folder;

        private DocumentSaver()
        {
            _folder = Path.Combine(AppContext.BaseDirectory, "Docs");
        }

        public static DocumentSaver Instance => _instance.Value;

        public void Save(string content)
        {
            // Папка створюється під час збереження: якщо її видалили, поки
            // програма працює, запис усе одно вдасться.
            Directory.CreateDirectory(_folder);
            string fullPath = Path.Combine(_folder, FileName);
            File.WriteAllText(fullPath, content);
            Logger.Instance.Log($"[DocumentSaver] Збережено файл: {fullPath}");
        }
    }
}
