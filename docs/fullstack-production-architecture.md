# Gia Sach Cua Toi - Fullstack Production Architecture

## 1. Architecture Overview

"Gia sach cua toi" is a personal digital bookshelf application for managing books, tracking reading progress, storing notes and quotes, and presenting books in premium 3D-inspired views.

Recommended architecture:

- Frontend: Next.js App Router, TypeScript, TailwindCSS, Framer Motion, Zustand, TanStack Query.
- Backend: ASP.NET Core Web API on .NET 9, Clean Architecture, Entity Framework Core, PostgreSQL, JWT authentication.
- Deployment: Docker Compose for local and production-like environments.
- API style: RESTful, versioned, JSON response wrapper, global exception handling.
- UI style: dark mode first, minimal, premium, responsive, smooth animation, CSS-based 3D book effects.

Use PostgreSQL as the source of truth. Store uploaded book covers in local storage during development and move to S3-compatible object storage later if needed.

## 2. Monorepo Folder Structure

```txt
GiaSachCuaToi/
  apps/
    web/
      src/
        app/
        components/
        config/
        features/
        hooks/
        lib/
        providers/
        stores/
        styles/
        types/
      public/
      .env.example
      components.json
      next.config.ts
      package.json
      postcss.config.mjs
      tailwind.config.ts
      tsconfig.json

    api/
      src/
        GiaSach.Api/
        GiaSach.Application/
        GiaSach.Domain/
        GiaSach.Infrastructure/
      tests/
        GiaSach.Api.Tests/
        GiaSach.Application.Tests/
        GiaSach.Infrastructure.Tests/
      GiaSach.sln
      Directory.Build.props

  deploy/
    docker/
      api.Dockerfile
      web.Dockerfile
      nginx.conf
    compose/
      docker-compose.yml
      docker-compose.override.yml

  docs/
    project-overview.md
    master-ai-prompt.md
    fullstack-production-architecture.md

  scripts/
    dev.ps1
    migrate.ps1
    seed.ps1

  .editorconfig
  .env.example
  .gitignore
  README.md
```

## 3. Frontend App Structure

Feature-based structure for `apps/web/src`:

```txt
src/
  app/
    (auth)/
      login/
        page.tsx
      register/
        page.tsx
      layout.tsx
    (dashboard)/
      books/
        page.tsx
        new/
          page.tsx
        [bookId]/
          page.tsx
          edit/
            page.tsx
      bookshelf/
        page.tsx
      analytics/
        page.tsx
      timeline/
        page.tsx
      settings/
        page.tsx
      layout.tsx
    api-health/
      page.tsx
    globals.css
    layout.tsx
    not-found.tsx
    error.tsx
    loading.tsx

  components/
    ui/
      button.tsx
      input.tsx
      textarea.tsx
      dialog.tsx
      dropdown-menu.tsx
      select.tsx
      tabs.tsx
      badge.tsx
      card.tsx
      skeleton.tsx
      progress.tsx
      toast.tsx
    layout/
      app-shell.tsx
      sidebar.tsx
      topbar.tsx
      mobile-nav.tsx
    motion/
      fade-in.tsx
      stagger.tsx
      page-transition.tsx
    feedback/
      empty-state.tsx
      error-state.tsx
      loading-state.tsx

  features/
    auth/
      api/
        auth.api.ts
      components/
        login-form.tsx
        register-form.tsx
      hooks/
        use-auth.ts
      schemas/
        auth.schema.ts
      stores/
        auth.store.ts
      types/
        auth.types.ts

    books/
      api/
        books.api.ts
      components/
        book-card.tsx
        book-form.tsx
        book-detail-panel.tsx
        book-progress-editor.tsx
        cover-uploader.tsx
      hooks/
        use-books.ts
        use-book-detail.ts
      schemas/
        book.schema.ts
      types/
        book.types.ts

    bookshelf/
      components/
        book-3d.tsx
        book-spine.tsx
        bookshelf-carousel.tsx
        cover-flow.tsx
        grid-bookshelf.tsx
        stack-view.tsx
        view-mode-switcher.tsx
      hooks/
        use-bookshelf-view.ts
      types/
        bookshelf.types.ts

    reading/
      api/
        reading.api.ts
      components/
        reading-session-form.tsx
        reading-session-list.tsx
        note-editor.tsx
        quote-list.tsx
      hooks/
        use-reading-sessions.ts
        use-notes.ts
      schemas/
        reading.schema.ts
      types/
        reading.types.ts

    analytics/
      api/
        analytics.api.ts
      components/
        analytics-overview.tsx
        reading-streak-card.tsx
        category-chart.tsx
        pages-read-chart.tsx
      hooks/
        use-analytics.ts
      types/
        analytics.types.ts

    timeline/
      components/
        reading-timeline.tsx
        timeline-item.tsx
      hooks/
        use-reading-timeline.ts

  config/
    env.ts
    routes.ts
    query-keys.ts

  hooks/
    use-debounce.ts
    use-media-query.ts
    use-mounted.ts

  lib/
    api-client.ts
    auth-token.ts
    cn.ts
    date.ts
    format.ts
    validators.ts

  providers/
    app-providers.tsx
    query-provider.tsx
    theme-provider.tsx

  stores/
    ui.store.ts
    theme.store.ts

  styles/
    tokens.css

  types/
    api.types.ts
    pagination.types.ts
```

