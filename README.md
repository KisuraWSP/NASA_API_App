# NASA APOD Gallery Application
- This is an ASP.NET MVC application developed to fulfill **Technical Assignment 02** 
- The application consumes the NASA Astronomy Picture of the Day (APOD) API, 
- stores the data in a local SQL Server database using ADO.NET, 
- and displays it in a gallery view.

# Project Setup
1. Database Configuration
```shell
Run the NasaDB_Query.sql script which is located in the Scripts folder in 
SQL Server Management Studio (SSMS) 
to create the NasaApodDB and the ApodData table.
```

2. Set Up NASA API Key
- To fetch data, you must provide your own NASA API key:
	- Go to the NASA API Portal.
	- Fill in your details (Name and Email) and click Sign Up .
	- Copy the API key sent to your email.
	- Open ApodService.cs in the project located in the services folder.
	- Locate the _apiKey variable and replace the placeholder value with your key:

```c#
private readonly string _apiKey = "YOUR_KEY_HERE";
```

3. Update Connection String
In ApodService.cs, verify the _connectionString matches your local SQL Server instance:
```c#
private readonly string _connectionString = "Server=.\\SQLEXPRESS;Database=NasaApodDB;Trusted_Connection=True;TrustServerCertificate=True;";
```

# How to Run the Project
- Open the solution (.sln) in Visual Studio.
- Press F5 or click the Run button.
- The application will automatically fetch 10 random records from NASA, save them to your database, and display them on the home page gallery .
