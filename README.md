# actions-demo

Małe API w .NET 10 do nauki GitHub Actions.

| Cel | Polecenie |
|---|---|
| Build | `dotnet build -c Release` |
| Testy | `dotnet test -c Release` |
| Uruchomienie | `dotnet run --project src/ActionsDemo.Api` |
| Obraz | `docker build -t actions-demo .` |

Adresy: `/health`, `/fahrenheit/{celsius}`. W kontenerze port 8080.
