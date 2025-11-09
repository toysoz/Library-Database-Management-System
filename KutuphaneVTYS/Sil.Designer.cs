namespace KutuphaneVTYS
{
    partial class Sil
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
            this.silLbl = new System.Windows.Forms.Label();
            this.islemComboBox = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.araTxt = new System.Windows.Forms.TextBox();
            this.GeriBtn = new KutuphaneVTYS.Custom_Classes.CustomButton();
            this.KayitSilBtn = new KutuphaneVTYS.Custom_Classes.CustomButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // silLbl
            // 
            this.silLbl.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.silLbl.AutoSize = true;
            this.silLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.silLbl.Location = new System.Drawing.Point(405, 12);
            this.silLbl.Name = "silLbl";
            this.silLbl.Size = new System.Drawing.Size(47, 32);
            this.silLbl.TabIndex = 1;
            this.silLbl.Text = "Sil";
            // 
            // islemComboBox
            // 
            this.islemComboBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.islemComboBox.FormattingEnabled = true;
            this.islemComboBox.Location = new System.Drawing.Point(12, 52);
            this.islemComboBox.Name = "islemComboBox";
            this.islemComboBox.Size = new System.Drawing.Size(212, 24);
            this.islemComboBox.TabIndex = 2;
            this.islemComboBox.SelectedIndexChanged += new System.EventHandler(this.islemComboBox_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 133);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(441, 279);
            this.dataGridView1.TabIndex = 3;
            // 
            // araTxt
            // 
            this.araTxt.Location = new System.Drawing.Point(12, 105);
            this.araTxt.Name = "araTxt";
            this.araTxt.Size = new System.Drawing.Size(212, 22);
            this.araTxt.TabIndex = 4;
            this.araTxt.TextChanged += new System.EventHandler(this.araTxt_TextChanged);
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
            this.GeriBtn.TabIndex = 10;
            this.GeriBtn.Text = "Geri";
            this.GeriBtn.TextColor = System.Drawing.Color.White;
            this.GeriBtn.UseVisualStyleBackColor = false;
            this.GeriBtn.Click += new System.EventHandler(this.GeriBtn_Click);
            // 
            // KayitSilBtn
            // 
            this.KayitSilBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.KayitSilBtn.BackColor = System.Drawing.Color.Firebrick;
            this.KayitSilBtn.BackgroundColor = System.Drawing.Color.Firebrick;
            this.KayitSilBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.KayitSilBtn.BorderColor = System.Drawing.Color.IndianRed;
            this.KayitSilBtn.BorderRadius = 20;
            this.KayitSilBtn.BorderSize = 0;
            this.KayitSilBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.KayitSilBtn.FlatAppearance.BorderSize = 0;
            this.KayitSilBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.KayitSilBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KayitSilBtn.ForeColor = System.Drawing.Color.White;
            this.KayitSilBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.KayitSilBtn.Location = new System.Drawing.Point(303, 418);
            this.KayitSilBtn.Name = "KayitSilBtn";
            this.KayitSilBtn.Size = new System.Drawing.Size(150, 63);
            this.KayitSilBtn.TabIndex = 11;
            this.KayitSilBtn.Text = "Kayıt Sil";
            this.KayitSilBtn.TextColor = System.Drawing.Color.White;
            this.KayitSilBtn.UseVisualStyleBackColor = false;
            this.KayitSilBtn.Click += new System.EventHandler(this.KayitSilBtn_Click);
            // 
            // Sil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(942, 493);
            this.Controls.Add(this.KayitSilBtn);
            this.Controls.Add(this.GeriBtn);
            this.Controls.Add(this.araTxt);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.islemComboBox);
            this.Controls.Add(this.silLbl);
            this.Name = "Sil";
            this.Text = "Sil";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label silLbl;
        private System.Windows.Forms.ComboBox islemComboBox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox araTxt;
        private Custom_Classes.CustomButton GeriBtn;
        private Custom_Classes.CustomButton KayitSilBtn;
    }
}