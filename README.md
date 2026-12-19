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

Gebruik Unity 6.2 (6000.2.2f1). Sluit de Unity Editor voor dit project. Voer vanuit de hoofdmap van de repository uit:

```powershell
.\tools\Test-HandTracking.ps1
```

Staat Unity op een andere plek? Geef het pad naar Unity.exe op met `-Unity`. Je hebt geen headset nodig.

Het script test het webgebaar, loslaten en trackingverlies, en controleert of beide handen onafhankelijk kunnen schieten en herstellen. Beide checks draaien met 45, 72, 90 en 120 metingen per seconde. Het script stopt bij de eerste fout en toont het logpad. Dit zijn simulaties, geen tests van de prestaties op een headset.
