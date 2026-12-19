# Cómo colaborar

Los errores y las propuestas se gestionan en **Issues**. Para cambios de gran alcance, abra uno antes de comenzar el desarrollo.

1. Cree un fork y una rama desde `main`.
2. Incluya un único cambio por pull request.
3. Compruebe que `.\build.ps1 -Test` finaliza sin errores.
4. Si el cambio es visible para el usuario, regístrelo en `CHANGELOG.md` y en `CHANGELOG.en.md`: la aplicación muestra ambos.
5. Si añade o modifica una función, actualice el tutorial (`Tour.Steps`): los pasos nuevos llevan el número de la versión que los incorpora.
6. Describa en el pull request el cambio y el equipo de prueba (gráfica, versión de Windows y uso de HDR).

## Normas del código

- Todo está en `src/NoBlackZone.cs` y se compila con el compilador incluido en Windows, limitado a **C# 5**.
- Sin dependencias externas.
- No se aceptan cambios que lean o modifiquen la memoria, los archivos o la red de un juego.

Toda colaboración implica la aceptación de que la aportación se publique con la licencia MIT.
