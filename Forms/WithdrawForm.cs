using BankAccountManagementSystem.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Windows.Forms;
using BankAccountManagementSystem.Models;
using BankAccountManagementSystem.Enums;

namespace BankAccountManagementSystem.Forms
{
    public partial class WithdrawForm : Form
    {

        private BankSystem bankSystem;
        private MainMenuForm mainMenu;
        public WithdrawForm(BankSystem bankSystem, MainMenuForm mainMenu)
        {
            InitializeComponent();
            LayoutHelper.Hook(this, ApplyLayout);
            this.bankSystem = bankSystem;
            this.mainMenu = mainMenu;
        


        // hover effect for the withdraw button ( AI generated code )

        btnWithdraw.MouseEnter += (s, e) =>
            {
                btnWithdraw.BackColor = Color.FromArgb(0, 140, 0);
            };

            btnWithdraw.MouseLeave += (s, e) =>
            {
                btnWithdraw.BackColor = Color.FromArgb(0, 122, 204);
            };


            btnWithdraw.MouseDown += (s, e) =>
            {
                btnWithdraw.BackColor = Color.FromArgb(0, 110, 0);
            };

            btnWithdraw.MouseUp += (s, e) =>
            {
                btnWithdraw.BackColor = Color.FromArgb(0, 140, 0);
            };
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            mainMenu.OpenFormInPanel(new OperationsForm(bankSystem, mainMenu));
        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (txtAccountId.Text.Trim() == "" || txtWithdrawAmount.Text.Trim() == "")
            {
                MessageBox.Show("Please enter account ID and amount.");
                return;
            }

            int accountId;
            if (!int.TryParse(txtAccountId.Text.Trim(), out accountId))
            {
                MessageBox.Show("Invalid account ID.");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtWithdrawAmount.Text.Trim(), out amount))
            {
                MessageBox.Show("Invalid amount.");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than zero.");
                return;
            }

            Account account = bankSystem.FindAccountById(accountId);


            if (account == null)
            {
                MessageBox.Show("Account not found.");
                return;
            }

            bool success = account.Withdraw(amount);

            if (!success)
            {
                MessageBox.Show("Withdraw failed. Check balance or account status.");
                return;
            }

            Transaction transaction = new Transaction
            (
                bankSystem.TransactionCount + 1,
                account.AccountId,
                TransactionType.Withdraw,
                amount,
                DateTime.Now
            );

            bankSystem.AddTransaction(transaction);
            bankSystem.SaveData();

            MessageBox.Show("Withdraw completed successfully.");

            dgvWithdrawResult.Rows.Clear();

            dgvWithdrawResult.Rows.Add
            (
                account.AccountId,
                account.CustomerId,
                account.Type,
                account.Balance,
                account.Status
            );

            txtAccountId.Clear();
            txtWithdrawAmount.Clear();
        }
    
        // Fit the screen to the panel it is shown in (see LayoutHelper)
        private void ApplyLayout()
        {
            int y = LayoutHelper.Header(this, label1, label2);

            LayoutHelper.PlaceCard(panel1, this, y, panel1.Height);
            LayoutHelper.CenterChildren(panel1);

            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBack.Location = new Point(LayoutHelper.SideMargin, ClientSize.Height - btnBack.Height - 16);

            int y2 = panel1.Bottom + LayoutHelper.Gap;
            LayoutHelper.PlaceCard(panel2, this, y2, Math.Max(140, btnBack.Top - LayoutHelper.Gap - y2));
            LayoutHelper.StretchGrid(panel2, dgvWithdrawResult);
        }
}
}