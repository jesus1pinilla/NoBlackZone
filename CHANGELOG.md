# Registro de cambios

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/). El primer número corresponde a las versiones principales, el segundo a las nuevas funciones y el tercero a las correcciones.

## [1.6]

### Añadido
- Temperatura de color en cada perfil, de fría a cálida.
- Pestaña Atajos, con combinaciones generales para aplicar el perfil siguiente, restablecer el color y modificar las sombras y la gamma.
- Ajuste rápido: los atajos de sombras y gamma modifican el perfil aplicado sin abrir la ventana y muestran el valor en pantalla. Los cambios no se guardan automáticamente.
- Registro de actividad con los cambios de perfil y de HDR, para facilitar el diagnóstico de errores. Se guarda únicamente en el equipo y se abre desde Configuración.
- Pasos nuevos en el tutorial para estas funciones.

### Corregido
- En el primer inicio, la actualización obligatoria se muestra antes que el tutorial.
- El estado de la parte inferior de la ventana cambia de idioma con el resto de la aplicación.

## [1.5]

### Añadido
- Actualización automática: la aplicación busca una nueva versión al iniciarse y, si existe, es necesario instalarla para continuar. La descarga, la verificación, la instalación y el reinicio son automáticos, tanto en la versión instalada como en la portable.
- Tutorial guiado de las funciones principales en el primer inicio, que se puede repetir desde Configuración.
- Curva de color interactiva: cada punto controla un ajuste (sombras, gamma, brillo o contraste) y se sincroniza con su control deslizante. Un doble clic restablece el valor neutro.
- Resumen de novedades al iniciar la aplicación por primera vez después de una actualización.
- Pestaña Versiones, con el historial de cambios.
- Menú contextual en cada perfil, mediante clic derecho o la tecla Menú: aplicar, renombrar, cambiar la combinación de teclas, asignar a un juego, duplicar, exportar, reordenar y eliminar.
- Teclas en la lista de perfiles: Intro aplica el perfil, F2 lo renombra y Supr lo elimina.

### Cambiado
- La ventana permite cambiar el tamaño y maximizarse, y conserva sus dimensiones entre sesiones.
- La imagen de prueba se integra en la pestaña Perfiles, con mayor resolución, y se muestra automáticamente al maximizar la ventana. Si el perfil se aplica en otro monitor, se indica y se ofrece mover la ventana.
- Revisión completa de los textos de la aplicación y del instalador.
- Nueva numeración de versiones. Las versiones 2.0, 2.1, 2.2 y 2.2.1 pasan a ser 1.2, 1.3, 1.4 y 1.4.1.

## [1.4.1]

### Cambiado
- Los perfiles iniciales se denominan Por defecto, Tarkov Low y Tarkov Full. El cambio solo afecta a las instalaciones nuevas.

### Corregido
- Las copias preliminares de la versión 1.4 no recibían la notificación de nueva versión.

## [1.4]

### Añadido
- Exportación e importación de perfiles en archivos `.nbz`. La importación permite seleccionar los perfiles y no sustituye los existentes.
- Imagen de prueba para ajustar los perfiles sin iniciar el juego: una captura de Escape from Tarkov o una ilustración, con comparación sin perfil.
- Notificación de nuevas versiones. La consulta a GitHub se realiza como máximo una vez al día, nunca con un juego configurado en ejecución, y se puede desactivar. No se descarga ni se instala nada automáticamente.

## [1.3]

### Añadido
- Instalador en español e inglés, sin permisos de administrador. Conserva la configuración de la versión portable en ejecución, permite actualizar sobre la instalación existente y se desinstala desde Aplicaciones de Windows.

### Cambiado
- La versión instalada guarda la configuración en la carpeta del usuario. La versión portable la mantiene en la carpeta del archivo `.exe`.

## [1.2]

### Añadido
- Control de sombras, que aclara únicamente las zonas oscuras de la imagen.
- Saturación (*digital vibrance*) por perfil en gráficas NVIDIA. Al restablecer el color se recupera el valor original.
- Pestaña Juegos, con un perfil y opciones de HDR para cada juego.
- Perfiles por monitor, con un perfil activo independiente en cada uno.
- Interfaz en español e inglés.
- Recuperación tras un cierre inesperado: el color original se restablece al iniciar la aplicación.
- Notificación en pantalla al cambiar el perfil o el HDR, con posición configurable y opción de desactivarla.

### Cambiado
- Los controles deslizantes no guardan el perfil automáticamente. Los cambios se pueden guardar, guardar como un perfil nuevo o descartar.
- La configuración de versiones anteriores se convierte automáticamente.
- Las curvas extremas se limitan a los valores admitidos por Windows.

## [1.1]

### Cambiado
- Nuevo diseño en negro y gris con detalles en verde, y nuevo logotipo.

### Añadido
- Activación y desactivación del HDR en el monitor seleccionado.
- Desactivación automática del HDR al iniciar el juego y restauración al cerrarlo.

## [1.0]

### Añadido
- Perfiles de brillo, contraste y gamma con combinaciones de teclas globales.
- Selección del monitor por modelo.
- Activación manual o automática según el proceso del juego.
- Inicio con Windows e icono en el área de notificación de la barra de tareas.
