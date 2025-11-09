namespace KutuphaneVTYS
{
    partial class Guncelle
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
            this.araTxt = new System.Windows.Forms.TextBox();
            this.baslikLbl = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.guncellePanel = new System.Windows.Forms.Panel();
            this.GeriBtn = new KutuphaneVTYS.Custom_Classes.CustomButton();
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
            this.islemComboBox.TabIndex = 3;
            this.islemComboBox.SelectedIndexChanged += new System.EventHandler(this.islemComboBox_SelectedIndexChanged);
            // 
            // araTxt
            // 
            this.araTxt.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.araTxt.Location = new System.Drawing.Point(12, 106);
            this.araTxt.Name = "araTxt";
            this.araTxt.Size = new System.Drawing.Size(212, 22);
            this.araTxt.TabIndex = 5;
            this.araTxt.TextChanged += new System.EventHandler(this.araTxt_TextChanged);
            // 
            // baslikLbl
            // 
            this.baslikLbl.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.baslikLbl.AutoSize = true;
            this.baslikLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.baslikLbl.Location = new System.Drawing.Point(401, 9);
            this.baslikLbl.Name = "baslikLbl";
            this.baslikLbl.Size = new System.Drawing.Size(128, 32);
            this.baslikLbl.TabIndex = 6;
            this.baslikLbl.Text = "Güncelle";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 134);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(441, 347);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
            // 
            // guncellePanel
            // 
            this.guncellePanel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.guncellePanel.Location = new System.Drawing.Point(489, 82);
            this.guncellePanel.Name = "guncellePanel";
            this.guncellePanel.Size = new System.Drawing.Size(441, 399);
            this.guncellePanel.TabIndex = 8;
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
            this.GeriBtn.Location = new System.Drawing.Point(810, 9);
            this.GeriBtn.Name = "GeriBtn";
            this.GeriBtn.Size = new System.Drawing.Size(120, 64);
            this.GeriBtn.TabIndex = 10;
            this.GeriBtn.Text = "Geri";
            this.GeriBtn.TextColor = System.Drawing.Color.White;
            this.GeriBtn.UseVisualStyleBackColor = false;
            this.GeriBtn.Click += new System.EventHandler(this.GeriBtn_Click);
            // 
            // Guncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(942, 493);
            this.Controls.Add(this.GeriBtn);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.guncellePanel);
            this.Controls.Add(this.baslikLbl);
            this.Controls.Add(this.araTxt);
            this.Controls.Add(this.islemComboBox);
            this.Name = "Guncelle";
            this.Text = "Guncelle";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox islemComboBox;
        private System.Windows.Forms.TextBox araTxt;
        private System.Windows.Forms.Label baslikLbl;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel guncellePanel;
        private Custom_Classes.CustomButton GeriBtn;
    }
}