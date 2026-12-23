# Tarea 3 · Implementar HU-04 en ASP.NET Core MVC (.NET 10)

Aplicación web desarrollada en **ASP.NET Core MVC (.NET 10)** que implementa la historia de usuario **HU-04** (activar y desactivar productos del menú utilizando una lista en memoria), manteniendo una separación estricta entre **Modelo, Vista y Controlador (M · V · C)**.

---

## Datos del estudiante

| Campo | Detalle |
| --- | --- |
| **Universidad** | Universidad de San Carlos de Guatemala (USAC) |
| **Facultad / Escuela** | Facultad de Ingeniería — Escuela de Ciencias y Sistemas |
| **Curso** | Análisis y Diseño de Sistemas 1 · Sección N |
| **Nombre** | Karvin Armaldo Lago Perez |
| **Carné** | 202200254 |
| **Fecha** | 22 de diciembre de 2026 |

---

## Descripción funcional (HU-04)

- **Lista en memoria compartida:** el catálogo inicial de productos se mantiene en memoria durante la ejecución de la aplicación mediante un servicio `Singleton`.
- **Vista de administración (`MenuAdminController`):**
  - `GET Index`: muestra todos los productos (activos e inactivos), su estado actual y un botón por fila.
  - `POST CambiarEstado(int id)`: activa o desactiva el producto seleccionado y redirige a `Index` (patrón *Post-Redirect-Get*).
- **Vista del estudiante (`MenuController`):**
  - `GET Index` (`/Menu/Index`): muestra únicamente los productos que se encuentran en estado **Activo**.

---

## Ejecución del proyecto

### Desde la raíz del repositorio (`TAREAS-MAGISTRAL_AYD1-VACACIONES2026-DICIEMBRE`)

```powershell
cd .\Tarea3encasa-U6-ImplementarHU-04
& "C:\Program Files\dotnet\dotnet.exe" run
```

### Usando la ruta completa en PowerShell

```powershell
cd "C:\Users\Compu Fire\Desktop\AYD1\REPOSITORIO\TAREAS-MAGISTRAL_AYD1-VACACIONES2026-DICIEMBRE\Tarea3encasa-U6-ImplementarHU-04"
& "C:\Program Files\dotnet\dotnet.exe" run
```

*(Si `dotnet` ya está cargado en tu `PATH`, basta con ejecutar `dotnet run` dentro de `Tarea3encasa-U6-ImplementarHU-04`.)*

### Rutas de la aplicación

| Pantalla | URL | Descripción |
| --- | --- | --- |
| **Administración del menú** | `http://localhost:5010/MenuAdmin` | Lista todos los productos con botón para activar/desactivar |
| **Menú del estudiante** | `http://localhost:5010/Menu/Index` (o `/`) | Lista únicamente los productos activos |

---

## Estructura del proyecto

```text
Tarea3encasa-U6-ImplementarHU-04/
├── Controllers/
│   ├── HomeController.cs
│   ├── MenuAdminController.cs         # GET Index y POST CambiarEstado(id)
│   └── MenuController.cs              # GET Index (solo productos activos)
├── Models/
│   ├── ErrorViewModel.cs
│   ├── IProductoRepositorio.cs        # Contrato del repositorio en memoria
│   ├── Producto.cs                    # Entidad con Activar(), Desactivar(), CambiarEstado()
│   └── ProductoRepositorioEnMemoria.cs# Catálogo en memoria (Singleton)
├── Views/
│   ├── Menu/
│   │   └── Index.cshtml               # Vista del estudiante (solo activos)
│   ├── MenuAdmin/
│   │   └── Index.cshtml               # Tabla admin con estado y botón por fila
│   └── Shared/
│       ├── _Layout.cshtml             # Barra de navegación principal
│       ├── _ValidationScriptsPartial.cshtml
│       └── Error.cshtml
├── Properties/
│   └── launchSettings.json            # Perfil local (puerto 5010)
├── img/
│   ├── 01_MenuAdmin_EstadosMixtos.png
│   ├── 02_MenuAdmin_CambioEstado.png
│   └── 03_MenuEstudiante_SoloActivos.png
├── wwwroot/                           # Archivos estáticos (Bootstrap, CSS, JS)
├── appsettings.json
├── appsettings.Development.json
├── MenuHU04.csproj                    # Proyecto .NET 10 (net10.0)
├── Program.cs                         # Registro DI (Singleton) y rutas MVC
├── .gitignore
└── README.md
```

