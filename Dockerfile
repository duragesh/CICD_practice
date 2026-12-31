FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source
COPY src/EmployeeManagement.Api/EmployeeManagement.Api.csproj src/EmployeeManagement.Api/
RUN dotnet restore src/EmployeeManagement.Api/EmployeeManagement.Api.csproj
COPY src/EmployeeManagement.Api/ src/EmployeeManagement.Api/
RUN dotnet publish src/EmployeeManagement.Api/EmployeeManagement.Api.csproj -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "EmployeeManagement.Api.dll"]
