# Artillery · Módulos 15–18

Proyecto de artillería con cámara lateral, cañón orientable, obstáculos y fortaleza. Incluye un singleton para la munición, partículas, Shader Graph, sonido y un ciclo completo con Input System, fuerza ajustable y menús.

![Explosión al impactar](Documentation/Modulo17Explosion.png)

## Abrir y probar

1. Clonar este repositorio y seleccionar la rama `Practica-Modulo-18`.
2. Añadir la carpeta del repositorio en Unity Hub y abrir con **Unity 2022.3.62f3 LTS**.
3. Abrir `Assets/Artillery/Scenes/Inicio.unity`.
4. Pulsar **Play** y elegir **Jugar**. Las escenas y los modelos están guardados; no se generan al iniciar el juego.
5. Usar **A/D** o **flechas izquierda/derecha** para inclinar el cañón. Mantener **clic izquierdo** a la derecha del cañón para apuntar hacia el cursor.
6. Pulsar **Espacio** o **clic derecho** para disparar. Cada pulsación lanza un proyectil y consume un disparo.
7. Ajustar la fuerza con **W/S**, **arriba/abajo** o arrastrando la barra situada encima del cañón. **Esc** abre la pausa.
8. Un impacto directo en cualquier parte de la fortaleza produce la victoria. Si las cinco balas terminan sin alcanzarla, aparece la derrota. Esperar a que termine cada disparo antes de lanzar el siguiente.

El ángulo inicial es **20°**, para que el primer disparo pueda impactar en el escenario visible. Con **10°** se puede observar rápidamente la explosión contra la barrera de madera. El sonido se reproduce al disparar; el efecto de partículas aparece al primer impacto. Una bala que no golpea nada se retira a los ocho segundos.

**Jugar** y **Reintentar** comienzan una partida con cinco disparos. Una recarga ordinaria de la escena conserva la munición gastada; solo las acciones explícitas de nueva partida reinician el contador del singleton. También se puede abrir `Artillery.unity` directamente para probar el nivel en el editor.

En Windows, `AbrirArtillery.cmd` abre este proyecto con la optimización Burst desactivada para esa sesión. Se incluye porque el control de aplicaciones de este equipo bloquea las bibliotecas generadas por Burst. El apuntado y URP funcionan con su ejecución administrada; el lanzador no cambia los ajustes de seguridad de Windows ni los de otros proyectos. Se puede indicar otra ruta al editor mediante la variable de entorno `UNITY_EDITOR`.

El apuntado está limitado entre **10° y 80°**. El indicador muestra el ángulo y una línea señala la dirección de la boca del cañón. La cámara mira al plano XY y el eje gira solamente alrededor de Z.

El módulo 15 prepara el escenario, el 16 incorpora el singleton, el 17 añade los efectos y el 18 completa la entrada y el ciclo de juego. Los obstáculos continúan bloqueando los tiros. La fortaleza se oculta al recibir un impacto y termina la partida; no se simula un derrumbe físico.

## Input System y ciclo de juego del módulo 18

Se incorpora **Input System 1.7.0** y se activa únicamente el sistema nuevo. `ControlCanon` lee acciones del asset editable `Assets/Artillery/Input/ArtilleryControls.inputactions`; no consulta `UnityEngine.Input`. Cada cañón instancia sus acciones, las habilita al activarse y las deshabilita al salir. Los menús utilizan `InputSystemUIInputModule`, con navegación por teclado, ratón y mando.

| Acción | Teclado y ratón | Mando |
| --- | --- | --- |
| Apuntar | A/D, izquierda/derecha; mantener clic izquierdo sobre el escenario | Stick izquierdo horizontal |
| ModificarFuerza | W/S, arriba/abajo; arrastrar el Slider | Stick derecho vertical |
| Disparar | Espacio o clic derecho | Botón sur: X en PlayStation / A en Xbox |
| Pausar / continuar | Esc o botón de pausa | Start / Options |
| Menús | Ratón; arriba/abajo y Enter | Cruceta/stick y X/A |

`ModificarFuerza` es una InputAction de tipo Value/Axis. Su valor modifica la fuerza a razón de 8 unidades por segundo, independiente de la tasa de frames. El Slider limita el valor entre **12 y 30**, empieza en **22** y actualiza el texto. Su valor determina la magnitud de la velocidad inicial de la bala; la dirección sigue dependiendo del ángulo del cañón. Arrastrar el Slider y usar una acción de entrada pasan por la misma función `EstablecerFuerza`.

