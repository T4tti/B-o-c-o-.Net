# QuanLyBanSach

Windows Forms desktop application for bookstore management, built with C#, .NET Framework 4.7.2, LINQ to SQL, and Microsoft SQL Server.

## Features

Authentication (`frmLogin`, `frmForgotPassword`)
- Sign in with role-based routing (`LOAITK = 0` opens the Admin workspace, `LOAITK = 1` opens the Staff workspace).
- Toggle password visibility and press `Esc` to close the login window.
- Reset an account password by matching its registered email address.

Administrator workspace (`frmAdmin`)
- Browse the book catalog (`QLSach.cs`), search by title, author, or publisher, and filter by category.
- Add, edit, delete, and search employee profiles (`frmQLNV.cs`), with numeric input validation on phone and citizen ID fields.
- Register new Admin or Staff accounts (`frmRegister.cs`) with duplicate username checks.

Staff workspace (`frmNhanVien`)
- Add, update, and delete books (`frmQLBSach.cs`) validated against existing book categories.
- View invoices and line items (`QLHDon.cs`) and search by invoice ID, customer name, or book title.

## Tech stack

- Language and UI: C#, Windows Forms (.NET Framework 4.7.2)
- Data access: LINQ to SQL (`System.Data.Linq`, `QLBS.dbml`)
- Database: Microsoft SQL Server (`QLCUAHANGSACH`)
- IDE and packaging: Visual Studio 2022, Microsoft Visual Studio Installer Projects (`Setup/Setup.vdproj`)

## Project structure

```text
QuanLyBanSach/
├── Img/                        # Application icons and UI image assets
├── QLBanSach/                  # Windows Forms project and solution
│   ├── Properties/             # Assembly metadata, resources, and settings
│   ├── Resources/              # Embedded form images
│   ├── App.config              # Designer connection string and runtime target
│   ├── LINQConnection.cs       # Runtime LINQ to SQL DataContext connection
│   ├── Program.cs              # Application entry point (starts frmLogin)
│   ├── QLBS.dbml               # LINQ to SQL mapping for QLCUAHANGSACH
│   ├── QLBanSach.csproj        # C# project file
│   ├── QLBanSach.sln           # Visual Studio solution (QLBanSach + Setup)
│   ├── frmLogin.cs             # Login form
│   ├── frmForgotPassword.cs    # Password reset form
│   ├── frmRegister.cs          # Account registration form
│   ├── frmAdmin.cs             # MDI container for administrators
│   ├── frmNhanVien.cs          # MDI container for staff
│   ├── QLSach.cs               # Book search and category filter form
│   ├── frmQLBSach.cs           # Book CRUD form
│   ├── frmQLNV.cs              # Employee CRUD and search form
│   └── QLHDon.cs               # Invoice lookup and search form
├── Setup/                      # MSI installer project and Release build output
├── Bao_Cao(dotNet).docx        # Project report (Vietnamese)
└── QLBanSach.sql               # SQL Server schema, seed data, and procedures
```

## Database schema

`QLBanSach.sql` creates the `QLCUAHANGSACH` database with six tables and CRUD stored procedures:

| Table | Primary key | Purpose |
| :--- | :--- | :--- |
| `LOAISACH` | `MALOAI` | Book categories (7 seeded genres) |
| `SACH` | `MASACH` | Books linked to `LOAISACH` (`MALOAI`) |
| `TAIKHOAN` | `MATK` | User accounts (`LOAITK`: `0` = Admin, `1` = Staff) |
| `NHANVIEN` | `ID` | Employee details linked to `TAIKHOAN` (`MATK`) |
| `HOADON` | `MAHD` | Customer invoices |
| `CHITIETHOADON` | `MAHD` | Invoice line items linked to `HOADON` and `SACH` |

## Getting started

### Prerequisites

- Windows with .NET Framework 4.7.2 Developer Pack
- Visual Studio 2019 or 2022 (install the Microsoft Visual Studio Installer Projects extension if you want to load or rebuild `Setup/Setup.vdproj`)
- Microsoft SQL Server and SQL Server Management Studio (SSMS)

### Setup

1. Clone the repository:
   ```powershell
   git clone https://github.com/T4tti/QuanLyBanSach.git
   cd QuanLyBanSach
   ```

2. Create the database:
   Open `QLBanSach.sql` in SSMS and execute it to create `QLCUAHANGSACH`, tables, stored procedures, and seed records.
   Note: `QLBanSach.sql` clears `NHANVIEN` before inserting `TAIKHOAN`. Run the `INSERT INTO NHANVIEN` block (lines 104-110) once more after `TAIKHOAN` is populated if you want the sample employee rows.

3. Configure the database connection:
   Update the SQL Server instance name and credentials in both files to match your local setup:
   - `QLBanSach/LINQConnection.cs` (`strConn`, used at runtime by all forms)
   - `QLBanSach/App.config` (`QLCUAHANGSACHConnectionString`, used by the LINQ to SQL designer)

4. Run the application:
   Open `QLBanSach/QLBanSach.sln` in Visual Studio, set `QLBanSach` as the startup project, and press `F5`.

## Default accounts

Seeded in `QLBanSach.sql` for local testing:

| Role | Username | Password | Email |
| :--- | :--- | :--- | :--- |
| Admin (`0`) | `admin1` | `admin1@A` | `admin1@gmail.com` |
| Admin (`0`) | `admin2` | `admin2@A` | `admin2@gmail.com` |
| Staff (`1`) | `user1` | `user1@A` | `anvn@gmail.com` |
| Staff (`1`) | `user2` | `user2@A` | `hanltn@gmail.com` |
