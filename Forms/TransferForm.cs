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
    public partial class TransferForm : Form
    {
        private BankSystem bankSystem;
        private MainMenuForm mainMenu;

        public TransferForm(BankSystem bankSystem, MainMenuForm mainMenu)
        {
            InitializeComponent();
            LayoutHelper.Hook(this, ApplyLayout);
            this.bankSystem = bankSystem;
            this.mainMenu = mainMenu;
            // hover effect for the transfer button ( AI generated code )

            btnTransfer.MouseEnter += (s, e) =>
            {
                btnTransfer.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnTransfer.MouseLeave += (s, e) =>
            {
                btnTransfer.BackColor = Color.FromArgb(0, 140, 0
                    );
            };
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            mainMenu.OpenFormInPanel(new OperationsForm(bankSystem, mainMenu));
        }


        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if 
            (
               txtFromAccountId.Text.Trim() == "" ||
               txtToAccountId.Text.Trim() == "" ||
               txtTransferAmount.Text.Trim() == ""
            )
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            int fromAccountId;
            int toAccountId;
            decimal amount;

            if (!int.TryParse(txtFromAccountId.Text.Trim(), out fromAccountId))
            {
                MessageBox.Show("Invalid sender account ID.");
                return;
            }

            if (!int.TryParse(txtToAccountId.Text.Trim(), out toAccountId))
            {
                MessageBox.Show("Invalid receiver account ID.");
                return;
            }

            if (!decimal.TryParse(txtTransferAmount.Text.Trim(), out amount))
            {
                MessageBox.Show("Invalid amount.");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than zero.");
                return;
            }

            if (fromAccountId == toAccountId)
            {
                MessageBox.Show("Sender and receiver accounts cannot be the same.");
                return;
            }

            Account fromAccount = bankSystem.FindAccountById(fromAccountId);
            Account toAccount = bankSystem.FindAccountById(toAccountId);

            if (fromAccount == null || toAccount == null)
            {
                MessageBox.Show("One or both accounts were not found.");
                return;
            }

            if (toAccount.Status == AccountStatus.Frozen)
            {
                MessageBox.Show("Receiver account is frozen.");
                return;
            }

            bool withdrawSuccess = fromAccount.Withdraw(amount);

            if (!withdrawSuccess)
            {
                MessageBox.Show("Transfer failed. Check sender balance or account status.");
                return;
            }

            toAccount.Deposit(amount);

            Transaction transaction = new Transaction
            (
                bankSystem.TransactionCount + 1,
                fromAccount.AccountId,
                TransactionType.Transfer,
                amount,
                DateTime.Now,
                toAccount.AccountId
            );

            bankSystem.AddTransaction(transaction);
            bankSystem.SaveData();

            MessageBox.Show("Transfer completed successfully.");

            dgvTransferResult.Rows.Clear();

            dgvTransferResult.Rows.Add(
                "Sender",
                fromAccount.AccountId,
                "-" + amount,
                fromAccount.Balance,
                fromAccount.Status,
                DateTime.Now
            );

            dgvTransferResult.Rows.Add(
                "Receiver",
                toAccount.AccountId,
                "+" + amount,
                toAccount.Balance,
                toAccount.Status,
                DateTime.Now
            );
            txtFromAccountId.Clear();
            txtToAccountId.Clear();
            txtTransferAmount.Clear();
        }
    
        // Fit the screen to the panel it is shown in (see LayoutHelper)
        private void ApplyLayout()
        {
            int y = LayoutHelper.Header(this, lblTitleTransfer, label4);

            LayoutHelper.PlaceCard(pnlDepositInfo, this, y, pnlDepositInfo.Height);
            LayoutHelper.CenterChildren(pnlDepositInfo);

            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBack.Location = new Point(LayoutHelper.SideMargin, ClientSize.Height - btnBack.Height - 16);

            int y2 = pnlDepositInfo.Bottom + LayoutHelper.Gap;
            LayoutHelper.PlaceCard(panel2, this, y2, Math.Max(140, btnBack.Top - LayoutHelper.Gap - y2));
            LayoutHelper.StretchGrid(panel2, dgvTransferResult);
        }
}
}