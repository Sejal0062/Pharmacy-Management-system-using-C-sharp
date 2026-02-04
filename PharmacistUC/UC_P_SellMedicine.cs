using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DGVPrinterHelper;

namespace PMS.PharmacistUC
{
    public partial class UC_P_SellMedicine : UserControl
    {
        function fn = new function();
        String query;
        public UC_P_SellMedicine()
        {
            InitializeComponent();
        }

        private void UC_P_SellMedicine_Load(object sender, EventArgs e)
        {
            listBoxMedicines.Items.Clear();
            query = "select mname from medic where eDate >= getdate() and quantity > '0'";
            DataSet ds = fn.getData(query);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                listBoxMedicines.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            UC_P_SellMedicine_Load(this, null);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            listBoxMedicines.Items.Clear();
            query = "select mname from medic where mname like'" + txtSearch.Text + "%' and eDate >=getdate() and quantity >'0'";
            DataSet ds = fn.getData(query);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                listBoxMedicines.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void listBoxMedicines_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNoOfUnits.Clear();

            String name = listBoxMedicines.GetItemText(listBoxMedicines.SelectedItem);

            txtMedName.Text = name;
            query = "select mid,eDate,perUnit from medic where mname='" + name + "'";
            DataSet ds = fn.getData(query);
            txtMedId.Text = ds.Tables[0].Rows[0][0].ToString();
            txtExpireDate.Text = ds.Tables[0].Rows[0][1].ToString();
            txtPricePerUnit.Text = ds.Tables[0].Rows[0][2].ToString();

        }

        private void txtNoOfUnits_TextChanged(object sender, EventArgs e)
        {
            if (txtNoOfUnits.Text != "")
            {
                Int64 unitPrice = Int64.Parse(txtPricePerUnit.Text);
                Int64 noOfUnit = Int64.Parse(txtNoOfUnits.Text);
                Int64 totalAmount = unitPrice * noOfUnit;
                txtTotalPrice.Text = totalAmount.ToString();
            }
            else
            {
                txtTotalPrice.Clear();
            }
        }

        protected int n, totalAmount = 0;
        protected Int64 quantity, newQuantity;

        private void guna2DataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (txtMedId.Text != "")
            {
                query = "select quantity from medic where mid ='" + txtMedId.Text + "'";
                DataSet ds = fn.getData(query);

                quantity = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());
                newQuantity = quantity - Int64.Parse(txtNoOfUnits.Text);

                if (newQuantity >= 0)
                {
                    n = guna2DataGridView3.Rows.Add();
                    guna2DataGridView3.Rows[n].Cells[0].Value = txtMedId.Text;
                    guna2DataGridView3.Rows[n].Cells[1].Value = txtMedName.Text;
                    guna2DataGridView3.Rows[n].Cells[2].Value = txtExpireDate.Text;
                    guna2DataGridView3.Rows[n].Cells[3].Value = txtPricePerUnit.Text;
                    guna2DataGridView3.Rows[n].Cells[4].Value = txtNoOfUnits.Text;
                    guna2DataGridView3.Rows[n].Cells[5].Value = txtTotalPrice.Text;

                    totalAmount = totalAmount + int.Parse(txtTotalPrice.Text);
                    totalLabel.Text = "Rs." + totalAmount.ToString();

                    query = "update medic set quantity ='" + newQuantity + "' where mid = '" + txtMedId.Text + "'";
                    fn.setData(query, "Medicine Added.");
                }

                else
                {
                    MessageBox.Show("Medicine Is Out Of Stock.\n Only" + quantity + "Left", "Warning !!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                ClearAll();
                UC_P_SellMedicine_Load(this, null);
            }
            else
            {
                MessageBox.Show("Select Medicine First.", "Infomation !!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        int valueAmount;
        String ValueId;
        protected Int64 noOfunit;

       
        private void guna2DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                valueAmount = int.Parse(guna2DataGridView3.Rows[e.RowIndex].Cells[5].Value.ToString());
                ValueId = guna2DataGridView3.Rows[e.RowIndex].Cells[0].Value.ToString();
                noOfunit = Int64.Parse(guna2DataGridView3.Rows[e.RowIndex].Cells[4].Value.ToString());
            }
            catch (Exception)
            {

            }
        }

       

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(ValueId != null)
            {
                try
                {
                    guna2DataGridView3.Rows.RemoveAt(this.guna2DataGridView3.SelectedRows[0].Index);
                }
                catch
                {

                }
                finally
                {
                    query = "Select quantity from medic where mid = '" + ValueId + "'";
                    DataSet ds = fn.getData(query);
                    quantity = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());
                    newQuantity = quantity + noOfunit;

                    query = "update medic set quantity = '" + newQuantity + "' where mid = '" + ValueId + "'";
                    fn.setData(query, "Medicine Removed From Cart.");
                    totalAmount = totalAmount - valueAmount;
                    totalLabel.Text = "RS.  " + totalAmount.ToString();

                }
                UC_P_SellMedicine_Load(this, null);
            }
        }



        private void btnPurchasePrint_Click(object sender, EventArgs e)
        {
            DGVPrinter print = new DGVPrinter();
            print.Title = "Medicine Bill";
            print.SubTitle = String.Format("Date:-{0}", DateTime.Now.Date);
            print.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            print.PageNumbers = true;
            print.PageNumberInHeader = false;
            print.PorportionalColumns = true;
            print.HeaderCellAlignment = StringAlignment.Near;
            print.Footer = "Total Payable Amount :" + totalLabel.Text;
            print.FooterSpacing = 10;
            print.PrintDataGridView(guna2DataGridView3);

            totalAmount = 0;
            totalLabel.Text = "Rs. 00";
            guna2DataGridView3.DataSource = 0;


        }


        private void ClearAll()
        {
            txtMedId.Clear();
            txtMedName.Clear();
            txtExpireDate.ResetText();
            txtPricePerUnit.Clear();
            txtNoOfUnits.Clear();

        }
        }
    }


