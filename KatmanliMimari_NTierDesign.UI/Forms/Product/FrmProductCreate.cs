using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KatmanliMimari_NTierDesign.BusinessLayer;
using KatmanliMimari_NTierDesign.TypeLayer;

namespace KatmanliMimari_NTierDesign.UI.Forms.Product
{
    public partial class FrmProductCreate : Form
    {
        public FrmProductCreate()
        {
            InitializeComponent();
        }

        private void FrmProductCreate_Load(object sender, EventArgs e)
        {
            lbl_Telephone.Text = Cls_Common_Messages.Get_Telephone_Number();
           Fill_Category_Combobox(); //Category combobox dolduran metodu sonra buraya çağırdım
           Fill_Supplier_Combobox();
        }

        //Category combobox dolduran metodu önce yazdım
        void Fill_Category_Combobox()
        {
            cmb_CategoryID.Items.Add("Beyaz Eşya");
            cmb_CategoryID.Items.Add("Elektronik");
            cmb_CategoryID.Items.Add("Mobilya");
            cmb_CategoryID.Items.Add("Giyim");
            cmb_CategoryID.Items.Add("Temizlik");
        }

        void Fill_Supplier_Combobox()
        {
            cmb_SupplierID.Items.Add("Vestel");
            cmb_SupplierID.Items.Add("Asus");
            cmb_SupplierID.Items.Add("Lenovo");
            cmb_SupplierID.Items.Add("Arçelik");
            cmb_SupplierID.Items.Add("Beko");
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (txt_ProductName.Text.Trim().Length > 0)
            {
                string ProductName = txt_ProductName.Text;
                decimal UnitPrice = Convert.ToDecimal(txt_UnitPrice.Text);
                int UnitsInStock = Convert.ToInt32(txt_UnitsInStock.Text);
                int CategoryID = cmb_CategoryID.SelectedIndex;
                int SupplierID = cmb_SupplierID.SelectedIndex;

                Cls_Product cls_Product = new Cls_Product();
                bool Answer = cls_Product.Save(ProductName, UnitPrice, UnitsInStock, CategoryID, SupplierID);
                if (Answer == true)
                {
                    MessageBox.Show("Ürün başarıyla kaydedildi.");
                }
                else
                {
                    MessageBox.Show("HATA!!! Ürün kaydedilemedi...");
                }
            }
            else
            {
                MessageBox.Show("Ürün adı girmediniz.");
            }
          
        }
    }
}
