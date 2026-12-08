# EmployeeTrainingApp

A backend-only ASP.NET Core Web API for managing employees and their training enrolments. It uses .NET 10, EF Core, SQL Server, and Swagger UI.

## Data model

| Relationship | Implementation |
| --- | --- |
| Department → Employees (one-to-many) | Each employee belongs to one department through `DepartmentId`. |
| Employee → EmployeeProfile (optional one-to-one) | `EmployeeId` is both the profile's primary key and its foreign key. |
| Employees ↔ Courses (many-to-many) | `Enrollments` uses a composite key of `EmployeeId` and `CourseId` to prevent duplicates and stores `EnrolledAtUtc`. |

Deleting an employee also deletes their profile and enrolments. Departments and courses are not deleted.

## Run locally

1. Install the **.NET 10 SDK** and **SQL Server**. In SQL Server Management Studio (SSMS), connect to your local instance and run [`sql/setup.sql`](sql/setup.sql) **once** to create and seed `EmployeeTrainingDb`.
2. In the API project's `appsettings.Development.json`, set `ConnectionStrings:TrainingDb`. This example uses a local SQL Server Express instance and Windows authentication. Change the server name if your instance is different.

   ```json
   {
     "ConnectionStrings": {
       "TrainingDb": "Server=localhost\\SQLEXPRESS;Database=EmployeeTrainingDb;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. Open a terminal in the folder containing `EmployeeTrainingApp.csproj` and run:

   ```powershell
   dotnet run --launch-profile http
   ```

4. Open [Swagger UI](http://localhost:5216/swagger). If you change ports, use the URL printed in the terminal and append `/swagger`.

The database schema is created by the SQL script, not by EF Core migrations.

## API endpoints

| Method | Route | Purpose | Success |
| --- | --- | --- | --- |
| GET | `/api/employees` | List employees with their department, profile, and courses | `200 OK` |
| GET | `/api/employees/{id}` | Get one employee | `200 OK` |
| POST | `/api/employees` | Create an employee with an optional profile | `201 Created` |
| PUT | `/api/employees/{id}` | Update an employee and their profile | `204 No Content` |
| DELETE | `/api/employees/{id}` | Delete an employee | `204 No Content` |
| POST | `/api/employees/{id}/enrolments` | Enrol an employee in a course | `201 Created` |

For `PUT`, a blank, omitted, or null `emergencyContactName` removes the profile. Enrolment returns `404 Not Found` if the employee or course does not exist and `409 Conflict` if the employee is already enrolled.

### Try it in Swagger

**Create an employee** with `POST /api/employees`. Use a valid department ID (IT is `1` on a fresh setup):

```json
{
  "name": "Kiran",
  "departmentId": 1,
  "emergencyContactName": "Asha"
}
```

**Enrol the employee** with `POST /api/employees/{id}/enrolments`. Use the employee ID from the create response and an existing course ID:

```json
{
  "courseId": 2
}
```

Repeat the same enrolment to verify that the API returns `409 Conflict`.

## Project layout

- `Entity/`: EF Core entities and navigation properties.
- `DbContexts/`: `TrainingDbContext` and relationship mappings.
- `EmployeeService/Controller/`: HTTP endpoints.
- `EmployeeService/Model/`: Request and response models.
- `EmployeeService/Repository/`: `IEmployeeRepository` and its EF Core implementation.
- `sql/setup.sql`: Database setup and sample data.
