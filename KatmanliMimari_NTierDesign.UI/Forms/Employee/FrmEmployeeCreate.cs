using KatmanliMimari_NTierDesign.BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Employee
{
    public partial class FrmEmployeeCreate : Form
    {
        public FrmEmployeeCreate()
        {
            InitializeComponent();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (txt_EmployeeName.Text.Trim().Length > 0)
            {
                //kullanıcıdan kullanıcı adını aldım
                string EmployeeName = txt_EmployeeName.Text;
                //Cls_Employe ye ulaşmak için new ile nesne oluşturdum
                Cls_Employee cls_Employee = new Cls_Employee();

                byte Answer = cls_Employee.Save(EmployeeName);
                if (Answer == 1)
                {
                    MessageBox.Show("Kullanıcı başarıyla kaydedildi...");
                }
                else
                {
                    MessageBox.Show("HATA!!! Kullanıcı kaydedilemedi.");
                }

            }
            else
            {
                MessageBox.Show("Kullanıcı adı girmediniz.");
            }
        }
    }
}
