using BankAccountManagementSystem.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Forms
{
    public partial class CustomerForm : Form 
    {
        private BankSystem bankSystem; 
         
        public CustomerForm(BankSystem bankSystem) 
        {
            InitializeComponent();
            LayoutHelper.Hook(this, ApplyLayout);
            this.bankSystem = bankSystem; 


            // Hover effect for buttons ( AI used )

            btnAddCustomer.MouseEnter += (s, e) =>
            {
                btnAddCustomer.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnAddCustomer.MouseLeave += (s, e) =>
            {
                btnAddCustomer.BackColor = Color.FromArgb(0, 140, 0);
            };

            btnShowCustomers.MouseEnter += (s, e) =>
            {
                btnShowCustomers.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnShowCustomers.MouseLeave += (s, e) =>
            {
                btnShowCustomers.BackColor = Color.FromArgb(0, 122, 204);
            };
        }

        private void btnAddCustomer_Click(object sender, EventArgs e) 
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "")  
            {
                MessageBox.Show("Please enter name and phone.");
                return;
            }
            string phone = txtPhone.Text.Trim();
            if (phone.Length < 7 || phone.Length > 15 || !phone.All(char.IsDigit))
            {
                MessageBox.Show("Phone must contain digits only (7 to 15 digits).");
                return;
            }

            int newId = bankSystem.CustomerCount + 1; 

            Customer customer = new Customer(newId, txtName.Text.Trim(), txtPhone.Text.Trim()); 

            bankSystem.AddCustomer(customer);
            bankSystem.SaveData(); 

            MessageBox.Show("Customer added successfully.");

            txtName.Clear(); 
            txtPhone.Clear(); 
        }
        
       
        private void btnShowCustomers_Click(object sender, EventArgs e)
        {
            dgvCustomers.Rows.Clear();

            foreach (Customer customerItem in bankSystem.Customers)
            {
                dgvCustomers.Rows.Add(
                    customerItem.Id,
                    customerItem.Name,
                    customerItem.Phone
                );
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    
        // Fit the screen to the panel it is shown in (see LayoutHelper)
        private void ApplyLayout()
        {
            int y = LayoutHelper.Header(this, lblTitleCustomers, label1);

            LayoutHelper.PlaceCard(pnlCustomerInfo, this, y, pnlCustomerInfo.Height);
            LayoutHelper.CenterChildren(pnlCustomerInfo);

            int y2 = pnlCustomerInfo.Bottom + LayoutHelper.Gap;
            LayoutHelper.PlaceCard(panel1, this, y2, LayoutHelper.Remaining(this, y2, 200));
            LayoutHelper.StretchGrid(panel1, dgvCustomers);
            LayoutHelper.RightAlign(panel1, 16, btnShowCustomers);
        }
}
}
