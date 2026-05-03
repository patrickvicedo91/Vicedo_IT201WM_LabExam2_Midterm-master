using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vicedo_IT201WM_LabExam2_Midterm
{
    public partial class MainForm : Form
    {
        private System.ComponentModel.IContainer components;

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;

        private TextBox txtItemName;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtTotalPrice;
        private TextBox txtCashGiven;
        private TextBox txtChange;
        private TextBox txtTotalBills;
        private TextBox txtDiscountAmount;

        private Button btnCalculate;
        private Button btnAdd;
        private Button btnNew;

        private ListBox lstItems;

        private RadioButton radSeniorCitizen;
        private RadioButton radWithDiscCard;
        private RadioButton radEmployeeDisc;
        private RadioButton radNoDiscount;

        private Label lblTitle;
        private Label lblPrice;
        private Label lblQty;
        private Label lblTotalLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.Text = "Gourmet POS";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(920, 540);
            this.BackColor = Color.FromArgb(250, 248, 245);

            lblTitle = new Label();
            lblTitle.Text = "Menu";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 48);
            lblTitle.Location = new Point(20, 12);
            lblTitle.AutoSize = true;

            var leftPanel = new Panel();
            leftPanel.Location = new Point(12, 50);
            leftPanel.Size = new Size(460, 480);
            leftPanel.BackColor = Color.FromArgb(245, 243, 240);
            leftPanel.BorderStyle = BorderStyle.FixedSingle;

            int pbW = 140; int pbH = 110; int gapX = 12; int gapY = 12;

            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox12 = new PictureBox();

            PictureBox[] pbs = new[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5, pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10, pictureBox11, pictureBox12 };

            for (int i = 0; i < pbs.Length; i++)
            {
                var r = i / 3; var c = i % 3;
                pbs[i].Size = new Size(pbW, pbH);
                pbs[i].Location = new Point(10 + c * (pbW + gapX), 10 + r * (pbH + gapY));
                pbs[i].SizeMode = PictureBoxSizeMode.Zoom;
                pbs[i].BackColor = Color.WhiteSmoke;
                pbs[i].Cursor = Cursors.Hand;
                pbs[i].BorderStyle = BorderStyle.FixedSingle;
                leftPanel.Controls.Add(pbs[i]);
            }

            var rightPanel = new Panel();
            rightPanel.Location = new Point(490, 12);
            rightPanel.Size = new Size(418, 518);
            rightPanel.BackColor = Color.FromArgb(255, 255, 255);
            rightPanel.BorderStyle = BorderStyle.None;

            lblPrice = new Label();
            lblPrice.Text = "Price";
            lblPrice.Location = new Point(14, 68);
            lblPrice.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblPrice.AutoSize = true;

            lblQty = new Label();
            lblQty.Text = "Qty";
            lblQty.Location = new Point(260, 68);
            lblQty.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblQty.AutoSize = true;

            txtItemName = new TextBox();
            txtItemName.PlaceholderText = "Selected Item";
            txtItemName.Location = new Point(14, 36);
            txtItemName.Width = 380;
            txtItemName.Font = new Font("Segoe UI", 10);

            txtPrice = new TextBox();
            txtPrice.Location = new Point(14, 86);
            txtPrice.Width = 230;
            txtPrice.Font = new Font("Segoe UI", 10);

            txtQuantity = new TextBox();
            txtQuantity.Location = new Point(260, 86);
            txtQuantity.Width = 134;
            txtQuantity.Font = new Font("Segoe UI", 10);

            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(14, 124);
            btnAdd.Size = new Size(120, 36);
            btnAdd.BackColor = Color.FromArgb(64, 120, 192);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;

            btnNew = new Button();
            btnNew.Text = "New";
            btnNew.Location = new Point(154, 124);
            btnNew.Size = new Size(120, 36);
            btnNew.BackColor = Color.FromArgb(200, 60, 60);
            btnNew.ForeColor = Color.White;
            btnNew.FlatStyle = FlatStyle.Flat;

            btnCalculate = new Button();
            btnCalculate.Text = "Calculate";
            btnCalculate.Location = new Point(294, 124);
            btnCalculate.Size = new Size(100, 36);
            btnCalculate.BackColor = Color.FromArgb(60, 180, 75);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;

            lstItems = new ListBox();
            lstItems.Location = new Point(14, 174);
            lstItems.Size = new Size(380, 160);
            lstItems.Font = new Font("Consolas", 9);

            lblTotalLabel = new Label();
            lblTotalLabel.Text = "Total";
            lblTotalLabel.Location = new Point(14, 344);
            lblTotalLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTotalLabel.AutoSize = true;

            txtTotalPrice = new TextBox();
            txtTotalPrice.Location = new Point(80, 342);
            txtTotalPrice.Width = 140;
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            radSeniorCitizen = new RadioButton();
            radSeniorCitizen.Text = "Senior 30%";
            radSeniorCitizen.Location = new Point(14, 384);
            radSeniorCitizen.AutoSize = true;

            radWithDiscCard = new RadioButton();
            radWithDiscCard.Text = "Card 10%";
            radWithDiscCard.Location = new Point(120, 384);
            radWithDiscCard.AutoSize = true;

            radEmployeeDisc = new RadioButton();
            radEmployeeDisc.Text = "Employee 15%";
            radEmployeeDisc.Location = new Point(210, 384);
            radEmployeeDisc.AutoSize = true;

            radNoDiscount = new RadioButton();
            radNoDiscount.Text = "No Discount";
            radNoDiscount.Location = new Point(320, 384);
            radNoDiscount.AutoSize = true;

            var lblCash = new Label();
            lblCash.Text = "Cash";
            lblCash.Location = new Point(14, 416);
            lblCash.AutoSize = true;

            txtCashGiven = new TextBox();
            txtCashGiven.Location = new Point(60, 412);
            txtCashGiven.Width = 120;

            var lblChange = new Label();
            lblChange.Text = "Change";
            lblChange.Location = new Point(200, 416);
            lblChange.AutoSize = true;

            txtChange = new TextBox();
            txtChange.Location = new Point(260, 412);
            txtChange.Width = 134;
            txtChange.ReadOnly = true;

            var lblBill = new Label();
            lblBill.Text = "Bill";
            lblBill.Location = new Point(14, 452);
            lblBill.AutoSize = true;

            txtTotalBills = new TextBox();
            txtTotalBills.Location = new Point(60, 448);
            txtTotalBills.Width = 120;
            txtTotalBills.ReadOnly = true;

            var lblDiscAmt = new Label();
            lblDiscAmt.Text = "Disc";
            lblDiscAmt.Location = new Point(200, 452);
            lblDiscAmt.AutoSize = true;

            txtDiscountAmount = new TextBox();
            txtDiscountAmount.Location = new Point(260, 448);
            txtDiscountAmount.Width = 134;
            txtDiscountAmount.ReadOnly = true;

            rightPanel.Controls.Add(txtItemName);
            rightPanel.Controls.Add(lblPrice);
            rightPanel.Controls.Add(lblQty);
            rightPanel.Controls.Add(txtPrice);
            rightPanel.Controls.Add(txtQuantity);
            rightPanel.Controls.Add(btnAdd);
            rightPanel.Controls.Add(btnNew);
            rightPanel.Controls.Add(btnCalculate);
            rightPanel.Controls.Add(lstItems);
            rightPanel.Controls.Add(lblTotalLabel);
            rightPanel.Controls.Add(txtTotalPrice);
            rightPanel.Controls.Add(radSeniorCitizen);
            rightPanel.Controls.Add(radWithDiscCard);
            rightPanel.Controls.Add(radEmployeeDisc);
            rightPanel.Controls.Add(radNoDiscount);
            rightPanel.Controls.Add(lblCash);
            rightPanel.Controls.Add(txtCashGiven);
            rightPanel.Controls.Add(lblChange);
            rightPanel.Controls.Add(txtChange);
            rightPanel.Controls.Add(lblBill);
            rightPanel.Controls.Add(txtTotalBills);
            rightPanel.Controls.Add(lblDiscAmt);
            rightPanel.Controls.Add(txtDiscountAmount);

            this.Controls.Add(lblTitle);
            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);

            pictureBox1.Click += pictureBox1_Click;
            pictureBox2.Click += pictureBox2_Click;
            pictureBox3.Click += pictureBox3_Click;
            pictureBox4.Click += pictureBox4_Click;
            pictureBox5.Click += pictureBox5_Click;
            pictureBox6.Click += pictureBox6_Click;
            pictureBox7.Click += pictureBox7_Click;
            pictureBox8.Click += pictureBox8_Click;
            pictureBox9.Click += pictureBox9_Click;
            pictureBox10.Click += pictureBox10_Click;
            pictureBox11.Click += pictureBox11_Click;
            pictureBox12.Click += pictureBox12_Click;

            btnAdd.Click += btnAdd_Click;
            btnCalculate.Click += btnCalculate_Click;
            btnNew.Click += btnNew_Click;

            lstItems.SelectedIndexChanged += lstItems_SelectedIndexChanged;

            radSeniorCitizen.CheckedChanged += radSeniorCitizen_CheckedChanged;
            radWithDiscCard.CheckedChanged += radWithDiscCard_CheckedChanged;
            radEmployeeDisc.CheckedChanged += radEmployeeDisc_CheckedChanged;
            radNoDiscount.CheckedChanged += radNoDiscount_CheckedChanged;
        }
    }
}
