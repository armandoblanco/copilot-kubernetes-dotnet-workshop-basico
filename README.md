# ☸️ Workshop Basico: .NET en Kubernetes con GitHub Copilot

## De localhost a Kubernetes con asistencia de IA

![GitHub Copilot](https://img.shields.io/badge/GitHub%20Copilot-Enabled-green)
![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![Docker](https://img.shields.io/badge/Docker-Enabled-blue)
![Kubernetes](https://img.shields.io/badge/Kubernetes-Minikube-326CE5)
![Duración](https://img.shields.io/badge/Duración-2%20horas-red)

---

## 📋 Tabla de Contenidos

- [Introducción](#-introducción)
- [GitHub Copilot: Conceptos Fundamentales](#-github-copilot-conceptos-fundamentales)
- [Pre-requisitos](#️-pre-requisitos)
- [Agenda del Workshop](#-agenda-del-workshop)
- [Ejercicio 1: Conocer y Extender la App .NET](#-ejercicio-1-conocer-y-extender-la-app-net-30-35-min)
- [Ejercicio 2: Containerizar con Docker](#-ejercicio-2-containerizar-con-docker-20-25-min)
- [Ejercicio 3: Desplegar en Minikube](#-ejercicio-3-desplegar-en-minikube-25-30-min)
- [Bonus: Despliegue en Azure Kubernetes Service (AKS)](#-bonus-despliegue-en-azure-kubernetes-service-aks)
- [Referencia Rápida](#-referencia-rápida)
- [Recursos Adicionales](#-recursos-adicionales)

---

## 🎯 Introducción

Este workshop práctico de **2 horas** te guiará en el proceso completo de llevar una aplicación web .NET 8 desde tu máquina local hasta un clúster de Kubernetes, todo asistido por **GitHub Copilot**.

El repositorio incluye una **aplicación .NET 8 funcional** como punto de partida. Tu trabajo será entenderla, extenderla, containerizarla y desplegarla, todo con la ayuda de Copilot y un **agente especializado en Kubernetes**.

Aprenderás a:

- ✅ Usar GitHub Copilot para entender y extender código .NET existente
- ✅ Configurar **Instructions, Agents y Skills** para guiar a Copilot
- ✅ Invocar un **agente experto en Kubernetes** para tareas de infraestructura
- ✅ Containerizar una app .NET con Docker
- ✅ Crear manifiestos YAML de Kubernetes
- ✅ Desplegar en Minikube (local)
- ✅ Documentar el camino hacia Azure Kubernetes Service (AKS)

### Escenario: Contoso Gobierno 🏛️

**Contoso Gobierno** necesita modernizar un portal web de trámites ciudadanos. El equipo decidió migrar a contenedores y Kubernetes para ganar escalabilidad y portabilidad. Tu misión es preparar la aplicación para ese viaje.

### El Viaje: De localhost a la Nube

Este es el camino que recorrerás durante el workshop, cada fase construye sobre la anterior:

```mermaid
graph LR
    A["🖥️ <b>localhost</b><br/>dotnet run<br/>Ejercicio 1"] --> B["🐳 <b>Docker</b><br/>Contenedor local<br/>Ejercicio 2"]
    B --> C["☸️ <b>Minikube</b><br/>K8s local<br/>Ejercicio 3"]
    C --> D["☁️ <b>AKS</b><br/>Azure producción<br/>Bonus"]

    style A fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px,color:#000
    style B fill:#e3f2fd,stroke:#1565c0,stroke-width:2px,color:#000
    style C fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px,color:#000
    style D fill:#fff3e0,stroke:#e65100,stroke-width:2px,color:#000
```

### Estándares del Proyecto

| Aspecto | Estándar |
|---------|----------|
| Framework | .NET 8 (ASP.NET Core MVC) |
| Idioma código | Inglés (clases, métodos, variables) |
| Idioma docs | Español (comentarios, documentación, UI) |
| Contenedores | Docker |
| Orquestación | Kubernetes (Minikube local, AKS en Azure) |
| Datos | En memoria (sin base de datos) |
| CI/CD | GitHub Actions (bonus) |

### Estructura del Repositorio

```
workshop-copilot-k8s/
├── .github/
│   ├── copilot-instructions.md      ← Reglas globales para Copilot
│   ├── agents/
│   │   └── kubernetes-expert.md     ← Agente experto en Kubernetes
│   └── instructions/                ← (para futuras instrucciones específicas)
├── doc/
│   └── spec.md                      ← Especificación técnica del proyecto
├── src/
│   └── ContosoGobierno.Web/         ← Aplicación .NET 8 (código base)
│       ├── Controllers/
│       ├── Models/
│       ├── Views/
│       ├── Program.cs
│       └── ContosoGobierno.Web.csproj
├── k8s/                             ← Manifiestos de Kubernetes (los crearás)
├── Dockerfile                       ← (lo crearás con Copilot)
├── .dockerignore                    ← (lo crearás con Copilot)
└── README.md                        ← Este archivo
```

---

## 🧠 GitHub Copilot: Conceptos Fundamentales

### Modos de Copilot Chat

GitHub Copilot tiene tres modos principales:

| Modo | Ícono | Qué hace | Cuándo usarlo |
|------|-------|----------|---------------|
| **Ask** | 💬 | Solo responde preguntas, NO modifica archivos | Explorar, entender, planificar |
| **Agent** | 🤖 | PUEDE crear y modificar archivos | Implementar, crear código, refactorizar |
| **Plan** | 📋 | Genera un plan antes de ejecutar | Tareas complejas multi-archivo |

> ⚠️ La interfaz de los modos puede variar según tu versión de VS Code. Consulta con el instructor si ves algo diferente.

### Cómo guiar a GitHub Copilot: Instructions, Agents y Skills

GitHub Copilot no solo lee tu código. También lee archivos especiales que influyen en cómo genera código. Este proyecto usa los tres mecanismos:

#### 1️⃣ Instructions: Reglas globales del proyecto

**Archivo:** `.github/copilot-instructions.md`

Son las reglas que se aplican **automáticamente siempre** que usas Copilot Chat en este workspace. Aquí defines estándares de código, idioma, convenciones y contexto general.

```markdown
# Ejemplo de copilot-instructions.md
- Código en inglés, documentación en español
- .NET 8, ASP.NET Core MVC
- Datos en memoria, sin Entity Framework
```

> 💡 Solo puede haber **un** archivo de instrucciones globales. Se aplica a todas las interacciones sin necesidad de invocarlo.

#### 2️⃣ Agents: Asistentes especializados que invocas por nombre

**Carpeta:** `.github/agents/*.md`

Cada archivo `.md` en esta carpeta define un **agente con un rol específico**. Lo invocas escribiendo `@nombre-del-agente` en Copilot Chat cuando necesitas ese expertise puntual.

Este proyecto incluye un agente `kubernetes-expert` que puedes invocar así:

```
@kubernetes-expert Crea un Deployment YAML para mi aplicación .NET
```

El agente tiene conocimiento especializado en:
- Mejores prácticas de Kubernetes (health checks, resource limits, labels)
- Patrones de Dockerfile para .NET
- Configuración de servicios, ingress y namespaces
- Diferencias entre Minikube y AKS

> 💡 Puedes crear tantos agentes como necesites: `@security-expert`, `@testing-expert`, `@dotnet-expert`, etc. Consulta [github/awesome-copilot](https://github.com/github/awesome-copilot) para más ejemplos.

#### 3️⃣ Skills: Conocimiento adicional del proyecto

**Archivos:** `doc/spec.md`, `doc/api.md`, etc.

Cualquier archivo de documentación en tu proyecto actúa como **conocimiento que Copilot puede consultar** cuando usas `@workspace`. El archivo `doc/spec.md` en este proyecto le da a Copilot una visión clara de la arquitectura y decisiones técnicas.

```
@workspace ¿Cómo está organizada la aplicación?
→ Copilot lee doc/spec.md y responde con contexto específico
```

#### Comparativa

| Mecanismo | Archivo | Se aplica... | Ejemplo |
|-----------|---------|-------------|---------|
| **Instructions** | `.github/copilot-instructions.md` | Automáticamente siempre | "Código en inglés, docs en español" |
| **Agents** | `.github/agents/kubernetes-expert.md` | Cuando lo invocas con `@` | `@kubernetes-expert` crea un Service YAML |
| **Skills/Docs** | `doc/spec.md` | Con `@workspace` | "La app usa datos en memoria" |

```mermaid
graph TB
    subgraph "Tu Proyecto"
        I["📄 .github/copilot-instructions.md<br/><i>Reglas globales</i>"]
        A["🤖 .github/agents/kubernetes-expert.md<br/><i>Agente especializado</i>"]
        S["📋 doc/spec.md<br/><i>Contexto del proyecto</i>"]
        C["💻 src/ , k8s/ , Dockerfile<br/><i>Tu código</i>"]
    end

    subgraph "GitHub Copilot"
        CP["🧠 Copilot Chat"]
    end

    I -- "se aplica<br/>siempre" --> CP
    A -- "cuando invocas<br/>@kubernetes-expert" --> CP
    S -- "cuando usas<br/>@workspace" --> CP
    C -- "contexto<br/>automático" --> CP
    CP --> R["✨ Código, YAML,<br/>explicaciones<br/>con contexto"]

    style I fill:#e8f5e9,stroke:#2e7d32,color:#000
    style A fill:#e3f2fd,stroke:#1565c0,color:#000
    style S fill:#fff3e0,stroke:#e65100,color:#000
    style C fill:#f5f5f5,stroke:#616161,color:#000
    style CP fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px,color:#000
    style R fill:#fce4ec,stroke:#c62828,color:#000
```

### Comandos Especiales

| Comando | Descripción | Ejemplo |
|---------|-------------|---------|
| `@workspace` | Contexto del proyecto entero | `@workspace ¿qué endpoints tiene la API?` |
| `@kubernetes-expert` | Agente experto en K8s | `@kubernetes-expert ¿qué resources limits uso?` |
| `/tests` | Genera pruebas unitarias | Selecciona código → `/tests` |
| `/explain` | Explica código | Selecciona código → `/explain` |
| `/fix` | Propone corrección | Selecciona código con error → `/fix` |
| `/doc` | Genera documentación | Selecciona función → `/doc` |

---

## 🛠️ Pre-requisitos

### Software Necesario

```bash
# Verificar instalaciones
dotnet --version          # Debe ser 8.x
docker --version          # Docker Desktop o Engine
kubectl version --client  # Kubernetes CLI
minikube version          # Minikube
code --version            # VS Code
```

### Extensiones de VS Code

1. **GitHub Copilot** - Extensión principal
2. **GitHub Copilot Chat** - Chat integrado
3. **C#** (Microsoft) - Soporte para .NET
4. **Kubernetes** (Microsoft) - Soporte para YAML y clústeres

### Cuenta de GitHub

- Necesitas una cuenta con acceso a **GitHub Copilot**

### Para el Bonus de AKS

- Suscripción de Azure con un clúster AKS existente
- Azure CLI (`az`) instalado y configurado
- (El instructor indicará si aplica)

---

## 📅 Agenda del Workshop

| Hora | Bloque | Actividad | Herramientas |
|------|--------|-----------|-------------|
| 0:00 - 0:15 | Bienvenida | Setup, clonar repo, verificar pre-requisitos | - |
| 0:15 - 0:50 | Ejercicio 1 | Conocer y extender la app .NET con Copilot | Ask → Agent |
| 0:50 - 0:55 | ☕ Break | Descanso rápido | - |
| 0:55 - 1:20 | Ejercicio 2 | Containerizar con Docker | Agent + @kubernetes-expert |
| 1:20 - 1:50 | Ejercicio 3 | Desplegar en Minikube | @kubernetes-expert |
| 1:50 - 2:00 | Cierre | Recap, AKS overview y recursos | - |

> ⏱️ Los tiempos son aproximados. **Nunca excedas 2 horas.** El bonus de AKS es material de referencia para después del workshop.

> 🎓 **Nota para el instructor:** Si el setup toma más de 15 minutos, reduce el Ejercicio 1 (omite el paso de tests) para asegurar que todos lleguen al Ejercicio 3 con la app en Minikube.

---

## 🔬 Ejercicio 1: Conocer y Extender la App .NET (30-35 min)

### Objetivos

- ✅ Explorar la aplicación .NET 8 existente con Copilot
- ✅ Ejecutarla localmente
- ✅ Extenderla con nuevas funcionalidades usando Copilot
- ✅ Entender Instructions y Skills en acción

### Paso 1.1: Clonar y ejecutar la app base

```bash
# Clonar el repositorio (este paso sí es manual)
git clone https://github.com/armandoblanco/copilot-kubernetes-dotnet-workshop-basico.git workshop-k8s
cd workshop-copilot-k8s
```

> 💡 **A partir de aquí, abre la carpeta en VS Code** y usa Copilot para todo.

🤖 **PROMPT en Modo Agent 🤖:**

```
Ejecuta la aplicación .NET de Contoso Gobierno que está en src/ContosoGobierno.Web/
```

📝 **Alternativa manual:**
```bash
cd src/ContosoGobierno.Web
dotnet run
```

**Abre en el navegador:** `http://localhost:5000`

✅ **Verificar:**
- La página muestra "Portal de Trámites - Contoso Gobierno"
- La sección de trámites muestra 4 trámites de ejemplo
- El endpoint `/api/tramites` retorna JSON con los trámites

> 📝 **¿Qué incluye la app base?** Un ASP.NET Core MVC con un controlador de trámites (MVC + API), un modelo con datos en memoria, y una vista HTML con Bootstrap 5. Todo lo mínimo para funcionar. Nota que aún **no tiene health checks**: los agregarás tú en el paso 1.4.

---

### Paso 1.2: Explorar con Copilot (Modo Ask)

🤖 **PROMPT en Copilot Chat (Modo Ask 💬):**

```
@workspace Explícame la estructura de esta aplicación .NET:
1. ¿Qué controladores tiene y qué hacen?
2. ¿Cómo se almacenan los datos?
3. ¿Qué endpoints están disponibles?
4. ¿Qué necesitaría para containerizarla y desplegarla en Kubernetes?
```

> 🌟 **Momento wow:** Copilot lee `doc/spec.md`, los archivos de código y las instrucciones del proyecto para darte una respuesta con contexto completo. No es solo "un modelo que lee código", es un asistente que entiende tu proyecto.

---

### Paso 1.3: Documentar la exploración en doc/spec.md

🤖 **PROMPT en Modo Agent 🤖:**

```
Actualiza doc/spec.md para agregar la sección de "Plan de Kubernetes" basándote en la exploración anterior.

Agrega:
- Estrategia de containerización (multi-stage Docker build)
- Recursos de Kubernetes necesarios (Deployment, Service, ConfigMap)
- Health checks recomendados (liveness, readiness)
- Plan para Minikube local y luego AKS
```

---

### Paso 1.4: Agregar un endpoint de health check

> 💡 **¿Por qué?** Kubernetes necesita saber si tu app está viva (liveness) y lista para recibir tráfico (readiness). Agregaremos un endpoint `/health` que K8s consultará.

🤖 **PROMPT en Modo Agent 🤖:**

```
@workspace Agrega un health check a la aplicación de Contoso Gobierno.

Necesito:
1. Un endpoint GET /health que retorne { "status": "healthy", "timestamp": "..." }
2. Un endpoint GET /ready que verifique que los datos en memoria están cargados y retorne { "status": "ready", "tramites_count": N }
3. Registra ambos endpoints en Program.cs usando minimal APIs (no necesita un controlador separado)
```

**Verificar:**

🤖 **PROMPT en Modo Agent 🤖:**

```
Reinicia la aplicación .NET y verifica que los endpoints /health y /ready respondan correctamente
```

📝 **Alternativa manual:**
```bash
cd src/ContosoGobierno.Web
dotnet run
# En otra terminal:
curl http://localhost:5000/health
curl http://localhost:5000/ready
```

---

### Paso 1.5: Agregar un nuevo trámite con Copilot

🤖 **PROMPT en Modo Agent 🤖:**

```
@workspace Agrega un nuevo trámite al catálogo de Contoso Gobierno: "Constancia de No Antecedentes Penales"

Incluye:
- Los campos del modelo existente (Id, Nombre, Categoria, Descripcion, Requisitos, Costo, TiempoEstimado)
- Datos realistas para el trámite
- Que aparezca en la vista HTML y en el endpoint API

Sigue el patrón exacto de los trámites existentes.
```

> 💡 **Observa:** Al usar `@workspace` y decir "sigue el patrón existente", Copilot analiza `TramiteService.cs` y replica la estructura de datos sin que le dictes los campos.

---

### Paso 1.6: Generar tests *(si hay tiempo)*

🤖 **PROMPT en Modo Agent 🤖:**

```
@workspace Crea pruebas unitarias para TramiteService en un archivo tests/ContosoGobierno.Tests/TramiteServiceTests.cs

Verifica:
- Que GetAll retorne todos los trámites
- Que GetById retorne el trámite correcto
- Que GetById con un ID inválido retorne null
- Usa xUnit con nombres descriptivos en inglés
```

🤖 **PROMPT para ejecutar los tests:**

```
Ejecuta las pruebas unitarias del proyecto ContosoGobierno.Tests y muéstrame los resultados
```

📝 **Alternativa manual:**
```bash
cd tests/ContosoGobierno.Tests
dotnet test
```

---

### 🛠️ Troubleshooting Ejercicio 1

| Problema | Solución |
|----------|----------|
| `dotnet run` falla | Verifica que tienes .NET 8 SDK: `dotnet --list-sdks` |
| Puerto 5000 en uso | Cambia en `Properties/launchSettings.json` o usa `dotnet run --urls http://localhost:5001` |
| Copilot no entiende el proyecto | Verifica que abriste la carpeta raíz del repo en VS Code (donde está `.github/`) |

---

## 🔬 Ejercicio 2: Containerizar con Docker (20-25 min)

### Objetivos

- ✅ Crear un Dockerfile multi-stage con Copilot
- ✅ Construir la imagen con Copilot Agent
- ✅ Ejecutar y verificar la app en Docker antes de pasar a Kubernetes
- ✅ Invocar al agente `@kubernetes-expert` por primera vez
- ✅ Inspeccionar logs y consumo de recursos del contenedor

### Arquitectura del Contenedor

El Dockerfile usa un **multi-stage build**, un patrón que separa la compilación del runtime para producir imágenes pequeñas y seguras:

```mermaid
graph TB
    subgraph "Stage 1: Build"
        SDK["📦 mcr.microsoft.com/dotnet/sdk:8.0<br/><i>~900 MB</i>"]
        SDK --> RESTORE["dotnet restore"]
        RESTORE --> BUILD["dotnet publish"]
    end

    subgraph "Stage 2: Runtime"
        RT["📦 mcr.microsoft.com/dotnet/aspnet:8.0<br/><i>~220 MB</i>"]
        BUILD -- "copia solo<br/>los binarios" --> RT
        RT --> APP["🏛️ Contoso Gobierno<br/>Puerto 8080<br/>Usuario no-root"]
    end

    style SDK fill:#fff3e0,stroke:#e65100,color:#000
    style RT fill:#e8f5e9,stroke:#2e7d32,color:#000
    style APP fill:#e3f2fd,stroke:#1565c0,stroke-width:2px,color:#000
```

El SDK se usa para compilar pero no se incluye en la imagen final. El resultado es una imagen liviana con solo el runtime necesario.

### Paso 2.1: Crear el Dockerfile con el agente de Kubernetes

> 💡 **Primera vez usando el agente:** Ahora invocamos a `@kubernetes-expert`, el agente especializado que vive en `.github/agents/kubernetes-expert.md`. Tiene conocimiento específico sobre mejores prácticas de Docker para .NET y Kubernetes.

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea un Dockerfile para la aplicación .NET 8 de Contoso Gobierno.

La app está en src/ContosoGobierno.Web/. Necesito un multi-stage build que sea eficiente para Kubernetes:
- Stage de build con el SDK de .NET 8
- Stage de runtime con la imagen slim
- Que corra como usuario no-root (seguridad)
- Que exponga el puerto 8080
- Que incluya las mejores prácticas para imágenes de contenedor en K8s
```

> 🌟 **Momento wow:** Compara la respuesta de `@kubernetes-expert` vs un prompt genérico. El agente agrega automáticamente best practices como usuario no-root, HEALTHCHECK instruction, labels y optimización de capas, porque está configurado para pensar en Kubernetes.

---

### Paso 2.2: Crear el .dockerignore

🤖 **PROMPT en Modo Agent 🤖:**

```
@kubernetes-expert Crea un .dockerignore optimizado para este proyecto .NET que excluya todo lo innecesario del contexto de build de Docker.
```

---

### Paso 2.3: Construir la imagen Docker con Copilot

🤖 **PROMPT en Modo Agent 🤖:**

```
Construye la imagen Docker de la aplicación de Contoso Gobierno con el tag contoso-gobierno:local
```

📝 **Alternativa manual:**
```bash
docker build -t contoso-gobierno:local .
```

---

### Paso 2.4: Ejecutar y verificar la app en Docker

🤖 **PROMPT en Modo Agent 🤖:**

```
Ejecuta la imagen contoso-gobierno:local como contenedor:
- Nombre del contenedor: contoso-web
- Mapea el puerto 8080 del contenedor al puerto 8080 del host
- Ejecútalo en modo detached

Después verifica que la app esté funcionando haciendo requests a:
- http://localhost:8080/health
- http://localhost:8080/api/tramites
```

📝 **Alternativa manual:**
```bash
docker run -d -p 8080:8080 --name contoso-web contoso-gobierno:local
curl http://localhost:8080/health
curl http://localhost:8080/api/tramites
```

**Abre:** `http://localhost:8080`

✅ **Verificar:**
- La página carga correctamente en el contenedor (no en dotnet run)
- `/health` retorna `{ "status": "healthy" }`
- `/api/tramites` retorna los trámites en JSON
- Los trámites se ven en la interfaz web
- Verifica los logs del contenedor para confirmar que no hay errores

🤖 **PROMPT para inspeccionar el contenedor:**

```
Muéstrame los logs del contenedor contoso-web y dime si hay errores. También muéstrame cuánta memoria y CPU está consumiendo.
```

📝 **Alternativa manual:**
```bash
docker logs contoso-web
docker stats contoso-web --no-stream
```

> 💡 **¿Por qué verificar en Docker?** Que la app funcione con `dotnet run` no garantiza que funcione en un contenedor. Podrían faltar archivos en el build, el puerto podría estar mal configurado, o los permisos del usuario no-root podrían causar problemas. Siempre verifica en Docker antes de pasar a Kubernetes.

---

### Paso 2.5: Limpiar el contenedor

🤖 **PROMPT en Modo Agent 🤖:**

```
Detén y elimina el contenedor contoso-web
```

📝 **Alternativa manual:**
```bash
docker stop contoso-web && docker rm contoso-web
```

---

### 🛠️ Troubleshooting Ejercicio 2

| Problema | Solución |
|----------|----------|
| `docker build` falla en restore | Verifica que el `.dockerignore` no excluya `*.csproj` |
| Contenedor no arranca | Revisa logs: `docker logs contoso-web` |
| Puerto 8080 en uso | Cambia el mapeo: `docker run -p 9090:8080 ...` |
| Imagen muy grande | Verifica que usas multi-stage build con imagen `aspnet` (no `sdk`) en el runtime |

---

## 🔬 Ejercicio 3: Desplegar en Minikube (25-30 min)

### Objetivos

- ✅ Crear manifiestos de Kubernetes con el agente experto
- ✅ Desplegar la aplicación en Minikube
- ✅ Exponer el servicio y verificar que funciona
- ✅ Experimentar con escalamiento

### Arquitectura en Kubernetes

Así se ve la aplicación desplegada en Minikube. Los tres recursos YAML que crearás con `@kubernetes-expert` trabajan juntos:

```mermaid
graph TB
    U["🌐 Navegador<br/>http://localhost:xxxxx"] --> SVC

    subgraph "Minikube Cluster"
        subgraph "Namespace: contoso-gobierno"
            SVC["⚡ Service<br/><i>NodePort</i><br/>Puerto 80 → 8080"]
            
            SVC --> P1["🟢 Pod 1<br/>contoso-gobierno<br/>/health ✓<br/>/ready ✓"]
            SVC --> P2["🟢 Pod 2<br/>contoso-gobierno<br/>/health ✓<br/>/ready ✓"]

            DEP["📋 Deployment<br/><i>replicas: 2</i><br/><i>liveness + readiness probes</i>"] -.-> P1
            DEP -.-> P2

            CM["🗂️ ConfigMap<br/><i>variables de entorno</i>"] -.-> P1
            CM -.-> P2
        end
    end

    style U fill:#f5f5f5,stroke:#616161,color:#000
    style SVC fill:#e3f2fd,stroke:#1565c0,stroke-width:2px,color:#000
    style P1 fill:#e8f5e9,stroke:#2e7d32,color:#000
    style P2 fill:#e8f5e9,stroke:#2e7d32,color:#000
    style DEP fill:#f3e5f5,stroke:#7b1fa2,color:#000
    style CM fill:#fff3e0,stroke:#e65100,color:#000
```

El **Deployment** define cuántas réplicas quieres y cómo verificar la salud de cada pod. El **Service** balancea el tráfico entre los pods. El **ConfigMap** inyecta configuración sin tocar la imagen.

### Paso 3.1: Iniciar Minikube y preparar la imagen

🤖 **PROMPT en Modo Agent 🤖:**

```
Necesito preparar Minikube para desplegar la app de Contoso Gobierno:

1. Inicia Minikube si no está corriendo
2. Configura el shell para usar el Docker daemon de Minikube (eval $(minikube docker-env))
3. Reconstruye la imagen contoso-gobierno:local dentro del contexto de Minikube
```

📝 **Alternativa manual:**
```bash
minikube start
eval $(minikube docker-env)
docker build -t contoso-gobierno:local .
```

> 📝 **¿Por qué reconstruir?** Con `minikube docker-env`, Docker apunta al daemon de Minikube. La imagen se construye directamente ahí, evitando la necesidad de un registry externo.

---

### Paso 3.2: Crear el Namespace

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea el manifiesto YAML para un Namespace de Kubernetes llamado "contoso-gobierno" en k8s/namespace.yaml

Incluye labels estándar para organización.
```

🤖 **PROMPT para aplicar:**

```
Aplica el manifiesto k8s/namespace.yaml en Minikube
```

📝 **Alternativa manual:**
```bash
kubectl apply -f k8s/namespace.yaml
```

---

### Paso 3.3: Crear el Deployment

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea un Deployment YAML para la app de Contoso Gobierno en k8s/deployment.yaml

La imagen es contoso-gobierno:local (imagePullPolicy: Never porque está en Minikube).
Necesito:
- 2 réplicas
- Liveness probe en /health
- Readiness probe en /ready
- Resource limits apropiados para un workshop (no exceder 256Mi RAM, 250m CPU)
- Labels estándar de Kubernetes (app, version, component)
- Namespace: contoso-gobierno
- El contenedor corre en puerto 8080
```

> 🌟 **Momento wow:** El agente `@kubernetes-expert` genera YAML con health checks, resource limits, labels y todas las mejores prácticas automáticamente. No necesitas recordar la estructura YAML de memoria.

---

### Paso 3.4: Crear el Service

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea un Service YAML para exponer la app de Contoso Gobierno en k8s/service.yaml

Tipo: NodePort (para acceso en Minikube).
Que apunte a los pods del Deployment anterior usando los mismos labels.
Puerto: 80 → 8080 (target port del contenedor).
Namespace: contoso-gobierno.
```

---

### Paso 3.5: Desplegar en Minikube

🤖 **PROMPT en Modo Agent 🤖:**

```
Despliega la aplicación de Contoso Gobierno en Minikube:

1. Aplica todos los manifiestos de la carpeta k8s/
2. Espera a que los pods estén listos (Ready)
3. Muéstrame el estado de todos los recursos en el namespace contoso-gobierno
```

📝 **Alternativa manual:**
```bash
kubectl apply -f k8s/
kubectl wait --for=condition=ready pod -l app=contoso-gobierno -n contoso-gobierno --timeout=120s
kubectl get all -n contoso-gobierno
```

✅ **Verificar:**

🤖 **PROMPT en Modo Agent 🤖:**

```
Verifica el despliegue de Contoso Gobierno en Minikube:
1. Muéstrame los pods y su estado (deberían ser 2 pods Running)
2. Muéstrame el servicio y su NodePort
3. Abre la aplicación en el navegador usando minikube service
```

📝 **Alternativa manual:**
```bash
kubectl get pods -n contoso-gobierno
kubectl get svc -n contoso-gobierno
minikube service contoso-gobierno-svc -n contoso-gobierno
```

> 🌟 **Momento wow:** Tu aplicación .NET está corriendo en Kubernetes con 2 réplicas, health checks y balanceo de carga, ¡todo generado por Copilot y el agente de Kubernetes!

---

### Paso 3.6: Experimentar con Kubernetes

🤖 **PROMPT para escalar:**

```
Escala el deployment contoso-gobierno a 4 réplicas en el namespace contoso-gobierno y muéstrame cómo se crean los nuevos pods en tiempo real
```

📝 **Alternativa manual:**
```bash
kubectl scale deployment contoso-gobierno -n contoso-gobierno --replicas=4
kubectl get pods -n contoso-gobierno -w
```

🤖 **PROMPT para ver logs:**

```
Muéstrame los últimos 20 logs de todos los pods de contoso-gobierno
```

📝 **Alternativa manual:**
```bash
kubectl logs -l app=contoso-gobierno -n contoso-gobierno --tail=20
```

🤖 **PROMPT para simular una falla:**

```
Elimina uno de los pods de contoso-gobierno y muéstrame en tiempo real cómo Kubernetes lo recrea automáticamente
```

📝 **Alternativa manual:**
```bash
kubectl delete pod -l app=contoso-gobierno -n contoso-gobierno --wait=false
kubectl get pods -n contoso-gobierno -w
```

🤖 **PROMPT para entender qué pasó:**

```
@kubernetes-expert ¿Qué pasó cuando eliminé un pod? Explícame el reconciliation loop de Kubernetes y cómo el Deployment Controller garantiza que siempre haya el número deseado de réplicas.
```

---

### Paso 3.7: Crear un ConfigMap *(si hay tiempo)*

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea un ConfigMap en k8s/configmap.yaml para la app de Contoso Gobierno.

Incluye variables de configuración como:
- APP_ENVIRONMENT: "production"
- APP_TITLE: "Portal de Trámites - Contoso Gobierno"

Actualiza el Deployment para montar estas variables como environment variables del contenedor.
```

---

### 🛠️ Troubleshooting Ejercicio 3

| Problema | Solución |
|----------|----------|
| `minikube start` falla | Verifica que Docker Desktop esté corriendo |
| Pod en `ImagePullBackOff` | Verifica que reconstruiste la imagen con `eval $(minikube docker-env)` y que `imagePullPolicy: Never` |
| Pod en `CrashLoopBackOff` | Revisa logs: `kubectl logs <pod-name> -n contoso-gobierno` |
| Health check falla | Verifica que `/health` y `/ready` funcionen en el contenedor: `docker run -p 8080:8080 contoso-gobierno:local` |
| `minikube service` no abre | Prueba: `kubectl port-forward svc/contoso-gobierno-svc 8080:80 -n contoso-gobierno` y abre `http://localhost:8080` |

---

## 🌐 Bonus: Despliegue en Azure Kubernetes Service (AKS)

> 📝 **Esta sección es documentación de referencia.** No forma parte de las 2 horas del workshop. Está diseñada para que la uses después, cuando tengas acceso a un clúster AKS existente.

### Arquitectura de Producción en AKS

Al migrar de Minikube a AKS, la arquitectura agrega el Azure Container Registry como fuente de imágenes y un LoadBalancer para exponer la app a internet:

```mermaid
graph TB
    GH["🐙 GitHub<br/>Push a main"] --> GA["⚙️ GitHub Actions<br/>Build + Push"]
    GA --> ACR["📦 Azure Container<br/>Registry (ACR)"]

    U["🌐 Internet<br/>IP pública"] --> LB

    subgraph "Azure Kubernetes Service"
        LB["⚡ LoadBalancer<br/>Service"]
        
        LB --> P1["🟢 Pod 1"]
        LB --> P2["🟢 Pod 2"]
        LB --> P3["🟢 Pod 3"]

        ACR -.-> P1
        ACR -.-> P2
        ACR -.-> P3

        DEP["📋 Deployment<br/><i>replicas: 3</i><br/><i>autoscaling habilitado</i>"] -.-> P1
        DEP -.-> P2
        DEP -.-> P3
    end

    style GH fill:#f5f5f5,stroke:#616161,color:#000
    style GA fill:#fff3e0,stroke:#e65100,color:#000
    style ACR fill:#e3f2fd,stroke:#1565c0,color:#000
    style LB fill:#e8f5e9,stroke:#2e7d32,stroke-width:2px,color:#000
    style U fill:#fce4ec,stroke:#c62828,color:#000
    style DEP fill:#f3e5f5,stroke:#7b1fa2,color:#000
    style P1 fill:#e8f5e9,stroke:#2e7d32,color:#000
    style P2 fill:#e8f5e9,stroke:#2e7d32,color:#000
    style P3 fill:#e8f5e9,stroke:#2e7d32,color:#000
```

### Pre-requisitos para AKS

- Azure CLI instalado y autenticado (`az login`)
- Un clúster AKS existente y funcionando
- Un Azure Container Registry (ACR) asociado al clúster
- `kubectl` configurado para apuntar al clúster AKS

```bash
# Verificar conexión al clúster AKS
az aks get-credentials --resource-group <tu-rg> --name <tu-aks>
kubectl get nodes
```

### Paso AKS-1: Subir la imagen al Azure Container Registry

```bash
# Login en ACR
az acr login --name <tu-acr>

# Tag y push de la imagen
docker tag contoso-gobierno:local <tu-acr>.azurecr.io/contoso-gobierno:v1
docker push <tu-acr>.azurecr.io/contoso-gobierno:v1
```

### Paso AKS-2: Adaptar los manifiestos para AKS

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Adapta los manifiestos de k8s/ para un clúster AKS en producción.

Cambios necesarios:
1. La imagen ahora viene de ACR: <tu-acr>.azurecr.io/contoso-gobierno:v1
2. Cambia imagePullPolicy a "Always"
3. El Service debe ser tipo LoadBalancer en lugar de NodePort (para obtener una IP pública en Azure)
4. Agrega resource requests además de limits
5. Agrega un Ingress si es necesario
6. Guarda los manifiestos adaptados en k8s/aks/
```

### Paso AKS-3: Desplegar en AKS

```bash
# Crear el namespace
kubectl apply -f k8s/aks/namespace.yaml

# Aplicar todos los manifiestos de AKS
kubectl apply -f k8s/aks/

# Verificar
kubectl get all -n contoso-gobierno

# Obtener la IP pública del LoadBalancer
kubectl get svc contoso-gobierno-svc -n contoso-gobierno -w
# Espera hasta que EXTERNAL-IP muestre una IP (puede tardar 1-2 minutos)
```

### Paso AKS-4: CI/CD con GitHub Actions (referencia)

🤖 **PROMPT en Copilot Chat:**

```
@kubernetes-expert Crea un workflow de GitHub Actions en .github/workflows/deploy-aks.yml que:

1. Se dispare en push a la rama main
2. Job "build-and-push":
   - Build de la imagen Docker
   - Push al Azure Container Registry
3. Job "deploy" (depende de build-and-push):
   - Login en Azure
   - Configurar kubectl para AKS
   - Aplicar los manifiestos de k8s/aks/
   - Verificar el rollout con kubectl rollout status

Incluye los secrets necesarios como comentarios al inicio del archivo.
```

#### Secrets necesarios en GitHub

| Secret | Descripción |
|--------|-------------|
| `AZURE_CREDENTIALS` | Output de `az ad sp create-for-rbac` |
| `ACR_LOGIN_SERVER` | `<tu-acr>.azurecr.io` |
| `ACR_USERNAME` | Usuario del ACR |
| `ACR_PASSWORD` | Contraseña del ACR |
| `AKS_RESOURCE_GROUP` | Resource group del AKS |
| `AKS_CLUSTER_NAME` | Nombre del clúster AKS |

### Diferencias clave: Minikube vs AKS

| Aspecto | Minikube | AKS |
|---------|----------|-----|
| Imagen | Local (`imagePullPolicy: Never`) | ACR (`imagePullPolicy: Always`) |
| Service | NodePort | LoadBalancer (IP pública) |
| Escalamiento | Limitado por tu máquina | Autoescalado con HPA |
| TLS/HTTPS | Manual | Azure integrado / cert-manager |
| Monitoreo | `kubectl logs` | Azure Monitor + Container Insights |
| Costo | Gratis | Pago por nodos y recursos |

---

## 📖 Referencia Rápida

### Comandos Docker

| Comando | Descripción |
|---------|-------------|
| `docker build -t nombre:tag .` | Construir imagen |
| `docker run -d -p 8080:8080 nombre:tag` | Ejecutar contenedor |
| `docker logs <container>` | Ver logs |
| `docker images` | Listar imágenes |

### Comandos Kubernetes

| Comando | Descripción |
|---------|-------------|
| `kubectl apply -f <archivo.yaml>` | Aplicar manifiesto |
| `kubectl get all -n <namespace>` | Ver todos los recursos |
| `kubectl get pods -n <namespace>` | Ver pods |
| `kubectl logs <pod> -n <namespace>` | Ver logs de un pod |
| `kubectl describe pod <pod> -n <namespace>` | Detalle de un pod |
| `kubectl scale deployment <name> --replicas=N` | Escalar |
| `kubectl delete -f k8s/` | Eliminar todos los recursos |
| `kubectl port-forward svc/<name> 8080:80` | Port forward local |

### Comandos Minikube

| Comando | Descripción |
|---------|-------------|
| `minikube start` | Iniciar clúster |
| `minikube stop` | Detener clúster |
| `minikube delete` | Eliminar clúster |
| `minikube service <name> -n <ns>` | Abrir servicio en navegador |
| `eval $(minikube docker-env)` | Usar Docker de Minikube |
| `minikube dashboard` | Abrir dashboard web |

---

## 🆘 ¿Te quedaste atrás?

| Situación | Qué hacer |
|-----------|-----------|
| No puedo ejecutar la app .NET | Verifica .NET 8 SDK: `dotnet --list-sdks` |
| Docker build falla | Pide al instructor el Dockerfile de referencia |
| Minikube no arranca | Verifica Docker Desktop y prueba `minikube delete && minikube start` |
| Los pods no arrancan en K8s | Revisa `kubectl describe pod <nombre> -n contoso-gobierno` |

> 🎓 **Para el instructor:** Se recomienda tener una rama `solucion` con el Dockerfile y los manifiestos YAML completos.

---

## 📚 Recursos Adicionales

### Documentación Oficial

- [GitHub Copilot Docs](https://docs.github.com/en/copilot)
- [GitHub Copilot Agents](https://docs.github.com/en/copilot/using-github-copilot/using-extensions-to-integrate-external-tools-with-copilot-chat)
- [awesome-copilot](https://github.com/github/awesome-copilot): Instructions, agents y skills de la comunidad
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Docker Documentation](https://docs.docker.com/)
- [Kubernetes Documentation](https://kubernetes.io/docs/)
- [Minikube Documentation](https://minikube.sigs.k8s.io/docs/)
- [Azure Kubernetes Service](https://learn.microsoft.com/en-us/azure/aks/)

---

## 🙋 Preguntas Frecuentes

### ¿Necesito experiencia previa con Kubernetes?

No. El agente `@kubernetes-expert` y los prompts guiados están diseñados para que puedas generar manifiestos correctos sin conocimiento previo. El workshop te enseña los conceptos sobre la marcha.

### ¿Por qué usamos Minikube y no AKS directamente?

Minikube es gratuito y corre en tu laptop. AKS requiere una suscripción de Azure con costos asociados. El flujo es: desarrollar y validar en Minikube → desplegar en AKS cuando estés listo.

### ¿Qué diferencia hay entre un Agent y las Instructions?

Las **Instructions** se aplican siempre, automáticamente. Los **Agents** los invocas tú cuando necesitas un expertise puntual. Piensa en Instructions como "reglas del equipo" y Agents como "consultores especializados".

### ¿Por qué la app no usa base de datos?

Simplicidad. El foco del workshop es el flujo de containerización y Kubernetes, no la configuración de bases de datos. En producción agregarías un StatefulSet con PostgreSQL o un servicio managed como Azure SQL.

---

## 👥 Créditos

**Autor:** Armando Blanco

**Workshop desarrollado para:** Demostración de GitHub Copilot + .NET + Kubernetes

**Tecnologías:** GitHub Copilot, .NET 8 (ASP.NET Core MVC), Docker, Kubernetes, Minikube, Azure Kubernetes Service

**Duración:** 2 horas + bonus

**Escenario ficticio:** Contoso Gobierno (entidad gubernamental ficticia para fines educativos)

---

> 🎉 **¡Gracias por participar!** Ahora sabes cómo llevar una aplicación de localhost a Kubernetes con la ayuda de GitHub Copilot y agentes especializados.
