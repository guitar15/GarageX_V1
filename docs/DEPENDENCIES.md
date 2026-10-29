# GarageX — Verified dependencies

Verification date: 2026-10-09, Windows10 x64. Exact SDK is pinned in global.json; package versions are pinned in project files with packages.lock.json; frontend uses package-lock.json; dotnet-ef is pinned in dotnet-tools.json.

| Component | Actual selected version | Verification |
| --- | --- | --- |
| .NET SDK | 10.0.401 | dotnet --info; pinned SDK; build passed |
| ASP.NET/.NET runtime | 10.0.12 | installed host and net10.0 tests/API execution |
| C# | 14.0 | explicit LangVersion and evaluated MSBuild property |
| EF Core / Relational / Design | 9.0.20 | exact dependency graph, migration generation/application, read/write/concurrency |
| Pomelo MariaDB provider | 9.0.0 | stable registry release, official matrix, executable spike |
| MySqlConnector | 2.4.0 | resolved lockfile and real MariaDB connection |
| dotnet-ef | 9.0.20 | local tool restore and migration commands |
| MariaDB | 11.4.13 | SELECT VERSION assertion on portable Windows runtime |
| Serilog.AspNetCore | 10.0.0 | API startup and structured JSON logging |
| Test SDK / xUnit / VS runner | 18.10.1 / 2.9.3 / 3.1.5 | backend tests executed |
| ASP.NET MVC Testing | 10.0.12 | WebApplicationFactory HTTP test executed |
| Node / npm | 24.21.0 / 11.19.0 | installed versions, npm ci/build |
| TypeScript / Vite | 7.0.2 / 8.3.4 | typecheck and production bundle build |
| Tailwind / Vite plugin | 4.3.3 / 4.3.3 | compiled CSS and responsive browser inspection |
| Playwright CLI | 0.1.22 | browser checks via pinned npx tool, not a production dependency |

## Compatibility findings

The [Pomelo compatibility matrix](https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql#compatibility) lists Pomelo9 for EF9 and .NET8+, including MariaDB11.4 in its tested server family. This project additionally proves the selected patch combination on net10.0 with a local executable spike. It does not claim that Pomelo9 supports EF10. The source fixed .NET10/C#14 but did not fix an EF major version.

[Microsoft EF9 documentation](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/whatsnew) states support ends2026-11-10. Production selection must be revisited before that date and before release; a passing local build does not extend vendor support.

Frontend setup follows [Tailwind's Vite integration](https://tailwindcss.com/docs/installation/using-vite) and [Vite prerequisites](https://vite.dev/guide/). Registry engine metadata for Vite8.3.4 accepts Node20.19+ or22.12+; the installed Node24.21.0 passed actual install/build. package.json pins this tested local version, not an unverified latest claim.

## Database artifacts

[MariaDB release API](https://downloads.mariadb.org/rest-api/mariadb/11.4/) supplied version11.4.13 and the Windows archive checksum. Verified portable archive SHA256:

```
d62986d433eeebfde218560b276103831604a61e929e87f1a17f5aebd80257e2
```

The official Docker registry returned HTTP200 for library/mariadb:11.4.13. compose.yaml pins its manifest digest:

```
sha256:1292844148b311e4ed4300022a996d39083f415a963e970cf47cad1b3b18e3a6
```

Manifest availability is verified; container execution is Not Run because Docker is absent. No container compatibility result is inferred from the Windows portable test.

NuGet transitive vulnerability scan and npm audit reported no known vulnerabilities from their configured sources at verification time. This is not a full security or license audit.
## Authentication dependency

Microsoft.AspNetCore.Authentication.JwtBearer 10.0.12 is now directly pinned. NuGet lockfiles include its transitive IdentityModel dependencies. The rest of the verified Foundation version set is unchanged. Local compatibility does not remove the EF9 support deadline.
