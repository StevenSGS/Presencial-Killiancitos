# Presencial-Killiancitos
Repositorio para el proyecto del equipo Killiancitos.

---

Sistema web para el Banco Los Patitos Ahorro y Crédito orientado al análisis de riesgo financiero ante posibles casos de LAFT (Lavado de Activos y Financiamiento del Terrorismo) en Costa Rica. Permite gestionar personas, asociarlas a actividades financieras vulnerables, y evaluar su nivel de riesgo a partir de archivos de noticias y palabras clave. Desarrollado en ASP.NET MVC con arquitectura por capas y SQL Server como base de datos.

## Personas

Módulo de registro y gestión de personas sujetas a supervisión. Cada persona puede ser de tipo física o jurídica, y posee un estado de riesgo que se actualiza automáticamente tras cada análisis. Se valida que no existan dos personas con la misma identificación al momento de registrar.

La tabla `PERSONAS` almacena datos de identificación, tipo de identificación, nombre, apellidos, teléfono, correo, dirección, estado de riesgo (0: Sin análisis, 1: Bajo, 2: Medio, 3: Alto, 4: Crítico) y estado activo/inactivo.

Operaciones: Listar, Registrar, Editar, Detalles.

## Actividades Financieras

Catálogo de las actividades financieras que se consideran vulnerables según la Ley Antilavado de dinero en Costa Rica. Cada actividad tiene un nivel de riesgo propio (Bajo, Medio o Alto) que influye directamente en el cálculo de riesgo de la persona. No pueden existir dos actividades con el mismo nombre.

La tabla `ActividadFinanciera` contiene nombre único, descripción, nivel de riesgo (1-3) y estado. Viene precargada con actividades como profesionales en derecho, contaduría, casinos, compra y venta de bienes, comercio de metales preciosos, administración de dinero y cuentas bancarias de ahorros.

Operaciones: Listar, Registrar, Editar.

## Actividades Persona

Manejo de las actividades financieras asociadas a cada persona. Una persona puede tener múltiples actividades, y cada una se puede activar o desactivar sin eliminar el registro de la base de datos. Al momento de agregar, se filtran las actividades ya registradas para evitar duplicados.

La tabla `ActividadesPersona` posee llaves foráneas hacia `PERSONAS` y `ActividadFinanciera`, junto con fecha de registro, fecha de modificación y estado. El "eliminar" es un cambio de estado a inactivo, no una eliminación física del registro.

Operaciones: Listar por persona, Registrar, Eliminar (cambio de estado).

## Palabras Clave

Almacenamiento de palabras clave relacionadas con actividades de LAFT. Estas palabras se utilizan para buscar menciones dentro de los archivos de análisis y determinar si una persona aparece asociada a temas sospechosos.

La tabla `PalabrasClave` contiene la palabra, un orden de aparición y estado. Viene precargada con 10 palabras: Lavado, Activos, Terrorismo, Financiamiento, Blanqueo, Corrupción, Narcotráfico, Fraude, Soborno y Extorsión.

Operaciones: Listar, Registrar, Editar.

## Archivos de Análisis

Repositorio de artículos, noticias o documentos de texto donde se pueden encontrar personas relacionadas con casos de LAFT. Estos archivos son la fuente de información que utiliza el motor de análisis para buscar coincidencias con personas registradas.

La tabla `Archivo` almacena el nombre del archivo, el contenido completo del texto, la fuente (URL de origen) y la fecha de registro.

Operaciones: Listar, Registrar, Detalles.

## Análisis de Riesgo

Módulo principal del sistema. Realiza un análisis automatizado de cada persona buscando su nombre o identificación en los archivos de análisis, contando las palabras clave encontradas y evaluando sus actividades financieras para determinar un nivel de riesgo.

El proceso obtiene los archivos relevantes para la persona, busca las palabras clave activas en esos archivos, cuenta las ocurrencias (sin repetir en el mismo archivo), y evalúa las actividades financieras según su nivel de riesgo. Con esta información se calcula el nivel de riesgo final: Bajo, Medio, Alto o Crítico, y se actualiza el estado en la tabla de personas.

La tabla `Analisis_Persona` almacena cada análisis realizado con su nivel de riesgo generado, total de palabras clave encontradas, archivos emparejados, fecha de análisis y un comentario descriptivo según el resultado.

Operaciones: Analizar persona, Ver histórico, Ver todos los análisis.

## Bitácora

