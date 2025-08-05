# Multi‑stage build for the Budget Tracker Enterprise app

# Build stage: build .NET backend and React front‑end
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers for better caching
COPY BudgetTrackerEnterprise/server/*.csproj BudgetTrackerEnterprise/server/
RUN dotnet restore "BudgetTrackerEnterprise/server/BudgetTrackerEnterprise.csproj"

# Copy the rest of the backend and client sources
COPY BudgetTrackerEnterprise/server/ BudgetTrackerEnterprise/server/
COPY BudgetTrackerEnterprise/client/ BudgetTrackerEnterprise/client/

# Publish .NET backend
RUN dotnet publish "BudgetTrackerEnterprise/server/BudgetTrackerEnterprise.csproj" -c Release -o /app/publish

# Build React front‑end
RUN cd BudgetTrackerEnterprise/client && npm install && npm run build

# Copy React build into backend publish directory
RUN mkdir -p /app/publish/wwwroot && cp -r BudgetTrackerEnterprise/client/build/* /app/publish/wwwroot

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# Expose port 8080 for Cloud Run
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BudgetTrackerEnterprise.dll"]