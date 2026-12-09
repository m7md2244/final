namespace BankAccountManagementSystem.Forms
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            this.pnlSideBar = new System.Windows.Forms.Panel();
            this.btnExitSide = new System.Windows.Forms.Button();
            this.btnAccountsSide = new System.Windows.Forms.Button();
            this.btnTransactionsSide = new System.Windows.Forms.Button();
            this.btnOperationsSide = new System.Windows.Forms.Button();
            this.btnCustomersSide = new System.Windows.Forms.Button();
            this.btnMainMenuSide = new System.Windows.Forms.Button();
            this.picBank = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBankTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblMainMenuSub = new System.Windows.Forms.Label();
            this.lblMainMenu = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBank)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSideBar
            // 
            this.pnlSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlSideBar.Controls.Add(this.btnExitSide);
            this.pnlSideBar.Controls.Add(this.btnAccountsSide);
            this.pnlSideBar.Controls.Add(this.btnTransactionsSide);
            this.pnlSideBar.Controls.Add(this.btnOperationsSide);
            this.pnlSideBar.Controls.Add(this.btnCustomersSide);
            this.pnlSideBar.Controls.Add(this.btnMainMenuSide);
            this.pnlSideBar.Controls.Add(this.picBank);
            this.pnlSideBar.Controls.Add(this.label4);
            this.pnlSideBar.Controls.Add(this.lblBankTitle);
            this.pnlSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideBar.Location = new System.Drawing.Point(0, 0);
            this.pnlSideBar.Name = "pnlSideBar";
            this.pnlSideBar.Size = new System.Drawing.Size(261, 687);
            this.pnlSideBar.TabIndex = 12;
            // 
            // btnExitSide
            // 
            this.btnExitSide.BackColor = System.Drawing.Color.Red;
            this.btnExitSide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExitSide.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExitSide.ForeColor = System.Drawing.Color.White;
            this.btnExitSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExitSide.Location = new System.Drawing.Point(67, 581);
            this.btnExitSide.Name = "btnExitSide";
            this.btnExitSide.Padding = new System.Windows.Forms.Padding(15, 0, 10, 0);
            this.btnExitSide.Size = new System.Drawing.Size(110, 53);
            this.btnExitSide.TabIndex = 8;
            this.btnExitSide.Text = "Exit";
            this.btnExitSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExitSide.UseVisualStyleBackColor = false;
            this.btnExitSide.Click += new System.EventHandler(this.btnExitSide_Click);
            // 
            // btnAccountsSide
            // 
            this.btnAccountsSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.btnAccountsSide.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccountsSide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnAccountsSide.ForeColor = System.Drawing.Color.White;
            this.btnAccountsSide.Image = ((System.Drawing.Image)(resources.GetObject("btnAccountsSide.Image")));
            this.btnAccountsSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccountsSide.Location = new System.Drawing.Point(18, 358);
            this.btnAccountsSide.Name = "btnAccountsSide";
            this.btnAccountsSide.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnAccountsSide.Size = new System.Drawing.Size(209, 51);
            this.btnAccountsSide.TabIndex = 7;
            this.btnAccountsSide.Text = "   Accounts";
            this.btnAccountsSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAccountsSide.UseVisualStyleBackColor = false;
            this.btnAccountsSide.Click += new System.EventHandler(this.btnAccountsSide_Click);
            // 
            // btnTransactionsSide
            // 
            this.btnTransactionsSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.btnTransactionsSide.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTransactionsSide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnTransactionsSide.ForeColor = System.Drawing.Color.White;
            this.btnTransactionsSide.Image = ((System.Drawing.Image)(resources.GetObject("btnTransactionsSide.Image")));
            this.btnTransactionsSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransactionsSide.Location = new System.Drawing.Point(18, 496);
            this.btnTransactionsSide.Name = "btnTransactionsSide";
            this.btnTransactionsSide.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnTransactionsSide.Size = new System.Drawing.Size(209, 51);
            this.btnTransactionsSide.TabIndex = 6;
            this.btnTransactionsSide.Text = "   Transactions";
            this.btnTransactionsSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTransactionsSide.UseVisualStyleBackColor = false;
            this.btnTransactionsSide.Click += new System.EventHandler(this.btnTransactionsSide_Click);
            // 
            // btnOperationsSide
            // 
            this.btnOperationsSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.btnOperationsSide.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOperationsSide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnOperationsSide.ForeColor = System.Drawing.Color.White;
            this.btnOperationsSide.Image = ((System.Drawing.Image)(resources.GetObject("btnOperationsSide.Image")));
            this.btnOperationsSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOperationsSide.Location = new System.Drawing.Point(18, 425);
            this.btnOperationsSide.Name = "btnOperationsSide";
            this.btnOperationsSide.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnOperationsSide.Size = new System.Drawing.Size(209, 51);
            this.btnOperationsSide.TabIndex = 6;
            this.btnOperationsSide.Text = "   Operations";
            this.btnOperationsSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOperationsSide.UseVisualStyleBackColor = false;
            this.btnOperationsSide.Click += new System.EventHandler(this.btnOperations_Click);
            // 
            // btnCustomersSide
            // 
            this.btnCustomersSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.btnCustomersSide.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCustomersSide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnCustomersSide.ForeColor = System.Drawing.Color.White;
            this.btnCustomersSide.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomersSide.Image")));
            this.btnCustomersSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomersSide.Location = new System.Drawing.Point(18, 295);
            this.btnCustomersSide.Name = "btnCustomersSide";
            this.btnCustomersSide.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCustomersSide.Size = new System.Drawing.Size(209, 51);
            this.btnCustomersSide.TabIndex = 4;
            this.btnCustomersSide.Text = "   Customers";
            this.btnCustomersSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCustomersSide.UseVisualStyleBackColor = false;
            this.btnCustomersSide.Click += new System.EventHandler(this.btnCustomersSide_Click);
            // 
            // btnMainMenuSide
            // 
            this.btnMainMenuSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));
            this.btnMainMenuSide.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMainMenuSide.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnMainMenuSide.ForeColor = System.Drawing.Color.White;
            this.btnMainMenuSide.Image = ((System.Drawing.Image)(resources.GetObject("btnMainMenuSide.Image")));
            this.btnMainMenuSide.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainMenuSide.Location = new System.Drawing.Point(18, 230);
            this.btnMainMenuSide.Name = "btnMainMenuSide";
            this.btnMainMenuSide.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnMainMenuSide.Size = new System.Drawing.Size(209, 51);
            this.btnMainMenuSide.TabIndex = 3;
            this.btnMainMenuSide.Text = "  MainMenu";
            this.btnMainMenuSide.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMainMenuSide.UseVisualStyleBackColor = false;
            this.btnMainMenuSide.Click += new System.EventHandler(this.btnMainMenuSide_Click);
            // 
            // picBank
            // 
            this.picBank.Image = ((System.Drawing.Image)(resources.GetObject("picBank.Image")));
            this.picBank.InitialImage = null;
            this.picBank.Location = new System.Drawing.Point(72, 3);
            this.picBank.Name = "picBank";
            this.picBank.Size = new System.Drawing.Size(120, 120);
            this.picBank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBank.TabIndex = 2;
            this.picBank.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Gold;
            this.label4.Location = new System.Drawing.Point(34, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(211, 28);
            this.label4.TabIndex = 1;
            this.label4.Text = "Management System";
            // 
            // lblBankTitle
            // 
            this.lblBankTitle.AutoSize = true;
            this.lblBankTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBankTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBankTitle.Location = new System.Drawing.Point(46, 126);
            this.lblBankTitle.Name = "lblBankTitle";
            this.lblBankTitle.Size = new System.Drawing.Size(202, 45);
            this.lblBankTitle.TabIndex = 0;
            this.lblBankTitle.Text = "NMU BANK";
            // 
            // lblSub
            // 
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location = new System.Drawing.Point(288, 528);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(351, 40);
            this.lblSub.TabIndex = 2;
            this.lblSub.Text = "Select an option from the sidebar";
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMainMenuSub
            // 
            this.lblMainMenuSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMainMenuSub.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMenuSub.ForeColor = System.Drawing.Color.Gray;
            this.lblMainMenuSub.Location = new System.Drawing.Point(190, 198);
            this.lblMainMenuSub.Name = "lblMainMenuSub";
            this.lblMainMenuSub.Size = new System.Drawing.Size(543, 32);
            this.lblMainMenuSub.TabIndex = 4;
            this.lblMainMenuSub.Text = "Welcome to Bank Account Management System";
            this.lblMainMenuSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblMainMenu
            // 
            this.lblMainMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMainMenu.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMenu.ForeColor = System.Drawing.Color.Navy;
            this.lblMainMenu.Location = new System.Drawing.Point(294, 160);
            this.lblMainMenu.Name = "lblMainMenu";
            this.lblMainMenu.Size = new System.Drawing.Size(345, 38);
            this.lblMainMenu.TabIndex = 3;
            this.lblMainMenu.Text = "Main Menu";
            this.lblMainMenu.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlMain.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlMain.BackgroundImage")));
            this.pnlMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlMain.Controls.Add(this.lblMainMenuSub);
            this.pnlMain.Controls.Add(this.lblSub);
            this.pnlMain.Controls.Add(this.lblMainMenu);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(261, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlMain.Size = new System.Drawing.Size(921, 687);
            this.pnlMain.TabIndex = 13;
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1182, 687);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideBar);
            this.Font = new System.Drawing.Font("Nirmala UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.Window;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainMenu";
            this.pnlSideBar.ResumeLayout(false);
            this.pnlSideBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBank)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlSideBar;
        private System.Windows.Forms.Button btnAccountsSide;
        private System.Windows.Forms.Button btnTransactionsSide;
        private System.Windows.Forms.Button btnCustomersSide;
        private System.Windows.Forms.Button btnMainMenuSide;
        private System.Windows.Forms.PictureBox picBank;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblBankTitle;
        private System.Windows.Forms.Button btnExitSide;
        private System.Windows.Forms.Button btnOperationsSide;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblMainMenuSub;
        private System.Windows.Forms.Label lblMainMenu;
        private System.Windows.Forms.Panel pnlMain;
    }
}

