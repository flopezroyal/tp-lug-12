# Documentación Técnica - UAIStore

## 🏛️ Arquitectura en Capas

### Dependencias entre Capas

```
UI (Windows Forms)
  ↓
BLL (Business Logic Layer)
  ↓ + ↓
DAL (Data Access Layer)  Mapper
  ↓ + ↓
Entity (Domain Objects)
```

**Regla de Dependencia:**
- UI solo depende de Entity y BLL
- BLL depende de Entity, DAL y Mapper
- DAL depende de Entity
- Mapper depende de Entity y DAL
- Entity no depende de nada

### 1. Capa Entity (UAIStore.Entity)

**Responsabilidad:** Contiene los objetos de dominio y excepciones.

**Clases principales:**

#### Aplicacion.cs
```csharp
public class Aplicacion
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }
    public string? Desarrolladora { get; set; }
    public decimal Precio { get; set; }
    public int IdCategoria { get; set; }
    public Categoria? Categoria { get; set; }
}
```

#### Categoria.cs
```csharp
public class Categoria
{
    public int Id { get; set; }
    public string? Descripcion { get; set; }
}
```

#### BusinessExceptions.cs
```csharp
// Excepciones de negocio personalizadas
- BusinessRuleException (base)
- InvalidPriceException
- InvalidTitleException
- InvalidDescriptionException
- InvalidCategoryException
- ApplicationNotFoundException
```

### 2. Capa DAL (UAIStore.DAL)

**Responsabilidad:** Acceso y persistencia de datos en SQL Server.

**Características:**
- ✅ Using statements para liberación de recursos
- ✅ SqlParameters para prevenir SQL Injection
- ✅ Transacciones ACID
- ✅ Manejo de SqlException

**Clases principales:**

#### BaseDAL.cs
```csharp
public abstract class BaseDAL
{
    // Lectura de cadena de conexión desde App.config
    protected string ConnectionString { get; private set; }
    
    // Factory para crear conexiones
    protected SqlConnection CreateConnection()
}
```

#### CategoriaDAL.cs
```csharp
public class CategoriaDAL : BaseDAL
{
    public List<Categoria> ObtenerTodas()
    public Categoria? ObtenerPorId(int id)
    public bool Existe(int id)
}
```

#### AplicacionDAL.cs
```csharp
public class AplicacionDAL : BaseDAL
{
    public int Insertar(Aplicacion aplicacion)
    public void InsertarMultiple(List<Aplicacion> aplicaciones)  // Con transacción
    public void Actualizar(Aplicacion aplicacion)
    public void Eliminar(int id)
    public Aplicacion? ObtenerPorId(int id)
    public List<Aplicacion> ObtenerTodas()
    public bool Existe(int id)
}
```

**Ejemplo de método transaccional:**
```csharp
public void InsertarMultiple(List<Aplicacion> aplicaciones)
{
    using (SqlConnection conexion = CreateConnection())
    {
        conexion.Open();
        SqlTransaction transaccion = conexion.BeginTransaction();
        
        try
        {
            foreach (var aplicacion in aplicaciones)
            {
                // INSERT statements con transacción
                using (SqlCommand comando = new SqlCommand(query, conexion, transaccion))
                {
                    comando.ExecuteNonQuery();
                }
            }
            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
        finally
        {
            transaccion.Dispose();
        }
    }
}
```

### 3. Capa Mapper (UAIStore.Mapper)

**Responsabilidad:** Convertir entre DTOs (Data Transfer Objects) y Entidades.

**DTO Pattern:**
```
Tabla BD → DataReader → DTO → Entity (Aplicacion)
    ↓                            ↓
  Datos crudos              Objeto de negocio
```

**Clases:**

#### CategoriaMapper.cs
```csharp
public class CategoriaDTO
{
    public int Id { get; set; }
    public string? Descripcion { get; set; }
}

public class CategoriaMapper
{
    public static Categoria DTOToEntity(CategoriaDTO dto)
    public static CategoriaDTO EntityToDTO(Categoria entity)
    public static List<Categoria> DTOListToEntityList(List<CategoriaDTO> dtoList)
    public static List<CategoriaDTO> EntityListToDTOList(List<Categoria> entityList)
}
```

