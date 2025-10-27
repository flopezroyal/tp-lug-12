# Guía de Ejecución y Debugging - UAIStore

## 🚀 Ejecución de la Aplicación

### Prerequisitos
1. ✅ Base de datos creada (ver INSTALACION_BD.md)
2. ✅ .NET 9.0 SDK instalado
3. ✅ Visual Studio 2022 o código de editor
4. ✅ SQL Server ejecutándose

### Método 1: Desde Visual Studio

1. Abra `UAIStore.sln` en Visual Studio
2. Haga clic derecho en `UAIStore.UI` → "Set as Startup Project"
3. Presione `F5` o "Debug" → "Start Debugging"
4. La aplicación se abrirá

### Método 2: Desde Terminal

```powershell
# Navegar a la carpeta del proyecto
cd C:\ruta\al\proyecto\tp-lug-12

# Ejecutar la aplicación
dotnet run --project UAIStore.UI\UAIStore.UI.csproj

# O compilar primero luego ejecutar
dotnet build -c Release
dotnet UAIStore.UI\bin\Release\net9.0-windows\UAIStore.UI.exe
```

### Método 3: Ejecutar desde el explorador

1. Navegue a: `UAIStore.UI\bin\Debug\net9.0-windows\`
2. Doble clic en `UAIStore.UI.exe`
3. La aplicación se ejecutará

## 🔍 Debugging en Visual Studio

### Configurar puntos de ruptura

```csharp
// En Form1.cs, línea de eventos
private void btnAgregarAplicacion_Click(object sender, EventArgs e)
{
    // Presione F9 aquí para agregar breakpoint
    // La ejecución se pausará en este punto
}
```

### Debug Step-by-Step

1. Presione `F5` para iniciar debugging
2. Ingrese datos en la interfaz
3. Presione el botón (ejecutará hasta breakpoint)
4. Use `F10` para avanzar línea por línea (Step Over)
5. Use `F11` para entrar en métodos (Step Into)
6. Use `Shift+F11` para salir de métodos (Step Out)
7. Presione `F5` para continuar ejecución

### Watch/Inspección de Variables

1. Durante ejecución pausada, haga clic derecho en variable
2. Seleccione "Add Watch"
3. Vea valor en ventana "Watch"

```csharp
// Ejemplo: ver contenido de lista
List<Aplicacion> _aplicacionesEnMemoria  // Right-click → Add Watch
// Verá: Count = 3, elementos individuales
```

### Immediate Window (Console de Debugging)

1. Presione `Ctrl+Alt+I` para abrir Immediate Window
2. Escriba comandos durante pausa:

```csharp
// Ver contenido de variable
?_aplicacionesEnMemoria.Count
> 3

// Ejecutar método
?_aplicacionBLL.ObtenerTodas()
> List<Aplicacion> with 5 items

// Cambiar variable (cuidado)
_aplicacionesEnMemoria.Clear()
```

## 🐛 Troubleshooting

### Problema: "No se encontró la cadena de conexión"

**Síntomas:**
```
System.InvalidOperationException: No se encontró la cadena de conexión 
'UAIStore' en el archivo de configuración
```

**Soluciones:**
1. Verifique que `App.config` existe en `UAIStore.UI\`
2. Verifique que contiene:
   ```xml
   <connectionStrings>
       <add name="UAIStore" connectionString="..." />
   </connectionStrings>
   ```
3. Asegúrese que el XML está bien formado (sin errores de sintaxis)

### Problema: "Cannot connect to server"

**Síntomas:**
```
System.Data.SqlClient.SqlException: A network-related or instance-specific 
error occurred while establishing a connection
```

**Soluciones:**
1. Verifique que SQL Server está ejecutándose
2. Abra SQL Server Management Studio y conecte manualmente
3. Si no puede conectar, use: `Server=(localdb)\mssqllocaldb` en App.config
4. Intente diferentes strings de conexión:
   ```xml
   <!-- LocalDB -->
   Server=(localdb)\mssqllocaldb;Database=UAIStore;Integrated Security=true;
   
   <!-- Local -->
   Server=localhost;Database=UAIStore;Integrated Security=true;
   
   <!-- SQL Express -->
   Server=localhost\SQLEXPRESS;Database=UAIStore;Integrated Security=true;
   ```

### Problema: "La base de datos no existe"

**Síntomas:**
```
System.Data.SqlClient.SqlException: Cannot open database "UAIStore" 
requested by the login.
```

**Soluciones:**
1. Ejecute el script `Scripts\CreateDatabase.sql`
2. Verifique en SSMS que la BD existe:
   ```sql
   USE master
   SELECT * FROM sys.databases WHERE name = 'UAIStore'
   ```
3. Si no existe, cree manualmente:
   ```sql
   CREATE DATABASE UAIStore
   ```

### Problema: "Los datos no coinciden con la regla de negocio"

**Síntomas:**
- Mensaje: "El título debe tener al menos 5 caracteres"
- Aplicación no se guarda

**Soluciones:**
1. Verifique que ingresó datos válidos:
   - Título: ≥ 5 caracteres
   - Descripción: ≥ 15 caracteres
   - Precio: ≥ 0
   - Categoría: seleccionada
2. Ver métodos de validación en `AplicacionBLL.cs`

### Problema: "Rollback en múltiple inserción"

**Síntomas:**
```
Error al insertar múltiples aplicaciones. 
Todos los cambios han sido revertidos
```

**Significa:**
- Una o más aplicaciones tienen datos inválidos
- Ninguna se guardó (comportamiento correcto)

**Solución:**
- Revise cada aplicación antes de "Confirmar Cambios"
- Verifique que cumplen reglas de negocio

### Problema: "Application no encontrada"

**Síntomas:**
```
No se encontró la aplicación con ID 999
```

**Soluciones:**
1. Verifique que el ID existe en BD
2. Abra tab "Ver Aplicaciones" para ver IDs disponibles
3. Use IDs válidos en Modificar/Eliminar

### Problema: "UI congelada o lenta"

**Diagnóstico:**
- Operación tarda más de 5 segundos
- Interfaz no responde

**Causas posibles:**
1. Base de datos muy lenta
2. Conexión de red lenta
3. Cantidad muy grande de datos

**Soluciones:**
1. Verifique performance de BD
2. Agregue índices (ver DOCUMENTACION_TECNICA.md)
3. Implemente async/await para operaciones largas

## 🧪 Testing Manual

### Test Case 1: Flujo básico

```
1. Ejecutar aplicación
2. Ir a "Alta de Aplicación"
3. Ingresar:
   - Título: "TestApp"
   - Descripción: "Esta es una descripción de prueba válida"
   - Desarrolladora: "TestDev"
   - Precio: 9.99
   - Categoría: Juegos
