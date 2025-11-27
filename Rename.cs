namespace Edit
{
    public partial class Replace : Form
    {
        public Replace()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Program.field.Text = Program.field.Text.Replace(textBox1.Text, textBox2.Text);
        }
    }
}
