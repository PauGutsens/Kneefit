# Béisbol (recepción): diseño

## Para qué

Minijuego de KneeFit para trabajar la **extensión completa de rodilla con flexión plantar**: el paciente, de pie, se pone de puntillas para atrapar una pelota que le llega alta. Cada atrapada válida es una repetición completa: talones apoyados → puntillas → talones apoyados.

Hay que garantizar que el paciente hace el movimiento de verdad (que no le baste con estirar el brazo) y que no aguanta de puntillas más de lo necesario, porque es una población (50–75 años, artrosis de rodilla) con riesgo de caída.

## Objetivos

- Atrapar solo cuenta si el paciente está de puntillas hasta su objetivo (configurable por el fisio, de 0 a 1 sobre su rango calibrado).
- Antes de la siguiente pelota hay que volver a apoyar los talones.
- Modo según la dificultad:
  - **Muy fácil:** el lanzador lanza cuando el paciente ya está de puntillas, y la pelota llega lenta.
  - **Fácil, Medio y Difícil:** el lanzador lanza con los talones apoyados y el paciente reacciona. La velocidad y la desviación lateral suben con la dificultad.
- Atrapar con la palma abierta: tocar la pelota con la palma basta, sin cerrar la mano.
- Una sola calibración por sesión, compartida por todos los minijuegos.
- Las repeticiones son pelotas por set y los sets son rondas, igual que en el baloncesto.

## Lo que no se hace

- Movimiento artificial del jugador: no se mueve de sitio.
- Bateo por parte del paciente.
- Personajes animados: el lanzador y el bateador pueden ser figuras simples o transparentes hasta que haya modelos.
- Mensajes en la consola: está decidido por el equipo.

## Lo que sería un fracaso

- Que se pueda atrapar sin ponerse de puntillas.
- Que haga aguantar de puntillas varios segundos esperando la pelota (salvo en Muy fácil, donde se lanza en cuanto sube y el vuelo es corto).
- Que la pelota llegue tan rápido que no haya tiempo de reaccionar.

## Restricciones

- Unity 6000.4, URP, Meta XR SDK v210. Solo manos (hand tracking), sin mandos.
- Pruebas por Quest Link: Multi-pass en PC.
- Estilo del proyecto: scripts en `KneeFit.<Juego>` con su asmdef, perfiles de dificultad como ScriptableObject, tests EditMode de la lógica pura, sin comentarios en los scripts, los Tooltip sí.
- No hacer commit hasta que el usuario lo diga.

## Enfoques considerados

- **A. Módulo común `KneeFit.Core` + un detector pequeño por juego.** *Elegido*: el documento pide una calibración por sesión, y el balonmano y el golf reutilizarán lo mismo. El coste es mover código del baloncesto y reasignar algunas referencias en su escena.
- B. Béisbol separado, copiando lo necesario. Descartado porque duplica la calibración y el tutorial, y serían cuatro copias.
- C. Ampliar `StandUpDetector` con las puntillas. Descartado porque mezcla los juegos en un script que crecería con cada minijuego.

## Diseño

### Módulo común `Assets/Scripts/Core/` (asmdef `KneeFit.Core`)

- **`PlayerHeights`**: alturas de cabeza del paciente (desde el suelo del rig): `Seated`, `Standing` y `Tiptoe`, con un flag `Has(…)` para cada una.
  - Tiene una calibración guiada por pasos: sentado, de pie quieto, de puntillas aguantando. Cada juego pide solo los pasos que necesita: el baloncesto, sentado y de pie; el béisbol, de pie y de puntillas.
  - Los pasos ya medidos en la sesión no se repiten.
  - Expone `HeadHeight` y `Instruction`, el texto del paso actual de la calibración.
  - Reutiliza `StoodStill` (cabeza quieta ±2 cm durante 1 s) para medir de pie y de puntillas.
  - Si no se detecta un paso a tiempo, usa un valor por defecto: de pie = sentado + 0.4 m; de puntillas = de pie + 0.05 m.
  - Va en un objeto de la escena. Más adelante podrá vivir en una escena común (`DontDestroyOnLoad`) cuando exista el menú: lo decidirá quien haga el menú.
- **`RiseGate`** (lógica pura, sin MonoBehaviour), extraída de `StandUpDetector`: el ciclo "abajo → subir hasta el objetivo → acción → volver abajo" con histéresis, entre una altura baja y otra alta.
  - Propiedades: `Progress`, `Armed`, `Ready`, `Low` (abajo, con histéresis) y el evento de "listo".
  - El baloncesto la usa con sentado → de pie y el béisbol con de pie → de puntillas.
  - Los tests actuales de `StandUpDetector` pasan a testear `RiseGate`.
- **`TutorialPanel`**: lo genérico del `BasketballTutorial` actual: seguir la mirada, colocarse al instante al cambiar el texto, dibujarse por encima de todo, `HintTimer` (siempre la primera vez, luego solo si tardas), avisos temporales.
  - Cada juego le pasa el paso actual y los textos.
  - Durante la calibración muestra `PlayerHeights.Instruction`.

