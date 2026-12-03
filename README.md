# Artillery · Módulos 15 y 16

Proyecto de artillería con cámara lateral, cañón orientable, obstáculos y fortaleza. El módulo 16 añade un singleton que limita los disparos de toda la sesión.

![Artillery con munición por sesión](Documentation/Modulo16.png)

## Abrir y probar

1. Clonar este repositorio y seleccionar la rama `Practica-Modulo-16`.
2. Añadir la carpeta del repositorio en Unity Hub y abrir con **Unity 2022.3.62f3 LTS**.
3. Abrir `Assets/Artillery/Scenes/Artillery.unity`.
4. Pulsar **Play**. La escena y todos sus modelos ya están guardados; no se generan al iniciar el juego.
5. Usar **A/D** o **flechas izquierda/derecha** para inclinar el cañón. Mantener **clic izquierdo** a la derecha del cañón para apuntar hacia el cursor.
6. Pulsar **Espacio** o **clic derecho** para disparar. Cada pulsación lanza un proyectil y consume un disparo.
7. Agotar los **5 disparos** iniciales: el indicador llega a `0 / 5` y los siguientes intentos quedan bloqueados.

Una sesión comienza al entrar en Play o abrir el ejecutable. Recargar la escena conserva la munición gastada. Para iniciar otra sesión en el editor, detener Play y volver a iniciarlo; en el ejecutable, cerrarlo y abrirlo de nuevo.

En Windows, `AbrirArtillery.cmd` abre este proyecto con la optimización Burst desactivada para esa sesión. Se incluye porque el control de aplicaciones de este equipo bloquea las bibliotecas generadas por Burst. El apuntado y URP funcionan con su ejecución administrada; el lanzador no cambia los ajustes de seguridad de Windows ni los de otros proyectos. Se puede indicar otra ruta al editor mediante la variable de entorno `UNITY_EDITOR`.

El apuntado está limitado entre **10° y 80°**. El indicador muestra el ángulo y una línea señala la dirección de la boca del cañón. La cámara mira al plano XY y el eje gira solamente alrededor de Z.

El módulo 15 prepara el escenario. El módulo 16 incorpora disparos físicos con gravedad y un presupuesto de munición. El daño y la destrucción de la fortaleza quedan fuera de estas dos actividades.

## Singleton del módulo 16

`AdministradorJuego.cs` está asignado al GameObject **AdministradorJuego**, con el mismo nombre que pide el enunciado. `Instancia` permite acceder al único administrador. `Awake` elimina los duplicados y `DontDestroyOnLoad` conserva el presupuesto al cambiar o recargar la escena.

El campo `disparosPorJuego` es privado y serializado, con valor inicial **5**. La propiedad **DisparosPorJuego** incluye `get` y `set`; el setter evita cantidades negativas. **DisparosRealizados** y **DisparosRestantes** exponen el estado sin permitir que otros scripts escriban directamente en el contador.

`ControlCanon.IntentarDisparar()` consulta `AdministradorJuego.Instancia.DisparosPorJuego` antes de crear un proyectil. El administrador registra el consumo para que todos los cañones compartan el mismo presupuesto. El cañón solo descuenta munición cuando tiene un prefab de proyectil válido y hay disparos disponibles. Cada proyectil permanece en el plano XY y se retira a los ocho segundos, sin devolver munición.

## Proyecto y assets

- Plantilla oficial de Unity **3D URP**: `com.unity.template.urp-blank` **14.0.0**.
- **Universal Render Pipeline 14.0.12**, con los assets de renderizado y los niveles de calidad de la plantilla asignados.
- `Assets/Artillery/Scenes/Artillery.unity`: escena inicial incluida en Build Settings.
- `Assets/Artillery/Prefabs/Canon.prefab`: cañón con base, soportes, eje de elevación, tubo hueco y boca.
- `Assets/Artillery/Prefabs/Proyectil.prefab`: proyectil con Rigidbody, gravedad y colisión continua.
- `Assets/Artillery/Prefabs/BarreraMadera.prefab`: primera barrera.
- `Assets/Artillery/Prefabs/ObstaculoPiedra.prefab`: segundo obstáculo.
- `Assets/Artillery/Prefabs/Fortaleza.prefab`: fortaleza con muro, torres, puerta y bandera.
- `Assets/Artillery/Materials/`: materiales propios compatibles con URP.
- `Assets/Artillery/Meshes/`: mallas del cañón y del fondo.
- `Assets/Artillery/Scripts/ControlCanon.cs`: apuntado, disparo, consulta del singleton e indicadores.
- `Assets/Artillery/Scripts/AdministradorJuego.cs`: singleton y presupuesto de disparos de la sesión.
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
| AdministradorJuego | Administrador de la sesión; conserva el nombre exacto del enunciado |

## Verificación

Con la escena abierta, **Artillery → Validar escena actual** comprueba URP, prefabs, colisiones, referencias, límites del ángulo y el eje de rotación. El informe se guarda en [Documentation/Validacion.txt](Documentation/Validacion.txt).

El módulo 16 pasó **34 comprobaciones**, incluidas las del escenario anterior y las del singleton: eliminación de duplicados, cinco disparos efectivos, bloqueo del sexto, interfaz a cero y conservación del presupuesto al recargar la escena. El informe está en [Documentation/ValidacionModulo16.txt](Documentation/ValidacionModulo16.txt), junto con las capturas [inicial](Documentation/Modulo16.png) y [con los disparos agotados](Documentation/Modulo16Agotado.png).

La compilación de Windows x64 terminó con **0 errores y 1 advertencia**, correspondiente a que el proyecto no está vinculado a Unity Cloud. Estas actividades no usan servicios en línea de Unity.

**Artillery → Compilar Windows** genera `Builds/Windows/Artillery.exe`. El informe se guarda en [Documentation/Compilacion.txt](Documentation/Compilacion.txt). La carpeta de compilación queda excluida de Git, junto con `Library`, `Temp`, `Logs` y los ajustes locales del editor.

La rama `main` conserva la plantilla inicial. `Practica-Modulo-15` contiene el escenario, y `Practica-Modulo-16` añade el singleton y los disparos. El Pull Request del módulo 16 parte de la rama del módulo 15 mientras su entrega sigue pendiente de integrar.

Referencia: [creación de proyectos URP en la documentación oficial de Unity](https://docs.unity.cn/Packages/com.unity.render-pipelines.universal%4014.0/manual/creating-a-new-project-with-urp).
