# Book & Quote App

Responsive CRUD web application built with **Angular 20** (frontend) and **.NET 9 C#** (backend API), featuring JWT-based authentication, a book management view, and a "My Quotes" view.

## Structure

```
book-quote-app/
├── backend/    .NET 9 Web API (JWT auth, EF Core + SQLite, Books & Quotes CRUD)
└── frontend/   Angular 20 app (Bootstrap, Font Awesome, light/dark theme toggle)
```

## Features

- User registration & login with JWT authentication
- Book list (home page) with add / edit / delete, each redirecting back to the list
- "Mina citat" (My Quotes) page — 5 starter quotes seeded per user, with add / edit / delete
- Responsive navbar that collapses into a mobile menu
- Bootstrap styling + Font Awesome icons throughout
- Light / dark theme toggle
- Per-user data isolation (JWT-protected API, each user only sees their own books/quotes)

## Running locally

### Backend

```bash
cd backend
dotnet run --urls "http://localhost:5080"
```

Swagger UI available at `http://localhost:5080/swagger` in development.

### Frontend

```bash
cd frontend
npm install
ng serve
```

App available at `http://localhost:4200`, configured to call the API at `http://localhost:5080/api` (see `src/environments/environment.ts`).

## Deployment

- **Backend**: deployed to [Render](https://render.com) (free tier)
- **Frontend**: deployed to [Netlify](https://netlify.com) / [Vercel](https://vercel.com)

See `DEPLOYMENT.md` for step-by-step deployment instructions.