## 4. Backend Solution Structure

Clean Architecture structure for `apps/api/src`:

```txt
src/
  GiaSach.Domain/
    Common/
      Entity.cs
      AuditableEntity.cs
      Result.cs
      Error.cs
    Users/
      User.cs
      RefreshToken.cs
    Books/
      Book.cs
      BookStatus.cs
      BookRating.cs
    Reading/
      ReadingSession.cs
      Note.cs
      Quote.cs
    Files/
      StoredFile.cs
    Events/
      IDomainEvent.cs

  GiaSach.Application/
    Abstractions/
      Authentication/
        ICurrentUser.cs
        IJwtTokenGenerator.cs
        IPasswordHasher.cs
      Data/
        IApplicationDbContext.cs
        IUnitOfWork.cs
      Files/
        IFileStorage.cs
        IImageProcessor.cs
      Time/
        IDateTimeProvider.cs
    Common/
      Behaviors/
        ValidationBehavior.cs
        LoggingBehavior.cs
      Models/
        ApiResponse.cs
        PagedResponse.cs
        PagedRequest.cs
      Exceptions/
        ValidationAppException.cs
        UnauthorizedAppException.cs
    Features/
      Auth/
        Commands/
          Register/
          Login/
          RefreshToken/
        Queries/
          GetProfile/
        Dtos/
      Books/
        Commands/
          CreateBook/
          UpdateBook/
          DeleteBook/
          UploadBookCover/
        Queries/
          GetBooks/
          GetBookById/
        Dtos/
      Reading/
        Commands/
          CreateReadingSession/
          CreateNote/
          CreateQuote/
        Queries/
          GetReadingSessions/
          GetNotes/
      Analytics/
        Queries/
          GetDashboardSummary/
          GetReadingTimeline/
    DependencyInjection.cs

  GiaSach.Infrastructure/
    Authentication/
      JwtOptions.cs
      JwtTokenGenerator.cs
      PasswordHasher.cs
    Persistence/
      ApplicationDbContext.cs
      Configurations/
        UserConfiguration.cs
        BookConfiguration.cs
        ReadingSessionConfiguration.cs
        NoteConfiguration.cs
        QuoteConfiguration.cs
      Interceptors/
        AuditableEntityInterceptor.cs
      Migrations/
      Seed/
        DatabaseSeeder.cs
    Files/
      LocalFileStorage.cs
      ImageSharpImageProcessor.cs
    Time/
      DateTimeProvider.cs
    DependencyInjection.cs

  GiaSach.Api/
    Controllers/
      V1/
        AuthController.cs
        BooksController.cs
        ReadingController.cs
        AnalyticsController.cs
        FilesController.cs
    Contracts/
      Requests/
      Responses/
    Middleware/
      GlobalExceptionMiddleware.cs
    Filters/
      ApiResponseFilter.cs
    Extensions/
      ServiceCollectionExtensions.cs
      ApplicationBuilderExtensions.cs
    Options/
      CorsOptions.cs
      SwaggerOptions.cs
    Program.cs
    appsettings.json
    appsettings.Development.json
```

## 5. Backend Layer Responsibilities

