namespace LV1_Zad1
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
            lbl_podaci = new Label();
            lbl_status = new Label();
            txt_kriticna = new TextBox();
            btn_start_stop = new Button();
            SuspendLayout();
            // 
            // lbl_podaci
            // 
            lbl_podaci.AutoSize = true;
            lbl_podaci.Location = new Point(202, 102);
            lbl_podaci.Name = "lbl_podaci";
            lbl_podaci.Size = new Size(0, 15);
            lbl_podaci.TabIndex = 0;
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            lbl_status.Location = new Point(287, 255);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(0, 15);
            lbl_status.TabIndex = 1;
            // 
            // txt_kriticna
            // 
            txt_kriticna.Location = new Point(554, 251);
            txt_kriticna.Name = "txt_kriticna";
            txt_kriticna.Size = new Size(100, 23);
            txt_kriticna.TabIndex = 2;
            // 
            // btn_start_stop
            // 
            btn_start_stop.Location = new Point(528, 102);
            btn_start_stop.Name = "btn_start_stop";
            btn_start_stop.Size = new Size(75, 23);
            btn_start_stop.TabIndex = 3;
            btn_start_stop.Text = "Pokreni";
            btn_start_stop.UseVisualStyleBackColor = true;
            btn_start_stop.Click += btn_start_stop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_start_stop);
            Controls.Add(txt_kriticna);
            Controls.Add(lbl_status);
            Controls.Add(lbl_podaci);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_podaci;
        private Label lbl_status;
        private TextBox txt_kriticna;
        private Button btn_start_stop;
    }
}
