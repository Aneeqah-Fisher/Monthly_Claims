# 💼 MonthlyClaims System

A web-based claim submission and approval platform developed for the **PROG6212** module.  
The system allows **lecturers**, **coordinators**, and **managers** to manage monthly claims efficiently, with proper authorization, tracking, and approval workflows.

---

## 🧭 Table of Contents
- [Project Overview](#project-overview)
- [Features](#features)
- [System Roles](#system-roles)
- [Technologies Used](#technologies-used)
- [Installation & Setup](#installation--setup)
- [Database & Migrations](#database--migrations)
- [Running the Application](#running-the-application)
- [Unit Testing](#unit-testing)
- [Screenshots](#screenshots)
- [GitHub Submission](#github-submission)
- [Author](#author)
- [License](#license)

---

## 🧩 Project Overview

**MonthlyClaims** is a web-based ASP.NET Core MVC application designed for managing the lecturer payment claim process.  
It simplifies the workflow between:
- **Lecturers**, who submit monthly claims,
- **Coordinators**, who review them, and
- **Managers**, who give final approval for payment.

The system ensures accurate record keeping, reduces paper usage, and provides real-time updates on claim statuses using **SignalR**.

---

## ✨ Features

| Role | Features |
|------|-----------|
| **Lecturer** | - Submit and edit claims.<br>- Upload supporting documents.<br>- Track claim status in real time. |
| **Coordinator** | - Review claims awaiting approval.<br>- Approve or reject submitted claims. |
| **Manager** | - View all approved claims.<br>- Approve final claims for payment. |

Other Features:
- Role-based authentication using **ASP.NET Identity**.
- Claim history tracking using **ClaimStatus** model.
- File uploads handled securely via **FileService**.
- Real-time status updates via **SignalR Hub**.
- Unit testing using **xUnit** and **Moq**.

---

## 🧑‍💻 System Roles

1. **Lecturer**
   - Create and submit claims.
   - Upload supporting documents (e.g., PDFs, receipts).
   - Track the claim’s approval progress.

2. **Coordinator**
   - Access pending claims.
   - Approve or reject lecturer submissions.

3. **Manager**
   - Finalize claims approved by coordinators.
   - Approve for payment processing.

---

## ⚙️ Technologies Used

| Category | Technology |
|-----------|-------------|
| Framework | ASP.NET Core MVC 8.0 |
| ORM | Entity Framework Core (Code First) |
| Database | SQL Server / EF InMemory (for tests) |
| Authentication | ASP.NET Core Identity |
| Real-time Updates | SignalR |
| Unit Testing | xUnit, Moq |
| Frontend | Bootstrap 5, Razor Views |
| IDE | Visual Studio 2022 |
| Version Control | Git + GitHub |

---

## 🚀 Installation & Setup

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/YourUsername/MonthlyClaims.git
