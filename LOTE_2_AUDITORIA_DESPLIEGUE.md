# Lote 2 — auditoría local

Rama `silksong-3p-mod`, base `59b0948`. No se abrió Unity ni se ejecutaron subagentes o agy. Ámbito de catálogo: Tut_01 y Cogwork Dancers. Los tests son del modelo y de las políticas usadas por el puente, no una partida en red. El servidor acota el daño comunicado por el cliente pero no simula colisiones ni comprueba independientemente el daño del arma.

## Archivos
- `SSMP/Game/Client/SharedHealth/HealthClientAddon.cs`: Registro y enlace Unity por escena, ruta y slot; aplica snapshots en hilo principal.
- `SSMP/Game/Client/SharedHealth/HealthHooks.cs`: Intercepción IL de escrituras de HP, SetHP y puerta de muerte/notificación.
- `SSMP/Game/Client/SharedHealth/VisitBindings.cs`: Token de visita, handle y tabla de objetos que se vacía al descargar.
- `SSMP/Game/Client/SharedHealth/EchoGuard.cs`: Guardia anidada anti-eco y política de HP de fase.
- `SSMP.Tests/ClientBridgeTests.cs`: Pruebas de supresión, procedencia, SetHP y cambio de visita.
- `SSMP/Game/SharedHealth/HealthWire.cs`: Envoltorio binario y canales de red.
- `SSMP/Game/SharedHealth/SharedHealthServerAddon.cs`: Admisión de visitantes, despacho de golpes y difusión de snapshots.
- `SSMP/Hooks/TutorialHealthTrace.cs`: Sonda diagnóstica preexistente, sin seguimiento en Git; no se cambió en esta reanudación.
- `SSMP/SSMPPlugin.cs`: Registro condicional de cliente, configuración y desmontaje.
- `SSMPServer/Launcher.cs`: Registro condicional del addon del dedicado.
- `SSMP/Game/Server/SharedHealth/EncounterAuthority.cs`: Valida daño efectivo acotado antes de modificar la fracción de vida; resuelve muerte final solo cuando corresponde.

## Bitácora de esta reanudación (salida íntegra)

### 1. Inspección inicial en disco — salida 0
```bash
git status -s
```
```text
M SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
 M SSMP/SSMPPlugin.cs
 M SSMPServer/Launcher.cs
?? SSMP.Tests/ClientBridgeTests.cs
?? SSMP/Game/Client/SharedHealth/
?? SSMP/Game/SharedHealth/
?? SSMP/Hooks/TutorialHealthTrace.cs
```

### 2. Inspección inicial en disco — salida 0
```bash
git diff --name-only
```
```text
warning: in the working copy of 'SSMP/Game/Server/SharedHealth/EncounterAuthority.cs', LF will be replaced by CRLF the next time Git touches it
SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
SSMP/SSMPPlugin.cs
SSMPServer/Launcher.cs
```

### 3. Inspección inicial en disco — salida 0
```bash
git status --short --branch -uall
```
```text
## silksong-3p-mod
 M SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
 M SSMP/SSMPPlugin.cs
 M SSMPServer/Launcher.cs
?? SSMP.Tests/ClientBridgeTests.cs
?? SSMP/Game/Client/SharedHealth/EchoGuard.cs
?? SSMP/Game/Client/SharedHealth/HealthClientAddon.cs
?? SSMP/Game/SharedHealth/HealthWire.cs
?? SSMP/Game/SharedHealth/SharedHealthServerAddon.cs
?? SSMP/Hooks/TutorialHealthTrace.cs
```

### 4. Inspección inicial en disco — salida 0
```bash
git log -1 --oneline
```
```text
59b0948 Add server-authoritative shared health model, protocol and tests
```

### 5. Reproducir estado inicial del puente incompleto — salida 1
```bash
dotnet test --filter FullyQualifiedName~ClientBridgeTests
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\SharedHealth\HealthClientAddon.cs(15,57): error CS0246: El nombre del tipo o del espacio de nombres 'HealthHooks' no se encontró (¿falta una directiva using o una referencia de ensamblado?) [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
```

### 6. Compilar el adaptador y comprobar firmas CLR — salida 0
```bash
dotnet build SSMP.sln
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  MMS -> C:\Proyectos\SilksongCoop\SSMP\MMS\bin\Debug\net9.0\MMS.dll
  SSMPServer -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\net9.0\SSMPServer.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll

Compilación correcta.

C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
    25 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:11.71
```

