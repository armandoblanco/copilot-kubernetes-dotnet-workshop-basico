# Instrucciones para GitHub Copilot - Contoso Gobierno (.NET + Kubernetes)

## Idioma
- **Código fuente:** inglés (clases, métodos, variables, propiedades)
- **Documentación, comentarios y UI:** español
- **Manifiestos YAML:** inglés con comentarios en español

## Stack Tecnológico
- .NET 8, ASP.NET Core MVC
- Datos en memoria (sin Entity Framework, sin base de datos)
- Docker para containerización (multi-stage builds)
- Kubernetes (Minikube local, AKS para producción)

## Estándares de Código
- Seguir convenciones de C# y .NET (PascalCase para métodos/propiedades, camelCase para variables locales)
- Mantener el código simple y legible - esto es un workshop, no una app de producción
- Cada controlador y servicio debe tener comentarios XML en español
- Usar `record` para DTOs simples cuando sea apropiado

## Contexto del Proyecto
Este es un portal de trámites ciudadanos para Contoso Gobierno (entidad ficticia). La aplicación:
- Muestra un catálogo de trámites gubernamentales (acta de nacimiento, licencia, etc.)
- Almacena datos en memoria con datos de ejemplo precargados
- Debe ser containerizable con Docker y desplegable en Kubernetes
- La especificación técnica está en `doc/spec.md`

## Kubernetes
- Los manifiestos YAML van en la carpeta `k8s/`
- Incluir siempre: liveness/readiness probes, resource limits, labels estándar
- Namespace: `contoso-gobierno`
- Para Minikube: imagePullPolicy Never, Service tipo NodePort
- Para AKS: imagePullPolicy Always, Service tipo LoadBalancer
