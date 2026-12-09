# #GRR MONDAYS - Port a Android

Proyecto de Unity 2022.3.62f3 recuperado de tu build de Windows, con controles tactiles agregados.

## Controles tactiles (Assets/Scripts/Mobile)
- Joystick flotante a la izquierda (mover). Arrastrar a la derecha = mirar.
- Botones: USAR, CORRER, ITEM, ATRAS (mirar atras), SALTAR (solo cuerda), 1-2-3 (ranuras), II (pausa).
- Pausa: botones CONTINUAR / SALIR. Mates: teclado numerico en pantalla.
- Se activa solo en Android. Para probar con mouse en PC: TouchInput.ForceTouchUI = true.

## Como compilar el APK
Opcion A (una PC, una sola vez): instala Unity Hub + Unity 2022.3.62f3 con el modulo "Android Build Support",
abre esta carpeta, y usa el menu  GRR Mondays > Compilar APK de Android. El APK sale en Build/GRRMONDAYS.apk.

Opcion B (nube): sube la carpeta a un repositorio de GitHub y ejecuta el workflow "Build Android APK".
Requiere secretos UNITY_LICENSE / UNITY_EMAIL / UNITY_PASSWORD. OJO: Unity ya no permite activacion manual
de licencias Personal, asi que esta via puede fallar con una cuenta gratuita.

## Que se cambio respecto al original
- InputManager: acepta entrada tactil. PlayerScript: giro tactil. FootstepObjectTrigger / CameraScript: usan las
  acciones de InputManager en vez de teclas fijas. MathGameScript: sin teclado del sistema (usa el teclado en pantalla).
- Se quitaron DLLs de Unity Services/Analytics (no se usaban) y se habilitaron en el Editor las DLLs de UI/TMP/Timeline.
- Texturas a max 1024 px con ASTC y audio Vorbis para Android (Assets/Editor/AndroidAssetOptimizer.cs).
