# 🎓 Student Management API

## 📌 Overview

This project is a backend application built using ASP.NET Core Web API to manage student records. It provides secure CRUD operations with JWT authentication.

---

## 🚀 Features

* Get all students
* Add new student
* Update student
* Delete student
* JWT Authentication (secure APIs)
* Global Exception Handling (Middleware)
* Swagger API Documentation
* Layered Architecture (Controller, Service, Repository)

---

## 🛠️ Tech Stack

* ASP.NET Core Web API (.NET 8)
* Entity Framework Core
* SQLite Database
* JWT Authentication
* Swagger (Swashbuckle)

---

## ⚙️ Setup Instructions

1. Clone the repository:

   ```
   git clone <your-repo-link>
   ```

2. Navigate to project folder:

   ```
   cd StudentManagementAPI_v2
   ```

3. Restore packages:

   ```
   dotnet restore
   ```

4. Run the project:

   ```
   dotnet run
   ```

5. Open Swagger:

   ```
   http://localhost:5141/swagger
   ```

---

## 🔐 Authentication

### 🔑 Login API

**POST** `/api/Auth/login`

### Request Body:

```json
{
  "username": "admin",
  "password": "1234"
}
```

### Response:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Usage:

* Copy the token
* Click **Authorize** in Swagger
* Enter:

```
Bearer YOUR_TOKEN
```

---

## 🧪 How to Test APIs (Step-by-Step)

1. **Login** using `/api/Auth/login`
2. Copy the JWT token
3. Click **Authorize** in Swagger and paste:

   ```
   Bearer YOUR_TOKEN
   ```
4. Now access secured endpoints below

---

## 📊 Student APIs

### ✅ Get All Students

**GET** `/api/Student`

---

### ➕ Add Student

**POST** `/api/Student`

```json
{
  "name": "Vijay",
  "email": "vijay@test.com",
  "age": 22,
  "course": "CSE"
}
```

---

### 🔄 Update Student

**PUT** `/api/Student`

```json
{
  "id": 1,
  "name": "Vijay Updated",
  "email": "vijay@test.com",
  "age": 23,
  "course": "IT"
}
```

---

### ❌ Delete Student

**DELETE** `/api/Student/{id}`

Example:

```
/api/Student/1
```

---

## 📂 Project Structure

* Controllers → API endpoints
* Services → Business logic
* Repositories → Database operations
* Models → Data models
* Middleware → Global exception handling
* Data → DbContext

---

## 🎯 Output

All APIs are secured using JWT and tested via Swagger.

---

## 📌 Notes

* This project focuses on backend API development.
* Swagger is used for API testing.
* SQLite is used for easy local database setup.

---
🙌 Author

Vijay Bagali

---