Registro automático de todas las operaciones realizadas en el sistema (registrar, editar, eliminar o errores). Cada evento queda registrado con la tabla afectada, tipo de evento, fecha, descripción y los datos antes y después del cambio en formato JSON. En caso de error, se almacena el mensaje y el stack trace completo.

La tabla `BITACORA_EVENTOS` contiene los campos: tabla de evento, tipo de evento, fecha, descripción, stack trace, datos anteriores y datos posteriores.

Operaciones: Registrar (automático), Listar.

## Autenticación

Sistema de autenticación y autorización basado en ASP.NET Identity. Permite el registro de usuarios con selección de rol y controla el acceso a los módulos según el rol asignado. Todas las vistas del sistema están bloqueadas hasta que el usuario se autentique.

Existen dos roles: Administrador (acceso a todos los módulos) y Analista (acceso limitado a Personas, Actividades Persona, Archivos, Palabras Clave y Análisis).

Las tablas de Identity incluyen `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims` y `AspNetUserLogins`.

Operaciones: Login, Registrar, Gestionar cuenta.

---

El sistema maneja errores y excepciones de forma controlada en cada operación, evitando que fallos inesperados interrumpan el funcionamiento de la aplicación.

## Diseño de Interfaz

Estética clara con acentos azules, inspirada principalmente en aplicaciones bancarias modernas y en la tendencia de interfaces fintech limpias, profesionales y fáciles de visualizar.

### Paleta de colores

<table>
  <tr>
    <td align="center" width="25%" bgcolor="#F8FAFC"><code>#F8FAFC</code></td>
    <td align="center" width="25%" bgcolor="#FFFFFF"><code>#FFFFFF</code></td>
    <td align="center" width="25%" bgcolor="#60A5FA"><code>#60A5FA</code></td>
    <td align="center" width="25%" bgcolor="#38BDF8"><code>#38BDF8</code></td>
  </tr>
</table>

### Recursos externos

- [Bootstrap 5.2.3](https://getbootstrap.com/) — framework CSS
- [Bootstrap Icons 1.11.3](https://icons.getbootstrap.com/) — librería de iconos
- [IBM Plex Sans](https://fonts.google.com/specimen/IBM+Plex+Sans) — tipografía

### Referencias

- [Mercury](https://mercury.com) — banca para startups, interfaz moderna y limpia
- [Revolut](https://revolut.com) — neobank, interfaz limpia y moderna
- [BCR Costa Rica](https://bcr.fi.cr) — referencia de diseño bancario
- [G2 Bank Dashboard](https://www.raghav4web.in/2025/08/g2-bank-dashboard-redefining-modern.html) — dashboard bancario moderno

## Requisitos

El proyecto está construido sobre ASP.NET MVC clásico (.NET Framework), por lo que **solo compila en Windows**.

| Componente | Versión |
|---|---|
| Sistema operativo | Windows 10/11 |
| SDK | .NET Framework 4.8 o 4.8.1 (incluido en Visual Studio 2022) |
| IDE | Visual Studio 2022 con la carga de trabajo "Desarrollo web y ASP.NET" |
| Base de datos | SQL Server 2019+ (Express es suficiente) |

### Puesta en marcha

1. Ejecutar los scripts de `Database/` en SQL Server para crear el esquema y los catálogos iniciales. `Database.sql` crea las tablas y `query identity.sql` prepara las tablas de ASP.NET Identity.
2. Abrir `Los_killiancitos_progra/Los_killiancitos_progra.slnx` en Visual Studio.
3. Ajustar la cadena de conexión `Contexto` en `Los_killiancitos_progra.UI/Web.config`. Por defecto apunta a `Server=(local);Database=PROYECTO_LOS_KILLIANCITOS` con autenticación integrada.
4. Restaurar paquetes NuGet y ejecutar el proyecto `Los_killiancitos_progra.UI`.

## Arquitectura

Solución en cuatro capas, sin dependencias cruzadas hacia arriba:

```
Los_killiancitos_progra.Abstracciones    Contratos, DTOs y modelos de UI
Los_killiancitos_progra.AccesoADatos    Entidades, contexto de EF y repositorios
Los_killiancitos_progra.LogicaDeNegocio Reglas de negocio y cálculo de riesgo
Los_killiancitos_progra.UI              Controladores MVC y vistas Razor
Los_killiancitos_progra.UI.Identity     Autenticación y autorización por roles
```
