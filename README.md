# 🥷 HR Ninja

HR Ninja is a fun and modern **HR Management System** built as a tiered **ASP.NET Core MVC** project.
It demonstrates a clean architecture with **DAL, BLL, and PL layers**, along with **Repository & Service patterns**, **Microsoft Identity**, and **Authorization**.

---

## 📁 Project Structure

* **DAL (Data Access Layer)**: Handles database context and entity models.
* **BLL (Business Logic Layer)**: Contains services, business rules, and logic.
* **PL (Presentation Layer)**: MVC project that contains controllers, views, and view models.

---

## ⚙️ Features

* ✅ Employee management (add, edit, delete, view)
* ✅ Role-based authorization and user management
* ✅ Department management with foreign key relationships
* ✅ Microsoft Identity for secure login & registration
* ✅ Fun, modern UI with Bootstrap 5 and emojis 🥷🎉
* ✅ Multi-language support (English 🇺🇸 / Arabic 🇪🇬)
* ✅ Repository & Service pattern implementation for maintainable code

---

## 🚀 Getting Started

1. Clone the repository:

```bash
git clone https://github.com/yourusername/HRNinja.git
```

2. Open in Visual Studio 2022 or later.

3. Update the **connection string** in `appsettings.json`:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=EmpDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

4. Run **Entity Framework Migrations** to create the database:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open your browser at [https://localhost:5001](https://localhost:5001) or your configured port.

---

## 🛠 Tech Stack

* ASP.NET Core MVC
* Entity Framework Core
* Microsoft Identity (Authentication & Authorization)
* Bootstrap 5
* C# 11
* Repository & Service Pattern Architecture

---

## 🎨 UI / UX Highlights

* Modern, card-based layout
* Responsive navbar with dynamic login/logout buttons
* Fun emojis and playful design (HR Ninja themed)
* RTL/LTR language support
* Role Index with user counts displayed in badges

---

## 🔑 User Authentication

* Sign Up / Sign In pages
* Role management with authorization
* Only logged-in users can manage roles and employees

---

## 📌 License

This project is open-source and free to use.

---

**Enjoy managing your employees like a ninja 🥷!**