Domain:

- Contains enterprise rules, entities, enums, value objects, domain events.
- Does not depend on Application, Infrastructure, or API.
- Owns core concepts: User, Book, ReadingSession, Note, Quote, RefreshToken.

Application:

- Contains use cases.
- Uses CQRS-style commands and queries.
- Owns DTOs, validators, interfaces, Result pattern, response models.
- Depends only on Domain.

Infrastructure:

- Implements persistence, file storage, image processing, JWT, password hashing, external services.
- Depends on Application and Domain.

API:

- Thin HTTP layer.
- Handles routing, versioning, authentication, authorization, exception middleware, Swagger.
- Does not contain business logic.

## 6. Backend Production Foundations

API versioning:

- Route format: `/api/v1/books`
- Controller annotation: `ApiVersion("1.0")`
- Keep version-specific controllers under `Controllers/V1`.

Global exception handling:

- `GlobalExceptionMiddleware` catches exceptions.
- Converts exceptions to a standard `ApiResponse`.
- Logs unexpected exceptions with request context.

Response wrapper:

```json
{
  "success": true,
  "message": "Book created successfully.",
  "data": {},
  "errors": [],
  "traceId": "00-..."
}
```

Result pattern:

- Application handlers return `Result<T>`.
- Controllers convert `Result<T>` into HTTP responses.
- Avoid throwing exceptions for expected domain/application failures.

Validation:

- Use FluentValidation validators per command/request.
- Add MediatR pipeline behavior for validation.

Logging:

- Use Serilog.
- Log request path, method, status code, elapsed time, user id when available.
- Send structured logs to console in Docker; optionally to Seq later.

Authentication:

- Access token: short-lived JWT.
- Refresh token: stored hashed in PostgreSQL.
- Rotate refresh token on every refresh.
- Revoke token on logout.

## 7. Suggested Database Schema

```txt
users
  id uuid pk
  email varchar(320) unique not null
  password_hash text not null
  display_name varchar(120) not null
  avatar_url text null
  created_at timestamptz not null
  updated_at timestamptz null

refresh_tokens
  id uuid pk
  user_id uuid fk users.id
  token_hash text not null
  expires_at timestamptz not null
  revoked_at timestamptz null
  created_at timestamptz not null

books
  id uuid pk
  user_id uuid fk users.id
  title varchar(240) not null
  author varchar(180) not null
  description text null
  publisher varchar(180) null
  publish_year int null
  isbn varchar(32) null
  category varchar(120) null
  language varchar(64) null
  cover_image_url text null
  spine_image_url text null
  status int not null
  current_page int not null default 0
  total_pages int not null
  started_at timestamptz null
  finished_at timestamptz null
  last_read_at timestamptz null
  rating int null
  thoughts text null
  favorite_quote text null
  mood_after_reading varchar(120) null
  created_at timestamptz not null
  updated_at timestamptz null

reading_sessions
  id uuid pk
  book_id uuid fk books.id
  from_page int not null
  to_page int not null
  duration_minutes int not null
  read_at timestamptz not null
  created_at timestamptz not null

notes
  id uuid pk
  book_id uuid fk books.id
  page int null
  content text not null
  created_at timestamptz not null
  updated_at timestamptz null

quotes
  id uuid pk
  book_id uuid fk books.id
  page int null
  content text not null
  created_at timestamptz not null
  updated_at timestamptz null

stored_files
  id uuid pk
  owner_user_id uuid fk users.id
  file_name varchar(255) not null
  content_type varchar(120) not null
  storage_path text not null
  public_url text not null
  size_bytes bigint not null
  created_at timestamptz not null
```

Important indexes:

- `users.email` unique.
- `books.user_id`.
- `books.user_id, status`.
- `books.user_id, created_at`.
- `reading_sessions.book_id, read_at`.
- Full-text search later for `books.title`, `books.author`, `books.category`.

## 8. API Endpoint Planning

Authentication:

```txt
POST   /api/v1/auth/register
POST   /api/v1/auth/login
POST   /api/v1/auth/refresh-token
POST   /api/v1/auth/logout
GET    /api/v1/auth/me
```

Books:

```txt
GET    /api/v1/books?search=&status=&category=&sort=&page=&pageSize=
POST   /api/v1/books
GET    /api/v1/books/{bookId}
PUT    /api/v1/books/{bookId}
DELETE /api/v1/books/{bookId}
POST   /api/v1/books/{bookId}/cover
PATCH  /api/v1/books/{bookId}/progress
```

Reading:

```txt
GET    /api/v1/books/{bookId}/sessions
POST   /api/v1/books/{bookId}/sessions
GET    /api/v1/books/{bookId}/notes
POST   /api/v1/books/{bookId}/notes
PUT    /api/v1/books/{bookId}/notes/{noteId}
DELETE /api/v1/books/{bookId}/notes/{noteId}
GET    /api/v1/books/{bookId}/quotes
POST   /api/v1/books/{bookId}/quotes
DELETE /api/v1/books/{bookId}/quotes/{quoteId}
```

Analytics:

```txt
GET    /api/v1/analytics/summary
GET    /api/v1/analytics/timeline
GET    /api/v1/analytics/categories
GET    /api/v1/analytics/pages-read
```

Files:

```txt
GET    /api/v1/files/{fileId}
```

## 9. Frontend UI Architecture

Main shell:

- Left sidebar on desktop.
- Bottom navigation on mobile.
- Topbar with search, view mode switcher, theme toggle, profile menu.
- Dashboard routes are protected by auth middleware/client guard.

Primary pages:

- `/books`: management grid/list with filters and sorting.
- `/books/new`: create book.
- `/books/[bookId]`: detail, progress, notes, quotes, sessions.
- `/bookshelf`: immersive display modes: 3D carousel, cover flow, grid, stack.
- `/analytics`: reading summary and charts.
- `/timeline`: chronological reading history.
- `/settings`: profile and preferences.

Reusable components:

- `Button`, `Input`, `Textarea`, `Select`, `Dialog`, `DropdownMenu`, `Tabs`, `Badge`, `Skeleton`, `Progress`.
- `AppShell`, `Sidebar`, `Topbar`, `MobileNav`.
- `Book3D`, `BookCard`, `BookSpine`, `BookshelfCarousel`, `CoverFlow`, `GridBookshelf`, `StackView`.
- `EmptyState`, `ErrorState`, `LoadingState`.
- `PageTransition`, `FadeIn`, `Stagger`.

Dark mode foundation:

- Use Tailwind `dark` class strategy.
- Store theme in Zustand and localStorage.
- Define CSS variables in `globals.css`:
  - `--background`
  - `--foreground`
  - `--card`
  - `--border`
  - `--muted`
  - `--primary`
  - `--accent`

State management:

- TanStack Query for server state: books, profile, analytics, reading sessions.
- Zustand for client UI state: sidebar open, active bookshelf view, theme, auth token cache.

API client:

- Axios instance in `lib/api-client.ts`.
- Request interceptor attaches access token.
- Response interceptor handles 401 and refresh-token flow.
- Query keys centralized in `config/query-keys.ts`.

## 10. Package Requirements

Frontend dependencies:

```txt
next@latest
react@latest
react-dom@latest
typescript
tailwindcss
@tailwindcss/postcss
framer-motion
zustand
@tanstack/react-query
@tanstack/react-query-devtools
axios
zod
react-hook-form
@hookform/resolvers
lucide-react
clsx
tailwind-merge
class-variance-authority
next-themes
date-fns
```

Frontend dev dependencies:

```txt
eslint
eslint-config-next
prettier
prettier-plugin-tailwindcss
```

Backend NuGet packages:

```txt
Asp.Versioning.Mvc
Asp.Versioning.Mvc.ApiExplorer
Microsoft.AspNetCore.Authentication.JwtBearer
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Design
Npgsql.EntityFrameworkCore.PostgreSQL
FluentValidation
FluentValidation.DependencyInjectionExtensions
MediatR
AutoMapper
AutoMapper.Extensions.Microsoft.DependencyInjection
Serilog.AspNetCore
Serilog.Sinks.Console
Serilog.Sinks.Seq
SixLabors.ImageSharp
BCrypt.Net-Next
Swashbuckle.AspNetCore
```

Backend test packages:

```txt
xunit
xunit.runner.visualstudio
FluentAssertions
Moq
Microsoft.AspNetCore.Mvc.Testing
Testcontainers.PostgreSql
```