Se usa `UnityEngine.UI.Slider`, que pertenece al Canvas de uGUI ya utilizado por este prototipo. El enlace del enunciado corresponde a `UIElements.Slider`, de UI Toolkit; esa clase no es un componente de Canvas. Referencias: [acciones de Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.7/manual/Actions.html) y [Slider de uGUI](https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/script-Slider.html).

`PartidaArtillery` controla los estados Jugando, Pausa, Victoria y Derrota. Registra la bala en vuelo para impedir disparos simultáneos y para esperar el último impacto o la expiración de la bala antes de declarar una derrota. `ObjetivoFortaleza` recibe la colisión real de `ImpactoProyectil`; una victoria con la última bala tiene prioridad sobre la derrota por munición.

La pausa detiene la física mediante `Time.timeScale = 0`, bloquea los controles del cañón y conserva la navegación del menú. Continuar, reintentar y volver al inicio restauran el tiempo. Las pantallas de resultado bloquean nuevos disparos y dejan terminar las partículas y el audio del impacto.

```mermaid
flowchart LR
    Inicio -->|Jugar: cinco disparos| Jugando
    Jugando -->|Esc / Options| Pausa
    Pausa -->|Continuar| Jugando
    Jugando -->|Impacto en fortaleza| Victoria
    Jugando -->|Sin balas ni proyectiles en vuelo| Derrota
    Victoria -->|Reintentar| Jugando
    Derrota -->|Reintentar| Jugando
    Pausa -->|Menú principal| Inicio
    Victoria -->|Menú principal| Inicio
    Derrota -->|Menú principal| Inicio
```

Las dos escenas están incluidas en Build Settings, con **Inicio** primero. Se conserva la paleta beige, turquesa y azul del escenario. El menú incluye Jugar, Cómo jugar y Salir; la pausa incluye Continuar, Reintentar y Menú principal; ambos resultados permiten volver a jugar o regresar al inicio. Se conservan las etiquetas coreanas añadidas por el usuario.

Para un tiro de referencia que alcanza la fortaleza: **25° y fuerza 22**. Con 10° y fuerza 22 se puede ver rápidamente el impacto contra la madera. La actividad se puede probar sin tener un mando conectado; las pruebas automáticas inyectan estados de dispositivos virtuales y la compatibilidad física del mando se puede comprobar después en Unity.

`ConfigurarModulo18.Preparar` amplía los assets guardados. `VerificarModulo18.Probar` superó **36 comprobaciones**: menús, tres tipos de entrada, Slider, pausa, último disparo, victoria, derrota, reintento, persistencia y efectos anteriores. Informe y capturas: `Documentation/ValidacionModulo18.txt` y `Documentation/Modulo18*.png`. La compilación de Windows también se probó con ratón: barra de fuerza, pausa, disparo, victoria, retorno al inicio y salida. La entrada física de un mando queda disponible para probar con el dispositivo del usuario; las comprobaciones automáticas usan dispositivos virtuales.

## Partículas y audio del módulo 17

`Explosion.prefab` es un efecto compuesto en Unity mediante tres emisores: un fogonazo con el atlas animado, una ráfaga de chispas y humo que crece y se desvanece. Los tres usan la textura CC0 de TheJosh/Kenney descargada de OpenGameArt. El efecto no se repite en bucle y se elimina al terminar.

`ImpactoProyectil.cs` recibe la primera colisión de la bala, crea una sola explosión y retira el proyectil. La estela se separa y termina de desvanecerse antes de desaparecer. No se generan explosiones al recargar la escena ni al eliminar una bala por tiempo de vida.

`Canon.prefab` incorpora un **AudioSource** con `cannon_01.ogg`, del paquete CC0 de rubberduck. Está configurado en 2D, con volumen moderado, sin bucle y sin reproducción al iniciar. `ControlCanon` llama a `PlayOneShot` después de lanzar una bala. Si no hay munición, no se reproduce el sonido.

Los archivos originales, sus autores, las licencias y las fuentes están documentados en [CREDITOS.md](CREDITOS.md). La licencia MIT del grafo del profesor se incluye íntegra con el proyecto.

## Shader Graph de la bala

