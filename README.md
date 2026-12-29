# PadBox

**Convierte cualquier controlador MIDI de pads en un instrumento y en un panel de atajos para Windows.**

PadBox tiene dos modos que cambias con el pad 1:

- **🎵 Música:** baterías, cumbia, cumbia villera, acordeón, saxofón, dubstep, blues y más. Cada preset tiene su propio ritmo en bucle, instrumento, tonalidad y batería. También puedes cargar tus propios sonidos (mp3, wav…) y tocar bucles sincronizados estilo *drum pad*.
- **💼 Oficina:** atajos para Windows, el navegador, OBS, Photoshop, Illustrator y Word/Excel. Por ejemplo: copiar y pegar, controles de música, volumen, escenas de OBS y herramientas.

Los pads 2 y 3 pasan al preset anterior y al siguiente. Al cambiar, aparece un aviso pequeño con el ícono y el nombre del preset.

La app está en **español e inglés**: se abre en el idioma de Windows y puedes cambiarlo abajo, en «Idioma».

![PadBox en modo Música](docs/captura-primera-vez.png)

## Aprender

El botón **APRENDER** abre un tutorial que ilumina los pads, en la pantalla y en el aparato (si tiene luces): **verde** = toca ahora, **azul** = sigue después, **rojo** = ese no era.

- **Qué practicar:** los 13 ritmos de PadBox en tres niveles, escalas, una canción de dominio público que usa 13 pads («En la gruta del rey de la montaña», de Grieg), notas que escribes (`Do4 Re4 Mi4*2`), lo que grabas tocando, un archivo MIDI o una canción (mp3, wav, m4a), que se corta en pedazos y pone uno en cada pad.
- **Cómo:** *Paso a paso* espera a que toques el pad correcto; *Con el tempo* mide si vas a tiempo; *Escuchar* toca la lección. La velocidad se puede bajar.
- **Luces al tocar** (abajo): los pads de alrededor se encienden en orden. Hay cinco efectos y puedes crear los tuyos.

## Descargar

**Microsoft Store (recomendado):** [PadBox en la Microsoft Store](https://apps.microsoft.com/detail/9N7H11FB7SL7?cid=github). Se instala y se actualiza solo.

**Versión portable:**

1. Descarga **PadBox-1.2.0.zip** desde la [página de descarga](https://yekam97.github.io/padbox/).
2. Descomprímelo en una carpeta (por ejemplo, en Documentos).
3. Conecta tu controlador por USB y abre **PadBox.exe**.

No necesita instalación ni conexión a internet. Funciona en **Windows 10 y 11**, que ya traen .NET Framework 4.8.

> **«Windows protegió tu PC»**: como PadBox todavía no tiene firma digital, Windows puede mostrar ese aviso la primera vez. Pulsa **Más información → Ejecutar de todas formas**. Algunos antivirus también desconfían de los programas que simulan teclas, que es lo que hace el modo Oficina para enviar atajos. El código está completo en este repositorio para que cualquiera lo revise.

## Controladores compatibles

PadBox reconoce el controlador por el nombre de su puerto MIDI. Si tu modelo no está en la lista, elige «Otro controlador (8 o 16 pads)». Con **Detectar pads**, PadBox aprende qué nota manda cada pad: lo tocas y listo.

| Controlador | Pads | Colores en los pads | Estado |
|---|---|---|---|
| M-VAVE SMC-PAD Pocket | 16 | ✅ RGB por pad | ✅ Probado |
| M-VAVE SMC-PAD | 16 | — | Sin probar |
| M-VAVE SMK-25 / SMK-37 | 8 | — | Sin probar |
| Akai MPD218 / MPD226 / MPD232 | 16 | — | Sin probar |
| Akai LPD8, MPK Mini | 8 | — | Sin probar |
| Novation Launchpad X, Mini MK3, Pro MK3 | 16 (bloque de 4×4) | ✅ RGB por pad | Sin probar |
| Cualquier otro controlador MIDI | 8 o 16 | — | Con «Detectar pads» |

*«Sin probar»* significa que el perfil se armó con la documentación del fabricante, pero no se ha probado con el aparato real. Si tienes uno de esos modelos y algo no funciona, abre un *issue*.

## Cómo se usa

- **Editar un pad:** haz clic en él en la pantalla. Puede ser un atajo de teclado (con el botón «Grabar»), texto, abrir un programa o una web, nota, acorde, melodía paso a paso, ritmo en bucle, sonido, CC o Program Change. También eliges su color en el aparato.
- **Cargar sonidos:** arrastra archivos de audio desde el Explorador y suéltalos sobre un pad. Se copian a la carpeta `Sonidos`, junto a PadBox.exe.
- **Usarlo con otros programas de música:** instala [loopMIDI](https://www.tobias-erichsen.de/software/loopmidi.html), crea un puerto, elígelo en «Salida música» y actívalo como entrada en tu DAW.
- **OBS:** el preset OBS usa las teclas F13 a F24, que no existen en el teclado y por eso no chocan con nada. En OBS, ve a *Configuración → Atajos*, haz clic en una acción y toca el pad.
- **En segundo plano:** al cerrar la ventana, PadBox sigue funcionando junto al reloj. Para salir del todo: clic derecho en el icono → Salir.

## Compilar desde el código

No hace falta instalar Visual Studio: basta el compilador de C# que trae Windows.

```bat
build.bat
```

Esto genera `dist\PadBox-1.0.0\` y `dist\PadBox-1.0.0.zip`. El script también ejecuta `GenSonidos`, que **sintetiza desde cero** los sonidos del preset «Drum Pad EDM» (no usa sonidos de terceros).

## Créditos

- El control de los colores del **SMC-PAD Pocket** se basa en la documentación del protocolo de configuración de M-VAVE del proyecto [DiscoFloor](https://github.com/krisvandecruys/DiscoFloor) (licencia MIT). PadBox solo cambia los colores en la memoria temporal del aparato y los devuelve al cerrar; nunca guarda nada de forma permanente.
- Los colores del **Launchpad** usan el protocolo público de Novation (*Programmer's Reference*).
- Los ritmos, presets y sonidos del pack EDM son originales de PadBox.

La única canción incluida, «En la gruta del rey de la montaña» (Edvard Grieg, 1875), es de dominio público y su arreglo es propio. Si cargas tus propios sonidos, asegúrate de tener derecho a usarlos.

PadBox no está afiliado a M-VAVE, Akai, Novation, OBS, Adobe ni Microsoft. Sus marcas pertenecen a sus dueños. Más detalles en [AVISOS.txt](AVISOS.txt).

## Licencia

[MIT](LICENSE). Los sonidos generados por `GenSonidos` se pueden usar libremente.

---

### English (short)

**PadBox** turns a MIDI pad controller into an instrument and a Windows shortcut panel. It includes music presets with looped beats, custom sounds (mp3/wav), synced drum-pad loops, and office presets for Windows, browsers, OBS, Photoshop, Illustrator and Word/Excel. Pad 1 switches modes, and pads 2 and 3 switch presets. The app is in English and Spanish: it follows your Windows language, and you can change it under "Language". It is tested on the M-VAVE SMC-PAD Pocket (with RGB pad colors); profiles for Akai, other M-VAVE models and Novation Launchpad are untested, and other controllers can be set up with "Detect pads".

Get it on the [Microsoft Store](https://apps.microsoft.com/detail/9N7H11FB7SL7?cid=github), or download the portable version from the [download page](https://yekam97.github.io/padbox/). Runs on Windows 10/11. Build it with `build.bat`. Licensed under MIT.

![PadBox in English](docs/en/captura-primera-vez.png)