#### AplicacionMapper.cs
```csharp
public class AplicacionDTO
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    // ... otros campos
}

public class AplicacionMapper
{
    // Métodos de conversión similares a CategoriaMapper
}
```

### 4. Capa BLL (UAIStore.BLL)

**Responsabilidad:** Implementar reglas de negocio y validaciones.

**Características:**
- ✅ Validación de datos antes de persisten cia
- ✅ Excepciones de negocio customizadas
- ✅ Lógica transaccional
- ✅ Encapsulación de complejidad

**Clases principales:**

#### CategoriaBLL.cs
```csharp
public class CategoriaBLL
{
    private CategoriaDAL _categoriaDAL;
    
    public CategoriaBLL()
    {
        _categoriaDAL = new CategoriaDAL();
    }
    
    public List<Categoria> ObtenerTodas()
    public Categoria ObtenerPorId(int id)
    public bool Existe(int id)
}
```

#### AplicacionBLL.cs
```csharp
public class AplicacionBLL
{
    private AplicacionDAL _aplicacionDAL;
    private CategoriaBLL _categoriaBLL;
    
    private const int TITULO_MIN_LENGTH = 5;
    private const int DESCRIPCION_MIN_LENGTH = 15;
    private const decimal PRECIO_MIN = 0m;
    
    // Validación centralizada
    private void ValidarAplicacion(Aplicacion aplicacion)
    {
        // Validar título (≥5 caracteres)
        if (aplicacion.Titulo?.Length < TITULO_MIN_LENGTH)
            throw new InvalidTitleException();
        
        // Validar descripción (≥15 caracteres)
        if (aplicacion.Descripcion?.Length < DESCRIPCION_MIN_LENGTH)
            throw new InvalidDescriptionException();
        
        // Validar precio (≥0)
        if (aplicacion.Precio < PRECIO_MIN)
            throw new InvalidPriceException();
        
        // Validar categoría existe
        if (!_categoriaBLL.Existe(aplicacion.IdCategoria))
            throw new InvalidCategoryException();
    }
    
    public int Insertar(Aplicacion aplicacion)
    public void InsertarMultiple(List<Aplicacion> aplicaciones)
    public void Actualizar(Aplicacion aplicacion)
    public void Eliminar(int id)
    public Aplicacion ObtenerPorId(int id)
    public List<Aplicacion> ObtenerTodas()
}
```

**Flujo de validación en InsertarMultiple:**
```
1. Validar que lista no esté vacía
2. Validar TODAS las aplicaciones (fail-fast)
3. Si todas son válidas → Insertarlas transaccionalmente
4. Si una falla → Rollback de todas
5. Excepciones se propagan a UI
```

### 5. Capa UI (UAIStore.UI)

**Responsabilidad:** Interfaz con el usuario y coordinación de operaciones.

**Componentes:**

#### Form1.cs (MainForm)
- TabControl con 4 pestañas
- Cargar categorías al iniciar
- Manejo de eventos de botones
- Captura de excepciones y mensajes

**Estructura de la UI:**

```
┌─────────────────────────────────────┐
│  UAIStore - Gestor de Aplicaciones  │
├─────────────────────────────────────┤
│ [Alta] [Modificar] [Eliminar] [Ver] │
├─────────────────────────────────────┤
│                                     │
│   Tab 1: Alta de Aplicación         │
│   ├─ TextBox: Título                │
│   ├─ TextBox: Descripción           │
│   ├─ TextBox: Desarrolladora        │
│   ├─ TextBox: Precio                │
│   ├─ ComboBox: Categoría            │
│   ├─ Button: Agregar a Lista        │
│   └─ Button: Confirmar Cambios      │
│                                     │
│   Tab 2: Modificar Aplicación       │
│   ├─ TextBox: ID                    │
│   ├─ TextBox: Nuevo Título          │
│   ├─ TextBox: Nueva Descripción     │
│   ├─ TextBox: Nueva Desarrolladora  │
│   ├─ TextBox: Nuevo Precio          │
│   ├─ ComboBox: Nueva Categoría      │
│   └─ Button: Modificar              │
│                                     │
│   Tab 3: Eliminar Aplicación        │
│   ├─ TextBox: ID                    │
│   └─ Button: Eliminar               │
│                                     │
│   Tab 4: Ver Aplicaciones           │
│   └─ DataGridView: Todas aplicaciones│
│                                     │
└─────────────────────────────────────┘
```

