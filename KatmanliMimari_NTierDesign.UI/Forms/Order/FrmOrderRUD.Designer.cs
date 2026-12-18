namespace KatmanliMimari_NTierDesign.UI.Forms.Order
{
    partial class FrmOrderRUD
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
            this.lsw_EmployeeList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lsw_EmployeeList
            // 
            this.lsw_EmployeeList.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lsw_EmployeeList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lsw_EmployeeList.FullRowSelect = true;
            this.lsw_EmployeeList.GridLines = true;
            this.lsw_EmployeeList.HideSelection = false;
            this.lsw_EmployeeList.Location = new System.Drawing.Point(62, 110);
            this.lsw_EmployeeList.Name = "lsw_EmployeeList";
            this.lsw_EmployeeList.Size = new System.Drawing.Size(698, 271);
            this.lsw_EmployeeList.TabIndex = 6;
            this.lsw_EmployeeList.UseCompatibleStateImageBehavior = false;
            this.lsw_EmployeeList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 85;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "KULLANICI ADI";
            this.columnHeader2.Width = 451;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(147, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(512, 31);
            this.label1.TabIndex = 5;
            this.label1.Text = "SİPARİŞ GÜNCELLEME/SİLME FORMU";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "ÜRÜN ADI";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "ADET";
            // 
            // FrmOrderRUD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 477);
            this.Controls.Add(this.lsw_EmployeeList);
            this.Controls.Add(this.label1);
            this.Name = "FrmOrderRUD";
            this.Text = "FrmOrderRUD";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lsw_EmployeeList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
    }
}