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
    public partial class MainMenuForm : Form
    {
        private BankSystem bankSystem;   

        public MainMenuForm()
        {
            InitializeComponent();

            bankSystem = new BankSystem();
            bankSystem.LoadData();
            SetActiveButton(btnMainMenuSide);
            AddServiceDeskButton();
            pnlMain.AutoScroll = false;   // every screen now fits the panel (see LayoutHelper), so no scroll bars
        }

         public void OpenFormInPanel(Form form)   
        {
            pnlMain.Controls.Clear();

            form.TopLevel = false;

            pnlMain.Controls.Add(form);
            form.Show();
        }
       

        private void SetActiveButton(Button activeBtn)
        {
            foreach (Control ctrl in pnlSideBar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(10, 35, 80);
                    btn.ForeColor = Color.White;
                    btnExitSide.BackColor = Color.Red;
                }
            }

            activeBtn.BackColor = Color.FromArgb(0, 122, 204);
        }

        private void btnMainMenuSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnMainMenuSide);
            pnlMain.Controls.Clear();


            pnlMain.Controls.Add(lblSub);
            pnlMain.Controls.Add(lblMainMenu);
            pnlMain.Controls.Add(lblMainMenuSub);

        }

        private void btnAccountsSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnAccountsSide);
            OpenFormInPanel(new AccountForm(bankSystem));
        }

        private void btnCustomersSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnCustomersSide);
            OpenFormInPanel(new CustomerForm(bankSystem));
        }

        private void btnTransactionsSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnTransactionsSide);
            OpenFormInPanel(new TransactionForm(bankSystem));
        }

        // Service Desk button (Priority Queue, Undo Stack, History, Reports) is added in code
        private Button btnServiceDeskSide;

        private void AddServiceDeskButton()
        {
            btnServiceDeskSide = new Button();
            btnServiceDeskSide.BackColor = btnTransactionsSide.BackColor;
            btnServiceDeskSide.FlatStyle = btnTransactionsSide.FlatStyle;
            btnServiceDeskSide.Font = btnTransactionsSide.Font;
            btnServiceDeskSide.ForeColor = Color.White;
            btnServiceDeskSide.Size = btnTransactionsSide.Size;
            btnServiceDeskSide.Padding = btnTransactionsSide.Padding;
            btnServiceDeskSide.TextAlign = ContentAlignment.MiddleLeft;
            btnServiceDeskSide.Location = new Point(btnTransactionsSide.Left, btnTransactionsSide.Bottom + 20);
            btnServiceDeskSide.Text = "   Service Desk";
            btnServiceDeskSide.UseVisualStyleBackColor = false;
            btnServiceDeskSide.Click += btnServiceDeskSide_Click;
            pnlSideBar.Controls.Add(btnServiceDeskSide);

            // keep the Exit button below the new button
            btnExitSide.Top = btnServiceDeskSide.Bottom + 14;
        }

        private void btnServiceDeskSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnServiceDeskSide);
            OpenFormInPanel(new ServiceDeskForm(bankSystem));
        }

        private void btnExitSide_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOperations_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnOperationsSide);
            OpenFormInPanel(new OperationsForm(bankSystem, this));
        }
    }
}