namespace LV1_Zad2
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
            lbl_vrijeme = new Label();
            txt_alarm = new TextBox();
            btn_start = new Button();
            SuspendLayout();
            // 
            // lbl_vrijeme
            // 
            lbl_vrijeme.AutoSize = true;
            lbl_vrijeme.Location = new Point(272, 117);
            lbl_vrijeme.Name = "lbl_vrijeme";
            lbl_vrijeme.Size = new Size(38, 15);
            lbl_vrijeme.TabIndex = 0;
            lbl_vrijeme.Text = "label1";
            // 
            // txt_alarm
            // 
            txt_alarm.Location = new Point(298, 221);
            txt_alarm.Name = "txt_alarm";
            txt_alarm.Size = new Size(100, 23);
            txt_alarm.TabIndex = 1;
            // 
            // btn_start
            // 
            btn_start.Location = new Point(550, 147);
            btn_start.Name = "btn_start";
            btn_start.Size = new Size(75, 23);
            btn_start.TabIndex = 2;
            btn_start.Text = "Pokreni";
            btn_start.UseVisualStyleBackColor = true;
            btn_start.Click += btn_start_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_start);
            Controls.Add(txt_alarm);
            Controls.Add(lbl_vrijeme);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_vrijeme;
        private TextBox txt_alarm;
        private Button btn_start;
    }
}
