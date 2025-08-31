
# Al-Furat Orientals (الفرات للشرقيات)

A landing page to show products for my family business.


## What this repo is?

This repository is a landing page that showcases products for my family business. While building it I used the project as an opportunity to learn and apply useful technologies and practices such as Angular, ASP .NET Core, Docker, microservices and more.

The solution is split into three main parts:

-   **Server (API)** — the main backend that serves the application data and API endpoints.
    
-   **ImageService (microservice)** — a dedicated microservice that stores, retrieves and secures image access.
    
-   **Client** — the front-end (Angular) landing page that displays products and media.    


## Projects in the solution & their purpose

-   **Al-Furat.Server**  
    The main API/server project. Hosts the business logic and endpoints used by the client and other services.
    
-   **al-furat.client**  
    The front-end landing page (Angular/TypeScript). Displays products, product images and the public pages for the family business.
    
-   **Al-Furat.ImageService**  
    A microservice responsible for image storing, retrieving and access control. Defines a set of endpoints secured by a simple key (shared-key approach). The image storing logic has been moved here to centralize and reuse it.
    
-   **Al-Furat.ImageServiceClient**  
    A shared library that wraps calls to the `ImageService` (client helpers / typed API) so each project does not re-implement the same HTTP calls.
    
-   **Al-Furat.Contracts**  
    Holds the interfaces, DTOs and contracts used between projects (API ↔ ImageService, etc.). Keeps cross-project contracts in a single place.
    
-   **Al-Furat.ApiModel** _(Required for correct orchestration)_  
    Stores models used by the main project so they can be shared between multiple projects without duplication.

-   **Al-Furat.MigrationService** _(Required for correct orchestration)_  
    A worker project that helps creating EF migrations and seeding the database (useful for CI/CD or developer workflows). Includes design-time DbContext support.

-   **Al-Furat.ServiceDefaults** _(Default for Aspire)_  
    Shared defaults (including the new `ServiceNames` class) used across services to avoid hard-coded strings and keep configuration consistent.
    
-   **Al-Furat.AppHost** _(Default for Aspire)_  
    Hosting/bootstrapping project for running the app in certain environments (local/dev/hosted scenarios).
   


## About hosting / history

> Note: This project was **not** hosted on GitHub originally — it was hosted on GitLab. I have now imported it here to GitHub.

