using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PIZZA
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void onLoginBtnClicked(object sender, EventArgs e)
        {
            if (usernameTxtBx.Text == "Admin" && passwordTxtBx.Text == "Admin")
            {
                OrderForm orderForm = new OrderForm();
                orderForm.ShowDialog();
                //this.Hide();
            }
        }

        private void onShowHideBtnClicked(object sender, EventArgs e)
        {
            if (passwordTxtBx.Tag.ToString() == "hided")
            {
                passwordTxtBx.UseSystemPasswordChar = false;
                passwordTxtBx.Tag = "showed";
                showHideBtn.Text = "hide";
            } else
            {
                passwordTxtBx.Tag = "hided";
                passwordTxtBx.UseSystemPasswordChar =true;
                showHideBtn.Text = "show";
            }
        }
    }
}