### 7. Suite completa después de integrar el puente — salida 0
```bash
dotnet test
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll
Serie de pruebas para C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll (.NETCoreApp,Version=v9.0)
Versión 17.14.2 (x64) de VSTest

Iniciando la ejecución de pruebas, espere...
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    41, Omitido:     0, Total:    41, Duración: 491 ms - SSMP.Tests.dll (net9.0)
```

### 8. Confirmar compilación de los detours y pruebas específicas — salida 0
```bash
dotnet test --filter FullyQualifiedName~ClientBridgeTests
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll
Serie de pruebas para C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll (.NETCoreApp,Version=v9.0)
Versión 17.14.2 (x64) de VSTest

Iniciando la ejecución de pruebas, espere...
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:     9, Omitido:     0, Total:     9, Duración: 306 ms - SSMP.Tests.dll (net9.0)
```

### 9. Validación de whitespace de cambios versionados — salida 0
```bash
git diff --check
```
```text
warning: in the working copy of 'SSMP/Game/Server/SharedHealth/EncounterAuthority.cs', LF will be replaced by CRLF the next time Git touches it
```

### 10. Enumerar código nuevo que el diff ordinario no muestra — salida 0
```bash
git ls-files --others --exclude-standard
```
```text
SSMP.Tests/ClientBridgeTests.cs
SSMP/Game/Client/SharedHealth/EchoGuard.cs
SSMP/Game/Client/SharedHealth/HealthClientAddon.cs
SSMP/Game/Client/SharedHealth/HealthHooks.cs
SSMP/Game/Client/SharedHealth/VisitBindings.cs
SSMP/Game/SharedHealth/HealthWire.cs
SSMP/Game/SharedHealth/SharedHealthServerAddon.cs
SSMP/Hooks/TutorialHealthTrace.cs
```

### 11. Auditar cambios versionados frente al punto de restauración — salida 0
```bash
git diff HEAD
```
```text
warning: in the working copy of 'SSMP/Game/Server/SharedHealth/EncounterAuthority.cs', LF will be replaced by CRLF the next time Git touches it
diff --git a/SSMP/Game/Server/SharedHealth/EncounterAuthority.cs b/SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
index cfb2a3e..402a444 100644
--- a/SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
+++ b/SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
@@ -52,11 +52,13 @@ internal sealed class EncounterAuthority {
     public SharedHealthSnapshot Snapshot(int member) {
         lock(gate) return new SharedHealthSnapshot(Id,member,phase,(int)((remaining[member]*max+units-1)/units),max,revision,defeated);
     }
-    public bool Hit(Guid sender,SharedHealthEnvelope hit) {
+    public bool Hit(Guid sender,SharedHealthEnvelope hit) => Hit(sender,hit,damage);
+    internal bool Hit(Guid sender,SharedHealthEnvelope hit,int effectiveDamage) {
+        if(effectiveDamage<1 || effectiveDamage>4096) return false;
         lock(gate) {
             int i=hit.Member;
             if(defeated || hit.Encounter!=Id || hit.Phase!=phase || (uint)i>=(uint)remaining.Length || remaining[i].IsZero || !ready.Contains(sender) || !sessions[sender].Accept(hit.Sequence)) return false;
-            remaining[i]=BigInteger.Max(BigInteger.Zero,remaining[i]-units/max*damage);
+            remaining[i]=BigInteger.Max(BigInteger.Zero,remaining[i]-units/max*effectiveDamage);
             if(remaining[i].IsZero) {
                 if(phase<phaseHp.Length) {
                     phase++; SetPhaseScale();
diff --git a/SSMP/SSMPPlugin.cs b/SSMP/SSMPPlugin.cs
index 94c15ad..121737a 100644
--- a/SSMP/SSMPPlugin.cs
+++ b/SSMP/SSMPPlugin.cs
@@ -25,7 +25,16 @@ public partial class SSMPPlugin : BaseUnityPlugin {
         CustomHooks.Initialize();
     }
 
+    private TutorialHealthTrace? _tutorialTrace;
+
+    private Game.Client.SharedHealth.HealthClientAddon? _sharedHealth;
+    private void OnDestroy() { _sharedHealth?.Dispose(); _tutorialTrace?.Dispose(); }
+
     private void Awake() {
+        if (Config.Bind("Diagnostics", "TraceTut01Health", false, "Temporary read-only Tut_01 health trace").Value) {
+            _tutorialTrace = new TutorialHealthTrace(base.Logger);
+            _tutorialTrace.Install();
+        }
         Logging.Logger.Info($"Plugin {Name} ({Id}) has loaded!");
 
         // Register the event to initialize SSMP once we enter the main menu.
@@ -43,6 +52,10 @@ public partial class SSMPPlugin : BaseUnityPlugin {
         // Add the MonoBehaviourUtil to the game object associated with this plugin
         gameObject.AddComponent<MonoBehaviourUtil>();
 
+        if (Config.Bind("Multiplayer", "SharedHealth", false, "Enable SharedHP addon for compatible dedicated servers").Value) {
+            _sharedHealth = new Game.Client.SharedHealth.HealthClientAddon();
+            Api.Client.ClientAddon.RegisterAddon(_sharedHealth);
+        }
         _gameManager = new Game.GameManager();
         _gameManager.Initialize();
     }
diff --git a/SSMPServer/Launcher.cs b/SSMPServer/Launcher.cs
index 8c36d58..f9aafd9 100644
--- a/SSMPServer/Launcher.cs
+++ b/SSMPServer/Launcher.cs
@@ -89,6 +89,7 @@ public class Launcher {
 
         var serverManager = new ConsoleServerManager(netServer, packetManager, serverSettings, consoleLogger);
         serverManager.HealthOptions = ConfigManager.SharedHealth;
+        if(ConfigManager.SharedHealth.Enabled) SSMP.Api.Server.ServerAddon.RegisterAddon(new SSMP.Game.SharedHealth.SharedHealthServerAddon(ConfigManager.SharedHealth));
         serverManager.Initialize();
         serverManager.Start(
             consoleSettings.Port,
```

