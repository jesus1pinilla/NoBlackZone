![NoBlackZone](assets/banner.png)

# NoBlackZone

Perfiles de brillo, contraste y gamma para Windows, por monitor y con teclas rápidas. Pensado para Escape from Tarkov, pero sirve para cualquier juego.

*English: per-monitor brightness, contrast and gamma profiles for Windows, with global hotkeys and automatic HDR switching. The interface is in Spanish.*

![Pestaña de perfiles](docs/perfiles.png)

## Qué hace

- Crea perfiles de color y los aplica con una tecla.
- Se aplica solo al monitor que elijas, o a todos. Reconoce el monitor por su modelo, así que no se confunde si un driver cambia la numeración.
- Puede aplicar un perfil al abrir el juego y quitarlo al cerrarlo.
- Activa y desactiva el HDR, a mano o automáticamente al entrar en el juego.
- Muestra un aviso breve en pantalla al cambiar de perfil o de HDR.
- Vuelve a poner el perfil si el juego o Windows lo quitan.

Es un único `.exe`, sin instalación ni permisos de administrador.

## Requisitos

Windows 10 u 11 con .NET Framework 4.x (ya viene incluido). Solo se ha probado en Windows 11 con una gráfica NVIDIA.

## Uso

1. Descarga `NoBlackZone.exe` desde **Releases**, o compílalo tú mismo.
2. Ábrelo y elige el monitor en **Configuración**.
3. Usa las teclas o edítalas en **Perfiles**.

| Tecla inicial | Perfil | Ajustes |
|---|---|---|
| Ctrl+Alt+0 | NORMAL | Sin cambios |
| Ctrl+Alt+9 | LOW | Contraste 5, gamma 2,0 |
| Ctrl+Alt+8 | FULL | Contraste 5, gamma 2,5 |

Los ajustes se guardan en `NoBlackZone.json`, junto al `.exe`. Al cerrar la ventana la app sigue junto al reloj; para cerrarla del todo, clic derecho en el icono y **Salir**.

El `.exe` no está firmado, así que Windows SmartScreen puede mostrar un aviso.

## Juegos y anticheat

La app usa las funciones de color y HDR de Windows. No lee ni modifica el juego: en modo automático solo comprueba si su proceso está abierto. El aviso en pantalla es una ventana normal de Windows, pequeña y opaca, que puedes desactivar en Configuración; no se ve en pantalla completa exclusiva. Aun así, **no hay garantía** sobre cómo lo tratará cada anticheat. Úsala bajo tu responsabilidad.

## Compilar

No hace falta instalar nada. En PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

El resultado queda en `dist\NoBlackZone.exe`.

## Colaborar

Lee [CONTRIBUTING.md](CONTRIBUTING.md). Los cambios de cada versión están en [CHANGELOG.md](CHANGELOG.md).

## Licencia

[MIT](LICENSE). Proyecto independiente, sin relación con Battlestate Games ni con los autores de RivaTuner. Los nombres y marcas son de sus propietarios.
