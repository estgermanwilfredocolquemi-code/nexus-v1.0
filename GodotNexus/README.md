# NEXUS · prototipo 3D en Godot C#

Este proyecto añade una ruta jugable en Godot 4.8 .NET y conserva la aplicación Windows Forms existente.

## Qué incluye esta versión

- Cámara en tercera persona con control de ratón, hombro, carrera continua con WASD, salto, esquiva y combo de tres golpes.
- Personaje construido por partes articuladas con silueta, ropa por capas, rostro, equipo y ciclo básico de caminata/carrera/ataque.
- Vigía con armadura, reacción al daño, persecución y golpe cercano.
- Seis dimensiones seleccionables con teclas 1–6: Tierra Salvaje, Reino Dracónico, Congelación, Era Jurásica, Ciudad Nexus y El Umbral. Cada una cambia cielo, terreno, luz, color y silueta del paisaje.
- Seis capítulos que conectan esas dimensiones con una historia y un objetivo breve; E interactúa con el Vigía si estás cerca.

## Controles

WASD mover · Shift correr · Espacio saltar · Ratón mirar · clic izquierdo atacar · clic derecho esquivar · E interactuar · 1–6 cambiar dimensión · Esc liberar/recapturar el ratón.

## Abrir y ejecutar

Abre `project.godot` con Godot 4.8 .NET y usa F6 para ejecutar la escena abierta o F5 para iniciar el proyecto. Requiere el .NET SDK 10. El proyecto también está agregado a la solución de Visual Studio para editar sus archivos C#.

## Próxima producción de arte y contenido

Los personajes y escenarios aún son mallas procedurales estilizadas, sin modelos humanos realistas, texturas PBR importadas ni animaciones capturadas. Los mundos tienen una identidad y una variación jugable iniciales, pero todavía no son seis mapas amplios y completos. Los catálogos y sistemas de doma de dragones/dinosaurios, misiones ramificadas, diálogos, voces y cinemáticas aún necesitan producción. Para subir el nivel visual harán falta modelos glTF/GLB riggeados, materiales PBR, mapas hechos a mano y animaciones con licencia compatible; guardar esos recursos en `Assets/Models`, `Assets/Textures` y `Assets/Animations`.