### 12. Compilación tras la revisión final — salida 0
```bash
dotnet build SSMP.sln
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  MMS -> C:\Proyectos\SilksongCoop\SSMP\MMS\bin\Debug\net9.0\MMS.dll
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll
  SSMPServer -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\net9.0\SSMPServer.dll

Compilación correcta.

C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\PredictiveInterpolation.cs(43,36): warning CS0414: El campo 'PredictiveInterpolation.visualCorrectionTime' está asignado pero su valor nunca se usa [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Animation\Effects\SilkSkills\BaseSilkSkill.cs(145,20): warning CS0419: Referencia ambigua en el atributo cref: 'DamageAnimationEffect.SetDamageHeroState'. Se supone 'DamageAnimationEffect.SetDamageHeroState(GameObject, int)', pero también podría haber coincidido con otras sobrecargas que incluyen 'DamageAnimationEffect.SetDamageHeroState(GameObject, bool, int)'. [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\DreamPlatformComponent.cs(46,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Entity\Component\EnemySpawnerComponent.cs(30,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(74,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(50,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(157,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(134,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\PauseManager.cs(118,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(9,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Hunter' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(10,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV2' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(11,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.HunterV3' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(12,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Reaper' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(13,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Wanderer' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(14,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Beast' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(15,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Witch' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(16,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Architect' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(17,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Shaman' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(18,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cursed' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Internals\CrestType.cs(19,5): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'CrestType.Cloakless' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Logging\BepInExLogger.cs(14,12): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'BepInExLogger.BepInExLogger()' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Networking\Transport\UDP\UdpEncryptedTransportServer.cs(10,43): warning CS1574: El comentario XML tiene un atributo cref 'IEncryptedTransportServer{TClient}' que no se pudo resolver [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Util\AnimationUtil.cs(10,21): warning CS1591: Falta el comentario XML para el tipo o miembro visible de forma pública 'AnimationUtil' [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Fsm\FsmPatcher.cs(25,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
C:\Proyectos\SilksongCoop\SSMP\SSMP\Game\Client\Save\SaveChanges.cs(53,5): warning CS1587: El comentario XML no está situado en un elemento válido del idioma [C:\Proyectos\SilksongCoop\SSMP\SSMP\SSMP.csproj]
    25 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:05.23
```

### 13. Suite final completa — salida 0
```bash
dotnet test
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll
Serie de pruebas para C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll (.NETCoreApp,Version=v9.0)
Versión 17.14.2 (x64) de VSTest

Iniciando la ejecución de pruebas, espere...
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    41, Omitido:     0, Total:    41, Duración: 379 ms - SSMP.Tests.dll (net9.0)
```

