# BentaPH POS

Point of Sale Windows Forms application - UI design phase (design-only, zero backend/database dependencies).

## Project Structure
- **Solution:** `BentaPH.sln`
- **Project:** `BentaPH/BentaPH.csproj`
- **Target Framework:** `.NET 8.0-windows`
- **Forms:** `FrmLogin`, `FrmMain`, `FrmProducts`, `FrmCategories`, `FrmSales`, `FrmROP`, `FrmSalesReport`, `FrmPassword`

## Forms

| Form | Owner | Description |
|---|---|---|
| `FrmLogin` | Kurt / Lead | Authentication entry point |
| `FrmMain` | Kurt / Lead | MDI dashboard & navigation |
| `FrmProducts` | Member 1 | Product maintenance CRUD |
| `FrmCategories` | Member 1 | Category maintenance CRUD |
| `FrmSales` | Member 2 | POS interface with cart & checkout |
| `FrmROP` | Member 3 | Reorder Point stock report |
| `FrmSalesReport` | Member 3 | Sales transaction history |
| `FrmPassword` | Kurt / Lead | Change password |

## Build
```
dotnet build
```

## Branding
- Primary Green: `#2E7D32`
- Accent Orange: `#F57C00`
- Background: `#F8F9FA`

See `TEAM_WORKFLOW.md` for team workflow instructions.