using System;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace KeysShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            DateTime dateTime = DateTime.Now;
            textBox2.Text = dateTime.ToString("yyyy/MM/dd");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            Dictionary<int, string> itemsdata = new Dictionary<int, string>();
            itemsdata.Add(5000, "„› «Õ „‰“·");
            itemsdata.Add(10000, "„› «Õ œ—«Ã… ");
            itemsdata.Add(15000, "„› «Õ ”Ì«—…");
            itemsdata.Add(50000, "ﬁ›· ff");
            itemsdata.Add(600000, "÷Œ… Pump");

            cbxItems.DataSource = new BindingSource(itemsdata, null);
            cbxItems.ValueMember = "key";
            cbxItems.DisplayMember = "value";

            foreach (DataGridViewColumn col in dgvInvoice.Columns)
            {
                col.DefaultCellStyle.ForeColor = Color.Navy;
            }

            dgvInvoice.Columns[1].DefaultCellStyle.ForeColor = Color.Red;
            dgvInvoice.Columns[3].DefaultCellStyle.ForeColor = Color.Green;

            textBox2_TextChanged(sender, e);
            txtinvNam.Focus();
            txtinvNam.Select();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTotalprice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtinvNam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    cbxItems.Focus();
                }
            }
        }

        private void cbxItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    txtItems.Focus();
                    txtItems.SelectAll();
                }
            }
        }

        private void txtItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    btnAdd.PerformClick();
                    cbxItems.Focus();
                }
            }
        }

        private void cbxItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPrice.Text = cbxItems.SelectedValue.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbxItems.SelectedIndex <= -1) return;

            string items = cbxItems.Text;
            int qty = Convert.ToInt32(txtItems.Text);
            int price = Convert.ToInt32(txtPrice.Text);
            int subTotal = qty * price;

            object[] row = { items, qty, price, subTotal };

            dgvInvoice.Rows.Add(row);
            txtTotalprice.Text = Convert.ToString(Convert.ToInt32(txtTotalprice.Text) + subTotal);

            //txtTotalprice.Text = Convert.ToString(price * qty) + Convert.ToInt32(txtTotalprice.Text);

        }

        private void txtItems_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtItems_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        string oldQty = "1";

        private void dgvInvoice_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvInvoice.CurrentRow != null)
            {
                oldQty = dgvInvoice.CurrentRow.Cells["colQuantity"].Value + "";
            }
        }

        private void dgvInvoice_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //if (dgvInvoice.CurrentRow != null)
            //{
            //    string newQty = dgvInvoice.CurrentRow.Cells[1].Value + "";

            //    if (newQty != oldQty) 
            //        return;

            //    if (Regex.IsMatch(newQty,"^//d+$"))
            //    {
            //        dgvInvoice.CurrentRow.Cells["colQuantity"].Value  = newQty;
            //    }
            //    else
            //    {
            //        int p = (int)dgvInvoice.CurrentRow.Cells[2].Value;
            //        int q = Convert.ToInt32(newQty);
            //        dgvInvoice.CurrentRow.Cells["colSubTotal"].Value = (q * p);

            if (dgvInvoice.CurrentRow != null)
            {

                string newQty = dgvInvoice.CurrentRow.Cells["colQuantity"].Value + "";

                if (oldQty == newQty) return;

                if (!Regex.IsMatch(newQty, "^\\d+$"))
                {
                    dgvInvoice.CurrentRow.Cells["colQuantity"].Value = oldQty;
                }
                else
                {
                    int p = (int)dgvInvoice.CurrentRow.Cells["colPrice"].Value;
                    int q = Convert.ToInt32(newQty);
                    dgvInvoice.CurrentRow.Cells["colSubTotal"].Value = (q * p);

                    int newTotal = 0;
                    foreach (DataGridViewRow r in dgvInvoice.Rows)
                    {
                        newTotal += Convert.ToInt32(r.Cells["colSubTotal"].Value);
                    }
                    txtTotalprice.Text = newTotal + "";
                }


            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ((Form)(printPreviewDialog1)).WindowState = FormWindowState.Maximized;
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float margin = 40;

            Font f = new Font("Arial", 18, FontStyle.Bold);

            string strNO = "#NO " + txtinvNum.Text;
            string strDate = "«· «—ÌŒ: " + textBox2.Text;
            string strName = "„ÿ·Ê» „‰ «·”Ìœ: " + txtinvNam.Text;

            SizeF fontSizeNO = e.Graphics.MeasureString(strNO, f);
            SizeF fontSizeDate = e.Graphics.MeasureString(strDate, f);
            SizeF fontSizeName = e.Graphics.MeasureString(strName, f);

            e.Graphics.DrawImage(Properties.Resources._8e1890f695c4ad3f84c783ebfdf9f10a_removebg_preview, 5, 5, 200, 200);

            e.Graphics.DrawString(strNO, f, Brushes.Red, (e.PageBounds.Width - fontSizeNO.Width) / 2, margin);
            e.Graphics.DrawString(strDate, f, Brushes.Black, e.PageBounds.Width - fontSizeDate.Width - margin, margin + fontSizeNO.Height);
            e.Graphics.DrawString(strName, f, Brushes.Navy, e.PageBounds.Width - fontSizeName.Width - margin, margin + fontSizeNO.Height + fontSizeDate.Height);

            float preHeights = margin + fontSizeNO.Height + fontSizeDate.Height + fontSizeName.Height + 70;

            e.Graphics.DrawRectangle(Pens.Black, margin, preHeights, e.PageBounds.Width - margin * 2, e.PageBounds.Height - margin - preHeights);

            float colHeight = 60;

            float col1Width = 300;
            float col2Width = 125 + col1Width;
            float col3Width = 125 + col2Width;
            float col4Width = 125 + col3Width;

            e.Graphics.DrawLine(Pens.Black, margin, preHeights + colHeight, e.PageBounds.Width - margin, preHeights + colHeight);

            e.Graphics.DrawString("«·’‰›", f, Brushes.Black, e.PageBounds.Width - margin * 2 - col1Width, preHeights);
            e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - margin * 2 - col1Width, preHeights, e.PageBounds.Width - margin * 2 - col1Width, e.PageBounds.Height - margin);

            e.Graphics.DrawString("«·ﬂ„Ì…", f, Brushes.Black, e.PageBounds.Width - margin * 2 - col2Width, preHeights);
            e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - margin * 2 - col2Width, preHeights, e.PageBounds.Width - margin * 2 - col2Width, e.PageBounds.Height - margin);

            e.Graphics.DrawString("«·”⁄—", f, Brushes.Black, e.PageBounds.Width - margin * 2 - col3Width, preHeights);
            e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - margin * 2 - col3Width, preHeights, e.PageBounds.Width - margin * 2 - col3Width, e.PageBounds.Height - margin);

            e.Graphics.DrawString("«Ã„«·Ì", f, Brushes.Black, e.PageBounds.Width - margin * 2 - col4Width, preHeights);
            float rowsHeight = 50;

            for (int x = 0; x < dgvInvoice.Rows.Count; x += 1)
            {
                e.Graphics.DrawString(dgvInvoice.Rows[x].Cells[0].Value.ToString(), f, Brushes.Navy, e.PageBounds.Width - margin * 2 - col1Width, preHeights + rowsHeight + 10);
                e.Graphics.DrawString(dgvInvoice.Rows[x].Cells[1].Value.ToString(), f, Brushes.Black, e.PageBounds.Width - margin * 2 - col2Width, preHeights + rowsHeight + 10);
                e.Graphics.DrawString(dgvInvoice.Rows[x].Cells[2].Value.ToString(), f, Brushes.Black, e.PageBounds.Width - margin * 2 - col3Width, preHeights + rowsHeight + 10);
                e.Graphics.DrawString(dgvInvoice.Rows[x].Cells[3].Value.ToString(), f, Brushes.Black, e.PageBounds.Width - margin * 2 - col4Width, preHeights + rowsHeight + 10);

                e.Graphics.DrawLine(Pens.Black, margin, preHeights + rowsHeight + colHeight, e.PageBounds.Width - margin, preHeights + rowsHeight + colHeight);

                rowsHeight += 50;
            }

            e.Graphics.DrawString("«·≈Ã„«·Ì", f, Brushes.Red, e.PageBounds.Width - margin * 2 - col3Width, preHeights + rowsHeight + 10);
            e.Graphics.DrawString(txtTotalprice.Text, f, Brushes.Blue, e.PageBounds.Width - margin * 2 - col4Width, preHeights + rowsHeight + 10);
            e.Graphics.DrawLine(Pens.Black, margin, preHeights + rowsHeight + colHeight, e.PageBounds.Width - margin, preHeights + rowsHeight + colHeight);



        }
    }
}
