# pixel-runner

Mini juego 2D tipo endless runner (estilo Chrome Dino / Canabalt): el personaje corre
automáticamente, saltas para esquivar obstáculos, la velocidad sube con el tiempo y
la puntuación se basa en la distancia sobrevivida + monedas recogidas.

## ⚠️ Sobre este entregable

Este proyecto **no incluye el editor de Unity** (no puedo abrirlo ni compilarlo desde aquí),
así que en lugar de intentar generar a mano un fichero `.unity` (muy propenso a corromperse
si no se valida en el Editor real), te dejo:

- Los **6 scripts C# completos y listos para usar** (`Assets/Scripts/`).
- Una **guía paso a paso** para montar la escena en el Editor de Unity en ~15-20 minutos.

Revisé cada script manualmente (balance de llaves, tipos, `using`) ya que no tengo `dotnet`/Unity
en este entorno para compilar de verdad. Te recomiendo abrir el proyecto y revisar la consola
de Unity la primera vez, por si hay algún ajuste menor de tu versión concreta del Editor.

## Requisitos

- Unity **2021 LTS o 2022 LTS** (recomendado; el curso de Udemy que hiciste era de 2021).
  Si usas Unity 6+, cambia `_rb.velocity` por `_rb.linearVelocity` en `PlayerController.cs`
  (renombrado en esa versión).
- Template **2D (URP o Built-in, cualquiera vale)**.

## 1. Crear el proyecto

1. Unity Hub → New Project → **2D (Core)** → nómbralo `pixel-runner`.
2. Copia la carpeta `Assets/Scripts/` de este repo dentro de `Assets/` de tu proyecto Unity.

## 2. Tags y Layers

- Crea el tag **`Obstacle`** y asígnalo a los prefabs de obstáculos.
- Crea el tag **`Coin`** y asígnalo a los prefabs de monedas.
- (Opcional) Crea un Layer **`Ground`** para el suelo, y selecciónalo en `groundLayer`
  del `PlayerController`.

## 3. Jerarquía de la escena

```
Main Camera            (Orthographic)
GameManager             ← componente GameManager.cs
Player                    ← Sprite + Rigidbody2D (Dynamic, Freeze Rotation Z) + Collider2D
  └─ GroundCheck            (Transform vacío, justo bajo los pies)
                              ← componente PlayerController.cs (arrastra GroundCheck y groundLayer)
Ground                    (objeto vacío padre)
  ├─ GroundPiece_A          (Sprite del suelo + BoxCollider2D estático, tag no necesario)
  └─ GroundPiece_B          (copia idéntica, colocada justo a la derecha de A)
                              ← GroundScroller.cs en "Ground", arrastrando A y B al array `pieces`
Background (opcional)     (mismo patrón que Ground pero con speedMultiplier < 1, p. ej. 0.4)
Spawner                  (Transform vacío fuera de cámara a la derecha)
  ← componente ObstacleSpawner.cs (arrastra spawnPoint = sí mismo, y tus prefabs)
Canvas
  ├─ ScoreText              (Text/TMP) ← ScoreUI.cs (arrastra scoreText)
  └─ GameOverPanel           (Panel, desactivado por defecto)
       ├─ FinalScoreText
       ├─ BestScoreText
       └─ RestartButton
                              ← GameOverUI.cs en el Canvas o en GameManager
                                (arrastra panel, los 2 textos y el botón)
```

## 4. Prefabs de obstáculos y monedas

- Crea 1-3 prefabs de obstáculo: Sprite + `BoxCollider2D` (no trigger) + tag `Obstacle`
  + componente `ObstacleMover.cs`.
- Crea 1 prefab de moneda: Sprite + `CircleCollider2D` marcado como **Is Trigger** + tag `Coin`
  + componente `ObstacleMover.cs`.
- Arrastra esos prefabs a los arrays `obstaclePrefabs` / `coinPrefabs` del `ObstacleSpawner`.

## 5. Físicas

- `Project Settings → Physics 2D → Gravity`: por defecto (-9.81 en Y) funciona bien con
  `jumpForce = 12` en el Player. Ajusta a gusto según la masa/escala de tus sprites.

## 6. Probar

Dale a Play. El jugador debería empezar a "correr" (el mundo se mueve hacia la izquierda),
saltar con `Espacio` / click / tap, chocar con obstáculos termina la partida, y el botón
de reinicio recarga la escena.

## 7. Build WebGL (para embeber en el portfolio)

```
File → Build Settings → WebGL → Switch Platform → Build
```

El build resultante puede subirse a `Server/paubarbarroja-web/` como carpeta estática y
embeberse con un `<iframe>` en la card del proyecto. Ten en cuenta que un build WebGL pesa
varios MB (aunque sea un juego simple) y el rendimiento en navegador es inferior al nativo.

## Scripts incluidos

| Script | Responsabilidad |
|---|---|
| `GameManager.cs` | Estado global: velocidad, puntuación, inicio/game over/reinicio, mejor puntuación (`PlayerPrefs`) |
| `PlayerController.cs` | Salto, detección de suelo, colisión con obstáculos/monedas |
| `ObstacleMover.cs` | Mueve cualquier objeto (obstáculo, moneda, pieza de suelo) hacia la izquierda y se autodestruye fuera de cámara |
| `ObstacleSpawner.cs` | Genera obstáculos/monedas a intervalos que se acortan según la velocidad actual |
| `GroundScroller.cs` | Bucle infinito de piezas de suelo/fondo (reutilizable para parallax) |
| `ScoreUI.cs` | Actualiza el texto de puntuación en vivo |
| `GameOverUI.cs` | Panel de fin de partida con puntuación final y récord |

## Ideas futuras

- Power-ups (invencibilidad temporal, imán de monedas).
- Sprites animados (correr/saltar/morir) vía `Animator` — los hooks (`IsGrounded`, `Jump`, `Die`) ya están en `PlayerController`.
- Tabla de puntuaciones online (podría conectar con `shrtn-api`/DynamoDB como backend ligero).
