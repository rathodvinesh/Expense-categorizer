# Expense Categorizer API

A lightweight backend API built with .NET 8, EF Core, and SQL Server that automatically categorizes expenses using keyword matching and provides monthly spending summaries.

---

## 🚀 Overview

This project demonstrates:

- Clean layered architecture (Controller → Service → Data)
- Async-first design
- EF Core best practices
- In-memory keyword optimization
- Aggregation queries with GroupBy
- DTO-based API responses
- Performance-aware backend design

---

## 🧠 Problem Statement

Users log expenses but often forget to categorize them.

This API:

- Stores expenses
- Automatically assigns category based on keywords
- Provides monthly spending summary
- Ensures scalable keyword matching

---

## ⚙️ Auto Categorization Logic

Each Category contains comma-separated keywords:

Example:

Food → "food,restaurant,swiggy"  
Travel → "uber,ola,flight"

When a new expense is created:

1. Categories are loaded.
2. Keywords are flattened into a Dictionary<string, int>.
3. Expense description is tokenized.
4. If a keyword matches → CategoryId is assigned.

Why Dictionary?

- O(1) lookup
- Avoids repeated DB calls
- Scales better than SQL string_split

---

## 🏗 Architecture
```
Controller  
    ↓  
Service  
    ↓  
DbContext  
```
Principles followed:

- No business logic in controllers
- Async all the way (no .Result / .Wait())
- AsNoTracking() for read queries
- DTO projection for responses
- Nullable CategoryId when no match found

---

## 📦 Entities

### Category
- Id (int)
- Name (string)
- Keywords (string, comma-separated)

### Expense
- Id (int)
- Amount (decimal)
- Description (string)
- CategoryId (int?)
- ExpenseDate (DateTime)
- CreatedAt (DateTime)

---

## 🔗 API Endpoints

### Category
```
POST   /api/categories  
GET    /api/categories  
```
### Expense
```
POST   /api/expenses  
GET    /api/expenses  
GET    /api/expenses/summary?month=2&year=2026  
```
---

## 📊 Sample Summary Response
```
{
  "totalSpent": 12500,
  "categoryBreakdown": [
    {
      "category": "Food",
      "totalAmount": 4500
    },
    {
      "category": "Travel",
      "totalAmount": 3000
    }
  ]
}
```
---

## ⚡ Performance Decisions

Why not use SQL string_split?

- Prevents index usage
- Causes table scans
- Slower under load

Why use in-memory dictionary?

- Single DB call
- O(1) keyword lookup
- Better scalability for 1000+ users

Why AsNoTracking?

- Reduces memory overhead
- Improves read performance

---

## 🛠 Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ Aggregations
- IMemoryCache

---

## 🏁 How To Run

1. Update connection string in appsettings.json

2. Apply migrations:

```dotnet ef database update```

3. Run project:

```dotnet run```

---

## 📈 Future Improvements

- Normalize keywords into separate table
- Add indexing on CategoryId and ExpenseDate
- Add Redis caching
- Add FluentValidation
- Add global exception middleware
- Add unit tests

---

## 🎯 What This Project Shows

- Clean backend design
- Performance thinking
- Proper async usage
- Scalable keyword matching
- Real-world API structuring

EOF