### Cambios en el baloncesto

- `StandUpDetector` pasa a usar `PlayerHeights` y `RiseGate`, sin cambiar su comportamiento.
- `BasketballTutorial` se queda con lo específico del baloncesto (los pasos y los textos) encima de `TutorialPanel`.
- En la escena `Basquet` hay que añadir `PlayerHeights` y reasignar las referencias: lo hace el usuario con instrucciones.

### Béisbol `Assets/Scripts/Baseball/` (asmdef `KneeFit.Baseball`)

- **`BaseballGame`**: el bucle de la sesión.
  - Pide la calibración de pie y de puntillas.
  - Para cada set: mientras queden pelotas, espera a que el lanzador pueda lanzar (según el modo), lanza, espera atrapada o fallo, y luego espera a que el paciente apoye los talones.
  - Al acabar emite `OnFinished(atrapadas, lanzadas)`.
- **`PitchProfile`** (ScriptableObject): uno por dificultad, en `Assets/Settings/Beisbol/`.
  - `throwWhenOnTiptoe`: el modo Muy fácil.
  - `flightTime`: segundos hasta llegar.
  - `lateralSpread`: metros de desviación a izquierda y derecha.
  - `heightAboveTiptoe`: a qué altura sobre la cabeza de puntillas llega la pelota.
  - `catchRadius`: tolerancia de la zona de la palma.
- **Trayectoria:** la pelota sale del punto del bateador y llega al punto objetivo en `flightTime`. La velocidad inicial se calcula por balística a partir del tiempo de vuelo: `v = (destino − origen)/t + ½·g·t` en vertical. Es un cálculo nuevo y pequeño en `PitchMath`, con test.
  - Punto objetivo: delante del paciente, a la altura de su cabeza de puntillas + `heightAboveTiptoe`, desviado a un lado al azar dentro de `lateralSpread`.
- **Indicador en el suelo:** una marca donde caerá la pelota, a la altura objetivo proyectada al suelo. Aparece al lanzar.
- **`PalmCatcher`**: uno por mano, con referencia a un `IHand` del rig de interacción.
  - Cada frame coloca una esfera trigger en la palma, si el tracking es válido.
  - Al tocar la pelota:
    - si el detector de puntillas está en `Ready`, la pelota queda en la mano (sigue a la palma) y suma;
    - si no, la pelota rebota (la física sigue) y salta el aviso "ponte de puntillas".
- **`BaseballBall`**: pelota con Rigidbody, gravedad activada y estados En vuelo / Atrapada / Fallada.
  - Si toca el suelo o pasa un tiempo sin atraparla, es un fallo y desaparece.
  - Si se atrapa, desaparece al poco rato.
- **`BaseballTutorial`**: los pasos sobre `TutorialPanel`:
  - "Apoya los talones" (no armado),
  - "Espera la pelota" (armado, sin lanzar),
  - "¡Ponte de puntillas!" (pelota en vuelo y no está de puntillas),
  - "¡Atrápala!" (de puntillas y pelota en vuelo).
  - En Muy fácil, el paso de espera es "Ponte de puntillas para que lance".
- **Escena `Beisbol`:** suelo, lanzador y bateador simples, Camera Rig y rig de interacción como en la de baloncesto. Lo monta el usuario con instrucciones.

### Tests (EditMode)

- `RiseGate`: el ciclo completo y la histéresis (vienen de los tests actuales).
- `PlayerHeights.StoodStill` (ya existe, se mueve).
- `PitchMath`: la pelota llega al destino en el tiempo indicado.
- Pasos del tutorial de béisbol según el estado.
- `HintTimer` (se mueve).

## Decisiones pendientes de revisar

- **Umbrales del béisbol más anchos que los del baloncesto.**
  - El rango de puntillas es de solo 4–8 cm, así que un 15 % serían menos de 1 cm, menos que el temblor de la cabeza.
  - En el béisbol, "talones apoyados" será por debajo del 30 % del rango, con 20 % de histéresis, y el objetivo por defecto será 0.6.
  - La calibración exige al menos 3 cm entre de pie y de puntillas. Si no los hay, usa el valor por defecto de +5 cm.
- **Atrapar con cualquiera de las dos manos.** Así el paciente puede apoyarse con la otra en el respaldo de una silla para mantener el equilibrio.
- **El paciente está a unos 6 m del bateador**, y el lanzador transparente queda entre los dos.

## Lo que queda a criterio de quien lo construya

- Las formas y materiales del lanzador, el bateador, el indicador y la pelota.
- El sonido al atrapar y al fallar (eventos `UnityEvent` para conectarlos).
- Los valores exactos de los 4 perfiles. Como punto de partida, `flightTime` de 2.2 / 1.8 / 1.4 / 1.1 s y `lateralSpread` de 0 / 0.15 / 0.3 / 0.45 m.
- El radio de la esfera de la palma, unos 8 cm.
