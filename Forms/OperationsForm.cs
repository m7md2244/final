using BankAccountManagementSystem.Helpers;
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

namespace BankAccountManagementSystem.Forms
{
        public partial class OperationsForm : Form
        {
            private BankSystem bankSystem;
            private MainMenuForm mainMenu;

            public OperationsForm(BankSystem bankSystem, MainMenuForm mainMenu)
            {
                InitializeComponent();
            LayoutHelper.Hook(this, ApplyLayout);
                this.bankSystem = bankSystem;
                this.mainMenu = mainMenu;
            }

            private void btnGoDeposit_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new DepositForm(bankSystem, mainMenu));
            }

            private void btnGoWithdraw_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new WithdrawForm(bankSystem, mainMenu));
            }

            private void btnGoTransfer_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new TransferForm(bankSystem, mainMenu));
            }
        
            // Fit the screen to the panel it is shown in (see LayoutHelper)
            private void ApplyLayout()
            {
                int y = LayoutHelper.Header(this, lblOperationsTitle, label4);
                LayoutHelper.PlaceCard(pnlOperations, this, y, LayoutHelper.Remaining(this, y, 300));

                Panel[] cards = { pnlCardDeposit, panel1, panel2 };
                const int pad = 24;
                const int gap = 24;
                int cardWidth = Math.Min(290, (pnlOperations.ClientSize.Width - 2 * pad - 2 * gap) / 3);
                int cardHeight = pnlCardDeposit.Height;
                int x = (pnlOperations.ClientSize.Width - (3 * cardWidth + 2 * gap)) / 2;
                int top = Math.Max(10, (pnlOperations.ClientSize.Height - cardHeight) / 2);

                foreach (Panel card in cards)
                {
                    foreach (Control child in card.Controls)
                        child.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    card.SetBounds(x, top, cardWidth, cardHeight);
                    LayoutHelper.CenterChildren(card);
                    x += cardWidth + gap;
                }
            }
}
}