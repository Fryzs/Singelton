namespace Singelton
{
    /// <summary>Одинак-імітація менеджера бази даних: журналює запити та зберігає їх у документ.</summary>
    public sealed class DbManager
    {
        private static readonly Lazy<DbManager> _instance = new(() => new DbManager());

        public string ConnectionString { get; set; } = "ExampleConnection";

        private DbManager() { }

        public static DbManager Instance => _instance.Value;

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