### 14. Verificación incremental final de la solución — salida 0
```bash
dotnet build SSMP.sln
```
```text
Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  MMS -> C:\Proyectos\SilksongCoop\SSMP\MMS\bin\Debug\net9.0\MMS.dll
  SSMP -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\netstandard2.1\SSMP.dll
  SSMPServer -> C:\Proyectos\SilksongCoop\SSMP\bin\Debug\net9.0\SSMPServer.dll
  SSMP.Tests -> C:\Proyectos\SilksongCoop\SSMP\SSMP.Tests\bin\Debug\net9.0\SSMP.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:01.80
```

### 15. Comparar todos los DLL desplegados por CopyMod con Steam — salida 0
```bash
powershell.exe -NoProfile -Command '$src="bin/Debug/netstandard2.1"; $dst="C:/Program Files (x86)/Steam/steamapps/common/Hollow Knight Silksong/BepInEx/plugins/SSMP"; $ErrorActionPreference="Stop"; foreach($f in Get-ChildItem $src -Filter *.dll | Sort-Object Name){$a=(Get-FileHash $f.FullName -Algorithm SHA256).Hash; $b=(Get-FileHash (Join-Path $dst $f.Name) -Algorithm SHA256).Hash; if($a -ne $b){throw $f.Name}; Write-Output ("OK {0} {1} bytes SHA256={2}" -f $f.Name,$f.Length,$b)}'
```
```text
OK BouncyCastle.Cryptography.dll 4885904 bytes SHA256=D61C1F2BA929A230A58E101CCD850E21F2675FA6B9814EC279633E8A089C3495
OK SSMP.dll 2113536 bytes SHA256=EA16056ED65D0C6E29FFF75B3DF9A4E3D91CFCB6526F09E0B99B0FCFB77C7CA9
```

### 16. Estado final — salida 0
```bash
git status -s
```
```text
M SSMP/Game/Server/SharedHealth/EncounterAuthority.cs
 M SSMP/SSMPPlugin.cs
 M SSMPServer/Launcher.cs
?? SSMP.Tests/ClientBridgeTests.cs
?? SSMP/Game/Client/SharedHealth/
?? SSMP/Game/SharedHealth/
?? SSMP/Hooks/TutorialHealthTrace.cs
```

### 17. Estadística final de archivos versionados — salida 0
```bash
git diff --stat
```
```text
warning: in the working copy of 'SSMP/Game/Server/SharedHealth/EncounterAuthority.cs', LF will be replaced by CRLF the next time Git touches it
 SSMP/Game/Server/SharedHealth/EncounterAuthority.cs |  6 ++++--
 SSMP/SSMPPlugin.cs                                  | 13 +++++++++++++
 SSMPServer/Launcher.cs                              |  1 +
 3 files changed, 18 insertions(+), 2 deletions(-)
```

## Código crítico literal (archivos completos para conservar contexto)

### `SSMP/Game/Client/SharedHealth/HealthHooks.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Reflection;
using HutongGames.PlayMaker.Actions;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using SSMP.Util;
namespace SSMP.Game.Client.SharedHealth;

