# Enterprise Service e Aplicacoes Distribuidas

![Enterprise Service e Aplicacoes Distribuidas preview](readme.png)

Enterprise Service e Aplicacoes Distribuidas is an educational ASP.NET project focused on enterprise services and distributed application patterns.

## Technologies

- ASP.NET Web Forms
- C#
- IIS Express or IIS
- HTML/CSS/JavaScript

## Installation / Setup

1. Open the web project in Visual Studio.
1. Restore any NuGet packages referenced by `packages.config` if Visual Studio does not do it automatically.
1. Use IIS Express or a local IIS profile to run the application.

## Usage

1. Start the project from Visual Studio with IIS Express or your configured IIS profile.
1. Open the default page in a browser and navigate through the available pages and data views.
1. Use the application as a reference implementation, legacy system, or modernization candidate.

## Project Structure

- `App_Code/` - shared server-side classes and helper logic.
- `App_Data/` - local application data and storage files.
- `*.aspx` and `*.aspx.cs` - pages and their code-behind files.

## Contributing

Contributions are welcome. A good contribution workflow is:

1. Fork the repository.
2. Create a focused branch for your improvement or fix.
3. Document the motivation for the change and keep the code consistent with the existing stack.
4. Open a pull request with context, screenshots, or sample data when relevant.

## License

This project is distributed under the MIT License unless a different license is explicitly added to the repository later.

## Contact / Additional Links

If you want to discuss the project, propose an improvement, or report an issue, use the GitHub repository discussion and issue features associated with this project.

## Suggested Challenges

- Separate presentation, business, and data access concerns more clearly.
- Add automated tests around the main service and page workflows.
- Introduce API endpoints or integration examples for distributed scenarios.
