# Plataformero 2D

Área/Categoría: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

## Equipo de trabajo

- [Jeremy Llerena](https://github.com/AlexGamerylo)

## Capturas / Demo

![Nivel 1 con enemigos y coleccionables](docs/screenshots/main.png)

## Funcionalidad

- [x] Escena 2D con tilemap y movimiento del jugador [Commit](https://github.com/AlexGamerylo/plataformero-2d/commit/0945595)
- [x] Personaje con animaciones de caminar y saltar [Commit](https://github.com/AlexGamerylo/plataformero-2d/commit/4a8b34e)
- [x] Vidas, puntaje, sonidos y pantalla de Game Over [Commit](https://github.com/AlexGamerylo/plataformero-2d/commit/7611c3c)
- [x] Coleccionables, música de fondo y build del juego [Commit](https://github.com/AlexGamerylo/plataformero-2d/commit/f2dd343)

## Tecnologías

`C#` | `Unity 6.6 (6000.6.8f1)` | `URP 2D` | `TextMeshPro`

## Ejecución

```bash
git clone https://github.com/AlexGamerylo/plataformero-2d.git
# abrir la carpeta desde Unity Hub con Unity 6000.6.8f1
# abrir Assets/Scenes/Nivel1.unity y presionar Play
# controles: A/D o flechas para moverse, Espacio para saltar
```

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 11 |
| Issues/PRs fusionados | 2/3 issues · 3/3 PRs |
| Cobertura de pruebas | 0 % |
| Última actualización | 2026-12-16 |

## Retrospectiva y Aprendizajes

- **Habilidades desarrolladas:** física 2D con Rigidbody2D, animaciones con Animator y una interfaz con puntaje y vidas.
- **Qué funcionó bien:** un `GameManager` que concentra puntaje, vidas y Game Over.
- **Qué se podría mejorar:** agregar más niveles y un menú de inicio.
- **Conceptos técnicos clave aplicados:** C# orientado a objetos, eventos de colisión y ciclo de vida de `MonoBehaviour` (`Update`, `OnCollisionEnter2D`).
