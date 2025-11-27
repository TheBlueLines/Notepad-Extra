namespace Edit
{
	public partial class Base : Form
	{
		public Base()
		{
			InitializeComponent();
			Program.field = field;
		}
		private void save_Click(object sender, EventArgs e)
		{
			if (Program.path == string.Empty)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Title = "Szöveg mentése";
				saveFileDialog.Filter = "TTMCX Fájl (*.ttmcx)|*.ttmcx|Minden fájl (*.*)|*.*";
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					Program.path = saveFileDialog.FileName;
					Program.SaveFile();
				}
			}
			else
			{
				Program.SaveFile();
			}
		}
		private void load_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = "Szöveg mentése";
			openFileDialog.Filter = "TTMCX Fájl (*.ttmcx)|*.ttmcx|Minden fájl (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				Program.path = openFileDialog.FileName;
				Program.LoadFile();
			}
		}
		private void replace_Click(object sender, EventArgs e)
		{
			Replace replace = new Replace();
			replace.ShowDialog();
		}
		private void timer1_Tick(object sender, EventArgs e)
		{
			if (Program.trigger)
			{
				LoadBase();
				timer1.Enabled = true;
			}
		}
		private void LoadBase()
		{
			field.Text = string.Empty;
			timer1.Enabled = false;
			for (int i = 0; i < Program.tmp.Length; i++)
			{
				if (Program.fore.ContainsKey(i))
				{
					field.SelectionColor = Color.FromArgb(Program.fore[i]);
				}
				if (Program.back.ContainsKey(i))
				{
					field.SelectionBackColor = Color.FromArgb(Program.back[i]);
				}
				if (Program.bold.ContainsKey(i))
				{
					if (Program.bold[i])
					{
						field.SelectionFont = new Font(field.Font, FontStyle.Bold);
					}
					else
					{
						field.SelectionFont = new Font(field.Font, FontStyle.Regular);
					}
				}
				field.AppendText(Program.tmp[i].ToString());
			}
			Program.trigger = false;
		}
		private void toolbox_Click(object sender, EventArgs e)
		{
			Toolbox form = new();
			form.ShowDialog();
		}
		private void style_Click(object sender, EventArgs e)
		{
			Style form = new();
			form.ShowDialog();
		}
	}
}