## 🔐 Seguridad y Buenas Prácticas

### 1. Prevención de SQL Injection
```csharp
// ✅ CORRECTO - Usando SqlParameters
using (SqlCommand cmd = new SqlCommand(query, conexion))
{
    cmd.Parameters.AddWithValue("@Titulo", aplicacion.Titulo);
    cmd.Parameters.AddWithValue("@Precio", aplicacion.Precio);
    cmd.ExecuteNonQuery();
}

// ❌ INCORRECTO - Concatenación de strings
string query = $"INSERT INTO Aplicacion VALUES ('{aplicacion.Titulo}')";
```

### 2. Liberación de Recursos
```csharp
// ✅ CORRECTO - Using statements
using (SqlConnection conexion = CreateConnection())
{
    using (SqlCommand comando = new SqlCommand(query, conexion))
    {
        // Los recursos se liberan automáticamente
    }
}

// ❌ INCORRECTO - Sin liberación explícita
SqlConnection conexion = new SqlConnection(connStr);
conexion.Open();
// Recurso no se libera correctamente
```

### 3. Transacciones ACID
```csharp
// ✅ CORRECTO - Transacción completa
SqlTransaction transaccion = conexion.BeginTransaction();
try
{
    // Ejecutar múltiples operaciones
    transaccion.Commit();
}
catch
{
    transaccion.Rollback();
}
finally
{
    transaccion.Dispose();
}
```

### 4. Manejo de Excepciones en Capas
```csharp
// DAL
try
{
    // Acceso a BD
}
catch (SqlException ex)
{
    throw new Exception("Error al insertar", ex);
}

// BLL
try
{
    ValidarAplicacion(app);
    _dal.Insertar(app);
}
catch (BusinessRuleException)
{
    throw; // Re-lanzar excepciones de negocio
}
catch (Exception ex)
{
    throw new BusinessRuleException("Error inesperado", ex);
}

// UI
try
{
    _bll.Insertar(app);
}
catch (BusinessRuleException ex)
{
    MessageBox.Show(ex.Message, "Error de Validación");
}
```

## 📋 Flujos de Operación

### Flujo: Alta de Aplicación

```
1. Usuario ingresa datos en Tab "Alta"
   ↓
2. Usuario presiona "Agregar a Lista"
   ↓
3. Form1.btnAgregarAplicacion_Click()
   ├─ Validar campos no vacíos
   ├─ ParsearPrecio a decimal
   ├─ Crear objeto Aplicacion
   ├─ Llamar a BLL.Insertar(aplicacion)
   │   ↓
   │   BLL.ValidarAplicacion()
   │   ├─ Validar título ≥5 caracteres
   │   ├─ Validar descripción ≥15 caracteres
   │   ├─ Validar precio ≥0
   │   ├─ Validar categoría existe (DAL.Existe)
   │   └─ Lanzar excepción si falla
   │
   ├─ Si es válida → Agregar a _aplicacionesEnMemoria
   ├─ Limpiar campos
   └─ Mostrar mensaje "Agregada a lista"
   
4. Usuario presiona "Confirmar Cambios"
   ↓
5. Form1.btnConfirmarCambios_Click()
   ├─ Verificar que haya aplicaciones en lista
   ├─ Llamar a BLL.InsertarMultiple()
   │   ↓
   │   Para cada aplicación en lista:
   │   ├─ Validar (como en paso 3)
   │   ├─ Si una falla → Rollback de todas
   │   └─ Si todas OK → Insertar transaccionalmente
   │
   ├─ Si OK → Vaciar lista en memoria
   ├─ Recargar DataGrid
   └─ Mostrar "Guardadas exitosamente"
```

