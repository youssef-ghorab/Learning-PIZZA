using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIZZA
{
    public partial class OrderForm : Form
    {
        int price = 47;
        Dictionary<string,Label> infoLabels = new Dictionary<string,Label>();

        public OrderForm()
        {
            InitializeComponent();
            fillInfoLabelsList();
        }

        void fillInfoLabelsList()
        {
            infoLabels["size"] = sizeLabel;
            infoLabels["spiciness"] = spicinessLabel;
            infoLabels["crust"] = crustLabel;
            infoLabels["sauce"] = sauceLabel;
            infoLabels["sidesDrinks"] = sidesDrinksLabel;
            infoLabels["meats"] = meatsLabel;
            infoLabels["veggies"]  = veggiesLabel;
            infoLabels["cheese"] = cheeseLabel;
        }

        int strToInt(string str)
        {
            return Convert.ToInt32(str);
        }

        void updatePrice(string str_price,bool add )
        {
            int int_price = strToInt(str_price);
            if (add)
                price += int_price;
            else
                price -= int_price;
            priceLabel.Text = price.ToString() + "$";
        }

        void updateInfo(string info_label_key,string text, bool add)
        {
            Label lbl = infoLabels[info_label_key];
            if (add)
            {
                if (lbl.Text.Length > 0)
                    lbl.Text += ',';
                lbl.Text += text;
            } else
            {
                string[] strParts = lbl.Text.Split(',');
                lbl.Text = "";

                for (int i = 0; i < strParts.Length;i++)
                {
                    if (strParts[i] == text)
                        continue;
                    if (lbl.Text.Length > 0)
                        lbl.Text += ',';
                    lbl.Text += strParts[i];
                }
            }
        }

        private void onElementCheckChanged(object sender, EventArgs e)
        {
            if (sender is CheckBox)
            {
                CheckBox chckBx = (CheckBox)sender;
                updatePrice(chckBx.Tag.ToString(), chckBx.Checked);
                updateInfo(chckBx.Parent.Tag.ToString(),chckBx.Text, chckBx.Checked);
            }
            else if (sender is RadioButton)
            {
                RadioButton rdBtn = (RadioButton)sender;
                updatePrice(rdBtn.Tag.ToString(), rdBtn.Checked);
                updateInfo(rdBtn.Parent.Tag.ToString(), rdBtn.Text, rdBtn.Checked);
            }

        }

        private void onOrderBtnClicked(object sender, EventArgs e)
        {
            MessageBox.Show($"Your order has been sent successfully ! \n\n -> Total price : {price}$", "Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
