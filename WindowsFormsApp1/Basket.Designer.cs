namespace WindowsFormsApp1
{
    partial class Basket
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pimage = new System.Windows.Forms.PictureBox();
            this.lname = new System.Windows.Forms.Label();
            this.lquantity = new System.Windows.Forms.Label();
            this.lcost = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pimage)).BeginInit();
            this.SuspendLayout();
            // 
            // pimage
            // 
            this.pimage.Location = new System.Drawing.Point(12, 3);
            this.pimage.Name = "pimage";
            this.pimage.Size = new System.Drawing.Size(144, 151);
            this.pimage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pimage.TabIndex = 1;
            this.pimage.TabStop = false;
            // 
            // lname
            // 
            this.lname.AutoSize = true;
            this.lname.BackColor = System.Drawing.Color.Transparent;
            this.lname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lname.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lname.Location = new System.Drawing.Point(3, 163);
            this.lname.Name = "lname";
            this.lname.Size = new System.Drawing.Size(76, 16);
            this.lname.TabIndex = 4;
            this.lname.Text = "Название:";
            // 
            // lquantity
            // 
            this.lquantity.AutoSize = true;
            this.lquantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lquantity.ForeColor = System.Drawing.Color.White;
            this.lquantity.Location = new System.Drawing.Point(3, 202);
            this.lquantity.Name = "lquantity";
            this.lquantity.Size = new System.Drawing.Size(54, 16);
            this.lquantity.TabIndex = 5;
            this.lquantity.Text = "Кол-во:";
            // 
            // lcost
            // 
            this.lcost.AutoSize = true;
            this.lcost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lcost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lcost.Location = new System.Drawing.Point(3, 183);
            this.lcost.Name = "lcost";
            this.lcost.Size = new System.Drawing.Size(80, 16);
            this.lcost.TabIndex = 6;
            this.lcost.Text = "Стоимость:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.button1.Location = new System.Drawing.Point(9, 222);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 30);
            this.button1.TabIndex = 7;
            this.button1.Text = "Удалить товар";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Basket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Blue;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lcost);
            this.Controls.Add(this.lquantity);
            this.Controls.Add(this.lname);
            this.Controls.Add(this.pimage);
            this.Location = new System.Drawing.Point(3, 163);
            this.Name = "Basket";
            this.Size = new System.Drawing.Size(171, 260);
            this.Load += new System.EventHandler(this.Basket_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pimage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pimage;
        private System.Windows.Forms.Label lname;
        private System.Windows.Forms.Label lquantity;
        private System.Windows.Forms.Label lcost;
        private System.Windows.Forms.Button button1;
    }
}
