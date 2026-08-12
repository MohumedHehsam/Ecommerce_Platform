🛒 E-Commerce API

A scalable and modular E-Commerce RESTful API built to handle the core functionalities of an online shopping platform.

The API provides endpoints for managing Accounts, Products, Categories, Baskets, and Orders, with a clean architecture designed to be easy to maintain and extend.

🚀 Features
🔐 Account & User Management
📦 Product Management
👤 Account Management & Security
🗂️ Category Management
🛒 Shopping Basket Management
📋 Order Management
📖 Swagger / OpenAPI Documentation

---

Endpoints : 
![Ecommerce Imgae](Images/EcommerceEndpoints.PNG)

---

🗄️ Database Schema
![Ecommerce Schema](Images/EcommerceSchema.PNG)

The application uses a relational database to manage users, products, categories, baskets, orders, and their relationships.

Database Diagram

The database contains the main entities required for the E-Commerce workflow, including:

Users / Accounts
Products
Categories
Baskets
Basket Items
Orders
Order Items
Addresses
Entity relationships
🔄 E-Commerce Workflow

The API supports the typical E-Commerce workflow:

User Registration / Login
          ↓
     Browse Products
          ↓
     Select Products
          ↓
     Add to Basket
          ↓
     Review Basket
          ↓
     Create Order
          ↓
   Order Confirmation

🏗️ Project Structure

⚙️ Getting Started
1. Clone the Repository
git clone https://github.com/MohumedHehsam/Ecommerce_Platform
 
2. Configure the Database

Update the connection string in appsettings.json:

{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}

3. Apply Database Migrations
dotnet ef database update

4. Run the Application
dotnet run

🔐 Authentication

Some API endpoints require authentication.

The API uses JWT Bearer Authentication to protect secured resources.

After obtaining a valid access token, include it in the request header:

👨‍💻 Author

GitHub: @MohumedHehsam

If you find this project useful, consider giving it a ⭐ on GitHub!