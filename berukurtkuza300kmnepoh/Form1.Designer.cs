namespace berukurtkuza300kmnepoh
{
    partial class Form1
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
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            button1 = new Button();
            timer2 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(104, 30);
            label1.Name = "label1";
            label1.Size = new Size(614, 47);
            label1.TabIndex = 0;
            label1.Text = "Крч привки это вирус(*()()(";
            // 
            // button1
            // 
            button1.FlatAppearance.BorderColor = Color.FromArgb(192, 0, 192);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Image = Properties.Resources.images;
            button1.ImageAlign = ContentAlignment.TopCenter;
            button1.Location = new Point(299, 215);
            button1.Name = "button1";
            button1.Size = new Size(202, 109);
            button1.TabIndex = 1;
            button1.Text = "кнопка ниче не делает)";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 15000;
            timer2.Tick += timer2_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "perkahollic";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Label label1;
        private Button button1;
        private System.Windows.Forms.Timer timer2;
    }
}
