# 🪟 Primera Ventana — Fundamentos de videojuegos 2D

![Unity 6](https://img.shields.io/badge/Unity_6-000000?logo=unity&logoColor=white) ![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)

Proyecto en **Unity 6 (URP 2D)** que reúne las prácticas de fundamentos de desarrollo de videojuegos: interfaz, bucle de juego, animación, colisiones y máquinas de estados.

## ✨ Qué incluye

- **Pantalla de menú** y **navegación entre páginas** de la interfaz (adelante/atrás, pestañas).
- **Primer escenario** y **programación de botones**.
- **Bucle de juego** controlable: estados *Running / Paused / Stepping / Stopped*, escala de tiempo y límite de FPS.
- **Animación de sprites** en bucle.
- **Detección de colisiones 2D** con `Rigidbody2D` y alineación de *colliders*.
- **Máquina de estados** para animaciones interactivas.
- **Sprites arrastrables** con el mouse.
- Interfaz construida por código con una paleta de colores propia.
- Ejecutor de **pruebas de resultados** para validar el comportamiento.

## 🗂️ Scripts principales

| Script | Responsabilidad |
| :-- | :-- |
| `PrimeraVentana.cs` | Construcción de la interfaz principal |
| `NavigationController.cs` | Navegación entre páginas |
| `GameLoopController.cs` | Bucle de juego y tiempo |
| `SpriteAnimationLoop.cs` | Animación de sprites |
| `Collision2DController.cs` | Colisiones 2D |
| `InteractiveAnimationStateMachine.cs` | Máquina de estados |
| `DraggableSprite.cs` | Arrastrar objetos |
| `TestResultsRunner.cs` | Pruebas de resultados |

## 🚀 Cómo abrirlo

1. Instala **Unity 6 (6000.6.0f1)** desde Unity Hub.
2. En Unity Hub: *Add → Add project from disk* y selecciona esta carpeta.
3. Abre la escena principal en `Assets/Scenes/` y presiona **Play**.

---

## 👤 Autor

**Angel Herrera Zermeño** — Desarrollador de software
[GitHub @AngelHerreraZe](https://github.com/AngelHerreraZe)
