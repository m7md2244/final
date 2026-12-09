using BankAccountManagementSystem.DataStructures;
using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankAccountManagementSystem.Forms
{
    /// <summary>
    /// Service Desk screen. Each tab shows one data structure working on real bank data:
    ///   Teller Queue    -> Priority Queue + Circular Linked List (+ Queue for the activity feed)
    ///   Undo            -> Stack
    ///   History Browser -> Doubly Linked List
    ///   Reports         -> Recursion over a Singly Linked List
    /// The controls are created in code (no designer file). Layout uses TableLayoutPanel, so the
    /// screen resizes with the window. Every colour is set explicitly because MainMenuForm uses a
    /// white ForeColor that child controls would otherwise inherit.
    /// </summary>
    public class ServiceDeskForm : Form
    {
        // ----- palette taken from the existing screens -----
        private static readonly Color NavyColor = Color.Navy;
        private static readonly Color BlueColor = Color.FromArgb(0, 122, 204);
        private static readonly Color GreenColor = Color.FromArgb(0, 140, 0);
        private static readonly Color RedColor = Color.FromArgb(200, 30, 30);
        private static readonly Color SideNavy = Color.FromArgb(10, 35, 80);
        private static readonly Color SoftColor = Color.FromArgb(245, 247, 250);
        private static readonly Color LineColor = Color.FromArgb(225, 229, 235);
        private static readonly Color InfoColor = Color.FromArgb(232, 241, 250);

        private readonly BankSystem bankSystem;

        private Panel[] pages;
        private Button[] tabButtons;

        // Teller queue page
        private ComboBox cmbQueueCustomer;
        private ComboBox cmbQueuePriority;
        private Label lblNowServing;
        private Label lblWaitingHeader;
        private Label lblActivityHeader;
        private ListBox lstWaiting;
        private ListBox lstActivity;

        // Undo page
        private ListBox lstUndo;
        private Button btnUndo;
        private Label lblUndoResult;

        // History page
        private DoublyNode<Transaction> cursor;
        private Label lblHistoryPosition;
        private Label lblHistId, lblHistType, lblHistAccount, lblHistAmount, lblHistDate;

        // Reports page
        private Label lblStatCustomers, lblStatAccounts, lblStatAccountsCaption, lblStatBalance, lblStatTransactions;
        private TextBox txtFindId;
        private Label lblFindResult;

        public ServiceDeskForm(BankSystem bankSystem)
        {
            this.bankSystem = bankSystem;

            Text = "Service Desk";
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            BackColor = Color.WhiteSmoke;
            ForeColor = Color.Black;
            Font = new Font("Segoe UI", 10F);

            BuildUi();
            LoadCustomersCombo();
            cursor = bankSystem.Transactions.Last;
            ShowTab(0);
        }

        /// <summary>Shows one of the four pages: 0 Teller Queue, 1 Undo, 2 History Browser, 3 Reports.</summary>
        public void ShowTab(int index)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = (i == index);
                StyleTabButton(tabButtons[i], i == index);
            }
            RefreshAll();
        }

        // =============================== layout helpers ===============================

        private static TableLayoutPanel Grid(int columns, int rows)
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.ColumnCount = columns;
            t.RowCount = rows;
            t.Margin = new Padding(0);
            t.Padding = new Padding(0);
            t.BackColor = Color.White;
            t.ForeColor = Color.Black;
            t.ColumnStyles.Clear();
            t.RowStyles.Clear();
            return t;
        }

        private static void Col(TableLayoutPanel t, SizeType type, float size)
        {
            t.ColumnStyles.Add(new ColumnStyle(type, size));
        }

        private static void Row(TableLayoutPanel t, SizeType type, float size)
        {
            t.RowStyles.Add(new RowStyle(type, size));
        }

        private static Label MakeLabel(string text, float size, FontStyle style, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", size, style);
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(0);
            return label;
        }

        // a label that fills its table cell (used for headers and values)
        private static Label MakeFillLabel(string text, float size, FontStyle style, Color color, ContentAlignment align)
        {
            Label label = MakeLabel(text, size, style, color);
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.TextAlign = align;
            return label;
        }

        private static Button MakeButton(string text, int width, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(width, 38);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            // same kind of hover effect used on the other screens
            Color hover = ControlPaint.Dark(color, 0.1f);
            button.MouseEnter += (s, e) => { if (button.Enabled) button.BackColor = hover; };
            button.MouseLeave += (s, e) => { button.BackColor = color; };
            return button;
        }

        private static ComboBox MakeCombo()
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Standard;
            combo.Font = new Font("Segoe UI", 10.5F);
            combo.BackColor = Color.White;
            combo.ForeColor = Color.Black;
            combo.Anchor = AnchorStyles.Left | AnchorStyles.Right;   // centred vertically in its cell
            combo.Margin = new Padding(0);
            return combo;
        }

        private static ListBox MakeList()
        {
            ListBox list = new ListBox();
            list.Dock = DockStyle.Fill;
            list.BorderStyle = BorderStyle.FixedSingle;
            list.IntegralHeight = false;
            list.HorizontalScrollbar = true;
            list.Font = new Font("Segoe UI", 10F);
            list.BackColor = Color.White;
            list.ForeColor = Color.Black;
            list.Margin = new Padding(0);
            return list;
        }

        private static Panel NewPage()
        {
            Panel page = new Panel();
            page.Dock = DockStyle.Fill;
            page.BackColor = Color.White;
            page.Margin = new Padding(0);
            return page;
        }

        // header label + list, stacked in one table
        private static TableLayoutPanel MakeListBlock(string headerText, out Label header, out ListBox list, Padding margin)
        {
            TableLayoutPanel block = Grid(1, 2);
            block.Margin = margin;
            Col(block, SizeType.Percent, 100);
            Row(block, SizeType.Absolute, 32);
            Row(block, SizeType.Percent, 100);

            header = MakeFillLabel(headerText, 11F, FontStyle.Bold, NavyColor, ContentAlignment.MiddleLeft);
            list = MakeList();
            block.Controls.Add(header, 0, 0);
            block.Controls.Add(list, 0, 1);
            return block;
        }

        // =============================== UI construction ===============================

        private void BuildUi()
        {
            TableLayoutPanel root = Grid(1, 3);
            root.BackColor = Color.WhiteSmoke;
            Col(root, SizeType.Percent, 100);
            Row(root, SizeType.Absolute, 60);
            Row(root, SizeType.Absolute, 30);
            Row(root, SizeType.Percent, 100);

            Label title = MakeFillLabel("Service Desk", 22.2F, FontStyle.Bold, NavyColor, ContentAlignment.MiddleCenter);
            title.BackColor = Color.WhiteSmoke;
            Label subtitle = MakeFillLabel("-------- Manage the teller queue, undo, history and reports --------",
                                           10.8F, FontStyle.Bold, Color.Gray, ContentAlignment.TopCenter);
            subtitle.BackColor = Color.WhiteSmoke;

            // white card that holds the tab bar and the pages
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Margin = new Padding(30, 10, 30, 24);

            TableLayoutPanel cardGrid = Grid(1, 3);
            Col(cardGrid, SizeType.Percent, 100);
            Row(cardGrid, SizeType.Absolute, 56);
            Row(cardGrid, SizeType.Absolute, 2);
            Row(cardGrid, SizeType.Percent, 100);

            // tab bar (flat buttons, same look as the sidebar: blue = selected)
            FlowLayoutPanel nav = new FlowLayoutPanel();
            nav.Dock = DockStyle.Fill;
            nav.BackColor = Color.White;
            nav.WrapContents = false;
            nav.Padding = new Padding(16, 9, 0, 0);
            nav.Margin = new Padding(0);

            string[] names = { "Teller Queue", "Undo", "History Browser", "Reports" };
            tabButtons = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                Button b = MakeButton(names[i], 160, SideNavy);
                b.Margin = new Padding(0, 0, 8, 0);
                b.Click += (s, e) => ShowTab(index);
                tabButtons[i] = b;
                nav.Controls.Add(b);
            }

            Panel line = new Panel();
            line.Dock = DockStyle.Fill;
            line.BackColor = LineColor;
            line.Margin = new Padding(0);

            Panel host = new Panel();
            host.Dock = DockStyle.Fill;
            host.BackColor = Color.White;
            host.Padding = new Padding(22, 18, 22, 18);
            host.Margin = new Padding(0);

            pages = new Panel[]
            {
                BuildQueuePage(),
                BuildUndoPage(),
                BuildHistoryPage(),
                BuildReportsPage()
            };
            foreach (Panel p in pages)
                host.Controls.Add(p);

            cardGrid.Controls.Add(nav, 0, 0);
            cardGrid.Controls.Add(line, 0, 1);
            cardGrid.Controls.Add(host, 0, 2);
            card.Controls.Add(cardGrid);

            root.Controls.Add(title, 0, 0);
            root.Controls.Add(subtitle, 0, 1);
            root.Controls.Add(card, 0, 2);
            Controls.Add(root);
        }

        private void StyleTabButton(Button b, bool selected)
        {
            Color normal = selected ? BlueColor : SideNavy;
            b.BackColor = normal;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10F, selected ? FontStyle.Bold : FontStyle.Regular);
        }

        private Panel BuildQueuePage()
        {
            Panel page = NewPage();
            TableLayoutPanel g = Grid(1, 3);
            Col(g, SizeType.Percent, 100);
            Row(g, SizeType.Absolute, 52);
            Row(g, SizeType.Absolute, 66);
            Row(g, SizeType.Percent, 100);

            // --- row 1: choose customer + priority, issue ticket
            TableLayoutPanel bar = Grid(5, 1);
            Col(bar, SizeType.AutoSize, 0);
            Col(bar, SizeType.Percent, 100);
            Col(bar, SizeType.AutoSize, 0);
            Col(bar, SizeType.Absolute, 150);
            Col(bar, SizeType.Absolute, 160);
            Row(bar, SizeType.Percent, 100);

            Label lblCustomer = MakeLabel("Customer", 10F, FontStyle.Bold, Color.Black);
            lblCustomer.Anchor = AnchorStyles.Left;
            lblCustomer.Margin = new Padding(0, 0, 12, 0);

            cmbQueueCustomer = MakeCombo();

            Label lblPriority = MakeLabel("Priority", 10F, FontStyle.Bold, Color.Black);
            lblPriority.Anchor = AnchorStyles.Left;
            lblPriority.Margin = new Padding(26, 0, 12, 0);

            cmbQueuePriority = MakeCombo();
            cmbQueuePriority.Items.Add(TicketPriority.Normal);
            cmbQueuePriority.Items.Add(TicketPriority.Priority);
            cmbQueuePriority.Items.Add(TicketPriority.VIP);
            cmbQueuePriority.SelectedIndex = 0;

            Button btnIssue = MakeButton("Issue Ticket", 160, GreenColor);
            btnIssue.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnIssue.Margin = new Padding(20, 0, 0, 0);
            btnIssue.Click += btnIssueTicket_Click;

            bar.Controls.Add(lblCustomer, 0, 0);
            bar.Controls.Add(cmbQueueCustomer, 1, 0);
            bar.Controls.Add(lblPriority, 2, 0);
            bar.Controls.Add(cmbQueuePriority, 3, 0);
            bar.Controls.Add(btnIssue, 4, 0);

            // --- row 2: call next + now serving
            TableLayoutPanel serve = Grid(2, 1);
            Col(serve, SizeType.Absolute, 220);
            Col(serve, SizeType.Percent, 100);
            Row(serve, SizeType.Percent, 100);

            Button btnCall = MakeButton("Call Next Customer", 220, BlueColor);
            btnCall.Height = 42;
            btnCall.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCall.Click += btnCallNext_Click;

            lblNowServing = MakeFillLabel("No customer is being served yet.", 10.5F, FontStyle.Bold, Color.Gray, ContentAlignment.MiddleLeft);
            lblNowServing.BackColor = InfoColor;
            lblNowServing.Padding = new Padding(16, 0, 0, 0);
            lblNowServing.Margin = new Padding(16, 10, 0, 10);

            serve.Controls.Add(btnCall, 0, 0);
            serve.Controls.Add(lblNowServing, 1, 0);

            // --- row 3: waiting list | recent activity
            TableLayoutPanel lists = Grid(2, 1);
            Col(lists, SizeType.Percent, 58);
            Col(lists, SizeType.Percent, 42);
            Row(lists, SizeType.Percent, 100);

            lists.Controls.Add(MakeListBlock("Waiting customers (0)", out lblWaitingHeader, out lstWaiting, new Padding(0, 0, 12, 0)), 0, 0);
            lists.Controls.Add(MakeListBlock("Recent activity", out lblActivityHeader, out lstActivity, new Padding(12, 0, 0, 0)), 1, 0);

            g.Controls.Add(bar, 0, 0);
            g.Controls.Add(serve, 0, 1);
            g.Controls.Add(lists, 0, 2);
            page.Controls.Add(g);
            return page;
        }

        private Panel BuildUndoPage()
        {
            Panel page = NewPage();
            TableLayoutPanel g = Grid(1, 2);
            Col(g, SizeType.Percent, 100);
            Row(g, SizeType.Percent, 100);
            Row(g, SizeType.Absolute, 70);

            Label header;
            g.Controls.Add(MakeListBlock("Operations of this session (top = most recent)", out header, out lstUndo, new Padding(0)), 0, 0);

            TableLayoutPanel bottom = Grid(2, 1);
            Col(bottom, SizeType.Absolute, 230);
            Col(bottom, SizeType.Percent, 100);
            Row(bottom, SizeType.Percent, 100);

            btnUndo = MakeButton("Undo Last Operation", 230, RedColor);
            btnUndo.Height = 42;
            btnUndo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnUndo.Click += btnUndo_Click;

            lblUndoResult = MakeFillLabel("", 10.5F, FontStyle.Bold, NavyColor, ContentAlignment.MiddleLeft);
            lblUndoResult.Margin = new Padding(16, 0, 0, 0);

            bottom.Controls.Add(btnUndo, 0, 0);
            bottom.Controls.Add(lblUndoResult, 1, 0);
            g.Controls.Add(bottom, 0, 1);

            page.Controls.Add(g);
            return page;
        }

        private Panel BuildHistoryPage()
        {
            Panel page = NewPage();
            TableLayoutPanel g = Grid(1, 4);
            Col(g, SizeType.Percent, 100);
            Row(g, SizeType.Absolute, 38);
            Row(g, SizeType.Absolute, 230);
            Row(g, SizeType.Absolute, 62);
            Row(g, SizeType.Percent, 100);

            lblHistoryPosition = MakeFillLabel("", 11F, FontStyle.Bold, NavyColor, ContentAlignment.MiddleLeft);

            // details card: key / value rows
            TableLayoutPanel details = Grid(2, 5);
            details.BackColor = SoftColor;
            details.Padding = new Padding(28, 12, 28, 12);
            details.Margin = new Padding(0, 0, 0, 8);
            Col(details, SizeType.Absolute, 190);
            Col(details, SizeType.Percent, 100);
            for (int i = 0; i < 5; i++)
                Row(details, SizeType.Percent, 20);

            string[] keys = { "Transaction ID", "Type", "Account", "Amount", "Date" };
            Label[] values = new Label[5];
            for (int i = 0; i < 5; i++)
            {
                Label key = MakeFillLabel(keys[i], 10F, FontStyle.Bold, Color.Gray, ContentAlignment.MiddleLeft);
                key.BackColor = SoftColor;
                values[i] = MakeFillLabel("-", 11.5F, FontStyle.Bold, Color.Black, ContentAlignment.MiddleLeft);
                values[i].BackColor = SoftColor;
                details.Controls.Add(key, 0, i);
                details.Controls.Add(values[i], 1, i);
            }
            lblHistId = values[0];
            lblHistType = values[1];
            lblHistAccount = values[2];
            lblHistAmount = values[3];
            lblHistDate = values[4];

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Color.White;
            buttons.WrapContents = false;
            buttons.Margin = new Padding(0);
            buttons.Padding = new Padding(0, 8, 0, 0);

            Button btnFirst = MakeButton("|<   First", 130, BlueColor);
            Button btnPrev = MakeButton("<   Previous", 130, BlueColor);
            Button btnNext = MakeButton("Next   >", 130, BlueColor);
            Button btnLast = MakeButton("Last   >|", 130, BlueColor);
            foreach (Button b in new Button[] { btnFirst, btnPrev, btnNext, btnLast })
                b.Margin = new Padding(0, 0, 10, 0);

            btnFirst.Click += (s, e) => { cursor = bankSystem.Transactions.First; ShowHistory(); };
            btnLast.Click += (s, e) => { cursor = bankSystem.Transactions.Last; ShowHistory(); };
            btnPrev.Click += (s, e) => { if (cursor != null && cursor.Prev != null) cursor = cursor.Prev; ShowHistory(); };
            btnNext.Click += (s, e) => { if (cursor != null && cursor.Next != null) cursor = cursor.Next; ShowHistory(); };

            buttons.Controls.Add(btnFirst);
            buttons.Controls.Add(btnPrev);
            buttons.Controls.Add(btnNext);
            buttons.Controls.Add(btnLast);

            g.Controls.Add(lblHistoryPosition, 0, 0);
            g.Controls.Add(details, 0, 1);
            g.Controls.Add(buttons, 0, 2);
            page.Controls.Add(g);
            return page;
        }

        private Panel BuildReportsPage()
        {
            Panel page = NewPage();
            TableLayoutPanel g = Grid(1, 4);
            Col(g, SizeType.Percent, 100);
            Row(g, SizeType.Absolute, 120);
            Row(g, SizeType.Absolute, 52);
            Row(g, SizeType.Absolute, 52);
            Row(g, SizeType.Percent, 100);

            // --- statistic tiles
            TableLayoutPanel tiles = Grid(4, 1);
            for (int i = 0; i < 4; i++)
                Col(tiles, SizeType.Percent, 25);
            Row(tiles, SizeType.Percent, 100);

            Label dummy;
            tiles.Controls.Add(MakeTile(out lblStatCustomers, out dummy, "Customers", new Padding(0, 0, 10, 0)), 0, 0);
            tiles.Controls.Add(MakeTile(out lblStatAccounts, out lblStatAccountsCaption, "Accounts", new Padding(5, 0, 5, 0)), 1, 0);
            tiles.Controls.Add(MakeTile(out lblStatBalance, out dummy, "Total balance (recursive sum)", new Padding(5, 0, 5, 0)), 2, 0);
            tiles.Controls.Add(MakeTile(out lblStatTransactions, out dummy, "Transactions recorded", new Padding(10, 0, 0, 0)), 3, 0);

            // --- recursive search
            Label findHeader = MakeFillLabel("Find account by ID (recursive search)", 11F, FontStyle.Bold, NavyColor, ContentAlignment.BottomLeft);

            TableLayoutPanel findRow = Grid(3, 1);
            Col(findRow, SizeType.Absolute, 220);
            Col(findRow, SizeType.Absolute, 120);
            Col(findRow, SizeType.Percent, 100);
            Row(findRow, SizeType.Percent, 100);

            txtFindId = new TextBox();
            txtFindId.Font = new Font("Segoe UI", 10.5F);
            txtFindId.BorderStyle = BorderStyle.FixedSingle;
            txtFindId.BackColor = Color.White;
            txtFindId.ForeColor = Color.Black;
            txtFindId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFindId.Margin = new Padding(0);

            Button btnFind = MakeButton("Find", 120, GreenColor);
            btnFind.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnFind.Margin = new Padding(12, 0, 0, 0);
            btnFind.Click += btnFind_Click;

            findRow.Controls.Add(txtFindId, 0, 0);
            findRow.Controls.Add(btnFind, 1, 0);

            lblFindResult = MakeFillLabel("", 10.5F, FontStyle.Regular, Color.Black, ContentAlignment.TopLeft);
            lblFindResult.Margin = new Padding(0, 6, 0, 0);

            g.Controls.Add(tiles, 0, 0);
            g.Controls.Add(findHeader, 0, 1);
            g.Controls.Add(findRow, 0, 2);
            g.Controls.Add(lblFindResult, 0, 3);
            page.Controls.Add(g);
            return page;
        }

        // a big number with a caption, on a soft grey tile
        private static TableLayoutPanel MakeTile(out Label value, out Label caption, string captionText, Padding margin)
        {
            TableLayoutPanel tile = Grid(1, 2);
            tile.BackColor = SoftColor;
            tile.Margin = margin;
            Col(tile, SizeType.Percent, 100);
            Row(tile, SizeType.Percent, 62);
            Row(tile, SizeType.Percent, 38);

            value = MakeFillLabel("0", 20F, FontStyle.Bold, NavyColor, ContentAlignment.BottomCenter);
            value.BackColor = SoftColor;
            caption = MakeFillLabel(captionText, 9F, FontStyle.Regular, Color.Gray, ContentAlignment.TopCenter);
            caption.BackColor = SoftColor;
            caption.Padding = new Padding(0, 4, 0, 0);

            tile.Controls.Add(value, 0, 0);
            tile.Controls.Add(caption, 0, 1);
            return tile;
        }

        // =============================== Data -> UI ===============================

        private void LoadCustomersCombo()
        {
            cmbQueueCustomer.Items.Clear();
            foreach (Customer customer in bankSystem.Customers)
                cmbQueueCustomer.Items.Add(customer);
            cmbQueueCustomer.DisplayMember = "Name";
        }

        private void RefreshAll()
        {
            RefreshQueue();
            RefreshUndo();
            ShowHistory();
            RefreshReport();
        }

        private void RefreshQueue()
        {
            lstWaiting.Items.Clear();
            int position = 1;
            foreach (QueueTicket ticket in bankSystem.ServiceQueue)
            {
                lstWaiting.Items.Add(position + ".  " + ticket);
                position++;
            }
            lblWaitingHeader.Text = "Waiting customers (" + bankSystem.ServiceQueue.Count + ")";

            lstActivity.Items.Clear();
            foreach (string item in bankSystem.RecentActivity)
                lstActivity.Items.Add(item);
        }

        private void RefreshUndo()
        {
            lstUndo.Items.Clear();
            foreach (Transaction t in bankSystem.UndoStack)
                lstUndo.Items.Add(t.DisplayTransaction());
            btnUndo.Enabled = !bankSystem.UndoStack.IsEmpty;
            btnUndo.BackColor = btnUndo.Enabled ? RedColor : Color.Silver;
        }

        private void ShowHistory()
        {
            // the cursor may point at a node that was removed by an undo
            if (cursor != null && bankSystem.Transactions.Last == null)
                cursor = null;
            if (cursor == null)
                cursor = bankSystem.Transactions.Last;

            if (cursor == null)
            {
                lblHistoryPosition.Text = "No transactions yet.";
                lblHistId.Text = lblHistType.Text = lblHistAccount.Text = lblHistAmount.Text = lblHistDate.Text = "-";
                lblHistType.ForeColor = Color.Black;
                return;
            }

            int index = 1;
            DoublyNode<Transaction> node = bankSystem.Transactions.First;
            while (node != null && node != cursor)
            {
                node = node.Next;
                index++;
            }

            if (node == null)   // cursor was detached from the list
            {
                cursor = bankSystem.Transactions.Last;
                ShowHistory();
                return;
            }

            Transaction t = cursor.Data;
            lblHistoryPosition.Text = "Transaction " + index + " of " + bankSystem.Transactions.Count;
            lblHistId.Text = t.TransactionId.ToString();
            lblHistType.Text = t.Type.ToString();
            lblHistAccount.Text = t.Type == TransactionType.Transfer
                ? t.AccountId + "   ->   " + t.ToAccountId
                : t.AccountId.ToString();
            lblHistAmount.Text = t.Amount.ToString("N2");
            lblHistDate.Text = t.Date.ToString("yyyy-MM-dd   HH:mm:ss");

            // same colour coding as the Transactions screen
            if (t.Type == TransactionType.Deposit)
                lblHistType.ForeColor = GreenColor;
            else if (t.Type == TransactionType.Withdraw)
                lblHistType.ForeColor = Color.Red;
            else
                lblHistType.ForeColor = BlueColor;
        }

        private void RefreshReport()
        {
            lblStatCustomers.Text = bankSystem.CustomerCount.ToString();
            lblStatAccounts.Text = bankSystem.AccountCount.ToString();
            lblStatAccountsCaption.Text = "Accounts  (" +
                bankSystem.CountAccountsByStatus(AccountStatus.Active) + " active, " +
                bankSystem.CountAccountsByStatus(AccountStatus.Frozen) + " frozen)";
            lblStatBalance.Text = bankSystem.GetTotalBalance().ToString("N2");
            lblStatTransactions.Text = bankSystem.TransactionCount.ToString();
        }

        // =============================== Events ===============================

        private void btnIssueTicket_Click(object sender, EventArgs e)
        {
            if (cmbQueueCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            Customer customer = (Customer)cmbQueueCustomer.SelectedItem;
            TicketPriority priority = (TicketPriority)cmbQueuePriority.SelectedItem;
            QueueTicket ticket = bankSystem.IssueTicket(customer, priority);

            lblNowServing.ForeColor = NavyColor;
            lblNowServing.Text = "Ticket #" + ticket.TicketNumber + " issued to " + customer.Name + " [" + priority + "]";
            RefreshQueue();
            RefreshReport();
        }

        private void btnCallNext_Click(object sender, EventArgs e)
        {
            QueueTicket ticket;
            string counter;

            if (!bankSystem.CallNextCustomer(out ticket, out counter))
            {
                MessageBox.Show("The queue is empty.");
                return;
            }

            lblNowServing.ForeColor = NavyColor;
            lblNowServing.Text = "Now serving:  Ticket #" + ticket.TicketNumber + " - " + ticket.CustomerName + "   ->   " + counter;
            RefreshQueue();
            RefreshReport();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            string message;
            bankSystem.UndoLastTransaction(out message);
            lblUndoResult.Text = message;

            RefreshUndo();
            ShowHistory();
            RefreshReport();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtFindId.Text.Trim(), out id))
            {
                MessageBox.Show("Invalid account ID.");
                return;
            }

            Account account = bankSystem.FindAccountByIdRecursive(id);
            lblFindResult.Text = account == null ? "Account not found." : account.DisplayAccount();
        }
    }
}
