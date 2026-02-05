# Employee Leave Management System

## Overview

This application is a small **Employee Leave Management module** built using **ASP.NET MVC (.NET Framework)** and **Entity Framework Code First**. It supports creating, listing, approving, and managing leave requests with full database integration.

---

## Features

- User login (Employee / Manager)
- Leave request creation
- Dashboard listing with filters
- Approval workflow
- Pagination support
- Database validation
- Audit and notification tracking

---

## Technology Stack

- ASP.NET MVC (.NET Framework)
- Entity Framework Code First
- SQL Server
- Razor Views

---

## Setup Instructions

### 1. Clone / Extract Project

Open the solution in **Visual Studio**.

---

### 2. Restore Packages

Go to:

```
Tools → NuGet Package Manager → Restore
```

---

### 3. Configure Database

Update the connection string in:

```
Web.config
```

Example:

```xml
<connectionStrings>
  <add name="LeaveDb"
       connectionString="Data Source=.;Initial Catalog=LeaveDb;Integrated Security=True"/>
</connectionStrings>
```

---

### 4. Run Migrations

Open **Package Manager Console**:

```
Update-Database
```

---

### 5. Insert Sample Data

Run the provided SQL dummy scripts in **SQL Server**.

---

### 6. Run Application

Press:

```
F5
```

---

## Login Credentials

### Employee

```
Email: hritikbhoite9@gmail.com
Password: Hritik123
```

### Manager

```
Email: bob.manager@example.com
Password: 123
```

---

## Demo Video

The demo video demonstrates:

- Login workflow
- Create leave request
- Approval process
- Database updates

---

## Notes

All database operations use **Entity Framework Code First** with validation and transactional safety to ensure consistency and reliability.

---

## Author

**Hritik Bhoite**

---

