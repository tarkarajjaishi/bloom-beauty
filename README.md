# Bloom Beauty - E-Commerce Web Application

**Developer:** Nikita Shrestha  
**Module:** CT081-3-3-MWM (Mobile Web & Multimedia)  
**Institution:** Asia Pacific University of Technology and Innovation  
**Year:** 2025

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Login Credentials](#login-credentials)
3. [Prerequisites](#prerequisites)
4. [Setup & Installation](#setup--installation)
5. [Database Setup & Connection](#database-setup--connection)
6. [Running the Application](#running-the-application)
7. [Project Structure](#project-structure)
8. [Website Pages](#website-pages)
9. [User Controls (.ascx)](#user-controls-ascx)
10. [Database Schema](#database-schema)
11. [Technologies Used](#technologies-used)
12. [Key Features](#key-features)
13. [Email Notification Configuration](#email-notification-configuration)
14. [Security Features](#security-features)
15. [Assignment Requirements Mapping](#assignment-requirements-mapping)
16. [Troubleshooting](#troubleshooting)

---

## Project Overview

Bloom Beauty is a fully functional e-commerce web application built using **ASP.NET Web Forms** (.NET Framework 4.8). It is an online beauty products store that allows customers to browse products by category, add items to cart, place orders, leave reviews, and track deliveries. Administrators can manage products, categories, orders, and users through a dedicated admin panel.

The application uses **SQL Server LocalDB** with `AttachDbFilename` for database storage in the `App_Data` folder, **Forms Authentication** for user login, and **Bootstrap 4** for responsive mobile-friendly design.

---

## Login Credentials

| Role          | Username  | Password     |
|---------------|-----------|--------------|
| Administrator | `admin`   | `Admin123!`  |
| Manager       | `manager` | `Manager123!`|

> Regular users can self-register via the **Register** page.

### Role Permissions

| Role    | Access Level                                                                 |
|---------|-----------------------------------------------------------------------------|
| Admin   | Full access - Admin dashboard, manage products, categories, orders, users   |
| Manager | Same as Admin - full admin panel access                                      |
| User    | Browse products, add to cart, place orders, leave reviews, manage profile    |
| Guest   | Browse products and categories, submit feedback, register/login             |

---

## Prerequisites

Before running the application, ensure you have the following installed:

- **Visual Studio 2019 or later** (2022 recommended)
  - ASP.NET and web development workload must be installed
- **SQL Server Express LocalDB** (included with Visual Studio)
- **.NET Framework 4.8** (included with Visual Studio 2019+)
- **IIS Express** (included with Visual Studio)

---

## Setup & Installation

### Step 1: Clone or Download the Project

```bash
git clone https://github.com/tarkarajjaishi/bloom-beauty.git
```

Or download and extract the ZIP file.

### Step 2: Open in Visual Studio

1. Navigate to the `Final Beauty` folder
2. Double-click **`BloomBeauty.sln`** to open in Visual Studio
3. Wait for Visual Studio to load the project and restore any dependencies

### Step 3: Build the Project

1. In Visual Studio, go to **Build > Build Solution** (or press `Ctrl+Shift+B`)
2. Ensure the build succeeds with no errors

### Step 4: Run the Application

1. Press **F5** (Debug) or **Ctrl+F5** (Run without Debug)
2. The application will open in your default web browser
3. On first run, the database is **automatically created** in the `App_Data` folder
4. Sample data (admin user, categories, 12 products) is **automatically seeded**

> **No manual database setup is required.** The `DatabaseInit.cs` class handles everything automatically on first run.

---

## Database Setup & Connection

### How It Works (Automatic Setup)

The database is created **automatically** on first run. No manual SQL scripts needed. Here's what happens:

1. `Global.asax.cs` calls `DatabaseInit.Initialize()` on `Application_Start`
2. `DatabaseInit.cs` checks if `App_Data/BloomBeauty.mdf` exists
3. If not, it creates the database, all 8 tables, and seeds sample data
4. `MigrateDatabase()` runs next to apply any schema updates to existing databases

### Default Connection String (Web.config)

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=(localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|BloomBeauty.mdf;Database=BloomBeautyFinal;Trusted_Connection=True;MultipleActiveResultSets=true"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Connection String Breakdown:**

| Part | Value | Meaning |
|------|-------|---------|
| `Server` | `(localdb)\MSSQLLocalDB` | SQL Server LocalDB instance (installed with Visual Studio) |
| `AttachDbFilename` | `\|DataDirectory\|BloomBeauty.mdf` | Database file path (`|DataDirectory|` = `App_Data` folder) |
| `Database` | `BloomBeautyFinal` | Logical database name |
| `Trusted_Connection` | `True` | Uses Windows Authentication (no username/password needed) |
| `MultipleActiveResultSets` | `true` | Allows multiple open DataReaders on one connection |

### Step-by-Step: Clone and Run with Database

#### Step 1: Verify LocalDB is Installed

Open **Command Prompt** or **PowerShell** and run:

```bash
sqllocaldb info
```

You should see `MSSQLLocalDB` in the list. If not, install it:

```bash
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

> LocalDB is automatically installed with Visual Studio 2019/2022 (ASP.NET workload).

#### Step 2: Clone the Project

```bash
git clone https://github.com/tarkarajjaishi/bloom-beauty.git
cd bloom-beauty
```

#### Step 3: Open and Run in Visual Studio

1. Open **`BloomBeauty.sln`** in Visual Studio
2. Press **Ctrl+Shift+B** to build
3. Press **F5** to run
4. On first run, the database is created automatically in `App_Data/`

#### Step 4: Verify Database Created

After running the app once, check the `App_Data` folder. You should see:

```
App_Data/
  BloomBeauty.mdf        (database file)
  BloomBeauty_log.ldf    (log file)
```

### Connect to Database Using SQL Server Management Studio (SSMS)

1. Open **SQL Server Management Studio (SSMS)**
2. In the Connect dialog:
   - **Server type:** Database Engine
   - **Server name:** `(localdb)\MSSQLLocalDB`
   - **Authentication:** Windows Authentication
3. Click **Connect**
4. Expand **Databases** > **BloomBeautyFinal**
5. Expand **Tables** to see all 8 tables (Users, Categories, Products, etc.)
6. Right-click any table > **Select Top 1000 Rows** to view data

### Connect to Database Using Visual Studio Server Explorer

1. In Visual Studio, go to **View > Server Explorer**
2. Right-click **Data Connections** > **Add Connection**
3. Set:
   - **Data source:** Microsoft SQL Server (SqlClient)
   - **Server name:** `(localdb)\MSSQLLocalDB`
   - **Authentication:** Windows Authentication
   - **Database:** `BloomBeautyFinal`
4. Click **Test Connection** to verify, then **OK**
5. Expand the connection to browse tables and data

### Connect via Command Line (sqlcmd)

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -d BloomBeautyFinal -Q "SELECT * FROM Users"
```

### Using a Different SQL Server (Optional)

If you want to use a full SQL Server instance instead of LocalDB, update the connection string in `Web.config`:

**For SQL Server with Windows Authentication:**

```xml
<add name="DefaultConnection"
     connectionString="Server=YOUR_SERVER_NAME;Database=BloomBeautyFinal;Trusted_Connection=True;MultipleActiveResultSets=true"
     providerName="System.Data.SqlClient" />
```

**For SQL Server with SQL Authentication:**

```xml
<add name="DefaultConnection"
     connectionString="Server=YOUR_SERVER_NAME;Database=BloomBeautyFinal;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=true"
     providerName="System.Data.SqlClient" />
```

> **Important:** When using a full SQL Server (not LocalDB), remove the `AttachDbFilename` part. The database will be created inside SQL Server directly, not as an `.mdf` file.

### Reset Database (Start Fresh)

If you want to reset all data and start fresh:

1. Stop the application
2. Delete `App_Data/BloomBeauty.mdf` and `App_Data/BloomBeauty_log.ldf`
3. Detach the database from LocalDB (if needed):
   ```bash
   sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF EXISTS(SELECT * FROM sys.databases WHERE name='BloomBeautyFinal') ALTER DATABASE BloomBeautyFinal SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE BloomBeautyFinal;"
   ```
4. Run the application again - a fresh database with seed data will be created

---

## Running the Application

### Using Visual Studio (Recommended)

1. Open `BloomBeauty.sln` in Visual Studio
2. Press **F5** to start with debugging, or **Ctrl+F5** to start without debugging
3. IIS Express will start and open the application in your browser

### Using IIS Express from Command Line

```bash
"C:\Program Files\IIS Express\iisexpress.exe" /path:"D:\bloom beauty\Final Beauty" /port:5050
```

Then open `http://localhost:5050` in your browser.

### Using MSBuild (Build Only)

```bash
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" BloomBeauty.csproj /p:Configuration=Debug /t:Build
```

---

## Project Structure

```
Final Beauty/
|
|-- App_Code/                      # Shared application code
|   |-- DatabaseInit.cs            # Auto-creates database & seeds data on first run
|   |-- DbHelper.cs                # ADO.NET database helper (parameterized queries)
|   |-- PasswordHelper.cs          # PBKDF2 password hashing & verification
|
|-- App_Data/                      # Database files (auto-generated)
|   |-- BloomBeauty.mdf            # SQL Server LocalDB database file
|   |-- BloomBeauty_log.ldf        # Database log file
|
|-- Admin/                         # Admin-only pages (role-restricted)
|   |-- Dashboard.aspx             # Admin dashboard with statistics
|   |-- ManageProducts.aspx        # Product CRUD with GridView
|   |-- AddProduct.aspx            # Add new product form
|   |-- ManageCategories.aspx      # Category CRUD with GridView
|   |-- AddCategory.aspx           # Add new category form
|   |-- ManageOrders.aspx          # Order status management with GridView
|   |-- ManageUsers.aspx           # User & role management with GridView
|
|-- Controls/                      # Reusable User Controls (.ascx)
|   |-- HeaderBanner.ascx          # Configurable page header banner
|   |-- FooterInfo.ascx            # Footer info bar (delivery, returns, etc.)
|   |-- ProductCard.ascx           # Reusable product card component
|
|-- Content/                       # Static CSS files
|-- Images/                        # Static image assets
|   |-- esewa-logo.svg             # eSewa digital wallet logo
|   |-- cod-icon.svg               # Cash on Delivery icon
|
|-- Site.Master                    # Master Page (shared layout, navbar, footer)
|-- Site.Master.cs                 # Master Page code-behind
|-- Web.config                     # Application configuration file
|-- Global.asax                    # Application lifecycle events
|-- Global.asax.cs                 # Database init & authentication handler
|-- BloomBeauty.csproj             # MSBuild project file
|-- BloomBeauty.sln                # Visual Studio solution file
|-- ReadMe.html                    # HTML readme (assignment requirement)
|-- README.md                      # This file
|
|-- Default.aspx                   # Home page
|-- Products.aspx                  # Product catalog (all products)
|-- ProductDetails.aspx            # Single product detail + reviews
|-- Categories.aspx                # All categories listing
|-- CategoryProducts.aspx          # Products filtered by category
|-- Login.aspx                     # User login page
|-- Register.aspx                  # User registration page
|-- Cart.aspx                      # Shopping cart (members only)
|-- Checkout.aspx                  # Order checkout (members only)
|-- Orders.aspx                    # Order history (members only)
|-- OrderDetails.aspx              # Order details & tracking (members only)
|-- Profile.aspx                   # User profile management (members only)
|-- Feedback.aspx                  # Contact/feedback form (public)
|-- Error.aspx                     # Custom error page
```

---

## Website Pages

### Public Pages (No Login Required)

| Page                  | Description                                                      |
|-----------------------|------------------------------------------------------------------|
| `Default.aspx`        | Home page with featured categories, hero banner, quick links     |
| `Products.aspx`       | Full product catalog displayed using **Repeater** control        |
| `ProductDetails.aspx` | Product detail page with image, description, price, and customer reviews using **Repeater** |
| `Categories.aspx`     | All categories displayed in responsive grid using **Repeater**   |
| `CategoryProducts.aspx` | Products filtered by selected category                        |
| `Feedback.aspx`       | Feedback/contact form with validation controls                   |
| `Login.aspx`          | User login with Forms Authentication                             |
| `Register.aspx`       | New user registration with validation                            |
| `ReadMe.html`         | Static HTML readme page with setup instructions                  |

### Member Pages (Login Required)

| Page                  | Description                                                      |
|-----------------------|------------------------------------------------------------------|
| `Cart.aspx`           | Shopping cart with quantity update/remove using **GridView**      |
| `Checkout.aspx`       | Order placement with eSewa/COD payment, shipping address, email  |
| `Orders.aspx`         | Order history list using **GridView**                            |
| `OrderDetails.aspx`   | Detailed order view with items using **Repeater**, delivery tracking |
| `Profile.aspx`        | View and update user profile information                         |

### Admin Pages (Admin/Manager Role Required)

| Page                         | Description                                              |
|------------------------------|----------------------------------------------------------|
| `Admin/Dashboard.aspx`       | Dashboard with total users, products, orders, revenue    |
| `Admin/ManageProducts.aspx`  | View, edit, delete products using **GridView**           |
| `Admin/AddProduct.aspx`      | Add new product with validation controls                 |
| `Admin/ManageCategories.aspx`| View, edit, delete categories using **GridView**         |
| `Admin/AddCategory.aspx`     | Add new category with validation                         |
| `Admin/ManageOrders.aspx`    | Update order status, sends email notification to customer|
| `Admin/ManageUsers.aspx`     | View users, change roles, soft-delete using **GridView** |

---

## User Controls (.ascx)

| Control                      | Description                                              | Properties           |
|------------------------------|----------------------------------------------------------|----------------------|
| `Controls/HeaderBanner.ascx` | Reusable page header with purple gradient background     | `Title`, `Subtitle`  |
| `Controls/FooterInfo.ascx`   | Info bar showing Free Delivery, Easy Returns, Secure Payment, 24/7 Support | None |
| `Controls/ProductCard.ascx`  | Product card with image, name, price, "View Details" link | Data-bound           |

---

## Database Schema

The database is **SQL Server LocalDB** stored as `BloomBeauty.mdf` in the `App_Data` folder. It contains 8 tables:

### Tables

| Table        | Description                                    | Key Columns                                    |
|--------------|------------------------------------------------|------------------------------------------------|
| `Users`      | All registered users                           | Id, Username, Email, PasswordHash, FullName, Phone, Address, Role, IsDeleted |
| `Categories` | Product categories                             | Id, Name, Description, ImageUrl, IsDeleted     |
| `Products`   | Product catalog                                | Id, Name, Description, Price, ImageUrl, CategoryId, IsDeleted |
| `CartItems`  | Shopping cart items (per user)                  | Id, UserId, ProductId, Quantity, AddedDate     |
| `Orders`     | Customer orders                                | Id, UserId, TotalAmount, Status, ShippingAddress, PaymentMethod, PaymentStatus, CreatedDate |
| `OrderItems` | Individual items within an order               | Id, OrderId, ProductId, ProductName, Price, Quantity |
| `Reviews`    | Product reviews and ratings                    | Id, ProductId, UserId, Rating (1-5), Comment, CreatedDate |
| `Feedback`   | Contact form submissions                       | Id, Name, Email, Subject, Message, CreatedDate |

### Relationships

```
Users (1) ----< CartItems (many)
Users (1) ----< Orders (many)
Users (1) ----< Reviews (many)
Categories (1) ----< Products (many)
Products (1) ----< CartItems (many)
Products (1) ----< OrderItems (many)
Products (1) ----< Reviews (many)
Orders (1) ----< OrderItems (many)
```

### Order Status Flow

```
Pending --> Confirmed --> Shipped --> Delivered
                |
                +--> Cancelled
```

### Seed Data (Auto-Generated on First Run)

- **2 Admin/Manager accounts** (see credentials above)
- **6 Categories:** Skincare, Haircare, Makeup, Body Care, Nail Care, Fragrance
- **12 Products** across all categories with prices in Rs. (Nepalese Rupees)

---

## Technologies Used

| Technology                    | Purpose                                         |
|-------------------------------|------------------------------------------------|
| ASP.NET Web Forms (.aspx)     | Server-side web framework                       |
| .NET Framework 4.8            | Runtime platform                                |
| C#                            | Programming language (code-behind)              |
| SQL Server LocalDB            | Database with AttachDbFilename in App_Data       |
| ADO.NET                       | Database connectivity (SqlConnection, SqlCommand)|
| Master Pages (.master)        | Consistent page layout across all pages          |
| User Controls (.ascx)         | Reusable UI components                           |
| GridView                      | Data display for cart, orders, admin tables       |
| Repeater                      | Data display for products, categories, reviews    |
| Validation Controls           | RequiredFieldValidator, RegularExpressionValidator, CompareValidator, RangeValidator |
| Forms Authentication          | User login/logout with FormsAuthenticationTicket |
| Role-Based Authorization      | Web.config location-based access control         |
| System.Net.Mail               | Email notifications (order confirmation, status) |
| HTML5 / CSS3                  | Markup and styling                               |
| Bootstrap 4.4.1               | Responsive mobile-first CSS framework            |
| jQuery 3.4.1                  | JavaScript library                               |
| Font Awesome 4.7              | Icon library                                     |
| PBKDF2 (Rfc2898DeriveBytes)  | Secure password hashing                          |
| IIS Express                   | Development web server                           |

---

## Key Features

### Customer Features
- Browse products by category with responsive grid layout
- View product details with images and descriptions
- Add products to shopping cart
- Update quantities or remove items from cart
- Place orders with shipping address
- View order history and delivery status tracking
- Leave product reviews and ratings (1-5 stars)
- Manage personal profile (name, email, phone, address)
- Receive email notifications on order confirmation and status updates

### Admin Features
- Dashboard with key statistics (total users, products, orders, revenue)
- Full CRUD for products (add, edit, delete with soft-delete)
- Full CRUD for categories (add, edit, delete with soft-delete)
- Order management - update status (Pending, Confirmed, Shipped, Delivered, Cancelled)
- User management - view all users, change roles, deactivate accounts
- Email notification sent to customer when order status changes

### General Features
- Mobile-responsive design (works on all screen sizes)
- Feedback/contact form for visitors
- Static ReadMe.html page with setup instructions
- Auto-database creation and seed data on first run
- Secure password storage using PBKDF2 hashing
- SQL injection prevention with parameterized queries
- Cross-browser compatible

---

## Email Notification Configuration

The application sends email notifications for:
1. **Order Confirmation** - When a customer places a new order
2. **Order Status Update** - When admin updates order status (Confirmed, Shipped, Delivered, Cancelled)

### SMTP Settings (Web.config)

```xml
<appSettings>
    <add key="SmtpHost" value="smtp.gmail.com" />
    <add key="SmtpPort" value="587" />
    <add key="SmtpUser" value="" />
    <add key="SmtpPass" value="" />
    <add key="FromEmail" value="noreply@bloombeauty.com" />
</appSettings>
```

### To Enable Email Sending

1. Open `Web.config`
2. Set `SmtpUser` to your Gmail address (e.g., `yourname@gmail.com`)
3. Set `SmtpPass` to your Gmail App Password (not your regular password)
4. Set `FromEmail` to your Gmail address

> **Note:** For Gmail, you need to generate an [App Password](https://myaccount.google.com/apppasswords) since regular passwords don't work with SMTP. Email sending is non-critical - if SMTP is not configured, orders still process normally without sending emails.

---

## Security Features

| Feature                      | Implementation                                            |
|------------------------------|----------------------------------------------------------|
| Password Hashing             | PBKDF2 with Rfc2898DeriveBytes (10,000 iterations, 16-byte salt) |
| SQL Injection Prevention     | All queries use parameterized SqlParameter objects        |
| Authentication               | ASP.NET Forms Authentication with encrypted tickets       |
| Authorization                | Role-based via web.config `<location>` elements           |
| Session Security             | FormsAuthenticationTicket with role stored in UserData    |
| Input Validation             | Server-side ASP.NET Validation Controls on all forms      |
| Soft Delete                  | Users, Products, Categories use IsDeleted flag (not permanent delete) |
| Transaction Safety           | Order placement uses SqlTransaction for atomicity         |

---

## Assignment Requirements Mapping

| # | Requirement                                      | Implementation                                    | Status |
|---|--------------------------------------------------|---------------------------------------------------|--------|
| 1 | Master Page for consistent layout                | `Site.Master` with navbar, footer, ContentPlaceHolders | Done |
| 2 | User Controls (.ascx)                            | HeaderBanner, FooterInfo, ProductCard in `/Controls/` | Done |
| 3a| Product catalog with Repeater/DataList/GridView  | `Products.aspx` using Repeater control            | Done   |
| 3b| Product details with reviews                     | `ProductDetails.aspx` with Repeater for reviews   | Done   |
| 4a| Shopping cart with GridView                       | `Cart.aspx` with GridView (update qty, remove)    | Done   |
| 4b| Checkout and order placement                     | `Checkout.aspx` with transaction-based order creation | Done |
| 5a| Email/notification on order events                | System.Net.Mail in Checkout.aspx.cs and ManageOrders.aspx.cs | Done |
| 5b| Order history and tracking                        | `Orders.aspx` (GridView) and `OrderDetails.aspx` (Repeater) | Done |
| 6 | Web.config for connection string & settings       | Connection string, Forms Auth, SMTP settings in Web.config | Done |
| 7 | Forms Authentication                              | Login.aspx with FormsAuthenticationTicket         | Done   |
| 8 | Role-based authorization                          | web.config location elements (Admin, User, Guest) | Done   |
| 9 | Registration with validation                      | Register.aspx with RequiredField, RegularExpression, Compare validators | Done |
| 10| Login with validation                             | Login.aspx with RequiredFieldValidator            | Done   |
| 11| User profile management                           | Profile.aspx (view & edit name, email, phone, address, password) | Done |
| 12| Admin dashboard                                   | Admin/Dashboard.aspx with statistics cards        | Done   |
| 13| Admin product management                          | Admin/ManageProducts.aspx (GridView) + AddProduct.aspx | Done |
| 14| Admin order management                            | Admin/ManageOrders.aspx with status updates (GridView) | Done |
| 15| Feedback/contact form                             | Feedback.aspx with validation controls            | Done   |
| 16| Responsive mobile design                          | Bootstrap 4.4.1 responsive grid and components    | Done   |
| 17| Database with proper schema                       | 8 tables with relationships, constraints, FKs     | Done   |
| 18| ReadMe file                                       | ReadMe.html (static) + README.md (this file)      | Done   |

---

## Troubleshooting

### Database Not Creating

- Ensure SQL Server LocalDB is installed: run `sqllocaldb info` in Command Prompt
- If LocalDB instance doesn't exist: `sqllocaldb create MSSQLLocalDB`
- Delete any existing `App_Data/BloomBeauty.mdf` and restart the application

### Build Errors

- Ensure .NET Framework 4.8 Targeting Pack is installed
- In Visual Studio: Tools > Get Tools and Features > Individual Components > .NET Framework 4.8 Targeting Pack
- Ensure ASP.NET and web development workload is installed

### "Cannot Attach Database" Error

- Another instance may be using the same database name
- Run: `sqllocaldb stop MSSQLLocalDB` then `sqllocaldb delete MSSQLLocalDB` then `sqllocaldb create MSSQLLocalDB`
- Delete `App_Data/BloomBeauty.mdf` and `BloomBeauty_log.ldf`, then restart

### Pages Return 403/401

- Ensure you are logged in with the correct role
- Admin pages require Admin or Manager role
- Cart, Checkout, Orders, Profile require any authenticated user

### Email Not Sending

- SMTP credentials must be configured in Web.config (SmtpUser, SmtpPass)
- For Gmail, use an App Password, not your regular password
- Email is non-critical - orders work without email configuration

---

## Currency

All prices are displayed in **Rs.** (Nepalese Rupees).

---

## License

This project is developed as an academic assignment for Asia Pacific University of Technology and Innovation (APU).
