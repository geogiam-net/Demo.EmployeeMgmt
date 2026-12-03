FROM mcr.microsoft.com/dotnet/sdk:11.0 AS publish
WORKDIR /source
COPY . .
ARG API_BASE_URL=http://localhost:50950/
RUN sed -i "s|https://localhost:50749/|${API_BASE_URL}|g" src/Demo.EmployeeMgmt.Web.Client/wwwroot/appsettings.json \
    && dotnet publish src/Demo.EmployeeMgmt.Web/Demo.EmployeeMgmt.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish/ ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Demo.EmployeeMgmt.Web.dll"]