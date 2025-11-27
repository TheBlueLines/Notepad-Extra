namespace Edit
{
    partial class Toolbox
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Toolbox));
			compress_on = new Button();
			compress_off = new Button();
			hex_on = new Button();
			hex_off = new Button();
			array_on = new Button();
			array_off = new Button();
			SuspendLayout();
			// 
			// compress_on
			// 
			compress_on.Font = new Font("Microsoft Sans Serif", 27.75F);
			compress_on.Location = new Point(12, 12);
			compress_on.Name = "compress_on";
			compress_on.Size = new Size(300, 100);
			compress_on.TabIndex = 0;
			compress_on.Text = "Convert text to base64";
			compress_on.UseVisualStyleBackColor = true;
			compress_on.Click += compress_on_Click;
			// 
			// compress_off
			// 
			compress_off.Font = new Font("Microsoft Sans Serif", 27.75F);
			compress_off.Location = new Point(318, 12);
			compress_off.Name = "compress_off";
			compress_off.Size = new Size(300, 100);
			compress_off.TabIndex = 1;
			compress_off.Text = "Convert base64 to text";
			compress_off.UseVisualStyleBackColor = true;
			compress_off.Click += compress_off_Click;
			// 
			// hex_on
			// 
			hex_on.Font = new Font("Microsoft Sans Serif", 27.75F);
			hex_on.Location = new Point(12, 118);
			hex_on.Name = "hex_on";
			hex_on.Size = new Size(300, 100);
			hex_on.TabIndex = 2;
			hex_on.Text = "Convert text to hex string";
			hex_on.UseVisualStyleBackColor = true;
			hex_on.Click += hex_on_Click;
			// 
			// hex_off
			// 
			hex_off.Font = new Font("Microsoft Sans Serif", 27.75F);
			hex_off.Location = new Point(318, 118);
			hex_off.Name = "hex_off";
			hex_off.Size = new Size(300, 100);
			hex_off.TabIndex = 3;
			hex_off.Text = "Convert hex string to text";
			hex_off.UseVisualStyleBackColor = true;
			hex_off.Click += hex_off_Click;
			// 
			// array_on
			// 
			array_on.Font = new Font("Microsoft Sans Serif", 27.75F);
			array_on.Location = new Point(12, 224);
			array_on.Name = "array_on";
			array_on.Size = new Size(300, 100);
			array_on.TabIndex = 4;
			array_on.Text = "Convert text to byte array";
			array_on.UseVisualStyleBackColor = true;
			array_on.Click += array_on_Click;
			// 
			// array_off
			// 
			array_off.Font = new Font("Microsoft Sans Serif", 27.75F);
			array_off.Location = new Point(318, 224);
			array_off.Name = "array_off";
			array_off.Size = new Size(300, 100);
			array_off.TabIndex = 5;
			array_off.Text = "Convert byte array to text";
			array_off.UseVisualStyleBackColor = true;
			array_off.Click += array_off_Click;
			// 
			// Toolbox
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(630, 334);
			Controls.Add(array_off);
			Controls.Add(array_on);
			Controls.Add(hex_off);
			Controls.Add(hex_on);
			Controls.Add(compress_off);
			Controls.Add(compress_on);
			FormBorderStyle = FormBorderStyle.Fixed3D;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Toolbox";
			Text = "Master Toolbox";
			ResumeLayout(false);

		}

		#endregion

		private Button compress_on;
        private Button compress_off;
        private Button hex_on;
        private Button hex_off;
        private Button array_on;
        private Button array_off;
    }
}