// Replace only the actual HP store. Armor, rejection and damage scaling run first.
internal sealed class HealthHooks : IDisposable {
    readonly HealthClientAddon client;
    readonly List<ILHook> hooks = new();
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    [ThreadStatic] static bool attributedLocal;
    delegate void HitOriginal(HealthManager hm,HitInstance hit);
    delegate void HitWrapper(HitOriginal original,HealthManager hm,HitInstance hit);
    readonly List<Hook> provenance=new();
    static bool Local(HitInstance hit)=>hit.Source && !RemoteAttackComponent.IsRemoteAttack(hit.Source) && (hit.IsHeroDamage || hit.Source.GetComponentInParent<HeroController>());
    static void WithOrigin(HitOriginal original,HealthManager hm,HitInstance hit){
        var previous=attributedLocal;attributedLocal=Local(hit);
        try{original(hm,hit);}finally{attributedLocal=previous;}
    }
    public HealthHooks(HealthClientAddon client) => this.client=client;
    public void Install() {
        try {
            foreach(var method in typeof(HealthManager).GetMethods(Flags)) {
                if(method.Name is "TakeDamage" or "ApplyExtraDamage") {
                    bool hasSource=method.GetParameters()[0].ParameterType==typeof(HitInstance);
                    if(hasSource)provenance.Add(new Hook(method,(HitWrapper)WithOrigin));
                    hooks.Add(new ILHook(method,il=>{
                        var c=new ILCursor(il); int count=0;
                        while(c.TryGotoNext(MoveType.Before,i=>Store(i,"hp"))) {
                            c.Remove();
                            if(hasSource){c.Emit(OpCodes.Ldarg_1);c.EmitDelegate<Action<HealthManager,int,HitInstance>>(WriteHit);}
                            else c.EmitDelegate<Action<HealthManager,int>>((hm,value)=>hm.hp=client.Damage(hm,value,attributedLocal,false));
                            count++;
                        }
                        if(count!=(method.Name=="TakeDamage"?3:1)) throw new InvalidOperationException("Unsupported damage IL: "+method);
                    }));
                }
                if(method.Name=="SendDeathEvent" || (method.Name=="Die" && method.GetParameters().Length==8)) {
                    hooks.Add(new ILHook(method,il=>{
                        var c=new ILCursor(il);var original=c.Next;
                        c.Emit(OpCodes.Ldarg_0);c.EmitDelegate<Func<HealthManager,bool>>(method.Name=="SendDeathEvent" ? client.BlockDeathNotice : client.BlockDeath);
                        c.Emit(OpCodes.Brfalse,original);c.Emit(OpCodes.Ret);
                    }));
                }
            }
            hooks.Add(new ILHook(typeof(SetHP).GetMethod(nameof(SetHP.OnEnter),Flags)!,il=>{
                var c=new ILCursor(il);
                if(!c.TryGotoNext(MoveType.Before,i=>Store(i,"hp"))) throw new InvalidOperationException("Missing SetHP.hp store");
                c.Remove();c.EmitDelegate<Action<HealthManager,int>>((hm,value)=>{if(!client.Reconcile(hm))hm.hp=value;});
                if(!c.TryGotoNext(MoveType.Before,i=>Store(i,"isDead")))throw new InvalidOperationException("Missing SetHP.isDead store");
                c.Remove();c.EmitDelegate<Action<HealthManager,bool>>((hm,value)=>{if(!client.Reconcile(hm))hm.SetIsDead(value);});
            }));
        } catch {Dispose();throw;}
    }
    static bool Store(Instruction i,string field)=>i.OpCode==OpCodes.Stfld && i.Operand is FieldReference f && f.DeclaringType.FullName=="HealthManager" && f.Name==field;
    void WriteHit(HealthManager hm,int value,HitInstance hit){
        bool local=Local(hit);
        hm.hp=client.Damage(hm,value,local,hit.NonLethal);
    }
    public void Dispose(){for(int i=hooks.Count-1;i>=0;i--)hooks[i].Dispose();hooks.Clear();for(int i=provenance.Count-1;i>=0;i--)provenance[i].Dispose();provenance.Clear();}
}
```

### `SSMP/Game/Client/SharedHealth/HealthClientAddon.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using SSMP.Api.Client;
using SSMP.Game.SharedHealth;
using SSMP.Networking.Packet.Data;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SSMP.Game.Client.SharedHealth;

