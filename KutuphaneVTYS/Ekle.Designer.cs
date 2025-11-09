namespace KutuphaneVTYS
{
    partial class Ekle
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
            this.islemComboBox = new System.Windows.Forms.ComboBox();
            this.yardımcıPanel = new System.Windows.Forms.Panel();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.araTxt2 = new System.Windows.Forms.TextBox();
            this.araTxt1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ekleLbl = new System.Windows.Forms.Label();
            this.kayitPanel = new System.Windows.Forms.Panel();
            this.GeriBtn = new KutuphaneVTYS.Custom_Classes.CustomButton();
            this.yardımcıPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // islemComboBox
            // 
            this.islemComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.islemComboBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.islemComboBox.FormattingEnabled = true;
            this.islemComboBox.Location = new System.Drawing.Point(12, 52);
            this.islemComboBox.Name = "islemComboBox";
            this.islemComboBox.Size = new System.Drawing.Size(212, 24);
            this.islemComboBox.TabIndex = 0;
            this.islemComboBox.SelectedIndexChanged += new System.EventHandler(this.islemComboBox_SelectedIndexChanged);
            // 
            // yardımcıPanel
            // 
            this.yardımcıPanel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.yardımcıPanel.BackColor = System.Drawing.Color.White;
            this.yardımcıPanel.Controls.Add(this.dataGridView2);
            this.yardımcıPanel.Controls.Add(this.araTxt2);
            this.yardımcıPanel.Controls.Add(this.araTxt1);
            this.yardımcıPanel.Controls.Add(this.dataGridView1);
            this.yardımcıPanel.Location = new System.Drawing.Point(12, 82);
            this.yardımcıPanel.Name = "yardımcıPanel";
            this.yardımcıPanel.Size = new System.Drawing.Size(441, 399);
            this.yardımcıPanel.TabIndex = 2;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(0, 265);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(441, 131);
            this.dataGridView2.TabIndex = 1;
            // 
            // araTxt2
            // 
            this.araTxt2.Location = new System.Drawing.Point(0, 237);
            this.araTxt2.Name = "araTxt2";
            this.araTxt2.Size = new System.Drawing.Size(212, 22);
            this.araTxt2.TabIndex = 4;
            this.araTxt2.TextChanged += new System.EventHandler(this.araTxt2_TextChanged);
            // 
            // araTxt1
            // 
            this.araTxt1.Location = new System.Drawing.Point(0, 23);
            this.araTxt1.Name = "araTxt1";
            this.araTxt1.Size = new System.Drawing.Size(212, 22);
            this.araTxt1.TabIndex = 3;
            this.araTxt1.TextChanged += new System.EventHandler(this.araTxt1_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 51);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(441, 131);
            this.dataGridView1.TabIndex = 0;
            // 
            // ekleLbl
            // 
            this.ekleLbl.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ekleLbl.AutoSize = true;
            this.ekleLbl.BackColor = System.Drawing.Color.Transparent;
            this.ekleLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ekleLbl.ForeColor = System.Drawing.Color.Black;
            this.ekleLbl.Location = new System.Drawing.Point(315, 12);
            this.ekleLbl.Name = "ekleLbl";
            this.ekleLbl.Size = new System.Drawing.Size(70, 32);
            this.ekleLbl.TabIndex = 4;
            this.ekleLbl.Text = "Ekle";
            this.ekleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // kayitPanel
            // 
            this.kayitPanel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.kayitPanel.BackColor = System.Drawing.Color.Transparent;
            this.kayitPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.kayitPanel.Location = new System.Drawing.Point(489, 82);
            this.kayitPanel.Name = "kayitPanel";
            this.kayitPanel.Size = new System.Drawing.Size(441, 399);
            this.kayitPanel.TabIndex = 1;
            // 
            // GeriBtn
            // 
            this.GeriBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.GeriBtn.BackColor = System.Drawing.Color.Brown;
            this.GeriBtn.BackgroundColor = System.Drawing.Color.Brown;
            this.GeriBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.GeriBtn.BorderColor = System.Drawing.Color.IndianRed;
            this.GeriBtn.BorderRadius = 20;
            this.GeriBtn.BorderSize = 0;
            this.GeriBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GeriBtn.FlatAppearance.BorderSize = 0;
            this.GeriBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GeriBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GeriBtn.ForeColor = System.Drawing.Color.White;
            this.GeriBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.GeriBtn.Location = new System.Drawing.Point(810, 12);
            this.GeriBtn.Name = "GeriBtn";
            this.GeriBtn.Size = new System.Drawing.Size(120, 64);
            this.GeriBtn.TabIndex = 9;
            this.GeriBtn.Text = "Geri";
            this.GeriBtn.TextColor = System.Drawing.Color.White;
            this.GeriBtn.UseVisualStyleBackColor = false;
            this.GeriBtn.Click += new System.EventHandler(this.GeriBtn_Click);
            // 
            // Ekle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(942, 493);
            this.Controls.Add(this.GeriBtn);
            this.Controls.Add(this.ekleLbl);
            this.Controls.Add(this.yardımcıPanel);
            this.Controls.Add(this.kayitPanel);
            this.Controls.Add(this.islemComboBox);
            this.Name = "Ekle";
            this.Text = "Ekle";
            this.yardımcıPanel.ResumeLayout(false);
            this.yardımcıPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox islemComboBox;
        private System.Windows.Forms.Panel yardımcıPanel;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox araTxt2;
        private System.Windows.Forms.TextBox araTxt1;
        private System.Windows.Forms.Label ekleLbl;
        private System.Windows.Forms.Panel kayitPanel;
        private Custom_Classes.CustomButton GeriBtn;
    }
}