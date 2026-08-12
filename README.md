# Instruments Application

API .NET 9 para importar exportaciones CSV de Mastersizer 2000 y Mastersizer 3000,
normalizarlas a un modelo canónico y almacenarlas en SQL Server.

## Arquitectura

- `Instruments.Domain`: agregado de análisis e importación.
- `Instruments.Application`: casos de uso CQRS con MediatR y Result Pattern.
- `Instruments.Infrastructure`: parsers CSV, EF Core, repositorio y Unit of Work.
- `Instruments.Api`: Minimal APIs para importar y consultar análisis.
- `Instruments.Tests`: pruebas del comportamiento específico de ambos formatos.

## Modelo SQL

- `InstrumentImports`: auditoría del archivo y cantidad de registros.
- `AnalysisRecords`: columnas canónicas y metadatos del instrumento.
- `DistributionPoints`: bins granulométricos ordenados; admite tamaños desconocidos de MS2000.
- `RawFields`: valores originales para trazabilidad sin pérdida.

Todas las filas de un archivo se guardan mediante un único `SaveChangesAsync`, por lo que la
importación es atómica. Los puntos y campos originales tienen claves únicas por análisis.

## Ejecución

Requisitos: SDK .NET 9 y SQL Server. Ajustar `ConnectionStrings:InstrumentsDatabase` en
`src/Instruments.Api/appsettings.json` o mediante variables de entorno.

```powershell
dotnet restore InstrumentsApplication.sln
dotnet run --project src/Instruments.Api/Instruments.Api.csproj
```

En ambiente `Development`, EF Core crea el esquema si no existe. Para importar:

```powershell
curl.exe -k -F "file=@C:\ruta\export.csv" https://localhost:7174/api/imports
```

El endpoint acepta ambos formatos, con un máximo de 20 MB:

- `POST /api/imports`
- `GET /api/analyses/{id}`

## Diferencias de los CSV resueltas

- MS2000: Windows-1252/Latin-1, coma como delimitador y punto decimal.
- MS3000: UTF-16 LE, punto y coma como delimitador y coma decimal.
- MS3000 exporta `D [4;3]` sin comillas; el parser recompone ese encabezado.
- MS2000 no etiqueta sus 100 bins; se conserva su ordinal y un tamaño `null`.
