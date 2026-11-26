# Virágöntöző

**Készítette:** Gosztola Kitti 
**Neptun-kód:** DGW6DS  
**Labor:** 2026/27/1 - Mobilprogramozás * - NSXMP1PBNF/MP_ÜM_LA

Féléves feladat – .NET MAUI mobilalkalmazás a szobanövények öntözésének nyomon követésére.

## Funkciók

- Növények felvétele névvel, öntözési gyakorisággal, megjegyzéssel
- A következő öntözés kiszámítása és kijelzése (késésnél piros, aznapi öntözésnél narancssárga)
- Növények módosítása és törlése
- Elvégzett öntözések rögzítése megjegyzéssel, öntözési napló
- Fénykép készítése a kamerával vagy kiválasztása a galériából
- Szöveg és fájl megosztása (a növény adatai és fotója a MAUI Share API-val)

## Technikai részletek

- **Platform:** .NET MAUI (Android)
- **Architektúra:** MVVM (CommunityToolkit.Mvvm), Shell navigáció, dependency injection
- **Adattárolás:** SQLite (sqlite-net-pcl), két tábla: `Plant` és `WateringLog`; a fotók az alkalmazás saját mappájában

## Oldalak

|		    Oldal | Feladata |
|
| `PlantListPage` | Növények listája sürgősség szerint, gyors öntözés gomb |
| `PlantDetailPage` | Részletek, öntözés rögzítése, napló, megosztás, törlés |
| `PlantEditPage` | Új növény felvétele / szerkesztés, fénykép |


