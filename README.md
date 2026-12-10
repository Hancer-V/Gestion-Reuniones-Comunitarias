# Sistema de Gestión de Reuniones Comunitarias

Aplicación web full-stack diseñada para administrar las reuniones de una Junta de Vecinos, permitiendo gestionar el padrón de residentes, convocar asambleas, controlar la asistencia (quórum) y dar seguimiento a los acuerdos comunitarios.

## Tecnologías Utilizadas

- **Backend:** ASP.NET Core Web API (.NET 10) con arquitectura en capas (`Domain`, `Application`, `Infrastructure`, `API`).
- **Base de Datos:** Microsoft SQL Server (`GestionReunionesDb`) con Entity Framework Core (Code-First y Migraciones).
- **Frontend:** React 18 + TypeScript + Vite (`Gestion-Reuniones.Web`).

## Requisitos del Sistema

### Requisitos Funcionales
- **RF-01 Gestión de Residentes:** Registrar, consultar, actualizar, filtrar por estado activo/inactivo y eliminar residentes con sus datos de contacto y unidad de vivienda.
- **RF-02 Gestión de Reuniones:** Convocar asambleas ordinarias y extraordinarias con fecha, hora, lugar, agenda y control de ciclo de vida (`Programada`, `En Curso`, `Finalizada`, `Cancelada`).
- **RF-03 Control de Asistencia:** Registrar la participación de cada residente por reunión, indicando asistencia/ausencia, hora de llegada y observaciones.
- **RF-04 Seguimiento de Acuerdos:** Crear compromisos vinculados a una reunión y asignar un residente responsable, fecha límite y estado de cumplimiento (`Pendiente`, `En Proceso`, `Cumplido`, `Vencido`).
- **RF-05 Panel de Indicadores (Dashboard):** Mostrar métricas consolidadas en tiempo real sobre residentes activos, reuniones programadas, acuerdos pendientes y asistencias registradas.

### Cualidades predispuestas
- **RNF-01 Arquitectura Desacoplada:** Separación clara entre frontend SPA (React) y backend RESTful (ASP.NET Core) mediante políticas CORS configuradas.
- **RNF-02 Persistencia e Integridad Referencial:** Almacenamiento relacional en SQL Server con llaves foráneas entre `Reuniones`, `Residentes`, `Asistencias` y `Acuerdos`, más campos de auditoría (`FechaCreacion`, `FechaModificacion`, `Eliminado`).
- **RNF-03 Usabilidad y Diseño Responsivo:** Interfaz adaptativa con retroalimentación visual inmediata (alertas de éxito/error, insignias de estado y validación de formularios).

### Requisitos Técnicos (Entorno de Ejecución)
- [.NET SDK 10](https://dotnet.microsoft.com/)
- [Node.js (v18 o superior)](https://nodejs.org/) y npm
- [Microsoft SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express o Developer Edition)
- Herramienta CLI `dotnet-ef` para aplicar migraciones de Entity Framework Core

## Estructura del Repositorio

```text
Gestion-Reuniones-Comunitarias/
├── Gestion-Reuniones/                     # Solución Backend (.NET)
│   ├── Gestion-Reuniones.Domain/          # Entidades del dominio y clases base
│   ├── Gestion-Reuniones.Application/     # DTOs, contratos y lógica de aplicación
│   ├── Gestion-Reuniones.Infrastructure/  # DbContext, repositorios y migraciones EF Core
│   └── Gestion-Reuniones.API/             # Controladores REST, CORS y configuración
├── Gestion-Reuniones.Web/                 # Aplicación Frontend (React + TypeScript)
└── README.md

## Instalación y Ejecución Local

### 1. Clonar el Repositorio
```bash
git clone [https://github.com/Hancer-V/Gestion-Reuniones-Comunitarias.git](https://github.com/Hancer-V/Gestion-Reuniones-Comunitarias.git)
cd Gestion-Reuniones-Comunitarias
```

### 2. Configurar y Crear la Base de Datos (SQL Server)
1. Abre el archivo `Gestion-Reuniones/Gestion-Reuniones.API/appsettings.json` y cambia `OWNER` en `DefaultConnection` por el nombre de tu instancia local de SQL Server (por ejemplo `localhost`, `.\SQLEXPRESS` o `(localdb)\mssqllocaldb`):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=TU_SERVIDOR_SQL;Database=GestionReunionesDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
2. Aplica las migraciones de Entity Framework Core para generar la base de datos y sus tablas:
   ```powershell
   dotnet ef database update --project Gestion-Reuniones\Gestion-Reuniones.Infrastructure\Gestion-Reuniones.Infrastructure.csproj --startup-project Gestion-Reuniones\Gestion-Reuniones.API\Gestion-Reuniones.API.csproj
   ```

### 3. Iniciar el Backend (ASP.NET Core Web API)
En una terminal ubicada en la raíz del proyecto, ejecuta:
```powershell
cd Gestion-Reuniones/Gestion-Reuniones.API
dotnet run --urls "http://localhost:5000"
```
La API quedará escuchando en `http://localhost:5000`.

### 4. Iniciar el Frontend (React + Vite)
Abre una segunda terminal en la raíz del proyecto, instala las dependencias y levanta el servidor de desarrollo:
```powershell
cd Gestion-Reuniones.Web
npm install
npm run dev
```
Abre **`http://localhost:5173`** en tu navegador para utilizar el sistema.
O abre el localhost en el puerto que te indique la terminal

## Autor

- **Hancer Israily Valdez Ozuna** — [@Hancer-V](https://github.com/Hancer-V)
