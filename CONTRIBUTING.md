# Cómo colaborar

Gracias por tu interés. Los errores y las ideas se comentan en **Issues**; para cambios grandes, abre uno antes de programar.

1. Haz un fork y crea una rama desde `main`.
2. Haz un cambio por pull request.
3. Comprueba que pasa `.\build.ps1 -Test`.
4. Si el usuario va a notar el cambio, anótalo en `CHANGELOG.md` y en `CHANGELOG.en.md`: la app enseña los dos.
5. Explica en el pull request qué cambia y en qué equipo lo has probado (gráfica, versión de Windows y si usas HDR).

## Normas del código

- Todo está en `src/NoBlackZone.cs` y se compila con el compilador incluido en Windows, limitado a **C# 5**.
- Sin dependencias externas.
- No se aceptan cambios que lean o modifiquen la memoria, los archivos o la red de un juego.

Al colaborar aceptas que tu aportación se publique con la licencia MIT.
