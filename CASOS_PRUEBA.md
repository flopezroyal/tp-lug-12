# Casos de Prueba - UAIStore

## 📝 Escenarios de Prueba

### 1. ALTA DE APLICACIÓN - Casos Exitosos

#### TC-001: Alta de aplicación válida
```
Datos de entrada:
- Título: "Minecraft Game"
- Descripción: "Juego sandbox de construcción muy popular"
- Desarrolladora: "Mojang Studios"
- Precio: 26.99
- Categoría: Juegos

Resultado esperado:
✓ Aplicación agregada a lista en memoria
✓ Mensaje: "Aplicación agregada a la lista en memoria"
```

#### TC-002: Confirmar cambios con múltiples aplicaciones
```
Datos de entrada:
- Agregar 3 aplicaciones válidas
- Presionar "Confirmar Cambios"

Resultado esperado:
✓ Las 3 aplicaciones se guardan en BD
✓ DataGrid se actualiza mostrando todas
✓ Lista en memoria se vacía
✓ Mensaje: "Aplicaciones guardadas exitosamente"
```

### 2. ALTA DE APLICACIÓN - Casos de Error

#### TC-003: Título menor a 5 caracteres
```
Datos de entrada:
- Título: "App" (3 caracteres)
- Descripción: "Una descripción válida de prueba"
- Desarrolladora: "Developer"
- Precio: 19.99
- Categoría: Productividad

Resultado esperado:
✗ Error: "El título debe tener al menos 5 caracteres"
✗ Aplicación NO se agrega a la lista
```

#### TC-004: Descripción menor a 15 caracteres
```
Datos de entrada:
- Título: "ValidTitle"
- Descripción: "Corta" (5 caracteres)
- Desarrolladora: "Developer"
- Precio: 19.99
- Categoría: Productividad

Resultado esperado:
✗ Error: "La descripción debe tener al menos 15 caracteres"
✗ Aplicación NO se agrega
```

#### TC-005: Precio negativo
```
Datos de entrada:
- Título: "ValidApp"
- Descripción: "Una descripción válida y completa"
- Desarrolladora: "Developer"
- Precio: -5.00
- Categoría: Juegos

Resultado esperado:
✗ Error: "El precio no puede ser menor que cero"
✗ Aplicación NO se agrega
```

#### TC-006: Sin categoría seleccionada
```
Datos de entrada:
- Título: "ValidTitle"
- Descripción: "Una descripción válida y completa"
- Desarrolladora: "Developer"
- Precio: 9.99
- Categoría: (ninguna)

Resultado esperado:
✗ Alerta: "Debe seleccionar una categoría"
✗ Aplicación NO se agrega
```

#### TC-007: Fallo en múltiple insert - Rollback
```
Datos de entrada:
- Agregar aplicación 1: Válida ✓
- Agregar aplicación 2: Título inválido (< 5 caracteres) ✗
- Presionar "Confirmar Cambios"

Resultado esperado:
✗ Error: Toda la transacción se revierte
✗ Ninguna de las 2 aplicaciones se guarda en BD
✗ Mensaje: "Error al insertar múltiples aplicaciones. Todos los cambios han sido revertidos"
```

### 3. MODIFICACIÓN - Casos Exitosos

#### TC-008: Modificación válida
```
Datos de entrada:
- ID Aplicación: 1 (existente)
- Nuevo Título: "Minecraft Pro"
- Nueva Descripción: "El mejor juego sandbox de construcción disponible"
- Nueva Desarrolladora: "Mojang Entertainment"
- Nuevo Precio: 29.99
- Nueva Categoría: Juegos

Resultado esperado:
✓ Aplicación actualizada en BD
✓ DataGrid se actualiza
✓ Mensaje: "Aplicación modificada exitosamente"
```

#### TC-009: Modificación parcial (campos vacíos mantienen valores)
```
Datos de entrada:
- ID Aplicación: 1
- Nuevo Título: (vacío - mantiene actual)
- Nueva Descripción: "Nueva descripción válida"
- Nueva Desarrolladora: (vacío - mantiene actual)
- Nuevo Precio: (vacío - mantiene actual)
- Nueva Categoría: (no seleccionada - mantiene actual)

Resultado esperado:
✓ Solo descripción se actualiza
✓ Resto de campos permanecen igual
✓ Validaciones se aplican solo a campos con valores
```

### 4. MODIFICACIÓN - Casos de Error

#### TC-010: ID no existe
```
Datos de entrada:
- ID Aplicación: 999 (no existe)
- Nuevo Título: "Título Nuevo"
- Nueva Descripción: "Una descripción válida y completa"

Resultado esperado:
✗ Error: "No se encontró la aplicación con ID 999"
✗ BD no se modifica
```

#### TC-011: Modificación con datos inválidos
```
Datos de entrada:
- ID Aplicación: 1
- Nuevo Título: "App" (< 5 caracteres)
- Nueva Descripción: "Una descripción válida y completa"

Resultado esperado:
✗ Error: "El título debe tener al menos 5 caracteres"
✗ BD no se modifica
```

