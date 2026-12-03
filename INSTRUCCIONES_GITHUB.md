# Guía breve para publicar el proyecto en GitHub

## Crear el repositorio

1. En GitHub, crear un repositorio vacío llamado `InTheTime`.
2. Descomprimir esta carpeta y abrir una terminal dentro de ella.
3. Ejecutar:

```bash
git init
git add .
git commit -m "Prepara proyecto base de In The Time"
git branch -M main
git remote add origin URL_DEL_REPOSITORIO
git push -u origin main
```

## Trabajo individual de cada integrante

Cada persona debe clonar el repositorio en su computadora, crear su rama, modificar los archivos de su responsabilidad, hacer commits con su propia cuenta y subir la rama. No compartan una misma cuenta para simular autores distintos.

### Hernán

```bash
git switch main
git pull origin main
git switch -c feature/hernan-inventario
# editar Services/Inventory.cs
git add Services/Inventory.cs
git commit -m "Implementa inventario con List"
git push -u origin feature/hernan-inventario
```

### Victoria

```bash
git switch main
git pull origin main
git switch -c feature/victoria-historial-eventos
# editar Services/ActionHistory.cs y Services/EventQueue.cs
git add Services/ActionHistory.cs Services/EventQueue.cs
git commit -m "Implementa historial y cola de eventos"
git push -u origin feature/victoria-historial-eventos
```

### Diego

```bash
git switch main
git pull origin main
git switch -c feature/diego-puntuaciones-integracion
# editar Services/ScoreBoard.cs, Services/GameEngine.cs, Program.cs y README.md
git add Services/ScoreBoard.cs Services/GameEngine.cs Program.cs README.md
git commit -m "Integra puntuaciones y flujo principal del juego"
git push -u origin feature/diego-puntuaciones-integracion
```

Después, cada integrante abre su Pull Request en GitHub. Una persona diferente revisa el PR. Pueden turnarse: Hernán revisa el de Victoria, Victoria el de Diego y Diego el de Hernán.

**Importante:** si alguien hace cambios en archivos que también fueron modificados por otra rama, primero debe actualizar su rama con `main` y resolver cualquier conflicto antes de abrir o completar el PR. Los commits y revisiones deben corresponder a trabajo que cada persona realmente hizo.
