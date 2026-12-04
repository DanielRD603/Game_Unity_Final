# Guía del nivel: selva, vidas, checkpoints y poderes

## Cómo aplicarlo
1. Abre el proyecto en Unity y espera a que compile.
2. Menú **Herramientas > Construir escenario**.
3. Guarda la escena (**Ctrl+S**) y pulsa **Play**.

Puedes volver a usar el menú las veces que quieras, porque rehace todo. **Ctrl+Z** lo deshace.

## Controles
| Tecla | Acción |
|---|---|
| Flechas o A/D | Moverse |
| Espacio | Saltar. Con la poción azul, se puede saltar otra vez en el aire |
| Esc o P | Pausa. También se puede pausar con el botón de arriba a la derecha |

## Lo nuevo

**Nuevo diseño.** Es una selva con rocas cubiertas de musgo, una laguna con cascada animada, cajas de madera, un letrero, helechos, flores, lianas y 4 capas de árboles con parallax. El nivel mide 150 x 24 tiles.

**Checkpoints (nuevo).** Hay 3 banderas. Al tocar una, se levanta y ondea. Si caes al agua o al vacío, vuelves a la última bandera que tocaste. Script: `Checkpoint.cs`.

**Sistema de vidas (nuevo).** Tienes 3 corazones.
- Si un enemigo te toca, pierdes 1 corazón, sales empujado y parpadeas 1,5 s, tiempo en el que no recibes daño.
- Si caes al agua, pierdes 1 corazón y vuelves al checkpoint.
- Con 0 corazones pierdes la partida.
- Si saltas encima de un enemigo, lo aplastas.
- Hay un corazón en el nivel que devuelve una vida.

Script: `SistemaVidas.cs`.

**Poderes especiales (nuevo).** Cada uno dura 10 s y la poción o la estrella vuelve a aparecer a los 15 s. Scripts: `PoderEspecial.cs` y `PoderesJugador.cs`.

| Objeto | Poder |
|---|---|
| Poción azul | Doble salto |
| Poción amarilla | Súper velocidad, con estela |
| Estrella | Invencible: cambias de color y derrotas a los enemigos con solo tocarlos |

**Efectos ambientales (mejora).** Hay luciérnagas que brillan, hojas que caen, rayos de luz que laten, agua y cascada animadas, salpicaduras, chispas al recoger cosas, la cámara tiembla al recibir daño y los objetos flotan. Scripts: `EfectosAmbientales.cs`, `Efectos.cs` y `TileAnimado.cs`.

**Interfaz renovada (mejora).**
- Corazones, y contadores con icono para monedas, bananas y cervezas.
- Barra con el poder activo y el tiempo que le queda.
- Mensajes en pantalla, como "¡Punto de control!".
- Botón y menú de pausa con Continuar, Reiniciar y Salir.
- Pantalla final con el estilo nuevo y el resumen de lo recogido.

Scripts: `HUDJuego.cs` y `PantallaFinal.cs`.

**Enemigos con movimiento.**
- Los enemigos simples ahora son hongos rojos que caminan con animación, rebotan al andar, se detienen al darse la vuelta y dan saltitos.
- Los enemigos complejos son hongos morados con picos, que se ponen rojos de enojo cuando te persiguen.
- Hay un enemigo nuevo: abejas que vuelan en ondas.

Scripts: `AnimacionEnemigo.cs` y `EnemigoVolador.cs`.

## Para ganar
Recoge los 11 objetos (5 monedas, 3 bananas y 3 cervezas). Hay una moneda muy alta que solo se alcanza con la poción de doble salto.

## Cambiar el nivel
Edita el dibujo `Mapa` en `Assets/Editor/ConstructorEscenario.cs` (la leyenda está arriba de él) y vuelve a usar el menú.
