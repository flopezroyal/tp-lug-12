# Instrucciones de Instalación de Base de Datos

## Opción 1: Usando SQL Server Management Studio (SSMS)

1. Abra SQL Server Management Studio
2. Conéctese a su instancia de SQL Server
3. Abra el archivo: `Scripts\CreateDatabase.sql`
4. Presione `F5` o haga clic en "Execute" (Ejecutar)
5. La base de datos "UAIStore" se creará con las tablas y datos iniciales

## Opción 2: Usando sqlcmd desde PowerShell

```powershell
# Navegar a la carpeta del proyecto
cd C:\Users\Fede\Downloads\tp-lug-12

# Ejecutar el script SQL
sqlcmd -S localhost -i Scripts\CreateDatabase.sql

# Si usa instancia nombrada:
sqlcmd -S localhost\SQLEXPRESS -i Scripts\CreateDatabase.sql

# Si usa autenticación SQL Server (no Windows Integrated):
sqlcmd -S servidor -U usuario -P contraseña -i Scripts\CreateDatabase.sql
```

## Opción 3: Usando Azure Data Studio

1. Abra Azure Data Studio
2. Conéctese a SQL Server
3. Presione `Ctrl+K Ctrl+O` para abrir un archivo
4. Seleccione `Scripts\CreateDatabase.sql`
5. Presione `Ctrl+Shift+E` para ejecutar
6. O haga clic en "Run" (Ejecutar)

## Opción 4: Usando Visual Studio

1. En Visual Studio, presione `Ctrl+Shift+E` para abrir SQL Server Object Explorer
2. Conéctese a su instancia local de SQL Server
3. Haga clic derecho en "SQL Server" y seleccione "Add SQL Server"
4. Una vez conectado, abra `Scripts\CreateDatabase.sql`
5. Presione `Ctrl+Shift+E` para ejecutar

## Verificación

Después de ejecutar el script, verifique que se creó correctamente:

```sql
-- En SSMS o cualquier cliente SQL, ejecute:

-- Ver base de datos creada
SELECT * FROM sys.databases WHERE name = 'UAIStore'

-- Cambiar a la base de datos
USE UAIStore

-- Ver tablas
SELECT * FROM INFORMATION_SCHEMA.TABLES

-- Ver datos en Categoria
SELECT * FROM Categoria

-- Ver datos en Aplicacion
SELECT * FROM Aplicacion
```

## Solución de Problemas

### Error: "Cannot connect to server"
- Verifique que SQL Server está corriendo
- Asegúrese de usar el nombre correcto del servidor
- Si usa LocalDB, intente: `(localdb)\mssqllocaldb`

### Error: "Login failed"
- Verifique credenciales de SQL Server
- Asegúrese de tener permisos para crear bases de datos

### Error: "The file does not exist"
- Verifique la ruta del archivo SQL
- Use rutas absolutas o relativas correctas

### La aplicación no puede conectarse
- Verifique que la cadena de conexión en `App.config` sea correcta
- Modifique el nombre del servidor en `App.config` si es necesario
- Ejemplo: `Server=localhost;Database=UAIStore;Integrated Security=true;`

## Cadenas de Conexión Comunes

```xml
<!-- LocalDB (desarrollo local) -->
<add name="UAIStore" 
     connectionString="Server=(localdb)\mssqllocaldb;Database=UAIStore;Integrated Security=true;" />

<!-- Instancia local -->
<add name="UAIStore" 
     connectionString="Server=localhost;Database=UAIStore;Integrated Security=true;" />

<!-- SQL Server Express -->
<add name="UAIStore" 
     connectionString="Server=localhost\SQLEXPRESS;Database=UAIStore;Integrated Security=true;" />

<!-- Con autenticación SQL Server -->
<add name="UAIStore" 
     connectionString="Server=servidor;Database=UAIStore;User Id=sa;Password=contraseña;" />
```

## Datos Iniciales

El script crea automáticamente:

### Categorías (5 registros):
- Juegos
- Productividad
- Educación
- Entretenimiento
- Comunicación

### Aplicaciones (5 ejemplos):
1. **Super Adventure Game** - Juegos - $29.99
2. **Office Suite Pro** - Productividad - $49.99
3. **Learn Math Fast** - Educación - $19.99
4. **Music Player Plus** - Entretenimiento - $9.99
5. **Chat Connect** - Comunicación - Gratis

## Restaurar Base de Datos

Si necesita restaurar a estado inicial:

```sql
-- Conectarse a master
USE master

-- Eliminar base de datos
DROP DATABASE IF EXISTS UAIStore

-- Luego ejecutar el script CreateDatabase.sql nuevamente
```

---

Para problemas adicionales, consulte el README.md
