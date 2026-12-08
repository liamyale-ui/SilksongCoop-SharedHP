# SilksongCoop · SharedHP v2.0

Instalador para jugar a *Hollow Knight: Silksong* con el cliente SSMP y vida compartida en los encuentros compatibles. No incluye el juego ni configura un servidor.

## Requisitos

- Windows 10 u 11 de 64 bits y el juego instalado en Steam.
- Tailscale instalado y conectado a la red que indique el anfitrión **por privado**.
- No necesitas instalar .NET 9 ni BepInEx 5 por separado: el instalador es autocontenido e incluye el cargador para Windows x64.

## Instalación

1. Cierra Silksong y descarga `SSMP_Instalador_Completo.exe` desde **Releases** de este repositorio.
2. El ejecutable no está firmado. Verifica su SHA-256 para `v1.0.0-sharedhp`: `e58504d712143f4dea15573610562a4b54c1e745d7ff24a57fa9c5d1ebb5455a`. Si no coincide, no lo ejecutes. Si coincide, confías en la procedencia y SmartScreen muestra el aviso azul, selecciona **Más información → Ejecutar de todas formas**. No desactives Defender.
3. Comprueba la carpeta detectada y pulsa **Enter**. También puedes pegar la carpeta que contiene `Hollow Knight Silksong.exe`. El instalador copia BepInEx 5 y el cliente con `SharedHealth = true` y `TraceTut01Health = false`; si ya existe `ssmp.cfg`, lo respalda antes de reemplazarlo.

## Conexión

Con el servidor del anfitrión en marcha y SharedHealth habilitado, abre el juego desde Steam y selecciona **Direct IP**. Introduce `<IP_TAILSCALE_DEL_HOST>` como dirección (sustituye el marcador por el valor recibido en privado) y `26960` como puerto. No publiques direcciones ni invitaciones en issues, capturas o logs.

## Créditos y licencia

Basado en [SSMP de Extremelyd1](https://github.com/Extremelyd1/SSMP). Copyright © 2026 Extremelyd1. Consulta `LICENSE` para la licencia del código; los componentes de terceros conservan sus propias licencias.
