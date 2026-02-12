# PatientTracking 🧠💡

**PatientTracking** is an artificial intelligence-supported web application developed to support patient monitoring in the healthcare field.

---

## Features 🚀

- **Patient & Diagnosis Management:** Effortlessly save, update, and delete your patients and diagnoses.
- **AI Support:** You can get support with your patient information and diagnoses from the artificial intelligence called Ascleon.

---

## Technologies Used 🛠️

### Backend:
- **.NET 8.0**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **Microsoft SQL Server**

### Additional Tools:
- **JWT** (Authentication)

---

## Getting Started 🏗️

### Prerequisites:
1. Install [.NET SDK](https://dotnet.microsoft.com/download/dotnet)
2. Set up a local or remote Microsoft SQL Server instance.

#### Backend Setup & Run 🚀
1️⃣ Navigate to Backend Directory
From the root project folder:

cd Backend
cd PatientTracking.Api

2️⃣ Database Configuration
The backend uses SQL Server LocalDB by default.
appsettings.json includes the following connection string:

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PatientTrackingDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

3️⃣ Apply Database Migrations
Before running the application for the first time, apply EF Core migrations:

dotnet ef database update

4️⃣ Run the Backend API
Start the backend using:

dotnet restore
dotnet run

The API will run at:
http://localhost:5185/

Swagger documentation is available at:
http://localhost:5185/swagger


### Package Dependencies

**API Documentation**

- Swashbuckle.AspNetCore 
- Microsoft.AspNetCore.OpenApi
  
**Authentication and Security**
  
- Microsoft.AspNetCore.Authentication.JwtBearer 
- System.IdentityModel.Tokens.Jwt
  
**Entity Framework Core**

- Microsoft.EntityFrameworkCore 
- Microsoft.EntityFrameworkCore.Design
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.EntityFrameworkCore.SqlServer

**Unit Test**

- Microsoft.NET.Test.Sdk
- Moq
- xunit

**Additional**

- AutoMapper
  
---
