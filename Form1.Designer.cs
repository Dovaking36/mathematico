namespace mathematico
{
    partial class Form1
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.labelCurrentCard = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.labelPlacedCount = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rb_PVP = new System.Windows.Forms.RadioButton();
            this.rb_PVE = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rb_dif_1 = new System.Windows.Forms.RadioButton();
            this.rb_dif_0 = new System.Windows.Forms.RadioButton();
            this.rb_dif_3 = new System.Windows.Forms.RadioButton();
            this.rb_dif_2 = new System.Windows.Forms.RadioButton();
            this.rb_dif_7 = new System.Windows.Forms.RadioButton();
            this.rb_dif_6 = new System.Windows.Forms.RadioButton();
            this.rb_dif_5 = new System.Windows.Forms.RadioButton();
            this.rb_dif_4 = new System.Windows.Forms.RadioButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.правилаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.колодаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(8, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(601, 601);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(721, 43);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(601, 601);
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // labelCurrentCard
            // 
            this.labelCurrentCard.AutoSize = true;
            this.labelCurrentCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCurrentCard.Location = new System.Drawing.Point(638, 199);
            this.labelCurrentCard.Name = "labelCurrentCard";
            this.labelCurrentCard.Size = new System.Drawing.Size(46, 51);
            this.labelCurrentCard.TabIndex = 2;
            this.labelCurrentCard.Text = "0";
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStatus.Location = new System.Drawing.Point(539, 680);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(268, 37);
            this.labelStatus.TabIndex = 3;
            this.labelStatus.Text = "Игра не началась";
            // 
            // labelPlacedCount
            // 
            this.labelPlacedCount.AutoSize = true;
            this.labelPlacedCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPlacedCount.Location = new System.Drawing.Point(625, 607);
            this.labelPlacedCount.Name = "labelPlacedCount";
            this.labelPlacedCount.Size = new System.Drawing.Size(80, 37);
            this.labelPlacedCount.TabIndex = 4;
            this.labelPlacedCount.Text = "0/50";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rb_PVE);
            this.groupBox1.Controls.Add(this.rb_PVP);
            this.groupBox1.Location = new System.Drawing.Point(615, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(100, 94);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Режим Игры";
            // 
            // rb_PVP
            // 
            this.rb_PVP.AutoSize = true;
            this.rb_PVP.Location = new System.Drawing.Point(6, 19);
            this.rb_PVP.Name = "rb_PVP";
            this.rb_PVP.Size = new System.Drawing.Size(46, 17);
            this.rb_PVP.TabIndex = 0;
            this.rb_PVP.TabStop = true;
            this.rb_PVP.Text = "PVP";
            this.rb_PVP.UseVisualStyleBackColor = true;
            // 
            // rb_PVE
            // 
            this.rb_PVE.AutoSize = true;
            this.rb_PVE.Location = new System.Drawing.Point(7, 42);
            this.rb_PVE.Name = "rb_PVE";
            this.rb_PVE.Size = new System.Drawing.Size(46, 17);
            this.rb_PVE.TabIndex = 1;
            this.rb_PVE.TabStop = true;
            this.rb_PVE.Text = "PVE";
            this.rb_PVE.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rb_dif_7);
            this.groupBox2.Controls.Add(this.rb_dif_6);
            this.groupBox2.Controls.Add(this.rb_dif_5);
            this.groupBox2.Controls.Add(this.rb_dif_4);
            this.groupBox2.Controls.Add(this.rb_dif_3);
            this.groupBox2.Controls.Add(this.rb_dif_2);
            this.groupBox2.Controls.Add(this.rb_dif_1);
            this.groupBox2.Controls.Add(this.rb_dif_0);
            this.groupBox2.Location = new System.Drawing.Point(615, 339);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(100, 265);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Сложность Бота";
            // 
            // rb_dif_1
            // 
            this.rb_dif_1.AutoSize = true;
            this.rb_dif_1.Location = new System.Drawing.Point(7, 60);
            this.rb_dif_1.Name = "rb_dif_1";
            this.rb_dif_1.Size = new System.Drawing.Size(55, 17);
            this.rb_dif_1.TabIndex = 1;
            this.rb_dif_1.TabStop = true;
            this.rb_dif_1.Tag = "1";
            this.rb_dif_1.Text = "Тупой";
            this.rb_dif_1.UseVisualStyleBackColor = true;
            // 
            // rb_dif_0
            // 
            this.rb_dif_0.AutoSize = true;
            this.rb_dif_0.Location = new System.Drawing.Point(6, 37);
            this.rb_dif_0.Name = "rb_dif_0";
            this.rb_dif_0.Size = new System.Drawing.Size(50, 17);
            this.rb_dif_0.TabIndex = 0;
            this.rb_dif_0.TabStop = true;
            this.rb_dif_0.Tag = "0";
            this.rb_dif_0.Text = "Коля";
            this.rb_dif_0.UseVisualStyleBackColor = true;
            // 
            // rb_dif_3
            // 
            this.rb_dif_3.AutoSize = true;
            this.rb_dif_3.Location = new System.Drawing.Point(8, 106);
            this.rb_dif_3.Name = "rb_dif_3";
            this.rb_dif_3.Size = new System.Drawing.Size(91, 17);
            this.rb_dif_3.TabIndex = 3;
            this.rb_dif_3.TabStop = true;
            this.rb_dif_3.Tag = "3";
            this.rb_dif_3.Text = "Нормальный";
            this.rb_dif_3.UseVisualStyleBackColor = true;
            // 
            // rb_dif_2
            // 
            this.rb_dif_2.AutoSize = true;
            this.rb_dif_2.Location = new System.Drawing.Point(7, 83);
            this.rb_dif_2.Name = "rb_dif_2";
            this.rb_dif_2.Size = new System.Drawing.Size(62, 17);
            this.rb_dif_2.TabIndex = 2;
            this.rb_dif_2.TabStop = true;
            this.rb_dif_2.Tag = "2";
            this.rb_dif_2.Text = "Лёгкий";
            this.rb_dif_2.UseVisualStyleBackColor = true;
            // 
            // rb_dif_7
            // 
            this.rb_dif_7.AutoSize = true;
            this.rb_dif_7.Location = new System.Drawing.Point(6, 198);
            this.rb_dif_7.Name = "rb_dif_7";
            this.rb_dif_7.Size = new System.Drawing.Size(43, 17);
            this.rb_dif_7.TabIndex = 7;
            this.rb_dif_7.TabStop = true;
            this.rb_dif_7.Tag = "7";
            this.rb_dif_7.Text = "Бог";
            this.rb_dif_7.UseVisualStyleBackColor = true;
            // 
            // rb_dif_6
            // 
            this.rb_dif_6.AutoSize = true;
            this.rb_dif_6.Location = new System.Drawing.Point(6, 175);
            this.rb_dif_6.Name = "rb_dif_6";
            this.rb_dif_6.Size = new System.Drawing.Size(54, 17);
            this.rb_dif_6.TabIndex = 6;
            this.rb_dif_6.TabStop = true;
            this.rb_dif_6.Tag = "6";
            this.rb_dif_6.Text = "Дима";
            this.rb_dif_6.UseVisualStyleBackColor = true;
            // 
            // rb_dif_5
            // 
            this.rb_dif_5.AutoSize = true;
            this.rb_dif_5.Location = new System.Drawing.Point(6, 152);
            this.rb_dif_5.Name = "rb_dif_5";
            this.rb_dif_5.Size = new System.Drawing.Size(75, 17);
            this.rb_dif_5.TabIndex = 5;
            this.rb_dif_5.TabStop = true;
            this.rb_dif_5.Tag = "5";
            this.rb_dif_5.Text = "Эйнштейн";
            this.rb_dif_5.UseVisualStyleBackColor = true;
            // 
            // rb_dif_4
            // 
            this.rb_dif_4.AutoSize = true;
            this.rb_dif_4.Location = new System.Drawing.Point(7, 129);
            this.rb_dif_4.Name = "rb_dif_4";
            this.rb_dif_4.Size = new System.Drawing.Size(72, 17);
            this.rb_dif_4.TabIndex = 4;
            this.rb_dif_4.TabStop = true;
            this.rb_dif_4.Tag = "4";
            this.rb_dif_4.Text = "Сложный";
            this.rb_dif_4.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.правилаToolStripMenuItem,
            this.колодаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1346, 24);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // правилаToolStripMenuItem
            // 
            this.правилаToolStripMenuItem.Name = "правилаToolStripMenuItem";
            this.правилаToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.правилаToolStripMenuItem.Text = "Правила";
            this.правилаToolStripMenuItem.Click += new System.EventHandler(this.правилаToolStripMenuItem_Click);
            // 
            // колодаToolStripMenuItem
            // 
            this.колодаToolStripMenuItem.Name = "колодаToolStripMenuItem";
            this.колодаToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.колодаToolStripMenuItem.Text = "Колода";
            this.колодаToolStripMenuItem.Click += new System.EventHandler(this.колодаToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1346, 742);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.labelPlacedCount);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelCurrentCard);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label labelCurrentCard;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label labelPlacedCount;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rb_PVE;
        private System.Windows.Forms.RadioButton rb_PVP;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rb_dif_7;
        private System.Windows.Forms.RadioButton rb_dif_6;
        private System.Windows.Forms.RadioButton rb_dif_5;
        private System.Windows.Forms.RadioButton rb_dif_4;
        private System.Windows.Forms.RadioButton rb_dif_3;
        private System.Windows.Forms.RadioButton rb_dif_2;
        private System.Windows.Forms.RadioButton rb_dif_1;
        private System.Windows.Forms.RadioButton rb_dif_0;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem правилаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem колодаToolStripMenuItem;
    }
}

