using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS.PharmacistUC
{
    public partial class userControl : UserControl
    {
        function fn = new function();
        String query;
        public userControl()
        {
            InitializeComponent();
        }

        private void UC_P_ModifyMedicine_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(txtMedId.Text!="")
            {
                query = "select * from medic where  mid ='"+txtMedId.Text+"'";
                DataSet ds = fn.getData(query);
                if(ds.Tables[0].Rows.Count != 0)
                {
                    txtMediName.Text = ds.Tables[0].Rows[0][2].ToString();
                    txtMediNumber.Text = ds.Tables[0].Rows[0][3].ToString();
                    txtMDate.Text = ds.Tables[0].Rows[0][4].ToString();
                    txtEDate.Text = ds.Tables[0].Rows[0][5].ToString();
                    txtAvailableQuantity.Text = ds.Tables[0].Rows[0][6].ToString();
                    txtPricePerUnit.Text = ds.Tables[0].Rows[0][6].ToString();
                }
                else
                {
                    MessageBox.Show("No Medidicine with ID :" + txtMedId.Text + "Exixts.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                clearAll();
            }
            
        }
        private void clearAll()
        {
            txtMedId.Clear();
            txtMediName.Clear();
            txtMediName.Clear();
            txtMDate.ResetText();
            txtEDate.ResetText();
            txtAvailableQuantity.ResetText();
            txtPricePerUnit.Clear();
            if(txtAddQuantity.Text !="0")
            {
                txtAddQuantity.Text = "0";
            }
            else
            {
                txtAddQuantity.Text = "0";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clearAll();
        }
        Int64 totalQuantity;
        private void btnUpdate_Click(object sender, EventArgs e)
        {
             String mname = txtMediName.Text;
            String mnumber = txtMediNumber.Text;
            String mdate = txtMDate.Text;
            String edate = txtEDate.Text;
            Int64 quantity = Int64.Parse(txtAvailableQuantity.Text);
            Int64 addQuantity = Int64.Parse(txtAddQuantity.Text);
            Int64 unitprice = Int64.Parse(txtPricePerUnit.Text);

            totalQuantity = quantity + addQuantity;
                          //mid,mname,mnumber,mDate,eDate,quantity,perUnit
            query = "update medic set mname  ='"+mname+"',  mnumber='"+mnumber+"', mDate ='"+mdate+"', eDate='"+edate+"', quantity='"+totalQuantity+"', perUnit="+unitprice+" where mid ='"+txtMedId.Text+"'";
            fn.setData(query, "Medicine Details Updated.");


        }
    }
}
