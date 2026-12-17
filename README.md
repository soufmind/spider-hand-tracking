# Spider Hand Tracking

Een VR-prototype voor de Quest 3S. Maak het webgebaar om tussen gebouwen te slingeren of zet je handpalmen tegen een muur om omhoog te klimmen. Tik met je open hand tegen je pols om van Swing Web naar Web Shot te wisselen.

In de hoofdmap staat de demo voor handtracking. De [momentopname van de gamecode](game-source/v59/README.md) laat ook het slingeren, de drones en het aantrekken van je uitrusting zien. Er zit geen installeerbare Quest-versie bij.

## Welke gebaren herkent de demo?

| Actie | Gebaar |
| --- | --- |
| Web schieten | Begin met een open hand. Strek je wijsvinger en pink, buig je middel- en ringvinger en houd dat gebaar even vast. Je duim hoeft niet gestrekt te zijn; knijp niet met duim en wijsvinger. |
| Web loslaten | Open je hand. Een korte trackingonderbreking laat de lijn niet meteen los; na een langere onderbreking begin je opnieuw met een open hand. |
| Van webmodus wisselen | Beweeg je vrije, open hand kort en vlot naar je andere pols, met je handpalm naar de pols gericht. Trek je hand terug vóór de volgende tik. Je hand op de pols laten liggen telt niet als tweede tik. |

## Waar staat wat?

- `SkylineHands.cs` leest de vingergewrichten en herkent de gebaren.
- `SkylineGesture.cs` houdt bij hoe lang je het webgebaar vasthoudt en wanneer je weer loslaat.
- `SkylineModeTap.cs` herkent één bewuste tik op je pols. Je hand laten liggen wisselt de stand niet opnieuw.

## Handtracking testen

Gebruik Unity 6.2 (6000.2.2f1). Sluit het project in de Unity Editor voordat je de tests uitvoert. Je hebt geen headset nodig. Pas het pad naar Unity aan als je het ergens anders hebt geïnstalleerd.

De opdrachten stoppen bij een mislukte test en schrijven per run nieuwe logbestanden. Zo kan een oude succesmelding geen nieuwe fout verbergen.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.2.2f1\Editor\Unity.exe'
$project = (Get-Location).Path # Voer dit uit vanuit de projectmap.
if (!(Test-Path -LiteralPath (Join-Path $project 'ProjectSettings\ProjectVersion.txt'))) {
    throw 'Open eerst de Unity-projectmap.'
}
$logs = Join-Path ([IO.Path]::GetTempPath()) "spider-hand-checks-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $logs | Out-Null

function Invoke-SpiderCheck($method, $marker, $file) {
    $log = Join-Path $logs $file
    $args = '-batchmode -nographics -quit -projectPath "{0}" -executeMethod {1} -logFile "{2}"' -f $project, $method, $log
    $run = Start-Process -FilePath $unity -Wait -PassThru -WindowStyle Hidden -ArgumentList $args
    if ($run.ExitCode -ne 0 -or !(Test-Path -LiteralPath $log) -or
        !(Select-String -LiteralPath $log -SimpleMatch -Pattern $marker -Quiet)) {
        throw "$method is niet geslaagd (exitcode $($run.ExitCode)). Log: $log"
    }
    Write-Output "$marker | $log"
}

Invoke-SpiderCheck 'SkylineTrackingChecks.Run' 'SKYLINE_TRACKING_OK' 'tracking-checks.log'
Invoke-SpiderCheck 'SkylineModeTapChecks.Run' 'SKYLINE_MODE_TAP_OK' 'mode-tap-checks.log'
```

De tests spelen webgebaren, polstikken en trackingonderbrekingen na met 45, 72, 90 en 120 metingen per seconde. Ze meten niet hoe snel het spel draait op de headset.
