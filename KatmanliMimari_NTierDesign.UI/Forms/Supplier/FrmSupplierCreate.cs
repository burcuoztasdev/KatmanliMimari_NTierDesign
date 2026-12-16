using KatmanliMimari_NTierDesign.BusinessLayer;
using KatmanliMimari_NTierDesign.TypeLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Supplier
{
    public partial class FrmSupplierCreate : Form
    {
        public FrmSupplierCreate()
        {
            InitializeComponent();
        }

        private void FrmSupplierCreate_Load(object sender, EventArgs e)
        {
            lbl_Telephone.Text = Cls_Common_Messages.Get_Telephone_Number();
            btn_Save.Enabled = false; //görünür ama tıklanamaz
            btn_Save.BackColor = Color.Gray;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (txt_SupplierName.Text.Trim().Length > 0)
            {
                string SupplierName = txt_SupplierName.Text;
                btn_Save.BackColor = Color.DarkSlateGray;
                Cls_Supplier cls_Supplier = new Cls_Supplier();
                string Answer = cls_Supplier.Save(SupplierName);
                if (Answer == "Başarılı")
                {
                    MessageBox.Show("Marka başarıyla kaydedildi.");
                }
                else
                {
                    MessageBox.Show("HATA!!! Marka kaydedilemedi.");       
                }
            }
            else
            {
                btn_Save.BackColor = Color.Gray;
                MessageBox.Show("Marka adı girmediniz.");
            }
        }

        private void txt_SupplierName_TextChanged(object sender, EventArgs e)
        {
            if (txt_SupplierName.Text.Length > 0)
            {
                btn_Save.Enabled = true; //tıklanabilir
                btn_Save.BackColor = Color.DarkSlateGray;
            }
            else
            {
                btn_Save.Enabled= false; //görünür ama tıklanamaz
                btn_Save.BackColor = Color.Gray;
            }
        }
    }
}
