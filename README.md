# PactPal – Enterprise Management System

PactPal is an enterprise management system designed to support organizations in managing customers, contracts, human resources, events, cards, and performance reports in a centralized and efficient way.  
The system aims to improve operational efficiency, data consistency, and decision-making through structured workflows and role-based access control.

---

## 🚀 Features

- **Authentication & Authorization**
  - Secure login and logout
  - Role-based access control (Manager, Team Leader, Employee)
  - Password recovery and change

- **Customer Management**
  - Create, update, view, and delete customer records
  - Customer classification based on contract history
  - Identification of potential and loyal customers

- **Contract Management**
  - Create, edit, view, and delete contracts
  - Automatic contract expiration tracking
  - Visual status indicators for contract deadlines

- **Human Resource Management**
  - Employee information management
  - Role assignment and team management
  - KPI and commission tracking

- **Card Management**
  - Manage card types and card information
  - View and update card details

- **Event Management**
  - Create, edit, and delete events
  - Event notifications and scheduling

- **Reporting & Analytics**
  - KPI statistics and performance analysis
  - Data filtering and search
  - Export reports to Excel format

---

## 🧩 System Architecture

PactPal follows a **3-tier architecture**:
- **Presentation Layer**: User Interface
- **Business Logic Layer**: Application logic and workflows
- **Data Layer**: Database and data access

This architecture ensures scalability, maintainability, and separation of concerns.

---

## 🛠️ Technology Stack

- **Programming Language**: C#
- **Framework**: .NET
- **Database**: Microsoft SQL Server
- **Development Environment**: Visual Studio 2022
- **Operating System**: Windows

---

## 👥 User Roles

- **Manager**
  - Full system access
  - Employee, contract, customer, and report management

- **Team Leader**
  - Manage assigned teams and related business data
  - Limited administrative permissions

- **Employee**
  - Manage assigned customers and contracts
  - Restricted access to sensitive operations

---

## 📋 Functional Highlights

- Automatic contract status updates based on expiration dates
- Color-coded contract status indicators
- Customer loyalty ranking based on contract renewal frequency
- Secure data validation and integrity constraints
- Consistent and user-friendly interface design

---

## 📖 Documentation

The project includes comprehensive documentation:
- Software Requirements Specification (SRS)
- Business Requirement Document (BRD)
- UML Diagrams (Use Case, Class, Sequence, Activity, State)
- Database Design (ERD, Relational Model)
- Testing Documentation
- User Manual

---

## ⚙️ Installation & Setup

1. Clone the repository
   ```bash
   git clone <repository-url>
2. Open the solution in Visual Studio 2022

3. Configure the database connection string in appsettings.json

4. Restore dependencies and build the solution

5. Run database scripts to initialize the schema

5. Start the application

🔒 Security Considerations

Role-based authorization

Input validation to prevent invalid data

Controlled access to sensitive operations (delete, update)

📈 Future Improvements

Web-based deployment

Advanced analytics dashboard

Integration with external CRM/ERP systems

Enhanced notification system (email, push notifications)

📜 License

This project is intended for academic and educational purposes.
All rights reserved.

📌 Project Status

✔ Completed core features
✔ Fully documented
✔ Tested with unit and static testing