Notes:

- Next.js official docs recommend creating the app with `create-next-app@latest` and require Node.js 20.9 or newer.
- TailwindCSS current setup should use the latest Tailwind installation flow for Next.js, typically with `tailwindcss` and `@tailwindcss/postcss`.

## 11. Naming Conventions

General:

- Use English names in code.
- Use Vietnamese only for user-facing labels if desired.
- Keep domain names singular for entities and plural for collections/routes.

Frontend:

- Components: PascalCase file exports, kebab-case filenames.
  - `BookCard` in `book-card.tsx`.
- Hooks: `useSomething`.
  - `useBooks`, `useBookDetail`.
- Zustand stores: `*.store.ts`.
  - `auth.store.ts`, `ui.store.ts`.
- API modules: `*.api.ts`.
  - `books.api.ts`.
- Types: `*.types.ts`.
- Schemas: `*.schema.ts`.
- Routes: lowercase kebab-case.

Backend:

- Projects: `GiaSach.Api`, `GiaSach.Application`, `GiaSach.Domain`, `GiaSach.Infrastructure`.
- Entities: singular PascalCase.
  - `Book`, `ReadingSession`, `Quote`.
- Commands: imperative.
  - `CreateBookCommand`, `UpdateBookCommand`.
- Queries: descriptive.
  - `GetBooksQuery`, `GetDashboardSummaryQuery`.
- Handlers:
  - `CreateBookCommandHandler`.
- Validators:
  - `CreateBookCommandValidator`.
- DTOs:
  - `BookDto`, `BookDetailDto`, `CreateBookRequest`.
- Controllers:
  - `BooksController`, `AuthController`.
- Database tables:
  - snake_case plural: `books`, `reading_sessions`.
- Columns:
  - snake_case: `created_at`, `current_page`.

## 12. Setup Commands

Create workspace folders:

```powershell
mkdir apps
mkdir apps\web
mkdir apps\api
mkdir deploy
mkdir deploy\docker
mkdir deploy\compose
mkdir scripts
```

Frontend setup:

```powershell
cd apps
npx create-next-app@latest web --typescript --tailwind --eslint --app --src-dir --import-alias "@/*"
cd web
npm install framer-motion zustand @tanstack/react-query @tanstack/react-query-devtools axios zod react-hook-form @hookform/resolvers lucide-react clsx tailwind-merge class-variance-authority next-themes date-fns
npm install -D prettier prettier-plugin-tailwindcss
```

Backend setup:

```powershell
cd apps\api
dotnet new sln -n GiaSach
mkdir src
mkdir tests
cd src
dotnet new webapi -n GiaSach.Api
dotnet new classlib -n GiaSach.Application
dotnet new classlib -n GiaSach.Domain
dotnet new classlib -n GiaSach.Infrastructure
cd ..
dotnet sln GiaSach.sln add src\GiaSach.Api\GiaSach.Api.csproj
dotnet sln GiaSach.sln add src\GiaSach.Application\GiaSach.Application.csproj
dotnet sln GiaSach.sln add src\GiaSach.Domain\GiaSach.Domain.csproj
dotnet sln GiaSach.sln add src\GiaSach.Infrastructure\GiaSach.Infrastructure.csproj
dotnet add src\GiaSach.Application\GiaSach.Application.csproj reference src\GiaSach.Domain\GiaSach.Domain.csproj
dotnet add src\GiaSach.Infrastructure\GiaSach.Infrastructure.csproj reference src\GiaSach.Application\GiaSach.Application.csproj
dotnet add src\GiaSach.Infrastructure\GiaSach.Infrastructure.csproj reference src\GiaSach.Domain\GiaSach.Domain.csproj
dotnet add src\GiaSach.Api\GiaSach.Api.csproj reference src\GiaSach.Application\GiaSach.Application.csproj
dotnet add src\GiaSach.Api\GiaSach.Api.csproj reference src\GiaSach.Infrastructure\GiaSach.Infrastructure.csproj
```

Backend package installation:

