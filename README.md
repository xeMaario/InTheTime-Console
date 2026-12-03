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

La rama principal será `main`. Cada integrante debe trabajar en su rama:

- Hernán: `feature/hernan-inventario`
- Victoria: `feature/victoria-historial-eventos`
- Diego: `feature/diego-puntuaciones-integracion`

Ejemplo de comandos para cada integrante (cambiar el nombre de la rama según corresponda):

```bash
git switch main
git pull origin main
git switch -c feature/hernan-inventario
# realizar los cambios asignados
git add .
git commit -m "Agrega inventario con List"
git push -u origin feature/hernan-inventario
```

Después, en GitHub:

1. Abrir **Pull requests** y seleccionar **New pull request**.
2. Elegir como destino `main` y como origen la rama propia.
3. Explicar qué se modificó y cómo se probó.
4. Solicitar a otro integrante que revise el código.
5. El revisor deja comentarios y aprueba cuando los cambios estén correctos.
6. Integrar el Pull Request a `main`.

El revisor debe ser una persona distinta del autor del Pull Request. Si los tres integrantes participan, pueden revisar por turnos: Hernán revisa a Victoria, Victoria revisa a Diego y Diego revisa a Hernán.

## 9. Evidencias recomendadas para la entrega

- Captura de las ramas de los tres integrantes.
- Historial de commits donde aparezca la cuenta real de cada autor.
- Los tres Pull Requests y sus revisiones/aprobaciones.
- Captura del juego ejecutándose en la terminal.
- Captura o revisión del código donde se observan las cuatro estructuras.

---

**Proyecto académico — Unidad 3: estructuras de datos y control de versiones.**
