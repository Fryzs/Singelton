namespace Singelton
{
    public partial class Form1 : Form
    {
        private const string BaseTitle = "Singleton";

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            Text = BaseTitle;
            Logger.OnLog += Logger_OnLog;
            FormClosed += (_, _) => Logger.OnLog -= Logger_OnLog;
        }

        // Останній запис журналу показується в заголовку вікна — так видно,
        // що кожен одинак справді спрацював.
        private void Logger_OnLog(string line)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Logger_OnLog(line)));
                return;
            }
            Text = $"{BaseTitle} — {line}";
        }

        private bool RequireText(TextBox box, string message)
        {
            if (!string.IsNullOrWhiteSpace(box.Text)) return true;
            MessageBox.Show(this, message, BaseTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            box.Focus();
            return false;
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Помилка запису файлу", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── DocumentSaver ──────────────────────────────────────────────────────

        private void button1_Click(object sender, EventArgs e)
        {
            if (!RequireText(textBox2, "Немає вмісту для збереження.")) return;
            Run(() => DocumentSaver.Instance.Save(textBox2.Text));
        }

        // ─── DbManager ──────────────────────────────────────────────────────────

        private void button2_Click(object sender, EventArgs e) => Run(() => DbManager.Instance.Execute("Create table"));

        private void button3_Click(object sender, EventArgs e) => Run(() => DbManager.Instance.Execute("Update table"));

        private void button4_Click(object sender, EventArgs e) => Run(() => DbManager.Instance.Execute("Delete table"));

        // execute — запит з поля на панелі DbManager (раніше брався текст
        // з поля DocumentSaver).
        private void button6_Click(object sender, EventArgs e)
        {
            if (!RequireText(textBox3, "Введіть запит!")) return;
            Run(() => DbManager.Instance.Execute(textBox3.Text));
        }

        // ─── Logger ─────────────────────────────────────────────────────────────

        private void button5_Click(object sender, EventArgs e)
        {
            if (!RequireText(textBox1, "Введіть текст для журналу.")) return;
            Run(() => Logger.Instance.Log(textBox1.Text));
        }
    }
}