```powershell
dotnet add src\GiaSach.Api package Asp.Versioning.Mvc
dotnet add src\GiaSach.Api package Asp.Versioning.Mvc.ApiExplorer
dotnet add src\GiaSach.Api package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src\GiaSach.Api package Serilog.AspNetCore
dotnet add src\GiaSach.Api package Serilog.Sinks.Console
dotnet add src\GiaSach.Api package Swashbuckle.AspNetCore

dotnet add src\GiaSach.Application package FluentValidation
dotnet add src\GiaSach.Application package FluentValidation.DependencyInjectionExtensions
dotnet add src\GiaSach.Application package MediatR
dotnet add src\GiaSach.Application package AutoMapper
dotnet add src\GiaSach.Application package AutoMapper.Extensions.Microsoft.DependencyInjection

dotnet add src\GiaSach.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add src\GiaSach.Infrastructure package Microsoft.EntityFrameworkCore.Design
dotnet add src\GiaSach.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add src\GiaSach.Infrastructure package SixLabors.ImageSharp
dotnet add src\GiaSach.Infrastructure package BCrypt.Net-Next
```

EF Core migration:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src\GiaSach.Infrastructure --startup-project src\GiaSach.Api
dotnet ef database update --project src\GiaSach.Infrastructure --startup-project src\GiaSach.Api
```

Run local development:

```powershell
docker compose -f deploy\compose\docker-compose.yml up -d postgres
cd apps\api
dotnet run --project src\GiaSach.Api
cd ..\web
npm run dev
```

## 13. Environment Configuration

Root `.env.example`:

```env
POSTGRES_DB=giasach
POSTGRES_USER=giasach
POSTGRES_PASSWORD=giasach_dev_password
POSTGRES_PORT=5432
API_PORT=5000
WEB_PORT=3000
```

Frontend `apps/web/.env.example`:

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000/api/v1
NEXT_PUBLIC_APP_NAME=Gia sach cua toi
```

Backend `apps/api/src/GiaSach.Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=giasach;Username=giasach;Password=giasach_dev_password"
  },
  "Jwt": {
    "Issuer": "GiaSach",
    "Audience": "GiaSach.Web",
    "Secret": "replace-with-a-long-development-secret",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 30
  },
  "FileStorage": {
    "RootPath": "storage",
    "PublicBaseUrl": "http://localhost:5000/files"
  }
}
```

## 14. Docker Support

Docker Compose services:

```txt
postgres
  image: postgres:16
  ports: 5432:5432
  volumes: postgres_data

api
  build: deploy/docker/api.Dockerfile
  ports: 5000:8080
  depends_on: postgres

web
  build: deploy/docker/web.Dockerfile
  ports: 3000:3000
  depends_on: api
```

Production notes:

- Do not bake secrets into Docker images.
- Use environment variables or secret manager.
- Configure CORS to allow only the deployed frontend origin.
- Store uploaded files in object storage for real production.
- Add health checks for API and PostgreSQL.

## 15. Development Roadmap

Phase 1 - Foundation:

- Create monorepo structure.
- Scaffold Next.js and .NET solution.
- Configure Docker Compose with PostgreSQL.
- Add API versioning, Swagger, Serilog, exception middleware, response wrapper.
- Add frontend providers, theme foundation, API client, query provider.

Phase 2 - Authentication:

- Register, login, refresh token, logout.
- JWT bearer authentication.
- Protected frontend routes.
- User profile endpoint.

Phase 3 - Books:

- Book CRUD.
- Search, filter, sort, pagination.
- Cover upload.
- CSS-based `Book3D` component.

Phase 4 - Reading Tracking:

- Progress update.
- Reading sessions.
- Notes and quotes.
- Timeline page.

Phase 5 - Analytics:

- Dashboard summary.
- Reading streak.
- Most-read category and author.
- Pages-read chart.

Phase 6 - Polish and Production:

- Responsive UI pass.
- Animation performance pass.
- Tests.
- Docker production build.
- CI pipeline.
- Object storage integration.

## 16. Recommended Initial Implementation Order

1. Scaffold backend solution and frontend app.
2. Add Docker Compose PostgreSQL.
3. Implement shared backend primitives: `Result`, `Error`, `ApiResponse`, global exception middleware.
4. Implement authentication.
5. Implement books CRUD.
6. Implement frontend auth flow and books list.
7. Add bookshelf display modes.
8. Add reading sessions, notes, quotes.
9. Add analytics.
10. Harden with tests, logging, Docker production build, and CI.
