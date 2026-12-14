# NEXUS · prototipo 3D en Godot C#

Este proyecto añade una ruta jugable en Godot 4.8 .NET y conserva la aplicación Windows Forms existente.

## Qué incluye esta versión

- Cámara en tercera persona con control de ratón, carrera continua con WASD, salto, esquiva con breve invulnerabilidad y combo de tres golpes.
- Personaje construido por partes articuladas con silueta, ropa por capas, rostro, equipo y ciclo básico de caminata/carrera/ataque.
- Primera dimensión urbana: distrito 3D texturizado, 65 coches aparcados y 18 coches de escena estáticos, farolas, casas y calles. El suelo tiene colisión de recorrido; los edificios aún no bloquean el paso.\n- Cuatro cajas rompibles dan 25 créditos cada una. El Caballero del Umbral tiene 420 HP y avisa su golpe pesado antes de atacar; esquiva durante el aviso para evitar el daño.
- Seis dimensiones seleccionables con teclas 1–6: Tierra Salvaje, Reino Dracónico, Congelación, Era Jurásica, Ciudad Nexus y El Umbral. Cada una cambia cielo, terreno, luz, color y silueta del paisaje.
- Seis capítulos con objetivo breve; E interactúa con el Vigía o intenta domesticar la criatura de las dimensiones naturales.
- Catálogo integrado: 31 especies de dinosaurios y un Pteranodon volador, 12 dragones originales y 11 variantes de zombis con ropa distinta; el Brute no se incluye.

## Controles

WASD mover · Shift correr · Espacio saltar · Ratón mirar · clic izquierdo atacar · clic derecho esquivar (usa la ventana de aviso del jefe) · golpea las cajas con clic izquierdo para obtener créditos · E interactuar/domesticar · C abrir catálogo · RePág/AvPág cambiar criatura · 1–6 cambiar dimensión · Esc liberar/recapturar el ratón.

## Abrir y ejecutar

Abre `project.godot` con Godot 4.8 .NET y usa F6 para ejecutar la escena abierta o F5 para iniciar el proyecto. Requiere el .NET SDK 10. El proyecto también está agregado a la solución de Visual Studio para editar sus archivos C#.

## Modelos y licencias
Los modelos del catálogo proceden de los paquetes originales de Vinish.dev y se publican bajo Creative Commons Attribution 4.0 (CC BY 4.0), con atribución. Se descargan en el flujo de compilación, se importan en Godot y se guardan en el repositorio tras compilar. Consulta [Assets/Models/CREDITS.md](Assets/Models/CREDITS.md). El distrito y el caballero también se distribuyen bajo CC BY 4.0 con atribución.

Las doce criaturas dracónicas son modelos originales genéricos. No son Toothless, Light Fury ni modelos de Cómo entrenar a tu dragón. Los diseños de una franquicia requieren licencia escrita del titular. Cambiarles manchas o colores no sustituye ese permiso.
