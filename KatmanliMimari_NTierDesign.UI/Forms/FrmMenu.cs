using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KatmanliMimari_NTierDesign.UI.Forms.Category;
using KatmanliMimari_NTierDesign.UI.Forms.Supplier;
using KatmanliMimari_NTierDesign.UI.Forms.Product;
using KatmanliMimari_NTierDesign.UI.Forms.Employee;
using KatmanliMimari_NTierDesign.UI.Forms.Order;


namespace KatmanliMimari_NTierDesign.UI.Forms
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void gİRİŞToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategoryCreate frmCategoryCreate = new FrmCategoryCreate();
            frmCategoryCreate.ShowDialog();
        }

        private void gİRİŞFORMUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSupplierCreate frmSupplierCreate = new FrmSupplierCreate();  
            frmSupplierCreate.ShowDialog();
            //ShowDialog yerine sadece Show koyarsak ana menü formu çarpıya tıklanıp kapatılabilir.bazen müşteri böyle isteyebilir.
        }

        private void gİRİŞFORMUToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmProductCreate frmProductCreate = new FrmProductCreate(); 
            frmProductCreate.ShowDialog();
        }

        private void gİRİŞToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmEmployeeCreate frmEmployeeCreate = new FrmEmployeeCreate();  
            frmEmployeeCreate.ShowDialog();
        }

        private void gİRİŞFORMUToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmOrderCreate frmOrderCreate = new FrmOrderCreate();   
            frmOrderCreate.ShowDialog();
        }

        private void gÜNCELLESİLLİSTELEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategoryRUD frmCategoryRUD = new FrmCategoryRUD();
            frmCategoryRUD.ShowDialog();
        }

        private void gÜNCELLESİLLİSTELEToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmSupplierRUD frmSupplierRUD = new FrmSupplierRUD();   
            frmSupplierRUD.ShowDialog();
        }

        private void gÜNCELLESİLLİSTELEToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmProductRUD frmProductRUD = new FrmProductRUD();
            frmProductRUD.ShowDialog();
        }

        private void gÜNCELLESİLLİSTELEToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FrmEmployeeRUD frmEmployeeRUD = new FrmEmployeeRUD();
            frmEmployeeRUD.ShowDialog();
        }

        private void gÜNCELLESİLLİSTELEToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FrmOrderRUD frmOrderRUD = new FrmOrderRUD();
            frmOrderRUD.ShowDialog();
        }
    }
}
