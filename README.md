# Order and price-ladder client

> Timed submission plus a buy/sell price ladder with live spread readout.

## What it does

The order client, extended with a price ladder. Instead of one price, the operator sets a new
price, a buy price and a sell price, and the client shows the difference between them before the
run starts — the spread is the thing that decides whether the run is worth submitting.

| Field | Meaning |
|---|---|
| `comtimetb` / `valuetb` | submit moment and quantity |
| `newtb` / `buytb` | new price and buy price |
| `sellpricelb` | sell price |
| `differencetb` | computed difference, live |
| `nppb` / `bppb` / `sppb` | quick-apply buttons for the three prices |
| `resulttb` | server response |

## Notes

- The server address is one field in `Global.cs`; it ships as `127.0.0.1`.
- No credentials are stored in the repository.

## Tech

WinForms on .NET Framework 4.x, built with MSBuild only — no installer, no NuGet restore.
Third-party assemblies are vendored under `lib/` so the project compiles on a machine with no
package feed:

| Assembly | Licence |
|---|---|
| Newtonsoft.Json | MIT |
| websocket-sharp | MIT |
| Interop.MSHTML | ships with the .NET Framework |

## Build

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe DelayOrderPrice.csproj /p:Configuration=Release
```

Output goes to `bin\Release\`. There is no installer: copy the folder and run the exe.

## Configuration

The server address is a single field in `Global.cs` and ships pointing at `127.0.0.1`. Replace it
with your own endpoint before using the client. No credentials, tokens or keys are stored in this
repository — the client authenticates at runtime and keeps nothing on disk.