Abrir **Assets/Artillery/Shaders/BalaEnergetica.shadergraph** en Unity para inspeccionar el grafo. Está basado en el Shader Graph MIT del profesor y adaptado con un nodo Lerp adicional para mezclar azul y turquesa, una emisión dorada HDR y un pulso remapeado. El material `BalaEnergetica.mat` está asignado al prefab del proyectil.

```mermaid
flowchart LR
    T[Time] --> R[Rotate UV] --> W[Twirl] --> M[Rectangle]
    M --> C[Lerp: azul y turquesa] --> B[Base Color]
    S[Sine Time] --> N[Remap: -1..1 a 0..1] --> P[Lerp: potencia 0.8..3.3]
    P --> F[Fresnel] --> H[Multiplicar por dorado HDR] --> E[Emission]
```

La rotación de las UV anima las franjas sobre la esfera; el pulso modifica el borde Fresnel. El material conserva iluminación URP, metalizado 0.25 y suavidad 0.7. La estela del proyectil ayuda a seguir su trayectoria.

## Singleton del módulo 16

`AdministradorJuego.cs` está asignado al GameObject **AdministradorJuego**, con el mismo nombre que pide el enunciado. `Instancia` permite acceder al único administrador. `Awake` elimina los duplicados y `DontDestroyOnLoad` conserva el presupuesto al cambiar o recargar la escena.

El campo `disparosPorJuego` es privado y serializado, con valor inicial **5**. La propiedad **DisparosPorJuego** incluye `get` y `set`; el setter evita cantidades negativas. **DisparosRealizados** y **DisparosRestantes** exponen el estado sin permitir que otros scripts escriban directamente en el contador.

`ControlCanon.IntentarDisparar()` consulta `AdministradorJuego.Instancia.DisparosPorJuego` antes de crear un proyectil. El administrador registra el consumo para que todos los cañones compartan el mismo presupuesto. El cañón solo descuenta munición cuando tiene un prefab de proyectil válido y hay disparos disponibles. Cada proyectil permanece en el plano XY y se retira a los ocho segundos, sin devolver munición.

## Proyecto y assets

- Plantilla oficial de Unity **3D URP**: `com.unity.template.urp-blank` **14.0.0**.
- **Universal Render Pipeline 14.0.12**, con los assets de renderizado y los niveles de calidad de la plantilla asignados.
- `Assets/Artillery/Scenes/Artillery.unity`: escena de juego incluida en Build Settings.
- `Assets/Artillery/Scenes/Inicio.unity`: menú inicial del módulo 18; primera escena de Build Settings.
- `Assets/Artillery/Input/ArtilleryControls.inputactions`: acciones editables del cañón y la pausa.
- `Assets/Artillery/Scripts/PartidaArtillery.cs`: estados y navegación del ciclo de juego.
- `Assets/Artillery/Scripts/MenuArtillery.cs`: inicio, instrucciones y salida.
- `Assets/Artillery/Scripts/ObjetivoFortaleza.cs`: objetivo de victoria por impacto.
- `Assets/Artillery/Prefabs/Canon.prefab`: cañón con base, soportes, eje de elevación, tubo hueco y boca.
- `Assets/Artillery/Prefabs/Proyectil.prefab`: proyectil con Rigidbody, gravedad y colisión continua.
- `Assets/Artillery/Prefabs/Explosion.prefab`: fogonazo, chispas y humo.
- `Assets/Artillery/Prefabs/BarreraMadera.prefab`: primera barrera.
- `Assets/Artillery/Prefabs/ObstaculoPiedra.prefab`: segundo obstáculo.
- `Assets/Artillery/Prefabs/Fortaleza.prefab`: fortaleza con muro, torres, puerta y bandera.
- `Assets/Artillery/Materials/`: materiales propios compatibles con URP.
- `Assets/Artillery/Meshes/`: mallas del cañón y del fondo.
- `Assets/Artillery/Scripts/ControlCanon.cs`: apuntado, disparo, consulta del singleton e indicadores.
- `Assets/Artillery/Scripts/AdministradorJuego.cs`: singleton y presupuesto de disparos de la sesión.
- `Assets/Artillery/Scripts/ImpactoProyectil.cs`: explosión en la primera colisión y limpieza de bala y estela.
- `Assets/Artillery/Shaders/BalaEnergetica.shadergraph`: grafo editable de la bala.
- `Assets/Artillery/ThirdParty/`: textura, audio y avisos de licencia.
- `Assets/Artillery/Editor/ConfigurarModulo17.cs`: configura los efectos y el audio del módulo 17.
- `Assets/Artillery/Editor/VerificarModulo17.cs`: pruebas de shader, audio, impacto y limpieza.
- `Assets/Artillery/Editor/ConfigurarModulo16.cs`: incorpora el administrador, el proyectil y el contador a la escena existente.
- `Assets/Artillery/Editor/VerificarModulo16.cs`: prueba del límite, duplicados, física y persistencia de la munición.
- `Assets/Artillery/Editor/CrearModulo15.cs`: herramienta que construye y guarda los assets de la actividad.
- `Assets/Artillery/Editor/VerificarModulo15.cs`: comprobaciones de la escena, el apuntado y la compilación.