### Flujo: Modificación de Aplicación

```
1. Usuario ingresa ID en Tab "Modificar"
   ↓
2. Usuario presiona "Modificar"
   ↓
3. Form1.btnModificar_Click()
   ├─ Parsear ID
   ├─ Llamar a BLL.ObtenerPorId(id)
   │   ├─ Validar ID > 0
   │   ├─ Llamar a DAL.ObtenerPorId(id)
   │   ├─ Si es null → ApplicationNotFoundException
   │   └─ Retornar aplicacion existente
   │
   ├─ Crear nueva Aplicacion con:
   │   ├─ Campos vacíos mantienen valor anterior
   │   ├─ Campos llenos usan nuevo valor
   │
   ├─ Llamar a BLL.Actualizar(nueva)
   │   ├─ Validar ID válido
   │   ├─ Validar aplicación existe
   │   ├─ ValidarAplicacion() con nuevos datos
   │   ├─ DAL.Actualizar() con transacción
   │
   ├─ Recargar DataGrid
   └─ Mostrar "Modificada exitosamente"
```

### Flujo: Eliminación de Aplicación

```
1. Usuario ingresa ID en Tab "Eliminar"
   ↓
2. Usuario presiona "Eliminar"
   ↓
3. Form1.btnEliminar_Click()
   ├─ Parsear ID
   ├─ Mostrar confirmación al usuario
   │
   ├─ Si usuario confirma:
   │   ├─ Llamar a BLL.Eliminar(id)
   │   │   ├─ Validar ID > 0
   │   │   ├─ Validar aplicación existe
   │   │   └─ DAL.Eliminar() con transacción
   │   │
   │   ├─ Recargar DataGrid
   │   └─ Mostrar "Eliminada exitosamente"
   │
   └─ Si usuario cancela: No hacer nada
```

## 📊 Diagrama de Clases

```
┌─────────────────────┐
│    Aplicacion       │
├─────────────────────┤
│ + Id: int           │
│ + Titulo: string    │
│ + Descripcion: str  │
│ + Desarrolladora: st│
│ + Precio: decimal   │
│ + IdCategoria: int  │
│ + Categoria: Cat    │
└─────────────────────┘
        ▲
        │ contiene
        │
    ┌───┴─────────────┐
    │                 │
┌───┴──────────┐  ┌──┴──────────┐
│  Categoria   │  │AplicacionDAL│
├──────────────┤  ├──────────────┤
│+ Id: int     │  │ + Insertar() │
│+ Descripcion │  │ + Actualizar │
└──────────────┘  │ + Eliminar() │
                  │ + Obtener*() │
                  └──────┬───────┘
                         │
                    ┌────▼──────────┐
                    │  BaseDAL      │
                    ├───────────────┤
                    │ # ConnString  │
                    │ # CreateConn()│
                    └───────────────┘
```

## 🗄️ Esquema de Base de Datos

```sql
CREATE TABLE Categoria (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Descripcion nvarchar(100) NOT NULL
)

CREATE TABLE Aplicacion (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Titulo nvarchar(100) NOT NULL,
    Descripcion nvarchar(500) NOT NULL,
    Desarrolladora nvarchar(100) NOT NULL,
    Precio decimal(18,2) NOT NULL CHECK (Precio >= 0),
    IdCategoria int NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categoria(Id)
)

CREATE INDEX IX_Aplicacion_Titulo ON Aplicacion(Titulo)
CREATE INDEX IX_Aplicacion_IdCategoria ON Aplicacion(IdCategoria)
```

## 🚀 Performance

### Optimizaciones implementadas:
1. Índices en claves foráneas (IdCategoria)
2. Índices en búsquedas frecuentes (Titulo)
3. Consultas parametrizadas (evitan re-parsing)
4. Caché de categorías en memoria (UI)
5. Conexiones reutilizables via using

### Mejoras futuras:
- Connection pooling automático en SqlClient
- Caché distribuida para categorías
- Paginación en DataGrid
- Lazy loading de relaciones
- Async/await para operaciones DB

---

Documento técnico completo de la arquitectura UAIStore.
