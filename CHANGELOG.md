# Cambios

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/). El primer número cambia con las versiones importantes, el segundo con las novedades y el tercero con los arreglos.

## [1.5]

### Añadido
- La curva se puede arrastrar: cada punto mueve un ajuste (sombras, gamma, brillo y contraste) y las barras lo siguen. Con doble clic, el punto vuelve a su valor neutro.
- Después de actualizar, la app enseña qué ha cambiado la primera vez que la abres.
- Pestaña Versiones, con los cambios de cada versión.
- Menú en cada perfil: haz clic derecho en él para ponerlo en pantalla, renombrarlo, cambiar su tecla, duplicarlo, exportarlo, moverlo, usarlo con un juego o eliminarlo. También sale con la tecla Menú.
- Teclas en la lista de perfiles: Intro lo pone en pantalla, F2 lo renombra y Supr lo elimina.

### Cambiado
- La ventana se puede estirar y poner a pantalla completa, y recuerda su tamaño.
- La imagen de prueba se abre dentro del programa, junto a los controles, y con más resolución. Con la ventana maximizada sale sola. Si el perfil se aplica en otro monitor, avisa y lleva la ventana allí.
- Las versiones se numeran de nuevo y la 2.0 queda para un cambio importante. Las que se llamaban 2.0, 2.1, 2.2 y 2.2.1 son ahora la 1.2, 1.3, 1.4 y 1.4.1.

## [1.4.1]

### Cambiado
- Los perfiles de serie se llaman Por defecto, Tarkov Low y Tarkov Full. Solo afecta a instalaciones nuevas: los perfiles que ya tengas no cambian.

### Corregido
- Quien probó la 1.4 antes de publicarse no recibía el aviso de versión nueva, porque tenía el mismo número.

## [1.4]

### Añadido
- Exportar e importar perfiles en un archivo `.nbz`. Al importar eliges cuáles añadir y nunca se sustituyen los tuyos.
- Imagen de prueba: una captura de Escape from Tarkov o una escena dibujada para ajustar un perfil sin entrar en el juego, con un botón para ver la pantalla sin perfil mientras lo mantienes pulsado.
- Aviso cuando hay una versión nueva. Se consulta en GitHub una vez al día como mucho, nunca con un juego de tu lista abierto, y se puede desactivar. No descarga ni instala nada.

## [1.3]

### Añadido
- Instalador en español e inglés, sin permisos de administrador. Copia los ajustes de la versión suelta que tengas abierta, se actualiza encima y se quita desde Aplicaciones de Windows.

### Cambiado
- La versión instalada guarda los ajustes en la carpeta del usuario. La suelta los sigue guardando junto al `.exe`.

## [1.2]

### Añadido
- Control de sombras: aclara solo las zonas oscuras, sin lavar el resto de la imagen.
- Saturación (*digital vibrance*) en cada perfil, con gráficas NVIDIA. Al quitar el color vuelve la que tenías.
- Pestaña Juegos: varios juegos, cada uno con su perfil y sus opciones de HDR.
- Perfiles por monitor: puede haber uno distinto activo en cada monitor a la vez.
- Interfaz en español e inglés.
- Recuperación: si la app se cierra de golpe, al volver a abrirla quita el color que quedó puesto.
- Aviso breve en pantalla al cambiar de perfil o de HDR, con posición configurable. Se puede desactivar.

### Cambiado
- Mover las barras ya no guarda el perfil: hay botones para guardar los cambios, guardarlos como un perfil nuevo o descartarlos.
- Los ajustes de versiones anteriores se convierten solos. El juego que tenías pasa a la pestaña Juegos.
- Windows ya no rechaza las curvas muy extremas: se recortan a lo que admite.

## [1.1]

### Cambiado
- Nuevo diseño en negro y gris con detalles en verde, y logo propio.

### Añadido
- Botón para activar y desactivar el HDR del monitor elegido.
- Opción para desactivar el HDR al entrar en el juego y devolverlo al salir.

## [1.0]

### Añadido
- Perfiles de brillo, contraste y gamma con teclas globales.
- Elección de monitor por modelo.
- Activación manual o automática según el proceso del juego.
- Inicio con Windows e icono junto al reloj.
