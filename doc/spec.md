# Especificación Técnica - Contoso Gobierno Web

## Descripción
Portal web de trámites ciudadanos para Contoso Gobierno. Permite a ciudadanos consultar el catálogo de trámites disponibles, ver requisitos, costos y tiempos estimados.

## Arquitectura
- **Tipo:** Aplicación monolítica ASP.NET Core MVC
- **Framework:** .NET 8
- **Datos:** En memoria (diccionario estático, sin base de datos)
- **Frontend:** Vistas Razor con Bootstrap 5 (sin frameworks JS)
- **API:** Endpoints REST para consumo programático

## Entidades

### Tramite
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Nombre | string | Nombre del trámite |
| Categoria | string | Categoría (Identificación, Vehículos, Construcción, etc.) |
| Descripcion | string | Descripción detallada |
| Requisitos | List<string> | Lista de documentos/requisitos |
| Costo | decimal | Costo en pesos |
| TiempoEstimado | string | Tiempo estimado de resolución |

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/` | Página principal con catálogo de trámites |
| GET | `/api/tramites` | Lista todos los trámites (JSON) |
| GET | `/api/tramites/{id}` | Detalle de un trámite (JSON) |

## Stack
- .NET 8 (ASP.NET Core MVC)
- Bootstrap 5 (CDN)
- Docker (multi-stage build)
- Kubernetes (Minikube local, AKS producción)
