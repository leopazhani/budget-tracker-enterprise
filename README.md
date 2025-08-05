# Budget Tracker Enterprise

This repository contains a modern, enterprise‑ready budgeting application built with a **C#/.NET 6 backend** and a **React** front‑end. The system is designed to let you track monthly commitments, funds and loans while providing a clean user interface and secure authentication. It supports continuous integration and deployment via **GitHub Actions**, making it suitable for production use within an organisation.

## Features

- **User authentication** – a basic JWT‑based login flow (placeholder users are defined in `AuthService.cs`, ready to be replaced by ASP.NET Core Identity or another provider).
- **Budget tracking** – endpoints for creating and listing planned vs. actual expenditures per month and category.
- **Fund management** – pages to view, add and update funds such as home commitments or travel budgets.
- **Loan management** – pages to record and monitor outstanding loans.
- **Responsive React front‑end** – includes protected routes, charts using Chart.js and forms for data entry.
- **RESTful API** – built on ASP.NET Core with minimal API configuration, easily extended or swapped for a database‑backed implementation.
- **Continuous deployment** – GitHub Actions workflow publishes both the backend and the compiled React front‑end to Azure Web App on every push to `main`.

## Running locally

To run the application locally, you need [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) and [Node.js 16](https://nodejs.org/) installed.

```bash
git clone https://github.com/yourusername/budget-tracker-enterprise.git
cd budget-tracker-enterprise

# Run the backend
cd BudgetTrackerEnterprise/server
dotnet run

# In a separate terminal run the front‑end
cd ../client
npm install
npm start
```

By default the API listens on `https://localhost:5001` and the React development server on `http://localhost:3000`. You may set the environment variable `REACT_APP_API_BASE` to point the client at a different API base URL.

## Deployment

By default the repository is configured to deploy to **Google Cloud Run** via the GitHub Actions workflow `.github/workflows/cloud-run.yml`. On every push to the `main` branch the pipeline builds a container image, pushes it to Google Container Registry and deploys it to Cloud Run.

To enable deployment:

1. Create a Google Cloud project (or use an existing one) and enable Cloud Run and Artifact Registry APIs.
2. Create a service account with the `roles/run.admin`, `roles/storage.admin`, and `roles/iam.serviceAccountUser` roles. Generate a JSON key for this account.
3. In your GitHub repository settings, add the following secrets:
   - `GCP_PROJECT_ID` – your Google Cloud project ID.
   - `GCP_REGION` – the region where your Cloud Run service will run (e.g. `us-central1`).
   - `CLOUD_RUN_SERVICE_NAME` – the desired name for your Cloud Run service (this will also determine the subdomain for your app).
   - `GCP_SA_KEY` – the JSON key content of the service account created above.
4. Commit your changes to the `main` branch. The workflow will build the .NET backend and React front‑end into a single container, push it to `gcr.io/<project>/<service>:<sha>` and deploy to Cloud Run.

### Custom domain

Cloud Run services can be mapped to custom domains. After deployment, follow Google Cloud’s [custom domains guide](https://cloud.google.com/run/docs/mapping-custom-domains) to connect your own domain (e.g. `budget.yourcompany.com`) to the Cloud Run service. Update DNS records as instructed. This ensures your budgeting dashboard is accessible via a professional URL without random IDs.

## Extending the application

This project provides a solid foundation for an enterprise budgeting solution. To make it production‑ready, consider the following enhancements:

- Replace the in‑memory repository with a persistent database such as SQL Server, PostgreSQL or Cosmos DB.
- Integrate ASP.NET Core Identity or Azure AD for secure user management and single sign‑on.
- Add role‑based authorisation (e.g. admin vs. regular users).
- Implement input validation and error handling throughout the API and client.
- Add more analytical charts and export capabilities (CSV, PDF reports, etc.).

Feel free to adapt the architecture to your organisation’s standards. Pull requests and feedback are welcome!