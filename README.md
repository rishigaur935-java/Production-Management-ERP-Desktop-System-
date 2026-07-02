# LAN Production Management ERP Desktop System

A Windows desktop ERP application built with **C# WinForms** and **SQL Server LocalDB** for managing production-related workflows at LAN Engineering & Technologies. The project focuses on Mechanical BOM creation, material requisition slips, final requisition tracking, production reports, PDF/file saving, and email-based record sharing.

> This repository has been cleaned for GitHub. Real company email passwords, SMTP passwords, and other credentials must be stored outside the source code using environment variables.

## Project Overview

This application is designed to help a manufacturing/production team manage meter-production documentation from one desktop system. It includes modules for login, admin/dashboard navigation, Mechanical BOM, material requisition, final requisition totals, daily/monthly production reports, final saved files, and email sending.

## Main Features

### Authentication and Dashboard

- Login screen with username and password flow.
- Admin/dashboard forms for navigating to production modules.
- Separate WinForms screens for BOM, requisition, final files, reports, and registration/admin-related work.

### Mechanical BOM Module

- Create and manage mechanical BOM records.
- Work with project names and meter types.
- Add/search components.
- Save BOM data into SQL Server.
- Export/save BOM-related data for final file tracking.

### Material Requisition Slip

- Create requisition slips for selected projects.
- Enter kit quantity and calculate required material quantity.
- Save and update slip records.
- Maintain requisition line items.

### Material Requisition Final

- Track final required quantity, issued quantity, and balance.
- Update totals when requisition slips are edited.
- Avoid duplicate final totals for the same slip/component combination.

### Final File Management

- Store generated final documents/files.
- Search and view saved project documents.
- Open or delete selected saved files.

### Production Reports

- Daily production report form.
- Monthly production report forms.
- Export/report helper services included.

### Email Support

- Email sending support through SMTP.
- Credentials are loaded from environment variables, not hardcoded in source code.
- Attachments/documents can be sent through the mail workflow depending on the form implementation.

## Technology Stack

- **Language:** C#
- **UI Framework:** Windows Forms
- **Target Framework:** .NET Framework 4.7.2
- **Database:** SQL Server LocalDB / SQL Server
- **IDE:** Visual Studio 2022
- **Reports/Exports:** PDF/export helper services
- **Email:** SMTP with environment-variable based configuration

## Repository Structure

```text
.
├── lanloginpage.slnx
├── lanloginpage/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Assets/
│   ├── Properties/
│   ├── Form1.cs
│   ├── admindashboard.cs
│   ├── MechBOMForm.cs
│   ├── RequisitionSlipForm.cs
│   ├── frmRequisitionFinal.cs
│   ├── finalfile.cs
│   ├── daliyproduction.cs
│   ├── Monthlyproductionreport.cs
│   ├── monthlyproreport.cs
│   ├── EmailForm.cs
│   ├── Program.cs
│   └── lanloginpage.csproj
├── .env.example
├── .gitignore
├── SECURITY.md
└── README_GITHUB_PUSH.md
```

## Important Forms and Files

| File / Folder | Purpose |
|---|---|
| `Form1.cs` | Login form |
| `admindashboard.cs` / `dashbord.cs` | Dashboard/navigation forms |
| `MechBOMForm.cs` | Mechanical BOM screen |
| `RequisitionSlipForm.cs` | Material requisition slip screen |
| `frmRequisitionFinal.cs` | Final requisition total screen |
| `finalfile.cs` | Final saved file management screen |
| `daliyproduction.cs` | Daily production report screen |
| `Monthlyproductionreport.cs` / `monthlyproreport.cs` | Monthly production report screens |
| `EmailForm.cs` | Email sending form |
| `Models/` | Data models/classes |
| `Repositories/` | SQL Server data access layer |
| `Services/` | Business logic, database helpers, PDF/export/email helpers |
| `SecureAppConfig.cs` | Safe config reader for SMTP settings |

## Security Setup

Do not write real passwords directly in code.

This project uses environment variables for SMTP settings:

```bat
setx LAN_SMTP_EMAIL "your-sender-email@example.com"
setx LAN_SMTP_PASSWORD "your-app-password-here"
setx LAN_SMTP_HOST "smtp.gmail.com"
setx LAN_SMTP_PORT "587"
setx LAN_SMTP_ENABLE_SSL "true"
```

After running these commands, close and reopen Visual Studio so it can read the new environment variables.

## Database Setup

The project is configured for SQL Server LocalDB in the source code, mainly using a database named:

```text
LAN_ERP
```

Example connection style used in the project:

```text
Server=(localdb)\MSSQLLocalDB;Database=LAN_ERP;Trusted_Connection=True;
```

Before running the application, create the required SQL Server database and tables used by the forms, such as project, BOM, component, requisition, final requisition, and final file tables. If your local database name or SQL Server instance is different, update the connection string in the repository/helper classes.

## How to Run the Project

1. Clone or download this repository.
2. Open `lanloginpage.slnx` in Visual Studio 2022.
3. Restore NuGet packages if Visual Studio asks.
4. Create/configure the SQL Server database.
5. Set SMTP environment variables if you want to use email features.
6. Build the solution.
7. Run the project from Visual Studio.

## GitHub Safety Notes

The following files/folders should not be pushed:

```text
.vs/
bin/
obj/
packages/
.env
*.user
*.suo
```

These are already handled in `.gitignore`.

## Status

This is a desktop ERP project under active development. Some modules may require database table creation or connection-string adjustment before running on a new system.

## Author

Developed by **Rishi Gaur** as a production-management ERP desktop application project.
