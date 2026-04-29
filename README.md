
# 🍽️ Food & Ingredient Service

A **.NET 8 Web API** built with a **3-layer architecture**, providing full **CRUD operations** for foods, ingredients, and their relationships.

This service is designed for **meal planning, nutrition tracking, and recipe management systems**.

---

## 🚀 Overview

This API allows you to:

* Manage foods
* Manage ingredients
* Manage food–ingredient relationships
* Perform full **Create, Read, Update, Delete (CRUD)** operations on all entities

It serves as a core backend component for any **nutrition or fitness application**.

---

## 🏗️ Architecture (3-Layer)

```text
├── Presentation Layer   # Controllers (API endpoints)
├── Business Layer       # Services, interfaces, business logic
├── Data Access Layer    # EF Core, repositories, database
```

### 🔹 Responsibilities

* **Presentation Layer**

  * Handles HTTP requests & responses
* **Business Layer**

  * Contains application logic
* **Data Access Layer**

  * Interacts with the database

---

## ⚙️ Technologies

* **.NET 8**
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **AutoMapper**
* **SQL Server (configurable)**

---

## 🔑 Features

### 🥗 Food (CRUD)

* Create food
* Get all foods
* Get food by ID
* Update food
* Delete food

---

### 🧂 Ingredient (CRUD)

* Create ingredient
* Get all ingredients
* Get ingredient by ID
* Update ingredient
* Delete ingredient

---

### 🔗 Food–Ingredient (CRUD)

* Add ingredient to a food
* Update ingredient quantity
* Remove ingredient from food
* Retrieve all ingredients for a food

Supports a **many-to-many relationship with quantity** (e.g., grams).

---

## 📦 Installation

```bash
git clone https://github.com/mwilaalexis/Food-IngredientService.git
cd Food-IngredientService
dotnet restore
```

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your_connection_string"
  }
}
```

---

## ▶️ Run the Project

```bash
dotnet run
```

Swagger:

```
https://localhost:{port}/swagger
```

---

## 📡 API Endpoints (Example)

### 🥗 Foods

| Method | Endpoint        | Description    |
| ------ | --------------- | -------------- |
| GET    | /api/foods      | Get all foods  |
| GET    | /api/foods/{id} | Get food by ID |
| POST   | /api/foods      | Create food    |
| PUT    | /api/foods/{id} | Update food    |
| DELETE | /api/foods/{id} | Delete food    |

---

### 🧂 Ingredients

| Method | Endpoint              | Description          |
| ------ | --------------------- | -------------------- |
| GET    | /api/ingredients      | Get all ingredients  |
| GET    | /api/ingredients/{id} | Get ingredient by ID |
| POST   | /api/ingredients      | Create ingredient    |
| PUT    | /api/ingredients/{id} | Update ingredient    |
| DELETE | /api/ingredients/{id} | Delete ingredient    |

---

### 🔗 Food Ingredients

| Method | Endpoint                            | Description                 |
| ------ | ----------------------------------- | --------------------------- |
| GET    | /api/foods/{id}/ingredients         | Get ingredients for a food  |
| POST   | /api/foods/{id}/ingredients         | Add ingredient to food      |
| PUT    | /api/foods/{id}/ingredients/{ingId} | Update ingredient quantity  |
| DELETE | /api/foods/{id}/ingredients/{ingId} | Remove ingredient from food |

---

## 🧠 Example

**Chicken Rice Bowl**

* Chicken Breast → 180g
* Rice → 200g
* Vegetables → 100g

➡️ Stored using the Food–Ingredient relationship with quantities.

---

## 🧪 Testing

* Swagger UI
* Postman
* REST Client

---

## 📈 Future Improvements

* Nutritional values (calories, protein, etc.)
* Filtering (diet type, calories)
* Image upload for foods
* Pagination & search
* Integration with Meal Planning Service

---

## 🤝 Contributing

1. Fork
2. Create branch
3. Commit
4. Pull Request

---

## 📄 License

MIT License

---

## 👤 Author

**Alexis Mwila**
[https://github.com/mwilaalexis](https://github.com/mwilaalexis)
