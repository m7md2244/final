# BAMS - Data Structures Edition: what changed

**New folder `DataStructures/`** (all generic, hand-written, no System.Collections used):
`SinglyLinkedList`, `DoublyLinkedList`, `CircularLinkedList`, `LinkedStack`, `LinkedQueue`, `LinkedPriorityQueue`.

| Area | Before | Now |
|---|---|---|
| Customers, Accounts | fixed arrays (100) | SinglyLinkedList (no limit) |
| Transaction history | fixed array (200) | DoublyLinkedList |
| Undo last operation | - | LinkedStack |
| Teller queue (Normal / Priority / VIP) | - | LinkedPriorityQueue |
| Counter assignment | - | CircularLinkedList (round-robin) |
| Recent activity feed | - | LinkedQueue (max 8 items) |
| Reports / search | loops | recursion (sum, count, find) |

**New screen:** `Forms/ServiceDeskForm.cs` (sidebar button "Service Desk") with tabs: Teller Queue, Undo, History Browser, Reports.

**Bug fixes**
- `transacations.txt` (typo) vs `transactions.txt`: the file is renamed and the csproj updated.
- Accounts were always loaded as the base `Account`; Savings/Current subclasses (interest rate, overdraft limit) are now saved and restored.
- Missing empty-line check in account loading; corrupted lines are skipped instead of crashing.
- Number/date files now use the invariant culture (safe on any Windows regional setting).
- Fixed-size arrays could crash the program after 100 customers/accounts or 200 transactions.

**Edited existing files:** `Transaction.cs` (+ToAccountId), `BankSystem.cs`, `FileManager.cs`, `CustomerForm.cs`, `AccountForm.cs`, `TransactionForm.cs`, `TransferForm.cs`, `MainMenuForm.cs`, `BankAccountManagementSystem.csproj`.
**UI:** every screen now fits the main panel (no scroll bars, centred titles, stretched tables) through `Helpers/LayoutHelper.cs`; Service Desk labels were invisible (inherited white text) and are fixed. Validation added: negative opening balance and invalid phone are rejected.

Login: username `1`, password `1` (unchanged).
