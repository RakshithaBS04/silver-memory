@echo off
echo Creating database migration for new payment models...
dotnet ef migrations add AddComprehensivePaymentModels --project SchoolFeeManagementAPI.csproj
echo Migration created successfully!
echo.
echo To update database, run:
echo dotnet ef database update --project SchoolFeeManagementAPI.csproj
pause