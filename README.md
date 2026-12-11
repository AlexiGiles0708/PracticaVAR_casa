# Práctica casa VR

Recorrido en primera persona por una casa: cocina-comedor, cochera y estancia. El jugador camina, enciende y apaga
las luces con los apagadores, y escucha efectos de sonido al interactuar.

**Unity 6000.3.10f1 · URP · Input System · versión de escritorio (teclado y mouse)**

<img src="docs/vista_game.png" width="700" alt="Vista del comedor y la cochera">

## Controles

| Acción | Tecla |
|---|---|
| Caminar | **W A S D** |
| Mirar | **Mouse** |
| Interactuar con los apagadores | **Espacio** |

## Apagadores (switches)

<img src="docs/switch.png" width="700" alt="Apagadores de la cocina con la leyenda en pantalla">

- Al acercarse a cualquier apagador aparece la leyenda **"Presiona ESPACIO para apagar/encender la luz"**.
- Los dos apagadores de la cocina controlan **2 luces cada uno**:

  | Apagador | Luces |
  |---|---|
  | `Switch` | Point Light y Point Light (8) |
  | `Switch (2)` | Point Light (6) y Point Light (12) |

- Si el jugador queda cerca de dos apagadores, **solo responde el más cercano**, para que no se activen ambos a la vez.

Script: `Assets/Scripts/Collider.cs` (clase `SwitchButton`).

## Efectos de sonido

- **Clic del apagador:** suena cada vez que se enciende o apaga una luz. Es un sonido 3D, así que se oye más fuerte
  cerca del apagador.
- **Grito en la oscuridad:** cuando se apagan **las 4 luces de la cocina**, suena un grito desde el centro del
  comedor. No suena al iniciar el juego, solo en el momento en que se apaga la última luz
  (script `Assets/Scripts/GritoOscuridad.cs`).

<img src="docs/cuarto_oscuro.png" width="700" alt="Cocina con las luces apagadas">

## Otros elementos

- **Espejo** en la estancia, que refleja el despachador de agua y el tinaco.
- **Despachador de agua:** garrafón sobre una base, junto al comedor.
- **Cochera** con el carro y un tinaco con logo.
- Muros de piedra y paredes blancas, piso de duela y techo blanco.

<img src="docs/espejo.png" width="345" alt="Espejo"> <img src="docs/garage_tinaco_carro.png" width="345" alt="Cochera con el carro y el tinaco">

## Modelos 3D usados

| Modelo | Archivo | Dónde está |
|---|---|---|
| Mesa | `Modelos/table.fbx` | Comedor |
| Sillas (6) | `Modelos/chair.fbx` | Comedor |
| Copas (4) | `Modelos/cup.fbx` | Sobre la mesa |
| Platos (4) | `Modelos/dish.fbx` | Sobre la mesa |
| Botella | `Modelos/botella.fbx` | Sobre la mesa |
| Tinaco y garrafón | `Modelos/tinaco_garrafon.fbx` | Cochera y despachador |
| Carro | `Modelos/modelo_carro.fbx` | Cochera |

## Plano de la escena

<img src="docs/plano_completo.png" width="700" alt="Vista general de la casa en el editor">

## Cómo ejecutarlo

Abre el proyecto en **Unity 6000.3.10f1**, abre `Assets/Scenes/Practica_casa` y presiona **Play**.

---
Sonidos: Pixabay (licencia libre). Textura de piso: WoodFloor064, ambientCG (CC0).
El logo del tinaco es una marca registrada de Rotoplas, usada solo con fines educativos.