---

## Diagrama de clases (M · V · C)

```mermaid
classDiagram
    class Producto {
        +int Id
        +string Nombre
        +string Categoria
        +decimal Precio
        +bool Activo
        +Activar() void
        +Desactivar() void
        +CambiarEstado() void
    }

    class IProductoRepositorio {
        <<interface>>
        +ObtenerTodos() IReadOnlyList~Producto~
        +ObtenerActivos() IReadOnlyList~Producto~
        +CambiarEstado(int id) Producto?
    }

    class ProductoRepositorioEnMemoria {
        -List~Producto~ _productos
        +ObtenerTodos() IReadOnlyList~Producto~
        +ObtenerActivos() IReadOnlyList~Producto~
        +CambiarEstado(int id) Producto?
    }

    class MenuAdminController {
        -IProductoRepositorio _repositorio
        +Index() IActionResult
        +CambiarEstado(int id) IActionResult
    }

    class MenuController {
        -IProductoRepositorio _repositorio
        +Index() IActionResult
    }

    IProductoRepositorio <|.. ProductoRepositorioEnMemoria
    ProductoRepositorioEnMemoria o-- Producto : administra en memoria
    MenuAdminController --> IProductoRepositorio : usa
    MenuController --> IProductoRepositorio : usa
```

## Flujo Post-Redirect-Get (`CambiarEstado`)

```mermaid
sequenceDiagram
    actor Admin as Administrador
    participant V as Vista MenuAdmin/Index
    participant C as MenuAdminController
    participant R as ProductoRepositorioEnMemoria
    participant M as Producto

    Admin->>V: Clic en botón "Desactivar" / "Activar"
    V->>C: POST /MenuAdmin/CambiarEstado (id)
    C->>R: CambiarEstado(id)
    R->>M: CambiarEstado()
    M-->>R: Estado actualizado
    R-->>C: Producto actualizado
    C-->>Admin: 302 RedirectToAction("Index")
    Admin->>C: GET /MenuAdmin/Index
    C-->>V: Renderiza tabla actualizada
```

---

## Trazabilidad HU → Acción → Vista

| HU | Acción | Vista |
| --- | --- | --- |
| **HU-04:** Listar todos los productos para administrarlos | `MenuAdminController.Index()` (`GET`) | `Views/MenuAdmin/Index.cshtml` |
| **HU-04:** Activar o desactivar un producto | `MenuAdminController.CambiarEstado(int id)` (`POST`) | Redirige a `MenuAdmin/Index` |
| **HU-04:** Mostrar solo productos activos al estudiante | `MenuController.Index()` (`GET`) | `Views/Menu/Index.cshtml` |

## Separación M · V · C

| Capa | Responsabilidad |
| --- | --- |
| **Modelo** | `Producto` encapsula su estado `Activo` y las reglas `Activar()`, `Desactivar()`, `CambiarEstado()`. `ProductoRepositorioEnMemoria` gestiona la lista en memoria y el filtrado de activos. |
| **Vista** | `Views/MenuAdmin/Index.cshtml` y `Views/Menu/Index.cshtml` solo presentan tablas, precios en quetzales (`Q`), badges de estado y el formulario `POST` por fila. |
| **Controlador** | `MenuAdminController` y `MenuController` solo reciben peticiones HTTP, delegan al repositorio y retornan la vista o redirección correspondiente. |

---

## Evidencia en ejecución (Capturas)

### 1. Administración del menú — Estados mixtos y activación (`MenuAdmin/Index`)
![Administración del menú con estados mixtos](img/01_MenuAdmin_EstadosMixtos.png)

### 2. Administración del menú — Cambio de estado a Inactivo (`POST CambiarEstado`)
![Administración del menú tras desactivar producto](img/02_MenuAdmin_CambioEstado.png)

### 3. Vista del estudiante — Solo productos activos (`Menu/Index`)
![Menú del estudiante mostrando solo productos activos](img/03_MenuEstudiante_SoloActivos.png)
