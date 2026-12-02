# Artillery · Módulo 15

Preparación de un proyecto de artillería con una cámara lateral, un cañón orientable, dos obstáculos y una fortaleza.

![Escena Artillery](Documentation/Artillery.png)

## Abrir y probar

1. Clonar este repositorio y seleccionar la rama `Practica-Modulo-15`.
2. Añadir la carpeta del repositorio en Unity Hub y abrir con **Unity 2022.3.62f3 LTS**.
3. Abrir `Assets/Artillery/Scenes/Artillery.unity`.
4. Pulsar **Play**. La escena y todos sus modelos ya están guardados; no se generan al iniciar el juego.
5. Usar **A/D** o **flechas izquierda/derecha** para inclinar el cañón. Mantener **clic izquierdo** a la derecha del cañón para apuntar hacia el cursor.

En Windows, `AbrirArtillery.cmd` abre este proyecto con la optimización Burst desactivada para esa sesión. Se incluye porque el control de aplicaciones de este equipo bloquea las bibliotecas generadas por Burst. El apuntado y URP funcionan con su ejecución administrada; el lanzador no cambia los ajustes de seguridad de Windows ni los de otros proyectos. Se puede indicar otra ruta al editor mediante la variable de entorno `UNITY_EDITOR`.

El apuntado está limitado entre **10° y 80°**. El indicador muestra el ángulo y una línea señala la dirección de la boca del cañón. La cámara mira al plano XY y el eje gira solamente alrededor de Z.

Esta entrega cubre el *setup* del módulo 15. Los disparos, el daño y la destrucción de la fortaleza todavía no forman parte de esta práctica.

## Proyecto y assets

- Plantilla oficial de Unity **3D URP**: `com.unity.template.urp-blank` **14.0.0**.
- **Universal Render Pipeline 14.0.12**, con los assets de renderizado y los niveles de calidad de la plantilla asignados.
- `Assets/Artillery/Scenes/Artillery.unity`: escena inicial incluida en Build Settings.
- `Assets/Artillery/Prefabs/Canon.prefab`: cañón con base, soportes, eje de elevación, tubo hueco y boca.
- `Assets/Artillery/Prefabs/BarreraMadera.prefab`: primera barrera.
- `Assets/Artillery/Prefabs/ObstaculoPiedra.prefab`: segundo obstáculo.
- `Assets/Artillery/Prefabs/Fortaleza.prefab`: fortaleza con muro, torres, puerta y bandera.
- `Assets/Artillery/Materials/`: materiales propios compatibles con URP.
- `Assets/Artillery/Meshes/`: mallas del cañón y del fondo.
- `Assets/Artillery/Scripts/ControlCanon.cs`: teclado, ratón, límites de elevación y actualización del indicador.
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

## Verificación

Con la escena abierta, **Artillery → Validar escena actual** comprueba URP, prefabs, colisiones, referencias, límites del ángulo y el eje de rotación. El informe se guarda en [Documentation/Validacion.txt](Documentation/Validacion.txt).

La entrega pasó **18 comprobaciones**, incluida la ejecución en Play. La compilación de Windows x64 terminó con **0 errores y 1 advertencia**, correspondiente a que el proyecto no está vinculado a Unity Cloud. Esta actividad no usa servicios en línea de Unity.

**Artillery → Compilar Windows** genera `Builds/Windows/Artillery.exe`. El informe se guarda en [Documentation/Compilacion.txt](Documentation/Compilacion.txt). La carpeta de compilación queda excluida de Git, junto con `Library`, `Temp`, `Logs` y los ajustes locales del editor.

La rama `main` contiene la plantilla inicial. `Practica-Modulo-15` contiene la escena y los assets de la actividad, presentados mediante Pull Request.

Referencia: [creación de proyectos URP en la documentación oficial de Unity](https://docs.unity.cn/Packages/com.unity.render-pipelines.universal%4014.0/manual/creating-a-new-project-with-urp).
