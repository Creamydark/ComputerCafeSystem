# Computer Cafe System

A **VB.NET Windows Forms** desktop application connected to **XAMPP (MySQL)** that demonstrates **Staff Login / Logout** and full **CRUD operations (Create, Read, Update, Delete)** for managing computer cafe stations.

---

## Features

- **Authentication (`frmLogin`)**
  - Verifies staff/admin credentials against the MySQL `users` table
  - **Show / Hide Password** toggle (`CheckBox`)
  - Clean session reset when logging out and returning from the dashboard
- **Computer Station & Customer Time Management (`frmMain`)**
  - **Base Hourly Pricing**: Selecting **Regular** auto-fills `20.00/hr` and **VIP** auto-fills `35.00/hr`
  - **Add Customer Time (`H:MM` & `+1 Hr`)**: Staff can type time as `H:MM` (e.g. `1:30`, `0:45`) or hours (e.g. `2`, `1.5`), or click **`+1 Hr`** to add 1 hour to a selected PC — live-calculating `Total Amount = (Minutes / 60) × Rate/Hr` (e.g., `1:30` at `20.00/hr` = `30.00`) and saving directly to MySQL
  - **Open Time (`Open Time`, `Consumed`, & `End / Bill`)**: Check **`Open Time`** to start an unlimited session recorded from `NOW()`; the table shows `Time = Open` alongside a dedicated **`Consumed`** (`H:MM`) column and live **`Total`**. Clicking **`+1 Hr`** on an Open Time PC adds 1 hour to consumed time for quick testing/adjustments, and **`End / Bill`** stops the clock, finalizes the amount due, and frees the PC
- **Admin Account Management (`frmUsers`)**
  - Accessible via **Manage Accounts** on `frmMain` when logged in as **Admin** (hidden for `Staff`)
  - Full CRUD for Staff accounts (`Add Staff`, `Update`, `Delete`, `Search`, `Refresh`) with a safeguard preventing deletion of the currently logged-in account
  - **Create**: Add new computer stations with PC Name, PC Type (`Regular` / `VIP`), Base Rate/Hr, Hours, Total Amount, Status, Customer Name, and Gaming Headset option
  - **Read & Search**: View all records (including Hours & Total) in a `DataGridView`, search by PC name/type/status/customer, or filter by **Available Only**
  - **Update**: Click any row in the table to load its details into the form and save edits to MySQL
  - **Delete**: Remove selected computer stations with confirmation prompt
  - **Session Activity Log**: Real-time `ListBox` log of login, add-time, and CRUD actions during the session
  - **Logout**: Clears the active user session and returns to `frmLogin`

---

## WinForms Controls Used

This project strictly uses only the following standard Windows Forms controls:

| Control | Purpose |
| :--- | :--- |
| `GroupBox` | Organizes sections (`Staff Login`, `Computer Station Details`, `PC Type`, `Computer Stations List`, `Session Activity Log`) |
| `Label` | Titles, field labels, and active user header |
| `TextBox` | Username, password, PC name, hourly rate, customer name, and search input |
| `RadioButton` | Selects PC Type (`Regular` or `VIP`) and auto-suggests default hourly rates |
| `ComboBox` | Selects PC Status (`Available`, `In Use`, `Maintenance`) |
| `CheckBox` | Show/Hide Password, Gaming Headset toggle (saved in DB), and `Available Only` filter |
| `Button` | Login, Exit, Add, Update, Delete, Clear, Search, Refresh, and Logout |
| `DataGridView` | Displays all MySQL `computers` records with click-to-select row loading |
| `ListBox` | Displays timestamped session activity logs |

---

## Tech Stack & Prerequisites

- **Language / UI**: VB.NET Windows Forms (`.NET Framework 4.7.2`)
- **IDE**: Visual Studio 2019 / 2022
- **Database**: XAMPP (MySQL / MariaDB + phpMyAdmin)
- **MySQL Driver**: `MySql.Data` (`8.4.0` via NuGet)

---

## Database Schema (`computer_cafe_db`)

Defined in [`database/computer_cafe_db.sql`](database/computer_cafe_db.sql):

1. **`users`**
   - `user_id` (`INT`, Primary Key, Auto Increment)
   - `username` (`VARCHAR(50)`, Unique)
   - `password` (`VARCHAR(50)`)
   - `role` (`VARCHAR(20)` — `Admin` / `Staff`)
2. **`computers`**
   - `pc_id` (`INT`, Primary Key, Auto Increment)
   - `pc_name` (`VARCHAR(50)`, Unique)
   - `pc_type` (`VARCHAR(20)` — `Regular` / `VIP`)
   - `hourly_rate` (`DECIMAL(10,2)` — Base price per hour: `20.00` Regular / `35.00` VIP)
   - `hours` (`VARCHAR(10)` — Customer time in `H:MM` format, e.g. `'1:30'`)
   - `is_open_time` (`TINYINT(1)` — `1` = Open Time active, `0` = Fixed Time)
   - `start_time` (`DATETIME` — Timestamp when Open Time started)
   - `total_amount` (`DECIMAL(10,2)` — Computed `(minutes / 60) * hourly_rate`)
   - `status` (`VARCHAR(20)` — `Available` / `In Use` / `Maintenance`)
   - `customer_name` (`VARCHAR(100)`)
   - `has_headset` (`TINYINT(1)` — `1` = Yes, `0` = No)

---

## Setup & How to Run

### 1. Import the MySQL Database (XAMPP)
1. Open **XAMPP Control Panel** and start **Apache** and **MySQL**.
2. Open **phpMyAdmin** at `http://localhost/phpmyadmin`.
3. Go to the **Import** tab, choose [`database/computer_cafe_db.sql`](database/computer_cafe_db.sql), and click **Import**.

*(Alternatively, run via command line:)*
```powershell
C:\xampp\mysql\bin\mysql.exe -u root < database\computer_cafe_db.sql
```

### 2. Configure Database Connection (Optional)
Default connection settings in [`ComputerCafeSystem/DatabaseModule.vb`](ComputerCafeSystem/DatabaseModule.vb):
```vb
Public ReadOnly ConnectionString As String = "server=localhost;port=3306;userid=root;password=;database=computer_cafe_db;"
```
Update `password=` if your local XAMPP MySQL `root` account has a password.

### 3. Open & Run in Visual Studio
1. Open [`ComputerCafeSystem.sln`](ComputerCafeSystem.sln) in **Visual Studio**.
2. Allow NuGet to restore `MySql.Data` if prompted.
3. Press **F5** (or **Start**) to build and run.

---

## Demo Login Accounts

| Role | Username | Password |
| :--- | :--- | :--- |
| Admin | `admin` | `admin123` |
| Staff | `staff` | `staff123` |

---

## Project Structure

```text
ComputerCafeSystem/
├── ComputerCafeSystem.sln
├── README.md
├── database/
│   └── computer_cafe_db.sql
└── ComputerCafeSystem/
    ├── App.config
    ├── ComputerCafeSystem.vbproj
    ├── DatabaseModule.vb
    ├── Program.vb
    ├── frmLogin.vb
    ├── frmLogin.Designer.vb
    ├── frmMain.vb
    ├── frmMain.Designer.vb
    ├── frmUsers.vb
    └── frmUsers.Designer.vb
```

---

## Note

This project is an educational demo built to illustrate basic WinForms CRUD operations and login/logout authentication with MySQL. For production applications, use parameterized SQL queries and hashed passwords.
