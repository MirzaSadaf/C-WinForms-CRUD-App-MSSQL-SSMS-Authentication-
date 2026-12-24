StockBook | OOP2 final lab

On this computer
StockBookLab is already installed on the default SQL Server instance.
Open StockBook.sln in Visual Studio, then press F5. The first sign-in
requires an account. Click Sign up, choose a username (3-30 characters)
and enter the same password twice (8-128 characters). Use a lab-only
password. Sign in with that account. Password hashing takes a few seconds.

On a different computer
1. Install Visual Studio with .NET desktop development and the .NET
   Framework 4.8 targeting pack. Use SQL Server and SSMS.
2. In SSMS, connect with Windows Authentication. Run database_setup.sql
   as a user allowed to create the database. It creates StockBookLab and
   seeds five products on first creation. Running it again preserves data.
3. App.config uses Server=. for the local default instance. If you use
   SQL Express, change it to Server=.\SQLEXPRESS or the instance you used
   in SSMS. Your Windows account needs access to both tables.
4. Open StockBook.sln and press F5. No external packages are needed.

Demonstration
Add Wireless Mouse, Electronics, 500, 12. Select its row, change the
price to 475 and quantity to 16, and click Update. Search for Electronics
and click Show all to reset. Select the mouse, click Delete and choose
No to cancel. Repeat and choose Yes. Click Log out to return to sign-in.
Clear fields leaves edit mode. All accounts use the same product list.

Source guide
Program.cs starts the application. Login.cs handles both account screens.
Products.cs handles the grid and buttons. DataAccess.cs contains SQL and
password hashing. Views.cs creates shared controls. Layout is defined in
C# code. Open the files with View Code (F7) to customize them.

