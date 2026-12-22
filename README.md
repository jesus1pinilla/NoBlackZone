![NoBlackZone](assets/banner.png)

# NoBlackZone

Perfiles de color para Windows, independientes por monitor y con combinaciones de teclas. Diseñado para Escape from Tarkov y compatible con cualquier juego.

[English version](README.en.md)

![Pestaña de perfiles](docs/perfiles.png)

## Características

- Perfiles de sombras, brillo, contraste, gamma, saturación y temperatura de color, que se aplican con una combinación de teclas.
- Atajos generales para aplicar el perfil siguiente, restablecer el color y ajustar las sombras y la gamma sin abrir la ventana.
- Ajuste en tiempo real mediante controles deslizantes o arrastrando la curva de color.
- Control de sombras que aclara únicamente las zonas oscuras de la imagen.
- Imagen de prueba para ajustar los perfiles sin iniciar el juego.
- Exportación e importación de perfiles en un archivo.
- Un perfil activo independiente en cada monitor. El monitor se identifica por su modelo, por lo que los cambios de numeración del controlador no afectan a la configuración.
- Aplicación automática de un perfil y desactivación del HDR durante la ejecución de cada juego.
- Notificación en pantalla al cambiar el perfil o el HDR.
- Restauración del perfil si el juego o Windows lo modifican, y del color original tras un cierre inesperado.
- Tutorial guiado, actualización automática e historial de versiones integrado.
- Interfaz en español e inglés.

Disponible con instalador o como un único archivo `.exe` portable. No requiere permisos de administrador.

![Pestaña de juegos](docs/juegos.png)

![Imagen de prueba](docs/imagen-de-prueba.png)

## Requisitos

Windows 10 u 11 con .NET Framework 4.x (incluido en el sistema). Probado únicamente en Windows 11 con una gráfica NVIDIA. La saturación requiere una gráfica NVIDIA y utiliza funciones no documentadas por el fabricante; si una actualización del controlador las modifica, las demás funciones no se ven afectadas.

## Uso

1. Descargue una de las dos versiones o compile el código fuente:
   - [**Instalador**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone-Instalador.exe) (recomendado): crea los accesos directos y se desinstala desde Aplicaciones de Windows. La configuración se conserva al actualizar.
   - [**Versión portable**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone.exe): un único archivo que no requiere instalación.
2. Inicie la aplicación y seleccione el monitor predeterminado y el idioma en **Configuración**.
3. Utilice las combinaciones de teclas iniciales o modifíquelas en **Perfiles**.
4. Ajuste el perfil con los controles deslizantes o la curva. Los cambios no se guardan hasta seleccionar **Guardar cambios** o **Guardar como nuevo**.
5. Para la activación automática, añada los juegos en **Juegos**.

| Combinación inicial | Perfil | Ajustes |
|---|---|---|
| Ctrl+Alt+0 | Por defecto | Sin cambios |
| Ctrl+Alt+9 | Tarkov Low | Contraste 5, gamma 2,0 |
| Ctrl+Alt+8 | Tarkov Full | Contraste 5, gamma 2,5 |

La configuración se guarda en `NoBlackZone.json`: en `%LOCALAPPDATA%\NoBlackZone` si la aplicación está instalada, o en la carpeta del archivo `.exe` en la versión portable. Durante la instalación se copia la configuración de la versión portable en ejecución. Al cerrar la ventana, la aplicación permanece en el área de notificación de la barra de tareas; para finalizarla, haga clic derecho en su icono y seleccione **Salir**.

**Registro de actividad:** `NoBlackZone.log`, en la misma carpeta que la configuración, anota los inicios, los cambios de perfil y de HDR, los juegos configurados que se detectan y los errores. No se envía a ningún servicio y se puede consultar en **Configuración > Abrir registro**.

**Conexión a internet:** la aplicación consulta en GitHub si existe una nueva versión al iniciarse y, mientras permanece abierta, una vez al día. Si al iniciarse hay una nueva versión, es necesario instalarla para continuar; si la actualización falla o no hay conexión, la aplicación se puede seguir utilizando. La descarga se verifica mediante su huella SHA-256. No se envían perfiles ni datos de configuración.

Los archivos no están firmados digitalmente, por lo que Windows SmartScreen puede mostrar una advertencia.

## Juegos y sistemas antitrampas

La aplicación utiliza las funciones de color y HDR de Windows. No lee ni modifica el juego: en modo automático solo comprueba si su proceso está en ejecución. La notificación en pantalla es una ventana estándar de Windows, pequeña y opaca, que se puede desactivar en **Configuración** y no es visible en pantalla completa exclusiva. No obstante, **no se ofrece garantía** sobre el comportamiento de cada sistema antitrampas. El uso de la aplicación es responsabilidad del usuario.

## Compilar

No se requieren herramientas adicionales. En PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

La opción `-Installer` genera también el instalador y requiere [Inno Setup 6](https://jrsoftware.org/isinfo.php).

El resultado se guarda en `dist\NoBlackZone.exe`.

## Colaborar

Consulte [CONTRIBUTING.md](CONTRIBUTING.md). Los cambios de cada versión figuran en [CHANGELOG.md](CHANGELOG.md).

## Licencia

[MIT](LICENSE). Proyecto independiente, sin relación con Battlestate Games. Los nombres y marcas son de sus propietarios.

Las capturas de juegos de `assets/escenas`, también visibles en `docs`, son de los creadores de cada juego y **no** entran en la licencia MIT. Se incluyen únicamente para ajustar el color. Los titulares de derechos pueden solicitar su retirada mediante un **Issue**.