internal sealed class HealthClientAddon : ClientAddon, IDisposable {
    protected override string Name=>"SharedHP"; protected override string Version=>"2.0"; public override uint ApiVersion=>1;public override bool NeedsNetwork=>true;
    readonly EchoGuard guard=new(); readonly VisitBindings<HealthManager> bindings=new();
    Dictionary<(byte,int),HealthManager> objects=>bindings.Objects;
    readonly Dictionary<HealthManager,HealthReplica> replicas=new(); readonly HashSet<byte> groups=new();
    Guid visit=>bindings.Token; int handle=>bindings.Handle; ulong seq; float nextReady; HealthManager? permittedDeath; readonly HashSet<HealthManager> deathNotices=new(); int appliedBossPhase; HealthHooks? hooks; Action<byte>? ready; IClientApi? api;
    public override void Initialize(IClientApi a){api=a;var tx=a.NetClient.GetNetworkSender<HealthChannel>(this);var rx=a.NetClient.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        ready=g=>tx.SendCollectionData(HealthChannel.Ready,new HealthWire{Visit=visit,Group=g});
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.State,w=>{
            if(!a.NetClient.IsConnected||w.Kind!=2||w.Visit!=visit)return;
            var state=SharedHealthSnapshot.Decode(w.Payload); if(!objects.TryGetValue((w.Group,state.Member),out var hm)||!hm||!bindings.Matches(w.Visit,hm.gameObject.scene.handle))return;
            bool first=!replicas.TryGetValue(hm,out var rep);
            if(first){rep=new HealthReplica(state.Encounter,state.Member,h=>tx.SendCollectionData(HealthChannel.Hit,new HealthWire{Visit=visit,Group=w.Group,Kind=1,Amount=pendingLoss,Payload=h.Encode()}),()=>checked(++seq));replicas.Add(hm,rep);}
            var before=rep!.State;
            rep.Receive(w.Payload,()=>guard.Apply(()=>{
                hm.hp=state.Hp;
                if(state.Hp>0){
                    hm.SetIsDead(false);
                    if(w.Group==3 && state.Phase>appliedBossPhase && state.Phase>1 && (state.Phase<4 || first)) {
                        appliedBossPhase=state.Phase;
                        var root=hm.transform.root;
                        var fsm=root.GetComponents<PlayMakerFSM>().FirstOrDefault(f=>f.FsmName=="Control");
                        fsm?.Fsm.SetState(state.Phase switch {2=>"Set Phase 2",3=>"Set Phase 3",_=>"Set Final Phase"});
                    }
                    return;
                }
                if(first){hm.SetIsDead(true);hm.gameObject.SetActive(false);return;} // no replay of rewards on join
                if(before.Hp>0){
                    deathNotices.Add(hm); permittedDeath=hm;
                    try {hm.Die(null,default,false);} finally {permittedDeath=null;}
                } // member only; terminal state comes exclusively from the server
            }));
        });
        hooks=new HealthHooks(this); hooks.Install();
        SceneManager.sceneLoaded+=Loaded;SceneManager.sceneUnloaded+=Unloaded;
        a.ClientManager.ConnectEvent+=Connected;a.ClientManager.DisconnectEvent+=Clear;
        SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent+=Tick;
    }
    int pendingLoss;
    internal int Damage(HealthManager hm,int proposed,bool local,bool nonlethal){
        if(!hm||!replicas.TryGetValue(hm,out var rep)||hm.gameObject.scene.handle!=handle)return proposed;
        int loss=guard.Loss(hm.hp,proposed,local,nonlethal);
        if(loss>0){pendingLoss=loss;try{rep.LocalHit();}finally{pendingLoss=0;}}
        return hm.hp;
    }
    internal bool Reconcile(HealthManager hm){
        if(!hm||hm.gameObject.scene.handle!=handle||!replicas.TryGetValue(hm,out var rep))return false;
        return EchoGuard.FilterSetHp(true,rep.State.Hp,v=>hm.hp=v);
    }
    internal bool BlockDeath(HealthManager hm)=>hm && hm!=permittedDeath && hm.gameObject.scene.handle==handle && replicas.ContainsKey(hm);
    // Some special deaths notify later from PlayMaker. Consume one permit only;
    // this callback never publishes a hit or declares the encounter defeated.
    internal bool BlockDeathNotice(HealthManager hm)=>hm && replicas.ContainsKey(hm) && !deathNotices.Remove(hm);
    void Clear(){deathNotices.Clear();appliedBossPhase=0;bindings.Clear();groups.Clear();replicas.Clear();permittedDeath=null;seq=0;}
    void Connected()=>Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);
    void Unloaded(Scene s){if(s.handle==handle)Clear();}
    void Loaded(Scene s,LoadSceneMode mode){if(!HealthWire.InScene(0,s.name)&&!HealthWire.InScene(3,s.name))return;Clear();if(api?.NetClient.IsConnected!=true)return;bindings.Begin(s.handle);nextReady=0;
        var duplicate=new HashSet<(byte,int)>();
        foreach(var root in s.GetRootGameObjects())foreach(var h in root.GetComponentsInChildren<HealthManager>(true)){
            var names=new Stack<string>();for(var n=h.transform;n!=null;n=n.parent)names.Push(Uri.EscapeDataString(n.name)+"["+n.GetSiblingIndex()+"]");
            var key=Resolve(s.name,"/"+string.Join("/",names),Array.IndexOf(h.GetComponents<Component>(),h));if(!key.HasValue)continue;
            if(!objects.TryAdd(key.Value,h))duplicate.Add(key.Value);
        }
        foreach(var k in duplicate)objects.Remove(k);
        if(objects.ContainsKey((3,0))!=objects.ContainsKey((3,1))){objects.Remove((3,0));objects.Remove((3,1));}
        foreach(var k in objects.Keys)groups.Add(k.Item1);
    }
    internal static (byte,int)? Resolve(string scene,string path,int slot){
        if(HealthWire.InScene(0,scene))return (path,slot) switch{
            ("/MossBone%20Fly%20%281%29[0]",13)=>(0,0),("/MossBone%20Fly%20%282%29[0]",13)=>(1,0),
            ("/Black%20Thread%20States%20Thread%20Only%20Variant[0]/Normal%20World[0]/Bone%20Thumper[1]",12)=>(2,0),_=>null};
        if(!HealthWire.InScene(3,scene)||slot!=10)return null;
        // Root ordering of this arena is not verified at runtime. Require the unique named root and exact child.
        if(System.Text.RegularExpressions.Regex.IsMatch(path,@"^/Dancer%20Control\[\d+\]/Dancer%20A\[20\]$"))return (3,0);
        if(System.Text.RegularExpressions.Regex.IsMatch(path,@"^/Dancer%20Control\[\d+\]/Dancer%20B\[21\]$"))return (3,1);
        return null;
    }
    void Tick(){if(api?.NetClient.IsConnected!=true||visit==Guid.Empty||Time.unscaledTime<nextReady)return;nextReady=Time.unscaledTime+2;foreach(var g in groups)if(objects.Any(k=>k.Key.Item1==g && k.Value && !replicas.ContainsKey(k.Value)))ready?.Invoke(g);}
    public void Dispose(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneUnloaded-=Unloaded;if(api!=null){api.ClientManager.ConnectEvent-=Connected;api.ClientManager.DisconnectEvent-=Clear;if(SSMP.Util.MonoBehaviourUtil.Instance)SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent-=Tick;}hooks?.Dispose();Clear();api=null;}
}
```

### `SSMP/Game/Client/SharedHealth/EchoGuard.cs`
```csharp
using System;
namespace SSMP.Game.Client.SharedHealth;
internal sealed class EchoGuard {
    int depth;
    internal static bool FilterSetHp(bool bound,int authoritative,Action<int> write) {
        if(!bound)return false;
        write(authoritative); return true;
    }
    public bool CanPublish=>depth==0;
    public void Apply(Action action){depth++;try{action();}finally{depth--;}}
    public int Loss(int hp,int proposed,bool local,bool nonlethal)=>!CanPublish||!local||hp<=0?0:System.Math.Max(0,hp-System.Math.Max(nonlethal?1:0,proposed));
}
```

### `SSMP/Game/Client/SharedHealth/VisitBindings.cs`
```csharp
using System;
using System.Collections.Generic;
namespace SSMP.Game.Client.SharedHealth;
internal sealed class VisitBindings<T> where T:class {
    internal readonly Dictionary<(byte,int),T> Objects=new();
    internal Guid Token { get; private set; }
    internal int Handle { get; private set; }
    internal void Begin(int handle){Clear();Handle=handle;Token=Guid.NewGuid();}
    internal bool Matches(Guid token,int handle)=>Token!=Guid.Empty && Token==token && Handle==handle;
    internal void Clear(){Objects.Clear();Token=Guid.Empty;Handle=0;}
}
```

### `SSMP/Game/SharedHealth/SharedHealthServerAddon.cs`
```csharp
using System;
using System.Collections.Generic;
using SSMP.Api.Server;
using SSMP.Game.Server.SharedHealth;
using SSMP.Game.Settings;
using SSMP.Networking.Packet.Data;
namespace SSMP.Game.SharedHealth;

