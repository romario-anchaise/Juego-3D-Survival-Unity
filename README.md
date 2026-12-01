# El bosque te llama

No mires al vigilante: explora un caserío aislado en la oscuridad, reúne las pistas del taller abandonado y escapa antes de que el bosque reclame lo suyo.

> **▶ Jugar en el navegador (itch.io): [Enlace pendiente de publicar]**

## Capturas de pantalla

Galería preparada para cuatro capturas de `SampleScene` en primera persona a 1920 × 1080.

| Sendero nocturno | Interior de la casa |
| --- | --- |
| *Atmósfera nocturna y linterna* <!-- ![Sendero nocturno iluminado con la linterna](docs/screenshots/01_sendero_nocturno.png) --> | *Exploración e iluminación interior* <!-- ![Interior iluminado de una casa del caserío](docs/screenshots/02_interior_casa.png) --> |
| **Taller y pistas** | **El Vigilante en el bosque** |
| *Taller abandonado y recolección* <!-- ![Banco del taller abandonado y objeto para recoger](docs/screenshots/03_taller_pistas.png) --> | *Encuentro entre los árboles* <!-- ![El Vigilante entre los árboles](docs/screenshots/04_vigilante_bosque.png) --> |

## Cómo jugar sin Unity

### Opción A — Navegador (WebGL)

Cuando se publique el enlace, abre la página de itch.io y pulsa **Run Game**. Juega en Chrome, Edge o Brave con aceleración por hardware activada. Usa audífonos y pantalla completa para distinguir de dónde vienen los sonidos.

### Opción B — Windows (sin instalar)

1. Descarga `Presentation_Package.zip` cuando esté disponible y extrae todo su contenido.
2. Abre `Build_Final/` y ejecuta `ElBosqueTeLlama.exe`.
3. Pulsa **Entrar al caserío**. Mantén el ejecutable junto a `ElBosqueTeLlama_Data/` y las bibliotecas incluidas.

**Requisitos mínimos de referencia.** Windows 10 u 11 x64, 8 GB de RAM, GPU compatible con DirectX 11 o 12, teclado y mouse. El arranque de la compilación se verificó con DirectX 12.

| Control | Acción |
| --- | --- |
| WASD | Moverse |
| Mouse | Mirar |
| Shift | Correr |
| Espacio | Saltar |
| E | Interactuar, recoger objetos, leer notas o usar el portón |
| F | Encender o guardar la linterna tras recogerla |
| V | Alternar entre primera y tercera persona |
| Esc | Cerrar una nota o liberar el cursor |

## Stack técnico

| Sistema | Implementación |
| --- | --- |
| Motor y renderizado | **Unity 6000.3.22f1**, **Universal Render Pipeline (URP)** y un `Global Volume` con ajuste de color, viñeta y bloom. |
| Jugador e interacción | Primera persona por defecto con `PlayerController3D`, Cinemachine y el Input System. Tercera persona opcional con **V**. Mira al objeto para que aparezca la indicación de interacción. |
| IA y navegación | El Vigilante usa `NavMeshAgent` sobre una `NavMeshSurface` horneada. Acecha tras un árbol, se retira si el jugador se acerca y puede perseguirlo en el tramo del portón. La animación de marcha se mezcla según la velocidad del agente. |
| Shaders y materiales | `BloodWall` es un shader HLSL de URP. Las manchas también usan `SG_ManchaSangre` en Shader Graph. El papel de las notas tiene su propio shader, `Survival/Notes/AgedPaper`. |
| Audio | `Sonido_Narrativo` reúne las fuentes 3D, la atenuación por distancia y los efectos ligados a eventos del caserío. |
| Rendimiento | En la prueba de sombras con Unity Profiler, la mediana pasó de 3 236,5 a 2 792 llamadas de dibujo (**−13,7 %**). El microbenchmark de CPU registró **0 B de GC Alloc** en la operación aislada. La captura por frame incluye otras asignaciones. |

Para editar el proyecto, abre `Assets/Scenes/SampleScene.unity` e importa las dependencias de la siguiente sección conservando sus archivos `.meta`. En **Tools → El bosque te llama** están los comandos de compilación para Windows x64 y WebGL. Activa el perfil de la plataforma correspondiente antes de compilar.

## Créditos y licencias

### Equipo de desarrollo

- **Jorge Daniel Ortecho Serrano** — Programación de mecánicas, interacción e inventario, IA con NavMesh, optimización y compilación.
- **Guedson Romario Quispe Anchaise** — Diseño de niveles, ambientación nocturna, iluminación URP, shaders y narrativa sonora.

### Assets de terceros