4. Presionar "Agregar a Lista"
5. Presionar "Confirmar Cambios"
6. Ir a "Ver Aplicaciones"
7. ✓ Aplicación aparece en grid
```

### Test Case 2: Validación

```
1. Ir a "Alta de Aplicación"
2. Ingresar título: "App" (solo 3 caracteres)
3. Presionar "Agregar a Lista"
4. ✓ Aparece error: "El título debe tener al menos 5 caracteres"
5. ✓ No se agrega a lista
```

### Test Case 3: Modificación

```
1. Ir a "Ver Aplicaciones"
2. Anotar un ID existente (ej: 1)
3. Ir a "Modificar Aplicación"
4. Ingresar ID: 1
5. Ingresar nuevo título: "TítuloCambiado"
6. Presionar "Modificar"
7. ✓ Mensaje "Modificada exitosamente"
8. Ir a "Ver Aplicaciones"
9. ✓ Título se actualizó en grid
```

## 📝 Logs y Tracing

### Agregar logging simple

En `AplicacionBLL.cs`:
```csharp
public int Insertar(Aplicacion aplicacion)
{
    Console.WriteLine($"[BLL] Insertando: {aplicacion.Titulo}");
    try
    {
        ValidarAplicacion(aplicacion);
        Console.WriteLine("[BLL] Validación pasada");
        return _aplicacionDAL.Insertar(aplicacion);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[BLL] Error: {ex.Message}");
        throw;
    }
}
```

Luego en terminal/Output verá los logs:
```
[BLL] Insertando: TestApp
[BLL] Validación pasada
[BLL] Éxito
```

### Ver queries SQL

En `AplicacionDAL.cs`, imprima queries:
```csharp
using (SqlCommand comando = new SqlCommand(query, conexion))
{
    Console.WriteLine($"[DAL] Ejecutando: {query}");
    // ... resto del código
}
```

## 🔧 Recompilación

### Limpiar solución

```powershell
# Eliminar todas las compilaciones anteriores
dotnet clean UAIStore.sln

# Compilar nueva
dotnet build UAIStore.sln
```

### Recompilar un proyecto específico

```powershell
dotnet build UAIStore.BLL\UAIStore.BLL.csproj

dotnet build UAIStore.UI\UAIStore.UI.csproj
```

## 📊 Inspeccionar Base de Datos

### Desde SSMS

```sql
-- Ver todas las aplicaciones
USE UAIStore
SELECT * FROM Aplicacion

-- Ver aplicación específica
SELECT * FROM Aplicacion WHERE Id = 1

-- Ver con categoría
SELECT A.*, C.Descripcion as CategoriaNombre
FROM Aplicacion A
JOIN Categoria C ON A.IdCategoria = C.Id

-- Contar aplicaciones
SELECT COUNT(*) as Total FROM Aplicacion

-- Ver últimas insertadas
SELECT TOP 5 * FROM Aplicacion ORDER BY Id DESC
```

### Desde línea de comandos

```powershell
# Conectar e inspeccionar
sqlcmd -S localhost -E -d UAIStore

# Dentro de sqlcmd
USE UAIStore
GO

SELECT * FROM Categoria
GO

SELECT * FROM Aplicacion
GO

-- Para salir, escriba: EXIT
```

## 🚨 Errores Comunes y Soluciones

| Error | Causa | Solución |
|-------|-------|----------|
| `CS8618` | Propiedad nullable sin inicializar | Agregue `?` o `= null` |
| `CS1729` | Constructor no existe | Use `new()` sin parámetros |
| `FileNotFoundException` | App.config no encontrado | Copie a carpeta de salida |
| `SqlException` | Error de BD | Verifique conexión |
| `InvalidOperationException` | Lógica incorrecta | Debug step-by-step |

## ✅ Checklist de Validación

Antes de enviar:

- [ ] Compilación sin errores: `dotnet build UAIStore.sln`
- [ ] Base de datos creada: Script ejecutado
- [ ] App.config con conexión correcta
- [ ] Todas las tabs funcionan
- [ ] Validaciones funcionan
- [ ] Transacciones funcionan (rollback OK)
- [ ] Mensajes de error claros
- [ ] DataGrid se actualiza correctamente
- [ ] Sin leaks de recursos (Debug Memory)
- [ ] Performance aceptable

---

Guía completa de ejecución y debugging para UAIStore.
