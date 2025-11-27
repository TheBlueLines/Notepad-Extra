using System.Text;

namespace Edit
{
    public partial class Toolbox : Form
    {
        public Toolbox()
        {
            InitializeComponent();
        }
        private void compress_on_Click(object sender, EventArgs e)
        {
            Program.field.Text = Convert.ToBase64String(Encoding.UTF8.GetBytes(Program.field.Text));
        }

        private void compress_off_Click(object sender, EventArgs e)
        {
            Program.field.Text = Encoding.UTF8.GetString(Convert.FromBase64String(Program.field.Text));
        }

        private void hex_on_Click(object sender, EventArgs e)
        {
            Program.field.Text = Convert.ToHexString(Encoding.UTF8.GetBytes(Program.field.Text));
        }

        private void hex_off_Click(object sender, EventArgs e)
        {
            Program.field.Text = Encoding.UTF8.GetString(Convert.FromHexString(Program.field.Text));
        }

        private void array_on_Click(object sender, EventArgs e)
        {
            string x = string.Empty;
            foreach (byte b in Encoding.UTF8.GetBytes(Program.field.Text))
            {
                x = x + b + " ";
            }
            x = x[..^1];
            Program.field.Text = x;
        }

        private void array_off_Click(object sender, EventArgs e)
        {
            List<byte> bytes = new();
            foreach (string value in Program.field.Text.Split(' '))
            {
                bytes.Add(byte.Parse(value));
            }
            Program.field.Text = Encoding.UTF8.GetString(bytes.ToArray());
        }
    }
}