| Recurso | Autor o editor | Licencia y condiciones |
| --- | --- | --- |
| [House Interior - Free](https://assetstore.unity.com/packages/3d/props/interior/house-interior-free-258782) | nappin | EULA estándar de Unity Asset Store |
| [Low Poly Environment - Nature Free](https://assetstore.unity.com/packages/3d/environments/low-poly-environment-nature-free-lowpoly-medieval-fantasy-series-187052) | Polytope Studio | EULA estándar de Unity Asset Store |
| [Low Poly - Apocalyptic Survivor/Assassin Character](https://assetstore.unity.com/packages/3d/characters/creatures/low-poly-apocalyptic-survivor-assassin-character-386630) | Shady_3d | EULA de la ficha de Unity Asset Store |
| [Free Scavenger](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/free-scavenger-261065) | Paul N. | EULA estándar de Unity Asset Store |
| [Starter Assets — First Person + Third Person](https://assetstore.unity.com/packages/3d/characters/first-person-third-person-character-controllers-196526) | Unity Technologies | EULA no estándar indicada en la ficha |
| [AllSky Free](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014) | rpgwhitelock | EULA estándar de Unity Asset Store |
| [Blood Decals — 3 Free Realistic PBR Decals](https://www.fab.com/listings/a4ffffd4-faa8-4e50-9ccd-278f1e7ec45c) | Weasel Whistle | Licencia asociada a la adquisición en Fab. Consulta tu biblioteca para comprobar la modalidad. |
| [Low Poly Garage Props — Free Sample](https://amano007.itch.io/low-poly-garage-props-free-sample) | Amano007 | Uso personal y comercial. Prohíbe redistribuir o revender los assets sueltos. [Licencia](Assets/ThirdParty/GarageProps/LICENSE.txt) |
| [Sackhead Killer / BagMan](https://arediuspsx.itch.io/sackhead-killer) | Aredius (Daniel Arias) | Uso en videojuegos con atribución. Prohíbe redistribuir el asset. El autor solicita que se le comunique su uso. [Licencia](Assets/ThirdParty/BagMan/License%20%28READ%29.txt) |
| [Little Wood Signpost](https://www.cgtrader.com/free-3d-models/exterior/street-exterior/little-wood-signpost) | GetDeadEntertainment | CGTrader Royalty Free License (no AI) |
| [Post Apocalyptic Wastelands](https://opengameart.org/node/79273) | SubspaceAudio / Juhani Junkala | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| [Help Me!](https://ggbot.itch.io/helpme-font) | GGBotNet | [SIL Open Font License 1.1](Assets/FearMansion/Fonts/HelpMe/License.txt) |
| [Caveat](https://github.com/googlefonts/caveat) | Caveat Project Authors | [SIL Open Font License 1.1](Assets/FearMansion/NotaDormitorio/CREDITS.txt) |
| [Paper001](https://ambientcg.com/view?id=Paper001) | ambientCG | CC0 1.0 |
| [Lantern](https://github.com/KhronosGroup/glTF-Sample-Assets/tree/main/Models/Lantern) | Microsoft / sbtron | [CC0 1.0](Assets/FearMansion/Iluminacion/KhronosLantern/CREDITS.txt) |
| [Lightbulb LED](https://polyhaven.com/a/lightbulb_led) | Josh Dean / Poly Haven | [CC0](Assets/FearMansion/Iluminacion/FocoDomestico/CREDITOS.md) |
| [Painted Wooden Chair 02](https://polyhaven.com/a/painted_wooden_chair_02) | Kirill Sannikov / Poly Haven | [CC0](Assets/FearMansion/AmbienteTerror/SillaMadera/CREDITOS.txt) |
| [Low Poly Dead Body Covered](https://sketchfab.com/3d-models/low-poly-dead-body-covered-game-ready-1e6ae13f6c2e46429eaca4d22d8bdbaa) | -Arthur- | [CC BY](Assets/FearMansion/AmbienteTerror/CuerpoCubierto/CREDITOS.txt) |
| [Rusty Roof House](https://sketchfab.com/3d-models/rusty-roof-house-3d-model-free-2bc2a0e65d074ed587d9a67b53ec95a8) | iGauravRajput | [CC BY 4.0](Assets/FearMansion/Caserio/Creditos_Cabana.txt) |
| [Old Tree With Vine](Assets/FearMansion/ArbolesRetorcidos/Creditos.txt) | iGauravRajput | CC BY |
| [A Forest (3) with a Road at Night for Game](Assets/FearMansion/Bosque/Creditos_Bosque.txt) | dasy444 | CC BY |
| [Stone Rock (part11)](https://sketchfab.com/3d-models/stone-rockpart11-a2acbcb6b767467483459be6ccaa4534) | YN14R | [CC BY 4.0](Assets/FearMansion/Rocas/Creditos_Roca.txt) |

Las [atribuciones completas de audio](Assets/Audio/Horror/CREDITOS.md) recogen las voces, la radio, las pisadas y otros efectos CC0.

**Importación de dependencias para editar en Unity.** Descarga los paquetes de Asset Store desde **My Assets** e impórtalos en sus carpetas originales. En Free Scavenger, convierte los tres materiales de `Materials` al SRP actual desde **Edit → Rendering → Materials**. Importa `blooddecals_v10.unitypackage` en `Assets/BloodDecals/`. Copia los FBX y las texturas de `Models/FBX` en `Assets/ThirdParty/GarageProps/`. Para el Vigilante, coloca `BagMan_Mesh_Tpose.fbx`, `BagMan_Idle.fbx`, `BagMan_Walk.fbx`, `BagMan_Run.fbx` y `PSX_BagMan_TEXTURES.png` en `Assets/ThirdParty/BagMan/`. Conserva los archivos `.meta` originales o los que ya estén versionados para mantener las referencias de la escena.

## Estado del proyecto

- **Terminado (v1.0).** Bucle jugable completo en primera persona. Incluye inicio, tres casas y un taller, recolección de linterna y llave inglesa, lectura de notas, encuentro con el Vigilante, escape por el portón y pantallas de victoria y derrota con reinicio. Compilaciones Windows x64 y WebGL generadas.
- **Fuera del alcance de v1.0.** Más capítulos narrativos, batería recargable para la linterna, soporte para mando y localización al inglés.

