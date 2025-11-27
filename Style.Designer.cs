namespace Edit
{
    partial class Style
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Style));
			colorDialog1 = new ColorDialog();
			setForeColor = new Button();
			setBackColor = new Button();
			bold = new Button();
			SuspendLayout();
			// 
			// setForeColor
			// 
			setForeColor.Font = new Font("Microsoft Sans Serif", 27.75F);
			setForeColor.Location = new Point(14, 12);
			setForeColor.Name = "setForeColor";
			setForeColor.Size = new Size(300, 50);
			setForeColor.TabIndex = 0;
			setForeColor.Text = "Fore Color";
			setForeColor.UseVisualStyleBackColor = true;
			setForeColor.Click += setForeColor_Click;
			// 
			// setBackColor
			// 
			setBackColor.Font = new Font("Microsoft Sans Serif", 27.75F);
			setBackColor.Location = new Point(14, 68);
			setBackColor.Name = "setBackColor";
			setBackColor.Size = new Size(300, 50);
			setBackColor.TabIndex = 2;
			setBackColor.Text = "Back Color";
			setBackColor.UseVisualStyleBackColor = true;
			setBackColor.Click += setBackColor_Click;
			// 
			// bold
			// 
			bold.Font = new Font("Microsoft Sans Serif", 27.75F);
			bold.Location = new Point(14, 124);
			bold.Name = "bold";
			bold.Size = new Size(300, 50);
			bold.TabIndex = 4;
			bold.Text = "Bold Text";
			bold.UseVisualStyleBackColor = true;
			bold.Click += bold_Click;
			// 
			// Style
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(326, 181);
			Controls.Add(bold);
			Controls.Add(setBackColor);
			Controls.Add(setForeColor);
			FormBorderStyle = FormBorderStyle.Fixed3D;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Style";
			SizeGripStyle = SizeGripStyle.Hide;
			Text = "Style";
			ResumeLayout(false);

		}

		#endregion

		private ColorDialog colorDialog1;
        private Button setForeColor;
        private Button setBackColor;
        private Button bold;
    }
}