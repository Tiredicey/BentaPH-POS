# BentaPH POS Team Workflow

## Quick Start (3 Steps)

### 1. Get the Latest Code
- Open **GitHub Desktop**
- Click **Fetch origin** (or **Pull**)

### 2. Work on Your Assigned Form
- Open **Visual Studio**
- Work **ONLY** on your assigned form (`FrmProducts`, `FrmCategories`, or `FrmSales`)
- Press **F5** to test the UI

### 3. Commit and Push
- Open **GitHub Desktop**
- Type a short summary in the summary box
- Click **Commit to main**
- Click **Push origin**

Done.

## Form Assignments (Zero Conflicts Policy)

In Visual Studio Windows Forms, each form consists of 3 files: `FrmXYZ.cs`, `FrmXYZ.Designer.cs`, `FrmXYZ.resx`. Follow this strict assignment:

| Team Member | Assigned Forms |
|---|---|
| **Member 1** | `FrmProducts` & `FrmCategories` |
| **Member 2** | `FrmSales` (POS interface) |
| **Member 3** | `FrmROP` & `FrmSalesReport` |
| **Kurt / Lead** | `FrmMain`, `FrmLogin`, `FrmPassword` |

**Because members never touch each other's form files, Git merge conflicts are mathematically eliminated.**

## Developer Notes

- **Build:** `dotnet build` or press **F5** in Visual Studio
- **UI Design:** All 8 forms are UI-only / design-only. Zero SQL connections, ADO.NET, or database logic in this phase.
- **Branding:** Logos use `#2E7D32` (Forest Green) and `#F57C00` (Orange). Wallpaper uses `#F8F9FA` neutral background.
- **Receipt Format:** Exported via F5 → Submit Transaction → writes `.txt` files to `Receipts/` folder.

## Form-Specific Instructions

- **FrmLogin:** Enter username/password, click Login → opens FrmMain
- **FrmMain:** MDI Dashboard with MenuStrip. Navigate to other forms via Maintenance/Transaction/Report/Settings menus
- **FrmProducts:** Add/update/delete products. Search catalog. CRUD operations.
- **FrmCategories:** Add/update/delete categories. Simple name-based CRUD.
- **FrmSales:** POS interface. Select products → add to cart → checkout with receipt.
- **FrmROP:** Reorder Point report. Shows items needing restock (highlighted in red/bold).
- **FrmSalesReport:** Sales transaction history log view.
- **FrmPassword:** Change password form. All fields required, minimum 6 chars, confirmation must match.

## Code Owner Rules

- **Kurt / Lead** owns `FrmMain`, `FrmLogin`, `FrmPassword`
- **Member 1** owns `FrmProducts`, `FrmCategories`
- **Member 2** owns `FrmSales`
- **Member 3** owns `FrmROP`, `FrmSalesReport`

If you need to edit another member's form, use **Visual Studio Live Share** (Kurt hosts), NOT direct Git edits.