#### TC-012: Precio negativo en modificación
```
Datos de entrada:
- ID Aplicación: 1
- Nuevo Precio: -10.00

Resultado esperado:
✗ Error: "El precio no puede ser menor que cero"
✗ BD no se modifica
```

### 5. ELIMINACIÓN - Casos Exitosos

#### TC-013: Eliminación válida
```
Datos de entrada:
- ID Aplicación: 1
- Confirmar eliminación: Sí

Resultado esperado:
✓ Aplicación eliminada de BD
✓ DataGrid se actualiza
✓ Campo ID se limpia
✓ Mensaje: "Aplicación eliminada exitosamente"
```

#### TC-014: Cancelar eliminación
```
Datos de entrada:
- ID Aplicación: 1
- Confirmar eliminación: No

Resultado esperado:
✓ Operación cancelada
✓ BD permanece sin cambios
```

### 6. ELIMINACIÓN - Casos de Error

#### TC-015: ID no existe
```
Datos de entrada:
- ID Aplicación: 999 (no existe)

Resultado esperado:
✗ Error: "No se encontró la aplicación con ID 999"
✗ BD no se modifica
```

#### TC-016: ID inválido
```
Datos de entrada:
- ID Aplicación: "abc" (no es número)

Resultado esperado:
✗ Alerta: "Debe ingresar un ID válido"
✗ BD no se modifica
```

### 7. CONSULTA - Casos Exitosos

#### TC-017: Visualizar todas las aplicaciones
```
Resultado esperado:
✓ DataGrid muestra todas las aplicaciones
✓ Columnas visibles: ID, Título, Descripción, Desarrolladora, Precio, ID Categoría
✓ Precios formateados como moneda (C2)
✓ Datos ordenados por Título
```

#### TC-018: Actualización de DataGrid después de alta
```
Acciones:
1. Agregar aplicación
2. Presionar "Confirmar Cambios"
3. Ir a tab "Ver Aplicaciones"

Resultado esperado:
✓ La nueva aplicación aparece en el DataGrid
✓ Posición correcta según orden alfabético
```

### 8. VALIDACIÓN DE CATEGORÍAS

#### TC-019: Categorías cargadas al inicio
```
Resultado esperado:
✓ ComboBox de alta cargado con 5 categorías:
  - Juegos
  - Productividad
  - Educación
  - Entretenimiento
  - Comunicación
✓ ComboBox de modificación cargado igual
```

#### TC-020: Validar categoría no existe
```
Datos de entrada:
- Crear aplicación con IdCategoria: 999 (no existe)

Resultado esperado:
✗ Error: "Toda aplicación debe tener una categoría asignada"
✗ Aplicación NO se agrega
```

### 9. INTEGRACIÓN

#### TC-021: Flujo completo alta-modificación-consulta
```
Secuencia:
1. Agregar aplicación "Test App"
2. Confirmar cambios
3. Ir a tab "Ver Aplicaciones" - ✓ Aparece en DataGrid
4. Ir a tab "Modificar" - Cambiar título a "Test App Updated"
5. Ir a tab "Ver Aplicaciones" - ✓ Título actualizado
6. Ir a tab "Eliminar" - Eliminar la aplicación
7. Ir a tab "Ver Aplicaciones" - ✓ Desaparece del DataGrid

Resultado esperado:
✓ Todos los pasos se ejecutan correctamente
✓ BD siempre refleja estado actual
```

#### TC-022: Múltiple inserción exitosa
```
Acciones:
1. Agregar 5 aplicaciones válidas
2. Confirmar cambios

Verificación:
- Antes: BD tiene X aplicaciones
- Después: BD tiene X+5 aplicaciones
✓ Las 5 nuevas aparecen en DataGrid
✓ Todas con datos correctos
```

#### TC-023: Rollback en múltiple inserción
```
Acciones:
1. Agregar 3 aplicaciones válidas
2. Agregar 1 aplicación con título inválido
3. Confirmar cambios

Verificación:
- Antes: BD tiene X aplicaciones
- Después: BD tiene X aplicaciones (sin cambios)
✓ Ninguna de las 4 se insertó
✓ Transacción completamente revertida
```

## 🔍 Criterios de Aceptación

### Funcionales
- ✓ Alta: Validar datos y guardar transaccionalmente
- ✓ Modificación: Validar existencia y datos
- ✓ Eliminación: Validar existencia
- ✓ Consulta: Mostrar todos los registros

### No Funcionales
- ✓ Manejo de excepciones en todas las operaciones
- ✓ Mensajes claros al usuario
- ✓ UI responsiva
- ✓ SqlParameters en todas las queries
- ✓ Using statements para liberación de recursos
- ✓ Transacciones ACID

## 📊 Datos de Prueba Iniciales

```sql
-- Categorías (crear automáticamente)
1. Juegos
2. Productividad
3. Educación
4. Entretenimiento
5. Comunicación

-- Aplicaciones de ejemplo
1. Super Adventure Game | Juegos | $29.99
2. Office Suite Pro | Productividad | $49.99
3. Learn Math Fast | Educación | $19.99
4. Music Player Plus | Entretenimiento | $9.99
5. Chat Connect | Comunicación | $0.00
```

---

Ejecute estos casos de prueba para validar que la aplicación cumple todos los requisitos.
