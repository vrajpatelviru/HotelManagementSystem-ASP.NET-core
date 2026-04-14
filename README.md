# 🏨 Hotel Management System

## 📌 Project Description
This is a Hotel Management System developed using ASP.NET Core.  
It helps manage hotel operations like room booking, customer management, check-in/check-out, and billing.

## 🚀 Features
### 🔹 Admin Features
- Add and manage hotels
- Add and manage rooms and room units
- Create offline bookings (auto check-in)
- Manage customer details
- Handle billing and payments

### 🔹 User Features
- Search and book rooms online
- View booking details
- Booking status remains **"Booked"** until check-in at hotel

### 🔹 System Features
- Check-In / Check-Out management
- Billing system with record tracking
- Structured database design
- Clean and simple UI

## 🛠️ Technologies Used
- **Backend:** ASP.NET Core  
- **Language:** C#  
- **Database:** SQL Server / LocalDB  
- **Frontend:** HTML, CSS, JavaScript, Bootstrap 5  
- **ORM:** Entity Framework Core  


## 📦 Installation

📦 Required NuGet Packages
###
Install the following packages before running the project:
###
🔹 Core Packages  
-Microsoft.EntityFrameworkCore  
-Microsoft.EntityFrameworkCore.SqlServer  
-Microsoft.EntityFrameworkCore.Tools  
-BCrypt.Net-Next  
### 
```bash
🔹 1. Clone the Repository

git clone https://github.com/vrajpatelviru/HotelManagementSystem-ASP.NET-core.git

🔹 2. Open the Project
Open Visual Studio
Click Open a project or solution
Select the .sln file from the project folder

🔹 3. Configure Database
Open appsettings.json
Update the connection string:
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=HotelDB;Trusted_Connection=True;"
}

👉 Example:

Server=localhost\\SQLEXPRESS;Database=HotelDB;Trusted_Connection=True;


🔹 4. Apply Migrations

Open Package Manager Console and run:

Add-Migration InitialCreate
Update-Database

🔹 5. Build the Project
Go to Build → Build Solution
Ensure there are no errors

🔹 6. Run the Application
Press F5 or click Start
The application will open in your browser
```

## 👨‍💻 Created By  
Vraj Patel
