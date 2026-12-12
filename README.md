<p align="center">
    <img src="https://github.com/KeirLoire/RimTerra/blob/master/About/Preview.png?raw=true" alt="RimTerra Preview"/><br>
    <b style="font-size:25px">RimTerra</b><br>
    <a href="https://store.steampowered.com/app/294100/RimWorld/"><img src="https://img.shields.io/badge/rimworld-1.7.5028-b5651d?label=RimWorld&style=flat&logo=rimworld" alt="RimWorld logo"/></a>
    <a href="https://dotnet.microsoft.com/en-us/download/dotnet/10.0"><img src="https://img.shields.io/badge/dotnet-10.0-512bd4?label=.NET%20&style=flat&logo=dotnet" alt=".NET logo"/></a>
    <a href="https://github.com/KeirLoire/RimTerra/commits/master"><img src="https://github.com/keirLoire/RimTerra/actions/workflows/ci.yml/badge.svg" alt="GitHub CI/CD"/></a>
</p>

## About

Transform various terrains into usable soil for expanding your colony's farmland and development.

- Transform various stone terrain, sand, and packed dirt into stony soil using a combination of limestone and hay.
- Transform stony soil into fertile soil terrain using hay and wood.
- Upgrade soil and lichen-covered soil into rich soil using neutroamine.
- Transform fungal gravel into lichen-covered soil using a mixture of wood and hay.

With Odyssey enabled on RimWorld 1.6 or 1.7, you can also turn dry lake beds into stony soil and upgrade glowforest and grassland soil to rich soil. Riverbanks already have 140% fertility and stay unchanged. You can terraform eligible flooded tiles once the water recedes.

## Terraforming research

Open **Options → Mod options → RimTerra** and choose the project your colony must finish before researching Terraforming. **Deep drilling** is the default. Search by project name, mod name, or `defName`. Projects that depend on Terraforming are excluded to prevent circular requirements.

Choose **No prerequisite** to start researching Terraforming immediately. Terraforming still costs 2,000 base research points. Stony soil still requires Stonecutting, and rich soil still requires Drug production.

Closing the settings window applies the choice to all colonies. If a colony is already researching Terraforming and lacks the new prerequisite, research pauses. You can select Terraforming again after completing the prerequisite without losing progress. Completed research stays complete.

If a selected project becomes unavailable, RimTerra falls back to Deep drilling until the project is available again or you select another option.

## Building
Requires Visual Studio with .NET Framework 4.8.0 SDK and .NET 10 SDK to compile the assemblies.
