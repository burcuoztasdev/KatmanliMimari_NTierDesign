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

namespace KatmanliMimari_NTierDesign.UI.Forms.Category
{
    public partial class FrmCategoryCreate : Form
    {
        public FrmCategoryCreate()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (txt_CategoryName.Text.Trim().Length > 0)
            {
                //string CategoryName = ConsoleReadline();
                //kullanıcıdan kategori adını aldım
                string CategoryName = txt_CategoryName.Text;
                //Cls_Category ye ulaşmak için new ile nesne oluşturdum
                Cls_Category cls_Category = new Cls_Category();
                //Cls_Category içindeki Save metoduna ulaşıp, kullanıcının girdiği kategori adını metoda gönderdim.
               
                //static olmayan metot çağırımı:
                string Answer = cls_Category.Save(CategoryName);
                //static metot çağırımı (büyük harf farkıyla):
                //Cls_Category.Save(CategoryName);

                //formül:
                //tip değişken adı = değeri
                if (Answer == "Başarılı")
                {
                    txt_CategoryName.Text = "";
                    //txt_CategoryName.Clear();
                    MessageBox.Show("Kategori başarıyla kaydedildi...");
                }
                else
                {
                    MessageBox.Show("HATA!!! Kategori kaydedilemedi.");
                }

            }
            else
            {
                MessageBox.Show("Kategori adı girmediniz.");
            }
        }

        private void FrmCategoryCreate_Load(object sender, EventArgs e)
        {
            lbl_Telephone.Text = Cls_Common_Messages.Get_Telephone_Number();
            btn_Save.Visible = false;
            //btn_Save.Enabled = false; görünür ama tıklanmaz
        }

        private void txt_CategoryName_TextChanged(object sender, EventArgs e)
        {
            if (txt_CategoryName.Text.Length > 0)
            {
                btn_Save.Visible=true; //görünür
               // btn_Save.Enabled=true; //görünür ve tıklanır
            }
            else
            {
                btn_Save.Visible=false; //görünmez
               // btn_Save.Enabled = false; //görünür ama tıklanmaz
            }
        }

        private void lbl_Telephone_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
