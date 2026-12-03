FROM mcr.microsoft.com/dotnet/sdk:11.0 AS publish
WORKDIR /source
COPY . .
RUN dotnet publish src/Demo.EmployeeMgmt.Api/Demo.EmployeeMgmt.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish/ ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Demo.EmployeeMgmt.Api.dll"]