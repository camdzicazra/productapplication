# Product Application - Full Stack CRUD

A full-stack product management application built with a React (Vite) frontend and a .NET 8 C# Web API. This project demonstrates end-to-end architecture, responsive UI design without external component libraries, and automated testing.

## Features

* **Full CRUD Operations:** Create, Read, Update, and Delete products seamlessly.
* **Debounced API Search:** Real-time, 2-character triggered search filtering by brand or name that minimizes API calls.
* **Zero-Config Database:** Utilizes SQLite for a plug-and-play database experience with Entity Framework Core.
* **Custom UI/UX:** Responsive CSS Grid and Flexbox layouts, inline validation styling, and custom toast notifications (no Bootstrap or Material UI).
* **Automated Testing Suite:** xUnit testing utilizing an In-Memory database to verify API logic and negative error-handling cases.

##  Prerequisites

To run this project locally, you will need the following installed on your machine:
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) (or later)
* [Node.js](https://nodejs.org/) (v18 or later)

## 🛠️ Getting Started

### 1. Start the Backend (.NET API)
The backend utilizes SQLite, so there are no database connection strings to configure. Entity Framework will handle the database creation automatically.

Open a terminal and navigate to the backend project folder (where the `.csproj` file is located):
```bash
# Restore dependencies and run the server
dotnet run
```
*The API will typically start on `http://localhost:5000` or `https://localhost:5001`.*

### 2. Start the Frontend (React + Vite)
Open a separate terminal and navigate to your frontend application folder:
```bash
# Install the required Node packages
npm install

# Start the Vite development server
npm run dev
```
*The frontend will typically start on `http://localhost:5173`. Click the link in the terminal to open the app in your browser.*

## 🧪 Running the Unit Tests

The testing suite uses xUnit and Microsoft's Entity Framework In-Memory Database provider to ensure tests run quickly and completely isolated from the local SQLite database.

To run the tests, open a terminal in the root folder of the backend and run:
```bash
dotnet test ./ProductApi.Tests
```
This will execute all positive (happy-path) and negative boundary tests for the service layer.

## 🏗️ Architecture & Design Decisions

* **Data Flow:** Form data is strictly managed via React State and passed to the .NET backend via DTOs (Data Transfer Objects) to ensure database models are never directly exposed.
* **CSS Architecture:** Viewport units (vh/vw) were intentionally replaced with percentage-based inheritance to prevent layout shifting on mobile browsers. CSS Grid fractional units (fr) were used for fluid table scaling.
* **Validation:** Implementation of standard enterprise UI patterns, moving away from bulky error text in favor of inline red asterisks and unified toast notifications.