internal sealed class SharedHealthServerAddon : ServerAddon {
    protected override string Name=>"SharedHP"; protected override string Version=>"2.0"; public override uint ApiVersion=>1; public override bool NeedsNetwork=>true;
    readonly SharedHealthOptions options; readonly object gate=new();
    sealed class Room {public readonly EncounterAuthority Auth; public readonly Dictionary<ushort,Guid> Visits=new(); public Room(EncounterAuthority a)=>Auth=a;}
    readonly Dictionary<byte,Room> rooms=new();
    public SharedHealthServerAddon(SharedHealthOptions o)=>options=o;
    public override void Initialize(IServerApi api){
        var tx=api.NetServer.GetNetworkSender<HealthChannel>(this);var rx=api.NetServer.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        void Push(byte group,Room room){foreach(var peer in room.Visits) for(int i=0;i<(group==3?2:1);i++){
            try {tx.SendCollectionData(HealthChannel.State,new HealthWire{Visit=peer.Value,Group=group,Kind=2,Payload=room.Auth.Snapshot(i).Encode()},peer.Key);} catch(InvalidOperationException){/* disconnected before flush */}
        }}
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.Ready,(id,w)=>{lock(gate){
            if(w.Kind!=0||w.Visit==Guid.Empty||!api.ServerManager.TryGetPlayer(id,out var p)||!HealthWire.InScene(w.Group,p.CurrentScene))return;
            if(!rooms.TryGetValue(w.Group,out var room)) rooms[w.Group]=room=new Room(new EncounterAuthority(options,w.Group==3,1,w.Group==3?2:1,w.Group==3?new[]{190,220,220,180}:new[]{w.Group==2?45:12}));
            if(room.Visits.TryGetValue(id,out var old)){if(old!=w.Visit)return;}else {room.Visits.Add(id,w.Visit);room.Auth.SetReady(w.Visit,true);}Push(w.Group,room);
        }});
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.Hit,(id,w)=>{lock(gate){if(w.Kind!=1||!rooms.TryGetValue(w.Group,out var room)||!room.Visits.TryGetValue(id,out var visit)||visit!=w.Visit||!api.ServerManager.TryGetPlayer(id,out var p)||!HealthWire.InScene(w.Group,p.CurrentScene))return;
            if(room.Auth.Hit(visit,SharedHealthEnvelope.Decode(w.Payload),w.Amount))Push(w.Group,room);
        }});
        void Leave(IServerPlayer player){lock(gate){for(byte g=0;g<4;g++){if(!rooms.TryGetValue(g,out var room)||!room.Visits.Remove(player.Id,out var visit))continue;room.Auth.SetReady(visit,false);if(room.Visits.Count==0)rooms.Remove(g);else Push(g,room);}}}
        api.ServerManager.PlayerLeaveSceneEvent+=Leave;api.ServerManager.PlayerDisconnectEvent+=Leave;api.ServerManager.ServerShutdownEvent+=()=>{lock(gate)rooms.Clear();};
    }
}
```

### `SSMP.Tests/ClientBridgeTests.cs`
```csharp
using SSMP.Game.Client.SharedHealth;
using Xunit;
namespace SSMP.Tests;
public class ClientBridgeTests {
 [Theory][InlineData(0)][InlineData(220)] public void BoundSetHpUsesOnlyAuthority(int canonical){int value=999;Assert.True(EchoGuard.FilterSetHp(true,canonical,x=>value=x));Assert.Equal(canonical,value);Assert.False(EchoGuard.FilterSetHp(false,10,x=>value=x));Assert.Equal(canonical,value);}
 [Fact] public void SceneChangeInvalidatesOldTokenAndReleasesBindings(){var b=new VisitBindings<object>();b.Begin(-84780);var v=b.Token;b.Objects.Add((0,0),new object());b.Begin(-212120);Assert.Empty(b.Objects);Assert.False(b.Matches(v,-84780));Assert.False(b.Matches(v,-212120));Assert.True(b.Matches(b.Token,-212120));b.Clear();Assert.False(b.Matches(Guid.Empty,0));}
 [Fact] public void ApplyingRemoteHpCannotGenerateEffectiveLoss(){var g=new EchoGuard();g.Apply(()=>Assert.Equal(0,g.Loss(12,0,true,false)));Assert.Equal(12,g.Loss(12,0,true,false));}
 [Fact] public void RemoteScopeBlocksNestedHitsAndRestoresAfterException(){var g=new EchoGuard(); Assert.Throws<FormatException>(()=>g.Apply(()=>g.Apply(()=>{Assert.False(g.CanPublish);throw new FormatException();}))); Assert.True(g.CanPublish);}
 [Theory][InlineData(12,8,true,false,4)][InlineData(12,12,true,false,0)][InlineData(12,-4,true,true,11)][InlineData(12,8,false,false,0)] public void EffectiveLoss(int hp,int next,bool local,bool nonlethal,int expected)=>Assert.Equal(expected,new EchoGuard().Loss(hp,next,local,nonlethal));
}
```
