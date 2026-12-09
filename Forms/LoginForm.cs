using BankAccountManagementSystem.Forms;
using BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankAccountManagementSystem
{
    public partial class LoginForm : Form
    {
        private BankSystem bankSystem;

        public LoginForm(BankSystem bankSystem)
        {
            InitializeComponent();


            //hover effect for login button
            btnLogin.MouseEnter += (s, e) =>  
            {
                btnLogin.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnLogin.MouseLeave += (s, e) =>
            {
                btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserLogin.Text == "1" && txtPassLogin.Text == "1")
            {
                MainMenuForm main = new MainMenuForm();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong username or password");
            }
        }



        // Show/hide password functionality for login form (AI generated)
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassLogin.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtUserLogin.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
