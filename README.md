# BlazorWebApp

A Microsoft Blazor Web Application built with .NET 10, demonstrating interactive server-side rendering capabilities.

## Overview

This is a standard Blazor Web App using the **Interactive Server** render mode. It combines server-side rendering with real-time interactivity via SignalR connections, allowing C# code to handle UI events on the server.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later
- An IDE such as Visual Studio 2022, VS Code, or JetBrains Rider

## Getting Started

### Run the Application

```bash
cd BlazorWebApp
dotnet run
```

The application will start and be accessible at:
- `https://localhost:7130` (HTTPS)
- `http://localhost:5006` (HTTP)

### Development Mode

For hot reload during development:

```bash
dotnet watch run
```

## Project Structure

```
BlazorWebApp/
├── BlazorWebApp.csproj          # Project file targeting .NET 10
├── Program.cs                   # Application entry point and service configuration
├── appsettings.json             # Application configuration (includes DB connection)
├── appsettings.Development.json # Development-specific configuration
├── Data/
│   └── TranProcessingDbContext.cs # Entity Framework DbContext
├── Models/
│   └── TranProcessing.cs        # Entity model for tranprocessing table
├── Components/
│   ├── App.razor                # Root HTML document component
│   ├── Routes.razor             # Router configuration
│   ├── _Imports.razor           # Global using directives for Razor components
│   ├── Layout/
│   │   ├── MainLayout.razor     # Main page layout template
│   │   ├── MainLayout.razor.css # Scoped styles for MainLayout
│   │   ├── NavMenu.razor        # Navigation sidebar component
│   │   ├── NavMenu.razor.css    # Scoped styles for NavMenu
│   │   ├── ReconnectModal.razor # SignalR reconnection UI
│   │   └── ReconnectModal.razor.css
│   └── Pages/
│       ├── Home.razor           # Home page (/)
│       ├── Counter.razor        # Interactive counter demo (/counter)
│       ├── Weather.razor        # Weather data demo (/weather)
│       ├── DatabaseTest.razor   # Database connection test (/database-test)
│       ├── TranProcessingCrud.razor # CRUD operations (/tranprocessing)
│       ├── Error.razor          # Error handling page
│       └── NotFound.razor       # 404 page
└── wwwroot/
    ├── app.css                  # Global application styles
    ├── favicon.png              # Site favicon
    └── lib/                     # Third-party libraries (Bootstrap)
```

## Database Connection

This application connects to a Microsoft SQL Server database using Entity Framework Core.

### Configuration

The database connection is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "TranProcessingDb": "Server=MARKK-1;Database=tranprocessor;User Id=tranprocessor_app;Password=***;TrustServerCertificate=True;Encrypt=True;"
  }
}
```

### CRUD Operations

The application provides full CRUD (Create, Read, Update, Delete) functionality for the `tranprocessing` table:

| Operation | Description |
|-----------|-------------|
| **Add** | Create new transaction records |
| **Edit** | Modify existing records |
| **Update** | Save changes to the database |
| **Delete** | Remove records from the database |

Access the CRUD interface at `/tranprocessing` or via the **Transactions** menu item.

## Key Components

### Program.cs

The application entry point configures services and middleware:

```csharp
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
```

- **AddRazorComponents()** - Registers Razor component services
- **AddInteractiveServerComponents()** - Enables Interactive Server render mode

### App.razor

The root component that defines the HTML document structure, including:
- Bootstrap CSS framework
- Application stylesheets
- Blazor framework scripts
- `<Routes />` component for page rendering
- `<ReconnectModal />` for SignalR connection status

### Routes.razor

Configures client-side routing:
- Scans the assembly for routable components (`@page` directive)
- Sets `MainLayout` as the default layout
- Handles 404 (Not Found) scenarios

### Pages

| Page | Route | Description |
|------|-------|-------------|
| **Home.razor** | `/` | Landing page with welcome message |
| **Counter.razor** | `/counter` | Interactive counter demonstrating event handling with `@onclick` and `@rendermode InteractiveServer` |
| **Weather.razor** | `/weather` | Demonstrates async data loading with `[StreamRendering]` attribute |
| **DatabaseTest.razor** | `/database-test` | Test SQL Server database connection |
| **TranProcessingCrud.razor** | `/tranprocessing` | Full CRUD interface for transaction records |

## Render Modes

This application uses two render modes:

### Static Server Rendering (SSR)
Default mode for pages. HTML is rendered on the server and sent to the client. No interactivity without additional configuration.

### Interactive Server
Enabled via `@rendermode InteractiveServer` directive. Provides:
- Real-time UI updates via SignalR
- Server-side event handling
- Full access to server resources

Example from `Counter.razor`:
```razor
@page "/counter"
@rendermode InteractiveServer

<button @onclick="IncrementCount">Click me</button>

@code {
    private int currentCount = 0;
    private void IncrementCount() => currentCount++;
}
```

## Streaming Rendering

The `Weather.razor` page demonstrates streaming rendering with the `[StreamRendering]` attribute:

```razor
@attribute [StreamRendering]
```

This allows the page to:
1. Render immediately with a loading state
2. Stream updated content as async data becomes available
3. Provide better perceived performance for data-heavy pages

## Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## Styling

- **Bootstrap 5** - Included for responsive layout and UI components
- **Scoped CSS** - Component-specific styles via `.razor.css` files
- **Global CSS** - Application-wide styles in `wwwroot/app.css`

## Adding New Pages

1. Create a new `.razor` file in `Components/Pages/`
2. Add the `@page` directive with the route:
   ```razor
   @page "/my-page"
   
   <PageTitle>My Page</PageTitle>
   
   <h1>My New Page</h1>
   ```
3. Optionally add to navigation in `NavMenu.razor`

## Adding Interactivity

To make a component interactive, add the render mode directive:

```razor
@rendermode InteractiveServer
```

Then use event handlers and state:

```razor
<button @onclick="HandleClick">Click</button>

@code {
    private void HandleClick()
    {
        // Handle the event
    }
}
```

## Building for Production

```bash
dotnet publish -c Release -o ./publish
```

The published output will be in the `./publish` directory.

## Additional Resources

- [Blazor Documentation](https://learn.microsoft.com/aspnet/core/blazor/)
- [Blazor Render Modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes)
- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core/)

## License

This project is created from the official Microsoft Blazor template.
