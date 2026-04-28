using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer_Maintenance
{
    public partial class frmAddModifyCustomer : Form
    {
        public bool addCustomer;
        public Customer customer;

        public frmAddModifyCustomer()
        {
            InitializeComponent();
        }

        private void frmAddModifyCustomer_Load(object sender, EventArgs e)
        {
            this.LoadStateComboBox(); 
            if (addCustomer)
            {
                this.Text = "Add Customer";
                cboState.SelectedIndex = -1;
            }
            else
            {
                this.Text = "Modify Customer";
                this.DisplayCustomer(); 
            }
        }

        private void LoadStateComboBox()
        {
            List<State> states = StateDB.GetStates();
            try
            {
                states = StateDB.GetStates();
                cboState.DataSource = states; 
                cboState.DisplayMember = "StateName";
                cboState.ValueMember = "StateCode"; 
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
        }

        private void DisplayCustomer()
        {
                txtName.Text = customer.Name;
                txtAddress.Text = customer.Address;
                txtCity.Text = customer.City;
                cboState.SelectedValue = customer.State;
                txtZipCode.Text = customer.ZipCode;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addCustomer)
                {
                    customer = new Customer();
                    this.PutCustomerData(customer);
                    try
                    {
                        customer.CustomerID = CustomerDB.AddCustomer(customer);
                        this.DialogResult = DialogResult.OK;
                    }catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    Customer newCustomer = new Customer(); 
                    newCustomer.CustomerID = customer.CustomerID;

                    this.PutCustomerData(newCustomer);
                    try{
                        if(!CustomerDB.UpdateCustomer(customer, newCustomer))
                        {
                            MessageBox.Show("Another user has updated or deleted that customer.", "Database Error");
                            this.DialogResult = DialogResult.Retry;
                        }
                        else
                        {
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                   
            }
        }

        private bool IsValidData()
        {
            return Validator.IsPresent(txtName) &&
                Validator.IsPresent(txtAddress) &&
                Validator.IsPresent(txtCity) &&
                Validator.IsPresent(cboState) &&
                Validator.IsPresent(txtZipCode);
        }

        private void PutCustomerData(Customer customer)
        {
            customer.Name = txtName.Text;
            customer.Address = txtAddress.Text;
            customer.City = txtCity.Text;
            customer.State = cboState.SelectedValue.ToString();
            customer.ZipCode = txtZipCode.Text;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

        }
    }
}
