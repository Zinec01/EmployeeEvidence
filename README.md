# Employee Evidence

A simple employee evidence web app running in Blazor WebAssembly and ASP.NET Core server

Prerequisites

- .NET 8 SDK
- SQL Server

Setup

- Set database connection string in ***EmployeeEvidence.Server\appsettings.json***
- Set client URLs that the client will be connecting to the server from
- Optional: Set logging destination and config

Run (Visual Studio)

1. Right-click solution -> **Set Startup Projects**
2. Choose **Multiple startup projects**, set EmployeeEvidence.Server and EmployeeEvidence.Client to **Start**
3. Press F5

Run (CLI)

1. Server:
   - cd EmployeeEvidence.Server
   - dotnet run
2. Client:
   - cd EmployeeEvidence.Client
   - dotnet run

Known issues:

- Modal popup displays twice
