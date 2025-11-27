namespace Edit
{
    partial class Base
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Base));
			field = new RichTextBox();
			save = new Button();
			load = new Button();
			replace = new Button();
			timer1 = new System.Windows.Forms.Timer(components);
			toolbox = new Button();
			style = new Button();
			SuspendLayout();
			// 
			// field
			// 
			field.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			field.Font = new Font("Microsoft Sans Serif", 27.75F);
			field.Location = new Point(0, 30);
			field.Name = "field";
			field.Size = new Size(800, 420);
			field.TabIndex = 0;
			field.Text = "";
			// 
			// save
			// 
			save.Font = new Font("Microsoft Sans Serif", 14.25F);
			save.Location = new Point(0, 0);
			save.Name = "save";
			save.Size = new Size(160, 30);
			save.TabIndex = 1;
			save.Text = "SAVE";
			save.UseVisualStyleBackColor = true;
			save.Click += save_Click;
			// 
			// load
			// 
			load.Font = new Font("Microsoft Sans Serif", 14.25F);
			load.Location = new Point(160, 0);
			load.Name = "load";
			load.Size = new Size(160, 30);
			load.TabIndex = 2;
			load.Text = "LOAD";
			load.UseVisualStyleBackColor = true;
			load.Click += load_Click;
			// 
			// replace
			// 
			replace.Font = new Font("Microsoft Sans Serif", 14.25F);
			replace.Location = new Point(320, 0);
			replace.Name = "replace";
			replace.Size = new Size(160, 30);
			replace.TabIndex = 3;
			replace.Text = "REPLACE";
			replace.UseVisualStyleBackColor = true;
			replace.Click += replace_Click;
			// 
			// timer1
			// 
			timer1.Enabled = true;
			timer1.Tick += timer1_Tick;
			// 
			// toolbox
			// 
			toolbox.Font = new Font("Microsoft Sans Serif", 14.25F);
			toolbox.Location = new Point(480, 0);
			toolbox.Name = "toolbox";
			toolbox.Size = new Size(160, 30);
			toolbox.TabIndex = 4;
			toolbox.Text = "TOOLBOX";
			toolbox.UseVisualStyleBackColor = true;
			toolbox.Click += toolbox_Click;
			// 
			// style
			// 
			style.BackColor = Color.White;
			style.Font = new Font("Microsoft Sans Serif", 14.25F);
			style.Location = new Point(640, 0);
			style.Name = "style";
			style.Size = new Size(160, 30);
			style.TabIndex = 7;
			style.Text = "STYLE";
			style.UseVisualStyleBackColor = false;
			style.Click += style_Click;
			// 
			// Base
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(style);
			Controls.Add(toolbox);
			Controls.Add(replace);
			Controls.Add(load);
			Controls.Add(save);
			Controls.Add(field);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "Base";
			Text = "Notepad Extra";
			ResumeLayout(false);

		}

		#endregion

		private RichTextBox field;
        private Button save;
        private Button load;
        private Button replace;
        private System.Windows.Forms.Timer timer1;
        private Button toolbox;
        private Button style;
    }
}