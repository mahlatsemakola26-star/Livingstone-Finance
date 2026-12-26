Build: April 2026
LIVINGSTONE FINANCE — DATABASE CONNECTED STARTER
================================================

WHAT THIS BUILD DOES
- Keeps the existing LivingStone dashboard and visual design.
- Removes the pink PROTOTYPE ribbon.
- Saves transactions, categories and user-account records to a local SQLite database.
- Keeps saved data after closing Chrome or restarting the computer.
- Provides a JSON database-state backup download.
- Runs locally through ASP.NET Core; Chrome is only the display/browser.

IMPORTANT LIMITATIONS — READ BEFORE USING REAL CHURCH MONEY
- This is a database-connected development build, not a security-audited production finance system.
- The current sign-in screen is still a demonstration flow. It does NOT yet enforce real passwords, password hashing, server-side roles or secure account sessions. Do not use real financial information or expose this app to the internet until authentication and authorization are completed and tested.
- The existing PDF/print screens are retained. Some export-to-Excel and restore actions in the original interface are still demonstration-only.
- The database stores the application's state as JSON in a SQLite table. It is a real SQLite database, but it is not yet a fully normalized accounting database with separate transaction, user and category tables.
- Existing browser localStorage records from the earlier HTML version are not automatically imported. The first launch creates a new SQLite database and seeds it with the sample records from the supplied prototype.

REQUIREMENTS
- Windows 10/11
- Visual Studio with .NET 11 support
- .NET 11 SDK
- Internet access the first time NuGet restores Microsoft.Data.Sqlite, unless the package is already cached.

RUN IT
1. Extract the ZIP file to a normal folder, for example Documents\LivingStone-Finance.
2. Open that folder in Visual Studio, or double-click RUN-LIVINGSTONE.bat.
3. On first run, wait for NuGet restore and the application to start.
4. Chrome opens at http://localhost:5086.
5. Keep the command window open while using the system.
6. The SQLite database is created at App_Data\LivingStoneFinance.db.
7. Back up the database file and also use the Backup & restore page's Download backup button.

TO OPEN IN VISUAL STUDIO
- Visual Studio > Open > Project/Solution > select LivingStone.Finance.csproj.
- Allow NuGet package restore.
- Press F5 or Ctrl+F5.

DATABASE LOCATION
App_Data\LivingStoneFinance.db
Do not delete this file; it contains the saved application data.


.NET 11 UPDATE
This package targets net11.0 and uses Microsoft.Data.Sqlite 11.0.0 to match a .NET 11 development environment.
