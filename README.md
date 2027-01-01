[![Recipe Journal — your personal digital cooking journal. View Application.](docs/images/readme-header.png)](https://kitchen-recipe-journal.netlify.app)

![Application workflow: Categories → Recipes → History → Entry. Hosting and deployment: Visual Studio → Netlify → iPhone.](docs/images/readme-workflow.png)

## Documentation

[![Version 1 — Technical Documentation (PDF): application design, architecture, database, hosting, deployment, and testing.](docs/images/readme-technical.png)](docs/RecipeJournal_Version1_Technical_Documentation.pdf)

[![Version 2 — User Guide (PDF): step-by-step instructions for using Recipe Journal.](docs/images/readme-user-guide.png)](docs/RecipeJournal_Version2_User_Guide.pdf)

## Project Background

I developed Recipe Journal because I enjoy cooking
and baking, and wanted a simple way to record my
recipes and track improvements each time I cook.

Instead of overwriting an existing recipe, users
can save individual cooking attempts and compare
their previous results.

## Key Features

- Organize recipes by category
- Record ingredients and cooking instructions
- Track cooking history
- Add personal notes and ratings
- Copy a previous entry without losing its history
- Store recipes locally using IndexedDB
- PWA support for mobile installation

## Design Inspiration

The application was inspired by traditional paper
recipe cards, using warm paper colors, terracotta
accents, and a simple journal-style layout.

## Technology Stack

| Component | Technology |
|---|---|
| Language | C# |
| Framework | .NET 11 |
| Frontend | Blazor WebAssembly |
| Styling | CSS |
| Database | IndexedDB |
| Database Integration | JavaScript Interop |
| Application Type | PWA |
| Hosting | Netlify Drop |
| Development Tool | Visual Studio |
| Version Control | Git / GitHub |

## Application Architecture

- Presentation Layer
- Service Layer
- Repository Layer
- IndexedDB Storage

## Hosting and Deployment

The application is deployed using Netlify Drop.

Deployment workflow:

Visual Studio → Release Publish → Netlify → Browser

Application URL:
https://kitchen-recipe-journal.netlify.app

Recipe data is stored locally on the user's device.

## Future Improvements

- Recipe photos
- Data backup and restore
- Recipe search
- Cross-device synchronization

## Developer

Sunny Smith — Software Engineer
