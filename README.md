# PageWise Blog

A modern blog platform built with Angular 19 and .NET 8, featuring a Hebrew RTL design based on Figma specifications.

## 🚀 Technologies

### Frontend
- **Angular 19** - Modern frontend framework with signals and standalone components
- **TypeScript** - Type-safe development
- **SCSS** - Centralized design system with variables and mixins
- **RxJS** - Reactive programming for data handling

### Backend
- **.NET 8** - Web API with clean architecture
- **Entity Framework Core 8** - ORM with code-first approach
- **Serilog** - Structured logging
- **SQL Server** - Database (with InMemory fallback for development)

## 📁 Project Structure

```
PageWise/
├── Backend/
│   ├── PageWise.API/           # Web API layer
│   │   ├── Controllers/        # API endpoints
│   │   └── Program.cs          # App configuration
│   ├── PageWise.Core/          # Domain layer
│   │   ├── Entities/           # Domain entities
│   │   ├── DTOs/               # Data transfer objects
│   │   └── Interfaces/         # Abstractions
│   ├── PageWise.Infrastructure/ # Data layer
│   │   ├── Data/               # DbContext
│   │   ├── Repositories/       # Data access
│   │   └── Services/           # Business logic
│   └── Database/
│       └── schema.sql          # SQL schema & seed data
│
└── Frontend/
    └── src/
        ├── app/
        │   ├── core/           # Services, models
        │   ├── features/       # Page components
        │   └── shared/         # Shared components
        ├── styles/             # SCSS variables & mixins
        └── environments/       # Environment configs
```

## 🎨 Design System

The project uses a centralized SCSS configuration for consistent styling:

### Colors
```scss
// Brand Colors
$color-primary: #582A80;
$color-primary-dark: #33337A;
$color-primary-accent: #D9CEFF;

// Accent Colors
$color-accent: #EE9591;

// Text Colors
$color-text-primary: #21272A;
$color-text-secondary: #585760;
```

### Typography
- **Playfair Display** - Logo
- **Assistant** - Primary Hebrew font
- **Roboto** - Navigation
- **Work Sans** - Body text

## 🔧 Setup & Running

### Prerequisites
- Node.js 18+
- .NET 8 SDK
- SQL Server (optional, uses InMemory by default)

### Backend Setup
```bash
cd Backend
dotnet restore
dotnet build
dotnet run --project PageWise.API
```

The API will run on `http://localhost:5000`

### Frontend Setup
```bash
cd Frontend
npm install
npm start
```

The app will run on `http://localhost:4200`

## 📊 Features

### Blog Page
- Paginated blog post listing
- Category filtering
- Search functionality
- RTL Hebrew support
- Responsive design

### Article Page
- Full article content
- Author information
- SEO metadata
- Structured data (JSON-LD)

### SEO
- Meta tags management
- Open Graph tags
- Twitter Card tags
- Canonical URLs
- Structured data for Blog and Articles

### Logging
- Serilog integration (backend)
- Custom LoggerService (frontend)
- Structured log format
- File and console outputs

### Analytics (Commented)
- Google Analytics 4 integration
- Page view tracking
- Event tracking
- Article view tracking
- Search tracking

## 🔌 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/blog/posts` | Get paginated posts |
| GET | `/api/blog/posts/{slug}` | Get post by slug |
| GET | `/api/blog/categories` | Get all categories |
| GET | `/api/blog/page-data` | Get combined page data |
| GET | `/api/blog/user/header` | Get user header info |
| GET | `/api/seo/post/{slug}` | Get post SEO metadata |
| GET | `/api/seo/blog` | Get blog page SEO |
| GET | `/health` | Health check |

## 📝 Configuration

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""  // Empty uses InMemory
  },
  "Seo": {
    "BaseUrl": "https://pagewise.com"
  },
  "GoogleAnalytics": {
    "TrackingId": "G-XXXXXXXXXX",
    "Enabled": false
  }
}
```

### Frontend (environment.ts)
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',
  googleAnalyticsId: 'G-XXXXXXXXXX',
  enableAnalytics: false
};
```

## 🔒 Code Quality

- **OOP Principles** - Abstract base classes, interfaces
- **SOLID** - Dependency injection, single responsibility
- **DRY** - Shared mixins, reusable components
- **Clean Architecture** - Separated layers

## 📱 Responsive Design

The application is fully responsive with breakpoints:
- Mobile: < 576px
- Tablet: 768px
- Desktop: 1200px
- Wide: 1440px

## 🌐 RTL Support

Full right-to-left support for Hebrew:
- `dir="rtl"` on HTML
- RTL-aware CSS with flexbox
- Proper text alignment

## 📄 License

MIT
