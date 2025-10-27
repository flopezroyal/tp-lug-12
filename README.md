# UAIStore - Gestor de Aplicaciones

Aplicación Windows Forms para gestionar aplicaciones en diferentes categorías con arquitectura en capas.

## 📋 Requisitos

- Visual Studio 2022 o superior
- .NET 9.0
- SQL Server (LocalDB o instancia local)
- Windows 10/11

## 🏗️ Arquitectura

El proyecto utiliza arquitectura en capas:

```
├── UAIStore.Entity          → Entidades y excepciones de negocio
├── UAIStore.DAL             → Acceso a datos (Data Access Layer)
├── UAIStore.Mapper          → Mapeo de DTOs a Entidades
├── UAIStore.BLL             → Lógica de negocio (Business Logic Layer)
└── UAIStore.UI              → Interfaz de usuario (Windows Forms)
```

## 🚀 Instalación y Configuración

### 1. Configurar la Base de Datos

Ejecute el script SQL en SQL Server Management Studio o Azure Data Studio:

```sql
-- Abra el archivo Scripts/CreateDatabase.sql
-- Ejecute completamente para crear la BD con datos iniciales
```

O desde la línea de comandos:

```powershell
sqlcmd -S localhost -i Scripts\CreateDatabase.sql
```

### 2. Configurar la Cadena de Conexión

Edite el archivo `UAIStore.UI\App.config` y actualice la cadena de conexión:

```xml
<connectionStrings>
    <add name="UAIStore" 
         connectionString="Server=localhost;Database=UAIStore;Integrated Security=true;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Reemplace `localhost` con el nombre de su servidor SQL Server.

### 3. Compilar la Solución

```powershell
cd c:\ruta\al\proyecto
dotnet build UAIStore.sln
```

### 4. Ejecutar la Aplicación

```powershell
dotnet run --project UAIStore.UI\UAIStore.UI.csproj
```

## 📱 Funcionalidades

### 1. Alta de Aplicación
- Ingrese título (mínimo 5 caracteres)
- Ingrese descripción (mínimo 15 caracteres)
- Ingrese desarrolladora
- Ingrese precio (no puede ser menor que 0)
- Seleccione categoría
- Presione "Agregar a Lista" para agregar a memoria
- Presione "Confirmar Cambios" para guardar en BD (transaccional)

**Nota:** Si alguna aplicación en la lista falla, se revierte toda la transacción.

### 2. Modificar Aplicación
- Ingrese el ID de la aplicación a modificar
- Complete los nuevos valores (campos vacíos mantienen los valores actuales)
- Se valida que la aplicación exista
- Se aplican todas las reglas de negocio

### 3. Eliminar Aplicación
- Ingrese el ID de la aplicación
- Confirme la eliminación
- Se valida que la aplicación exista

### 4. Consultar Aplicaciones
- Visualizar en DataGridView todas las aplicaciones guardadas
- Información: ID, Título, Descripción, Desarrolladora, Precio, Categoría

## 📝 Reglas de Negocio

✅ El precio no puede ser menor que cero
✅ El título debe tener al menos 5 caracteres
✅ La descripción debe tener al menos 15 caracteres
✅ Toda aplicación debe tener una categoría asignada

## 🔄 Características Transaccionales

- **Inserción Múltiple**: Si una aplicación no cumple las reglas o genera un error, TODAS las aplicaciones se revierten
- **Modificación**: Se valida la existencia del registro antes de modificar
- **Eliminación**: Se valida la existencia del registro antes de eliminar
- **Uso de SqlParameters**: Todas las consultas parametrizadas contra SQL Injection

## 📊 Categorías Precargadas

1. Juegos
2. Productividad
3. Educación
4. Entretenimiento
5. Comunicación

## 🔧 Estructura de la Base de Datos

### Tabla: Categoria
```sql
CREATE TABLE Categoria (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Descripcion nvarchar(100) NOT NULL
)
```

### Tabla: Aplicacion
```sql
CREATE TABLE Aplicacion (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Titulo nvarchar(100) NOT NULL,
    Descripcion nvarchar(500) NOT NULL,
    Desarrolladora nvarchar(100) NOT NULL,
    Precio decimal(18,2) NOT NULL CHECK (Precio >= 0),
    IdCategoria int NOT NULL FOREIGN KEY REFERENCES Categoria(Id)
)
```

## 📦 Paquetes NuGet Utilizados

- `System.Data.SqlClient` (v4.9.0) - Acceso a SQL Server
- `System.Configuration.ConfigurationManager` (v9.0.10) - Manejo de configuración

## 🎯 Patrones Implementados

- **Patrón DAL**: Separación entre lógica de datos y lógica de negocio
- **Patrón BLL**: Implementación de reglas de negocio
- **Patrón Mapper**: Conversión entre DTOs y Entidades
- **Patrón DTO**: Data Transfer Objects para acceso a datos
- **Try-Catch-Finally**: Manejo de excepciones en todas las capas
- **Using Statements**: Liberación correcta de recursos
- **Transacciones SQL**: Para operaciones múltiples
- **SqlParameters**: Prevención de SQL Injection

## ⚠️ Manejo de Excepciones

La aplicación captura y maneja:
- `BusinessRuleException` - Violaciones de reglas de negocio
- `InvalidPriceException` - Precio inválido
- `InvalidTitleException` - Título insuficiente
- `InvalidDescriptionException` - Descripción insuficiente
- `InvalidCategoryException` - Categoría no asignada
- `ApplicationNotFoundException` - Aplicación no encontrada
- `SqlException` - Errores de base de datos

Todos los errores se muestran al usuario con mensajes descriptivos.

## 🔐 Seguridad

✅ SqlParameters para evitar SQL Injection
✅ Validación de entrada en BLL
✅ Excepciones customizadas para errores de negocio
✅ Transacciones para integridad de datos
✅ Cadena de conexión en archivo de configuración

## 📞 Soporte

Para problemas o preguntas sobre la implementación, consulte:
- Archivo de configuración: `UAIStore.UI\App.config`
- Scripts SQL: `Scripts\CreateDatabase.sql`
- Documentación de excepciones: `UAIStore.Entity\Exceptions\BusinessExceptions.cs`

---

Desarrollado con .NET 9.0 y arquitectura en capas
