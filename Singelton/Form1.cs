namespace Singelton
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Logger.OnLog += Logger_OnLog;

        }

        private void Logger_OnLog(string line)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Logger_OnLog(line)));
                return;
            }


        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DbManager.Instance.Execute("Delete table");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string content = textBox2.Text;

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Немає вмісту для збереження.");
                return;
            }

            DocumentSaver.Instance.Save(content);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DbManager.Instance.Execute("Create table");
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            string query = textBox2.Text;
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть запит!");
                return;
            }

            DbManager.Instance.Execute(query);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DbManager.Instance.Execute("Update table");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string log = textBox1.Text;
            Logger.Instance.Log(log);
        }
    }
}
