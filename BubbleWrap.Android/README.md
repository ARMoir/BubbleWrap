# BubbleWrap — modern Android

Minimal native .NET 10 Android port of the June 5, 2019 Xamarin application. Original project, APK, assets, source and history are preserved on pre-ai and master. No refactoring of the 260 individually declared bubbles or handlers; original 13 x 20 layout, images, sounds, score, timer, menu and preferences retained. Removed obsolete ads and Xamarin dependencies. Native Android preferences, vibration and menu callbacks replace the old APIs. Equal-weight rows/cells fit the available window. Reset clears each flag; each bubble pops once per round; all four pop sounds are selectable. Audio released at Activity destruction. No network permission. Android 6+ ARM64, target API 36. Version 1.9.6.9 (20).

[Latest APK](https://github.com/ARMoir/BubbleWrap/releases/latest/download/BubbleWrap.apk) (private repo sign-in required). Master CI builds, verifies signature/checksums, publishes a verified draft and removes previous automated releases only after successful replacement. CI test signing is not permanent; installing over a differently signed old APK may require uninstalling and lose local scores. Device testing remains necessary.

## 1.9.6.6 haptics

Use Android 12+ VibratorManager with touch-feedback attributes, legacy vibration APIs on older Android versions, and randomized 25–199 ms pulses. The vibration toggle previews a pulse when enabled. System touch-feedback intensity and app preference are respected. Haptic exceptions are logged without interrupting game scoring. Device verification is required.

## 1.9.6.7

Correct the .NET Android vibration usage enum binding that prevented 1.9.6.6 compilation. Add an adaptive launcher icon with a gold background and the original GIMP bubble image inset into the safe zone; old launchers retain the original bitmap. Enlarge the score header from 12sp to 15sp, with slightly smaller margins. Device checks of launcher appearance, header fit and vibration are pending.

## 1.9.6.8 game vibration

Classify bubble-pop vibrations as media/game effects rather than ordinary UI touch feedback. Android 13+ uses VibratorManager and media usage attributes; Android 8–12 uses game audio usage with the legacy vibrator; Android 6–7 retains timed vibration. Preserve randomized 25–199 ms pulse duration, default amplitude, the in-app toggle and exception handling. This respects system media vibration and other device restrictions; whether it works with touch feedback disabled must be verified on hardware.

## 1.9.6.9 variable pop strength

Preserve the device-confirmed game/media vibration behavior and randomized 25–199 ms pulse duration. On Android 8+ vibrators reporting amplitude control, independently randomize the requested one-shot amplitude from 64–255 (approximately 25–100% of the API range); otherwise use the default amplitude or legacy timed vibration. System vibration settings still apply, and actual intensity depends on hardware. Device verification of the new amplitude variation is pending.
