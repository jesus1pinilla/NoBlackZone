![NoBlackZone](assets/banner.png)

# NoBlackZone

Perfiles de brillo, contraste y gamma para Windows, por monitor y con teclas rápidas. Pensado para Escape from Tarkov, pero sirve para cualquier juego.

[English version](README.en.md)

![Pestaña de perfiles](docs/perfiles.png)

## Qué hace

- Crea perfiles de sombras, brillo, contraste, gamma y saturación, y los aplica con una tecla.
- El control de sombras aclara solo lo oscuro, sin lavar el resto de la imagen.
- Trae una imagen de prueba para ajustar los perfiles sin entrar en el juego, y los comparte en un archivo.
- Cada perfil puede ir a un monitor distinto, y puede haber uno activo en cada monitor a la vez. Reconoce el monitor por su modelo, así que no se confunde si un driver cambia la numeración.
- Al abrir cada juego puede aplicar un perfil y desactivar el HDR, y lo deshace al cerrarlo.
- Muestra un aviso breve en pantalla al cambiar de perfil o de HDR.
- Vuelve a poner el perfil si el juego o Windows lo quitan, y limpia el color si la app se cerró de golpe.
- Se ajusta con las barras o arrastrando la curva, y se ve al momento.
- Enseña las novedades al actualizar y guarda un registro de versiones.
- En español y en inglés.

Se puede instalar o usar como un único `.exe` suelto. No pide permisos de administrador.

![Pestaña de juegos](docs/juegos.png)

![Imagen de prueba](docs/imagen-de-prueba.png)

## Requisitos

Windows 10 u 11 con .NET Framework 4.x (ya viene incluido). Solo se ha probado en Windows 11 con una gráfica NVIDIA. La saturación solo funciona con NVIDIA y usa funciones que NVIDIA no documenta: si un driver las cambia, el resto de la app sigue funcionando.

## Uso

1. Descarga una de las dos versiones, o compílala tú mismo:
   - [**Instalador**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone-Instalador.exe) (recomendado): crea los accesos directos y se quita desde Aplicaciones de Windows. Para actualizar, ejecuta el instalador nuevo; conserva tus ajustes.
   - [**Suelta**](https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/NoBlackZone.exe): un solo archivo que funciona sin instalar nada.
2. Ábrelo y elige el monitor predeterminado y el idioma en **Configuración**.
3. Usa las teclas o edítalas en **Perfiles**.
4. Mueve las barras para ajustar un perfil. No se guarda nada hasta que pulses **Guardar cambios** o **Guardar como nuevo**.
5. Para que actúe solo, añade tus juegos en **Juegos**.

| Tecla inicial | Perfil | Ajustes |
|---|---|---|
| Ctrl+Alt+0 | Por defecto | Sin cambios |
| Ctrl+Alt+9 | Tarkov Low | Contraste 5, gamma 2,0 |
| Ctrl+Alt+8 | Tarkov Full | Contraste 5, gamma 2,5 |

Los ajustes se guardan en `NoBlackZone.json`: en `%LOCALAPPDATA%\NoBlackZone` si la instalas, o junto al `.exe` si usas la suelta. Al instalar, se copian los de la versión suelta que tengas abierta. Al cerrar la ventana la app sigue junto al reloj; para cerrarla del todo, clic derecho en el icono y **Salir**.

**Conexión a internet:** la app solo consulta en GitHub, una vez al día como mucho, si hay una versión nueva. No envía tus perfiles ni tus ajustes, y no descarga nada sola. Se desactiva en **Configuración**.

Los archivos no están firmados, así que Windows SmartScreen puede mostrar un aviso.

## Juegos y anticheat

La app usa las funciones de color y HDR de Windows. No lee ni modifica el juego: en modo automático solo comprueba si su proceso está abierto. El aviso en pantalla es una ventana normal de Windows, pequeña y opaca, que puedes desactivar en Configuración; no se ve en pantalla completa exclusiva. Aun así, **no hay garantía** sobre cómo lo tratará cada anticheat. Úsala bajo tu responsabilidad.

## Compilar

No hace falta instalar nada. En PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

Con `-Installer` crea también el instalador; necesita [Inno Setup 6](https://jrsoftware.org/isinfo.php).

El resultado queda en `dist\NoBlackZone.exe`.

## Colaborar

Lee [CONTRIBUTING.md](CONTRIBUTING.md). Los cambios de cada versión están en [CHANGELOG.md](CHANGELOG.md).

## Licencia

[MIT](LICENSE). Proyecto independiente, sin relación con Battlestate Games. Los nombres y marcas son de sus propietarios.

Las capturas de juegos de `assets/escenas`, también visibles en `docs`, son de los creadores de cada juego y **no** entran en la licencia MIT. Se incluyen solo para ajustar el color. Si eres titular y quieres que se retire alguna, abre un **Issue**.
