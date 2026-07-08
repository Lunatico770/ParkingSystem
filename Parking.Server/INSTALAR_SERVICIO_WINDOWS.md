# Instalación del servidor 24/7 en Windows

Este servidor puede ejecutarse 24/7 como un servicio de Windows. Recomendación:

1. Publicar el servidor:

```powershell
dotnet publish Parking.Server\Parking.Server.csproj -c Release -o C:\ParkingSystem\Server
```

2. Crear el servicio desde PowerShell como administrador:

```powershell
sc.exe create ParkingServer binPath= "C:\ParkingSystem\Server\Parking.Server.exe" start= auto
```

3. Iniciar el servicio:

```powershell
sc.exe start ParkingServer
```

4. Verificar salud del servidor:

```powershell
Invoke-WebRequest http://127.0.0.1:5000/health -UseBasicParsing
```

5. Para detenerlo:

```powershell
sc.exe stop ParkingServer
```

6. Para eliminarlo:

```powershell
sc.exe delete ParkingServer
```

## Archivos importantes

- Base de datos: `Data\parking.db`
- Backups automáticos: `Backups\parking_yyyyMMdd_HHmmss.db`
- Retención de backups: 14 días
- Puerto API: `5000`

## Validaciones recomendadas

- El endpoint `/health` debe responder `ok: true`.
- El equipo servidor debe tener IP fija o reservada en el router.
- El firewall de Windows debe permitir conexiones entrantes al puerto `5000`.
- La carpeta del servidor debe tener permisos de escritura para `Data` y `Backups`.
