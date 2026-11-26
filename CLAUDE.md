# ShipLog
Release tracking API: records which app version is deployed to which environment,
compares environments, and pulls release notes from the GitHub API.

## Stack
- .NET 10, ASP.NET Core (controllers), EF Core + SQLite, xUnit
- CI/CD: Jenkins (Docker); deploys to Linux (systemd + Bash) and Windows (Windows Service + PowerShell)
- Layers: Controllers (HTTP only) → Services (logic) → EF Core DbContext (data)
- Models: Application, DeployTarget (not "Environment", which clashes with System.Environment), Deployment

## How to work with me (Walter)
- I'm learning C#. I know Java well, so explain C# concepts by comparing them to Java/Spring.
- Explain your plan before writing code.
- I write the core logic myself: models, controllers, compare logic, tests, Jenkinsfile.
  Leave TODO(human) markers for those parts instead of writing them for me.
- You can write boilerplate: config, Docker, project setup.
- After any change, explain what you changed and why.