# ECommerce – ASP.NET Core E-Commerce Application

An e-commerce web application developed with **C# and ASP.NET Core**. The project includes user authentication, product and category management, shopping cart operations, profile management, and an administration panel.

## Technologies

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- Microsoft SQL Server
- HTML, CSS, JavaScript
- Bootstrap

## Features

### User Management
- User registration and login
- Forgot password functionality
- Email-based password reset
- Profile viewing and editing

### Product Management
- Product listing and details
- Category-based product browsing
- Seller product management

### Shopping Cart
- Add and remove products
- Update product quantities
- Stock availability validation
- Clear shopping cart

### User Account
- Profile management
- My Products page
- My Orders page

### Admin Panel
- Category management
- Category deletion
- Administrative interface

## Project Structure

- **ECommerce.Web:** Main customer-facing web application.
- **ECommerce.Admin:** Administration panel.
- **App.Data:** Data access layer and database-related components.

## Getting Started

### Prerequisites

- Visual Studio 2026 or a compatible IDE
- .NET 10 SDK
- Microsoft SQL Server LocalDB

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/eenes97/ECommerce.git
   ```

2. Open `ECommerce.slnx` in Visual Studio.

3. Configure the database connection string in the application settings.

4. Configure email settings using .NET User Secrets. Do not store SMTP credentials or other sensitive information in source control.

5. Apply the Entity Framework Core migrations to create the database.

6. Build and run the applications.

## Purpose

This project was developed to strengthen practical skills in ASP.NET Core, Entity Framework Core, database operations, authentication, and backend application development.