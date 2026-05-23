# Restart Sound Services

A tiny Windows utility that restarts the core Windows sound services from a simple desktop app.

## What It Restarts

- Windows Audio (`Audiosrv`)
- Windows Audio Endpoint Builder (`AudioEndpointBuilder`)

The app requests administrator rights through its manifest because Windows requires elevated privileges to stop and start services.

## Build

This project can be built with the classic Windows .NET Framework C# compiler:

```bat
build.cmd
```

The compiled app is written to:

```text
SoundServiceRestarter\RestartSoundServices.exe
```

## Use

Double-click `RestartSoundServices.exe`, approve the Windows administrator prompt, then click **Restart Sound Services**.
