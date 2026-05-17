You are a senior full-stack architect and UI/UX engineer.

I want you to build a premium web application called:

"My Bookshelf" (Giá sách của tôi)

The purpose of the application is:

- Manage personal books
- Track reading progress
- Store notes and thoughts after reading
- Display books in beautiful 3D bookshelf views

The application should feel like:

- Steam Library
- Apple Cover Flow
- Premium digital bookshelf

==================================================
TECH STACK
==================================================

Frontend:

- Next.js
- TypeScript
- TailwindCSS
- Framer Motion
- Zustand
- TanStack Query

Backend:

- ASP.NET Core Web API (.NET 9)
- Clean Architecture
- Entity Framework Core
- SQL Server
- JWT Authentication

==================================================
UI/UX STYLE
==================================================

The design must be:

- Dark mode
- Modern
- Minimal
- Premium
- Cinematic
- Smooth animations
- Elegant shadows
- 3D perspective effects

Books must feel physical and realistic.

==================================================
CORE FEATURES
==================================================

Authentication:

- Register
- Login
- JWT auth
- Refresh token

Books:

- CRUD books
- Upload cover image
- Reading progress
- Rating
- Thoughts
- Favorite quotes

Reading Tracking:

- Current page
- Progress percentage
- Start date
- Finish date
- Reading sessions

Analytics:

- Total books
- Reading streak
- Most read category
- Pages read

==================================================
BOOK DISPLAY MODES
==================================================

1. 3D Bookshelf Carousel

- Horizontal scrolling
- Perspective transform
- Books slightly rotated
- Smooth hover animation

2. Cover Flow

- Center book highlighted
- Side books rotated
- Animated transitions

3. Grid Bookshelf

- Multiple books
- Responsive layout

4. Timeline View

- Books displayed by reading date
- Elegant timeline design

5. Stack View

- Books layered in depth

==================================================
BOOK 3D RENDERING
==================================================

When user uploads a cover image:

- Generate book spine automatically
- Use CSS perspective and rotateY
- Fake 3D effect without ThreeJS initially

Book component structure:

- Cover
- Spine
- Shadow
- Hover animation

==================================================
PROJECT STRUCTURE
==================================================

Frontend:

- Feature-based folder structure
- Reusable UI components
- Responsive layouts

Backend:

- Clean Architecture
- CQRS if needed
- Repository pattern
- Service layer
- DTO mapping

==================================================
IMPORTANT REQUIREMENTS
==================================================

- Write clean and scalable code
- Use TypeScript strictly
- Use reusable components
- Add smooth animations
- Use modern UI patterns
- Optimize rendering performance
- Mobile responsive
- Keep code production-ready

==================================================
FIRST TASK
==================================================

Generate:

1. Full project folder structure
2. Database schema
3. Backend architecture
4. Frontend architecture
5. Main UI layout
6. Reusable components list
7. API endpoint planning
8. Development roadmap

After that:
Start implementing the project step-by-step.
