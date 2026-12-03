# In The Time — Proyecto de consola en C#

## 1. Descripción

**In The Time** es una adaptación de consola en C# inspirada en el proyecto original de Unity. El jugador explora una estación detenida en el tiempo, encuentra objetos y desbloquea nuevas zonas. Esta versión permite demostrar el uso práctico de estructuras de datos del curso.

> Nota: el archivo original recibido es un proyecto de Unity 6. Esta carpeta contiene una versión independiente de consola para cumplir el requisito de C# de consola. No reemplaza ni modifica las escenas y recursos del proyecto Unity original.

## 2. Estructuras de datos utilizadas

| Estructura | Archivo | Aplicación dentro del juego | ¿Por qué se utiliza? |
|---|---|---|---|
| `List<string>` | `Services/Inventory.cs` | Guarda los objetos que recoge el jugador. | Permite agregar, consultar y recorrer los objetos del inventario. |
| `Stack<string>` | `Services/ActionHistory.cs` | Guarda las acciones realizadas. | Sigue el principio LIFO: la última acción registrada aparece primero. |
| `Queue<string>` | `Services/EventQueue.cs` | Organiza los sucesos narrativos pendientes. | Sigue el principio FIFO: el primer evento agregado es el primero en procesarse. |
| `Dictionary<string, int>` | `Services/ScoreBoard.cs` | Relaciona el nombre de cada jugador con su puntuación. | Permite consultar y actualizar puntos mediante una clave. |

Las estructuras se usan en la lógica del juego, no solamente como ejemplos aislados.

## 3. Requisitos

- .NET 8 SDK o superior.
- Windows, macOS o Linux.
- Terminal o consola.

## 4. Cómo ejecutar

1. Descargar o clonar el repositorio.
2. Abrir una terminal en la carpeta donde está `InTheTime.csproj`.
3. Ejecutar:

```bash
dotnet run
```

Para compilar sin iniciar el juego:

```bash
dotnet build
```

## 5. Controles y funcionamiento

- `1`: explorar la estación.
- `2`: consultar el inventario.
- `3`: consultar el historial de acciones.
- `4`: procesar el siguiente evento narrativo.
- `5`: consultar las puntuaciones.
- `6`: mostrar ayuda.
- `0`: finalizar la partida.

Durante la exploración, primero se puede revisar el andén para obtener un boleto. Después se puede entrar a la sala del reloj y conseguir un engranaje.

## 6. Errores conocidos y limitaciones

- Esta versión es de consola y no incluye gráficos, animaciones ni controles de teclado en tiempo real.
- El progreso y las puntuaciones se mantienen únicamente durante la ejecución; no se guardan en archivos.
- La opción de historial permite consultar las acciones, pero no deshacerlas.
- El contenido jugable es una adaptación académica breve y no contiene todos los niveles o recursos de la versión Unity.
- Se requiere tener instalado .NET 8 para compilar y ejecutar el proyecto.

## 7. Integrantes y distribución del trabajo

La siguiente es la **distribución propuesta** para que cada integrante desarrolle, revise y registre su parte mediante commits y Pull Requests propios:

| Integrante | Responsabilidad propuesta | Archivos / tareas |
|---|---|---|
| Hernán | Inventario y objetos del jugador (`List`). | `Services/Inventory.cs`; probar recolección y consulta de objetos. |
| Victoria | Historial y eventos (`Stack` y `Queue`). | `Services/ActionHistory.cs`, `Services/EventQueue.cs`; probar orden LIFO y FIFO. |
| Diego | Puntuaciones e integración del juego. | `Services/ScoreBoard.cs`, `Services/GameEngine.cs`, `Program.cs` y revisión del README. |

Cada integrante debe realizar realmente su parte y subir sus propios commits desde su cuenta. Los nombres de esta tabla indican el reparto previsto, no constituyen por sí solos evidencia de commits o revisiones ya realizados.

## 8. Flujo de trabajo con Git y GitHub

El proyecto utiliza Git y GitHub para organizar el desarrollo mediante ramas independientes y Pull Requests.

La rama principal es `main`. Cada integrante cuenta con una rama de trabajo:

- **Hernán:** `feature/inventario-hernan`
- **Victoria:** `feature/historial-eventos-victoria`
- **Diego:** `feature/puntuaciones-diego`

### Proceso de trabajo

Cada integrante debe realizar sus cambios en su propia rama y registrarlos mediante commits.

Ejemplo para actualizar la rama de Hernán:

```bash
git switch main
git pull origin main
git switch feature/inventario-hernan
git pull origin feature/inventario-hernan
```

Después de realizar los cambios correspondientes:

```bash
git add .
git commit -m "Mejora el inventario con List"
git push
```

Los demás integrantes siguen el mismo procedimiento utilizando sus respectivas ramas.

### Pull Requests y revisión

1. Entrar al repositorio en GitHub.
2. Abrir la sección **Pull requests**.
3. Seleccionar **New pull request**.
4. Elegir `main` como rama de destino y la rama del integrante como origen.
5. Describir los cambios realizados y las pruebas efectuadas.
6. Solicitar la revisión de otro integrante.
7. Después de la aprobación, integrar los cambios a `main`.

### Organización de las revisiones

Los integrantes pueden revisar el trabajo de sus compañeros por turnos:

- Hernán revisa el Pull Request de Victoria.
- Victoria revisa el Pull Request de Diego.
- Diego revisa el Pull Request de Hernán.

El autor del Pull Request no debe aprobar su propio trabajo.

## 9. Evidencias recomendadas para la entrega

- Captura de las ramas de los tres integrantes.
- Historial de commits donde aparezca la cuenta real de cada autor.
- Los tres Pull Requests y sus revisiones/aprobaciones.
- Captura del juego ejecutándose en la terminal.
- Captura o revisión del código donde se observan las cuatro estructuras.

---

**Proyecto académico — Unidad 3: estructuras de datos y control de versiones.**
