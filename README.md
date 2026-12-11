# Comportamiento Enemigo en Unity

Proyecto 3D en Unity y C# donde un enemigo patrulla entre dos puntos, detecta al jugador, lo persigue hasta cierta distancia y regresa a su ruta.

## Características

- Patrulla entre los puntos A y B.
- Detección por distancia y ángulo de visión (producto punto).
- Persecución con distancia mínima respecto al jugador.
- Abandono al superar una distancia máxima y retorno al punto donde dejó la patrulla.
- Movimiento del jugador relativo a la cámara.
- Cámara en tercera persona controlada con el mouse.

## Estados del enemigo

Patrulla → Persecución → Retorno → Patrulla

## Controles

| Acción | Control |
|---|---|
| Mover | WASD o flechas |
| Girar la cámara | Mouse |
| Liberar el cursor (en el editor) | Esc |

## Scripts

| Archivo | Función |
|---|---|
| `EnemigoInteligente.cs` | Patrulla, detección, persecución y retorno |
| `JugadorMovimiento.cs` | Movimiento del jugador |
| `CamaraTerceraPersona.cs` | Cámara orbital en tercera persona |

## Cómo ejecutarlo

1. Clona este repositorio.
2. Abre la carpeta del proyecto desde Unity Hub.
3. Abre la escena principal.
4. Presiona **Play**.
