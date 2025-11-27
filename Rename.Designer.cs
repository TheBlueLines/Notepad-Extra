namespace Edit
{
    partial class Replace
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Replace));
			textBox1 = new TextBox();
			textBox2 = new TextBox();
			button1 = new Button();
			SuspendLayout();
			// 
			// textBox1
			// 
			textBox1.Font = new Font("Microsoft Sans Serif", 18F);
			textBox1.Location = new Point(12, 12);
			textBox1.Name = "textBox1";
			textBox1.Size = new Size(200, 35);
			textBox1.TabIndex = 0;
			// 
			// textBox2
			// 
			textBox2.Font = new Font("Microsoft Sans Serif", 18F);
			textBox2.Location = new Point(12, 54);
			textBox2.Name = "textBox2";
			textBox2.Size = new Size(200, 35);
			textBox2.TabIndex = 1;
			// 
			// button1
			// 
			button1.Font = new Font("Microsoft Sans Serif", 15.75F);
			button1.Location = new Point(12, 96);
			button1.Name = "button1";
			button1.Size = new Size(200, 36);
			button1.TabIndex = 2;
			button1.Text = "REPLACE";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// Replace
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(221, 142);
			Controls.Add(button1);
			Controls.Add(textBox2);
			Controls.Add(textBox1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "Replace";
			Text = "Replace";
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
    }
}