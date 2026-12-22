# DevSecOps Demo

A small .NET 10 API with a secure CI pipeline in GitHub Actions.

![Pipeline](https://github.com/chkishore07/devsecops/actions/workflows/devsecops.yml/badge.svg)

| Stage | Tool |
|---|---|
| Unit tests | xUnit |
| SCA | NuGet Audit, Dependabot |
| SAST | CodeQL |
| DAST | OWASP ZAP |

## Run locally
    dotnet test
    dotnet run --project src/DemoApi

## Next
Deployment to Azure App Service.