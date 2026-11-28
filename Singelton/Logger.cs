namespace Singelton
{
    /// <summary>Одинак-журнал: дописує повідомлення з часом у log.txt поруч із програмою.</summary>
    public sealed class Logger
    {
        // Lazy<T> гарантує одне створення навіть з кількох потоків без ручного lock.
        private static readonly Lazy<Logger> _instance = new(() => new Logger());

        /// <summary>Сповіщення про кожен новий запис (раніше подія ніколи не викликалась).</summary>
        public static event Action<string>? OnLog;

        private readonly object _fileLock = new();
        private readonly string _file;

        private Logger()
        {
            _file = Path.Combine(AppContext.BaseDirectory, "log.txt");
        }

        public static Logger Instance => _instance.Value;

        public void Log(string msg)
        {
            string line = $"{DateTime.Now:HH:mm:ss} {msg}";
            lock (_fileLock)
            {
                File.AppendAllText(_file, line + Environment.NewLine);
            }
            OnLog?.Invoke(line);
        }
    }
}
