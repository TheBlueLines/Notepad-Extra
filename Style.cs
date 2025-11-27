namespace Edit
{
    public partial class Style : Form
    {
        public Style()
        {
            InitializeComponent();
        }
        private void setForeColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Program.foreColor = colorDialog1.Color;
                if (Program.field != null)
                {
                    Program.fore[Program.field.SelectionStart] = Program.foreColor.ToArgb();
                    Program.fore[Program.field.SelectionStart + Program.field.SelectionLength] = Color.Black.ToArgb();
                    Program.tmp = Program.field.Text;
                    Program.trigger = true;
                }
            }
        }

        private void setBackColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Program.backColor = colorDialog1.Color;
                if (Program.field != null)
                {
                    Program.back[Program.field.SelectionStart] = Program.backColor.ToArgb();
                    Program.back[Program.field.SelectionStart + Program.field.SelectionLength] = Color.Transparent.ToArgb();
                    Program.tmp = Program.field.Text;
                    Program.trigger = true;
                }
            }
        }
        private void bold_Click(object sender, EventArgs e)
        {
            if (Program.field != null)
            {
                if (Program.field.SelectionLength != 0)
                {
                    if (Program.field.SelectionFont.Bold)
                    {
                        Program.field.SelectionFont = new Font(Program.field.Font, FontStyle.Regular);
                        Program.bold[Program.field.SelectionStart] = false;
                    }
                    else
                    {
                        for (int i = Program.field.SelectionStart; i <= Program.field.SelectionLength; i++)
                        {
                            if (Program.bold.ContainsKey(i))
                            {
                                Program.bold.Remove(i);
                            }
                        }
                        Program.field.SelectionFont = new Font(Program.field.Font, FontStyle.Bold);
                        Program.bold[Program.field.SelectionStart] = true;
                        Program.bold[Program.field.SelectionStart + Program.field.SelectionLength] = false;
                    }
                }
            }
        }
    }
}
