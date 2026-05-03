using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Vicedo_IT201WM_LabExam2_Midterm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadProjectResourceImages();
            SetPlaceholderImages();
        }

        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Calculate();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddItem();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Adobo", "90.50");
            GetPriceItemValue();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Sinigang", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Kare-Kare", "88.50");
            GetPriceItemValue();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Pancit Canton", "100.50");
            GetPriceItemValue();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Pizza Margherita", "95.00");
            GetPriceItemValue();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Pizza Hawaiian", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Pizza Pepperoni", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Pizza Four Cheese", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Combo Platter", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Sisig", "110.00");
            GetPriceItemValue();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Spaghetti", "190.50");
            GetPriceItemValue();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Lechon", "220.50");
            GetPriceItemValue();
        }

        private void LoadProjectResourceImages()
        {
            try
            {
                // try to pull images from Properties.Resources by common keys
                // keys may be named without spaces; we attempt multiple variants
                pictureBox1.Image ??= TryGetResourceImage("Adobo") ?? TryGetResourceImage("AdoboImage") ?? TryGetResourceImage("adobo");
                pictureBox2.Image ??= TryGetResourceImage("Sinigang") ?? TryGetResourceImage("sinigang");
                pictureBox3.Image ??= TryGetResourceImage("Pancit") ?? TryGetResourceImage("PancitCanton");
                pictureBox4.Image ??= TryGetResourceImage("Kare-Kare") ?? TryGetResourceImage("KareKare");
                pictureBox5.Image ??= TryGetResourceImage("FourCheese") ?? TryGetResourceImage("4Cheese");
                pictureBox6.Image ??= TryGetResourceImage("Pepperoni") ?? TryGetResourceImage("pepperoni");
                pictureBox7.Image ??= TryGetResourceImage("Hawaiian");
                pictureBox8.Image ??= TryGetResourceImage("Margherita");
                pictureBox9.Image ??= TryGetResourceImage("Lechon");
                pictureBox10.Image ??= TryGetResourceImage("Spaghetti");
                pictureBox11.Image ??= TryGetResourceImage("Sisig");
                pictureBox12.Image ??= TryGetResourceImage("Combo");
            }
            catch
            {
                // ignore
            }
        }

        private Image TryGetResourceImage(string key)
        {
            try
            {
                var rm = Vicedo_IT201WM_LabExam2_Midterm.Properties.Resources.ResourceManager;
                var obj = rm.GetObject(key, CultureInfo.CurrentUICulture);
                if (obj is Image img) return img;
            }
            catch
            {
                // ignore
            }
            return null;
        }

        private void SetPlaceholderImages()
        {
            try
            {
                // create simple placeholder bitmaps with dish names if an image wasn't provided by resources
                pictureBox1.Image ??= CreatePlaceholderImage("Adobo");
                pictureBox2.Image ??= CreatePlaceholderImage("Sinigang");
                pictureBox4.Image ??= CreatePlaceholderImage("Kare-Kare");
                pictureBox3.Image ??= CreatePlaceholderImage("Pancit");
                pictureBox8.Image ??= CreatePlaceholderImage("Margherita");
                pictureBox7.Image ??= CreatePlaceholderImage("Hawaiian");
                pictureBox6.Image ??= CreatePlaceholderImage("Pepperoni");
                pictureBox5.Image ??= CreatePlaceholderImage("4 Cheese");
                pictureBox12.Image ??= CreatePlaceholderImage("Combo");
                pictureBox11.Image ??= CreatePlaceholderImage("Sisig");
                pictureBox10.Image ??= CreatePlaceholderImage("Spaghetti");
                pictureBox9.Image ??= CreatePlaceholderImage("Lechon");
            }
            catch
            {
                // ignore image generation errors
            }
        }

        private Bitmap CreatePlaceholderImage(string text)
        {
            int w = 143, h = 137;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (var brush = new SolidBrush(Color.DarkSlateGray))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    var font = new Font("Segoe UI", 10, FontStyle.Bold);
                    g.DrawString(text, font, brush, new RectangleF(0, 0, w, h), sf);
                }
            }
            return bmp;
        }
        private void GetPriceItemValue()
        {
            txtItemName.Text = (price_item_value.GetItemName());
            txtPrice.Text = (price_item_value.GetPrice());
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAllTextboxes(this);
            variables.ClearVariables();
            lstItems.Items.Clear();
            txtTotalPrice.Text = FormatCurrency(0);
        }

        private void radSeniorCitizen_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.30;
            radWithDiscCard.Checked = false;
            radEmployeeDisc.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radWithDiscCard_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.10;
            radSeniorCitizen.Checked = false;
            radEmployeeDisc.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radEmployeeDisc_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.15;
            radSeniorCitizen.Checked = false;
            radWithDiscCard.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radNoDiscount_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0;
            radSeniorCitizen.Checked = false;
            radEmployeeDisc.Checked = false;
            radWithDiscCard.Checked = false;
        }

        private void Calculate()
        {
            try
            {
                if (!double.TryParse(txtCashGiven.Text, out double paid))
                {
                    MessageBox.Show("Enter valid cash given.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                variables.amount_paid = paid;
                variables.discounted_amt = variables.total_price * variables.discount_amt;
                variables.total_bill = variables.total_price - variables.discounted_amt;

                if (variables.amount_paid >= variables.total_bill)
                {
                    variables.change = variables.amount_paid - variables.total_bill;
                    txtChange.Text = FormatCurrency(variables.change);
                    txtTotalBills.Text = FormatCurrency(variables.total_bill);
                    txtDiscountAmount.Text = FormatCurrency(variables.discounted_amt);
                }
                else
                {
                    MessageBox.Show("Insufficient Funds.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        void ClearAllTextboxes(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox textBox)
                {
                    textBox.Clear();
                }
                if (c.HasChildren)
                {
                    ClearAllTextboxes(c);
                }
            }
        }

        private void AddItem()
        {
            try
            {
                var item_name = txtItemName.Text.Trim();
                if (string.IsNullOrEmpty(item_name))
                {
                    MessageBox.Show("Select an item first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtPrice.Text, out double price))
                {
                    MessageBox.Show("Invalid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtQuantity.Text, out double qty))
                {
                    MessageBox.Show("Invalid quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var total = price * qty;

                variables.total_price += total;
                string entry = string.Format("{0} {1} - {2}", qty, item_name, FormatCurrency(total));

                lstItems.Items.Insert(0, entry);
                txtItemName.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();
                txtTotalPrice.Text = FormatCurrency(variables.total_price);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private string FormatCurrency(double value)
        {
            try
            {
                var ph = new CultureInfo("en-PH");
                return value.ToString("C", ph);
            }
            catch
            {
                // fallback: manual peso formatting
                return $"₱ {value:N2}";
            }
        }

        private void lstItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
