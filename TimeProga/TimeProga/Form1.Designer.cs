namespace TimeProga
{
    partial class OBJECTIVE1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnTimeNow = new System.Windows.Forms.Button();
            this.btnNextForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTimeNow
            // 
            this.btnTimeNow.BackColor = System.Drawing.Color.GreenYellow;
            this.btnTimeNow.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTimeNow.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnTimeNow.Location = new System.Drawing.Point(92, 107);
            this.btnTimeNow.Name = "btnTimeNow";
            this.btnTimeNow.Size = new System.Drawing.Size(594, 238);
            this.btnTimeNow.TabIndex = 0;
            this.btnTimeNow.Text = "Натисни щоб дізнатися теперішній час";
            this.btnTimeNow.UseVisualStyleBackColor = false;
            this.btnTimeNow.Click += new System.EventHandler(this.btnTimeNow_Click);
            // 
            // btnNextForm
            // 
            this.btnNextForm.BackColor = System.Drawing.Color.Cyan;
            this.btnNextForm.Location = new System.Drawing.Point(634, 388);
            this.btnNextForm.Name = "btnNextForm";
            this.btnNextForm.Size = new System.Drawing.Size(141, 50);
            this.btnNextForm.TabIndex = 1;
            this.btnNextForm.Text = "друга програма ->";
            this.btnNextForm.UseVisualStyleBackColor = false;
            this.btnNextForm.Click += new System.EventHandler(this.btnNextForm_Click);
            // 
            // OBJECTIVE1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnNextForm);
            this.Controls.Add(this.btnTimeNow);
            this.Name = "OBJECTIVE1";
            this.Text = "1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTimeNow;
        private System.Windows.Forms.Button btnNextForm;
    }
}

