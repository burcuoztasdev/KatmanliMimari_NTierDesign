namespace KatmanliMimari_NTierDesign.UI.Forms.Order
{
    partial class FrmOrderCreate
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
            this.lbl_Telephone = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Cmb_ProductID = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Cmb_EmployeeID = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NUD_Quantity = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Quantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Telephone
            // 
            this.lbl_Telephone.AutoSize = true;
            this.lbl_Telephone.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lbl_Telephone.Location = new System.Drawing.Point(72, 451);
            this.lbl_Telephone.Name = "lbl_Telephone";
            this.lbl_Telephone.Size = new System.Drawing.Size(27, 29);
            this.lbl_Telephone.TabIndex = 9;
            this.lbl_Telephone.Text = "0";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.btn_Save.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_Save.Location = new System.Drawing.Point(321, 394);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(206, 86);
            this.btn_Save.TabIndex = 8;
            this.btn_Save.Text = "KAYDET";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(222, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 39);
            this.label1.TabIndex = 5;
            this.label1.Text = "SİPARİŞ GİRİŞ FORMU";
            // 
            // Cmb_ProductID
            // 
            this.Cmb_ProductID.FormattingEnabled = true;
            this.Cmb_ProductID.Location = new System.Drawing.Point(321, 155);
            this.Cmb_ProductID.Name = "Cmb_ProductID";
            this.Cmb_ProductID.Size = new System.Drawing.Size(294, 24);
            this.Cmb_ProductID.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label6.Location = new System.Drawing.Point(80, 102);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(189, 29);
            this.label6.TabIndex = 10;
            this.label6.Text = "KULLANICI ADI";
            // 
            // Cmb_EmployeeID
            // 
            this.Cmb_EmployeeID.FormattingEnabled = true;
            this.Cmb_EmployeeID.Location = new System.Drawing.Point(320, 102);
            this.Cmb_EmployeeID.Name = "Cmb_EmployeeID";
            this.Cmb_EmployeeID.Size = new System.Drawing.Size(294, 24);
            this.Cmb_EmployeeID.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label5.Location = new System.Drawing.Point(136, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 29);
            this.label5.TabIndex = 11;
            this.label5.Text = "ÜRÜN ADI";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label2.Location = new System.Drawing.Point(176, 206);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 29);
            this.label2.TabIndex = 14;
            this.label2.Text = "ADET";
            // 
            // NUD_Quantity
            // 
            this.NUD_Quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.NUD_Quantity.Location = new System.Drawing.Point(340, 212);
            this.NUD_Quantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NUD_Quantity.Name = "NUD_Quantity";
            this.NUD_Quantity.Size = new System.Drawing.Size(120, 26);
            this.NUD_Quantity.TabIndex = 15;
            this.NUD_Quantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUD_Quantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FrmOrderCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 538);
            this.Controls.Add(this.NUD_Quantity);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Cmb_ProductID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Cmb_EmployeeID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_Telephone);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.label1);
            this.Name = "FrmOrderCreate";
            this.Text = "FrmOrderCreate";
            ((System.ComponentModel.ISupportInitialize)(this.NUD_Quantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Telephone;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox Cmb_ProductID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox Cmb_EmployeeID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown NUD_Quantity;
    }
}