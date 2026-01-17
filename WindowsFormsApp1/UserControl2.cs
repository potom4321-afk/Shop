using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UserControl2 : UserControl
    {

        
         
        string tovar;
        public UserControl2(int s,string time,List<product> products)
        {
            
            InitializeComponent();
            String[] names = new string[products.Count];
            label1.Text = "Время: " +time;
            label2.Text = "Сумма: " + s.ToString();
            for (int i = 0; i < products.Count; i++)
            {
                names [i] = products[i].name ;
            }
            tovar = string.Join(",", names);
            
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(tovar);

        }
    }
}
