# Company POS – Point of Sale System

A desktop POS application built with VB.NET (WPF) and SQL Server, using ADO.NET for data access. The project includes CI/CD pipelines with GitHub Actions and Jenkins.

## Technologies

- **Frontend:** WPF (Windows Presentation Foundation) with VB.NET
- **Backend:** SQL Server (local or remote)
- **Data Access:** ADO.NET (System.Data.SqlClient)
- **Build & CI:** .NET SDK, GitHub Actions, Jenkins

## Prerequisites

- Windows OS (for development and running WPF)
- [.NET SDK 8.0](https://dotnet.microsoft.com/download) (or the version specified in the project)
- SQL Server (Express edition is sufficient) – local or remote
- (Optional) Docker Desktop if you want to run SQL Server in a container

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/yourusername/CompanyPOS.git
cd CompanyPOS
```

### 2. Set up the database

The database schema and sample data are provided in the `DatabaseSetup.sql` script. Run it against your SQL Server instance.

**Using sqlcmd:**

```bash
sqlcmd -S localhost\SQLEXPRESS -E -i DatabaseSetup.sql
```

**Using SQL Server Management Studio (SSMS):**  
Open the script and execute it against your desired server.

The script creates the `CompanyPOS` database and its tables (`Categories`, `Products`, `Users`, `Customers`, `Orders`, `OrderDetails`), adds indexes for performance, and seeds initial data.

### 3. Update the connection string

In the `DatabaseHelper.vb` file, update the `connectionString` field to match your SQL Server instance:

```vb.net
Private ReadOnly connectionString As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=CompanyPOS;Integrated Security=True;"
```

If you use SQL Authentication or a remote server, adjust the string accordingly.

### 4. Restore dependencies and build

```bash
dotnet restore
dotnet build
```

### 5. Run the application

```bash
dotnet run
```

Or open the solution in Visual Studio and press `F5`.

## CI/CD Pipelines

### GitHub Actions

The repository includes a GitHub Actions workflow (`.github/workflows/build.yml`) that:

- Runs on pushes and pull requests to `main` / `master`
- Uses `windows-latest` runner
- Restores dependencies, builds the project in Release mode, and publishes the output
- Uploads the built application as an artifact

To see the pipeline in action, push changes to your GitHub repository and navigate to the **Actions** tab.

### Jenkins

A `Jenkinsfile` is provided for Jenkins pipelines. It defines the same stages: checkout, restore, build, publish, and archive artifacts. To use it:

1. Configure a Jenkins agent with .NET SDK and Windows capabilities.
2. Create a new pipeline job pointing to your repository.
3. The pipeline will trigger on commits (if configured).

## Project Structure

```
CompanyPOS/
├── .github/workflows/       # GitHub Actions definitions
├── DatabaseHelper.vb        # ADO.NET helper class
├── MainWindow.xaml           # Main UI (XAML)
├── MainWindow.xaml.vb        # Code-behind and business logic
├── DatabaseSetup.sql         # Production‑ready database creation script
├── test.vbproj               # Project file
├── Jenkinsfile               # Jenkins pipeline definition
└── README.md
```

## Contributing

Contributions are welcome. Please open an issue or submit a pull request.

## License

This project is licensed under the MIT License – see the [LICENSE](LICENSE) file for details.