Los modelos se han construido con primitivas y mallas del proyecto. Los obstáculos, el terreno y la fortaleza incluyen colliders; todavía no llevan lógica de destrucción. ProBuilder es opcional en el enunciado y no es necesario para estos modelos.

## Nombres en Hierarchy

| Coreano | Significado |
| --- | --- |
| 메인 카메라 | Cámara principal |
| 방향 조명 | Luz direccional |
| 대포 | Cañón |
| 포신 회전축 | Eje de giro del tubo |
| 포구 | Boca del cañón |
| 지면 | Suelo |
| 장애물 | Obstáculos |
| 성채 | Fortaleza |
| 게임 안내 | Interfaz de instrucciones |
| 포탄 | Bala de cañón |
| 탄도 잔상 | Estela de la bala |
| 폭발 | Explosión |
| 불꽃 | Chispas |
| 연기 | Humo |
| AdministradorJuego | Administrador de la sesión; conserva el nombre exacto del enunciado |

## Verificación

Con la escena abierta, **Artillery → Validar escena actual** comprueba URP, prefabs, colisiones, referencias, límites del ángulo y el eje de rotación. El informe se guarda en [Documentation/Validacion.txt](Documentation/Validacion.txt).

El módulo 16 pasó **34 comprobaciones**, incluidas las del escenario anterior y las del singleton: eliminación de duplicados, cinco disparos efectivos, bloqueo del sexto, interfaz a cero y conservación del presupuesto al recargar la escena. El informe está en [Documentation/ValidacionModulo16.txt](Documentation/ValidacionModulo16.txt), junto con las capturas [inicial](Documentation/Modulo16.png) y [con los disparos agotados](Documentation/Modulo16Agotado.png).

El módulo 17 añade **29 comprobaciones**, incluyendo el escenario base, la compilación del Shader Graph, las muestras del audio, el AudioSource activo al disparar, la explosión real al impactar, la limpieza de los efectos y el bloqueo del sonido cuando no hay munición. Informe: [Documentation/ValidacionModulo17.txt](Documentation/ValidacionModulo17.txt). Capturas: [bala en vuelo](Documentation/Modulo17Bala.png) y [explosión](Documentation/Modulo17Explosion.png).

La compilación de Windows x64 terminó con **0 errores y 1 advertencia**, correspondiente a que el proyecto no está vinculado a Unity Cloud. Estas actividades no usan servicios en línea de Unity.

**Artillery → Compilar Windows** genera `Builds/Windows/Artillery.exe`. El informe se guarda en [Documentation/Compilacion.txt](Documentation/Compilacion.txt). La carpeta de compilación queda excluida de Git, junto con `Library`, `Temp`, `Logs` y los ajustes locales del editor.

La rama `main` conserva la plantilla inicial. `Practica-Modulo-15` contiene el escenario, `Practica-Modulo-16` añade el singleton, `Practica-Modulo-17` incorpora los efectos y `Practica-Modulo-18` añade Input System y completa el ciclo. El PR del módulo 18 parte del módulo 17 mientras esa entrega sigue pendiente de integrar. Los informes de los módulos anteriores se conservan como evidencia histórica; la comprobación actual del juego completo es `VerificarModulo18`.

Referencia: [creación de proyectos URP en la documentación oficial de Unity](https://docs.unity.cn/Packages/com.unity.render-pipelines.universal%4014.0/manual/creating-a-new-project-with-urp).
