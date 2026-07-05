namespace TimeProga
{
    partial class OBJECTIVE3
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
            this.txtSchedule = new System.Windows.Forms.TextBox();
            this.btnShowHours = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSchedule
            // 
            this.txtSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSchedule.Location = new System.Drawing.Point(12, 12);
            this.txtSchedule.Multiline = true;
            this.txtSchedule.Name = "txtSchedule";
            this.txtSchedule.Size = new System.Drawing.Size(507, 426);
            this.txtSchedule.TabIndex = 0;
            // 
            // btnShowHours
            // 
            this.btnShowHours.BackColor = System.Drawing.Color.Violet;
            this.btnShowHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowHours.Location = new System.Drawing.Point(563, 189);
            this.btnShowHours.Name = "btnShowHours";
            this.btnShowHours.Size = new System.Drawing.Size(215, 83);
            this.btnShowHours.TabIndex = 1;
            this.btnShowHours.Text = " Показати час уроків";
            this.btnShowHours.UseVisualStyleBackColor = false;
            this.btnShowHours.Click += new System.EventHandler(this.btnShowHours_Click);
            // 
            // OBJECTIVE3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnShowHours);
            this.Controls.Add(this.txtSchedule);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "OBJECTIVE3";
            this.Text = "OBJECTIVE3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSchedule;
        private System.Windows.Forms.Button btnShowHours;
    }
}