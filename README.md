<p align="center">
    <img src="https://github.com/KeirLoire/RimTerra/blob/master/About/Preview.png?raw=true" alt="RimTerra Preview"/><br>
    <b style="font-size:25px">RimTerra</b><br>
    <a href="https://store.steampowered.com/app/294100/RimWorld/"><img src="https://img.shields.io/badge/rimworld-1.7.5028-b5651d?label=RimWorld&style=flat&logo=rimworld" alt="RimWorld logo"/></a>
    <a href="https://dotnet.microsoft.com/en-us/download/dotnet/10.0"><img src="https://img.shields.io/badge/dotnet-10.0-512bd4?label=.NET%20&style=flat&logo=dotnet" alt=".NET logo"/></a>
    <a href="https://github.com/KeirLoire/RimTerra/commits/master"><img src="https://github.com/keirLoire/RimTerra/actions/workflows/ci.yml/badge.svg" alt="GitHub CI/CD"/></a>
</p>

## About

Transform barren terrain into fertile farmland, dig ponds, and shape the landscape as your colony grows.

## Terraforming routes

- Turn stone, sand, and packed dirt into stony soil using limestone blocks and hay.
- Turn stony soil into regular soil with hay and wood.
- Upgrade soil and lichen-covered soil into rich soil using neutroamine.
- Turn fungal gravel into lichen-covered soil with wood and hay.
- Dig shallow ponds directly on supported land with no material cost.

With Odyssey enabled on RimWorld 1.6 or 1.7, you can also turn dry lake beds, volcanic rock, and smooth volcanic rock into stony soil. On maps with lava flows, replacing ordinary volcanic rock with stony soil can change where lava spreads.

RimTerra leaves ancient megastructure terrain and riverbanks unchanged. Riverbanks already have 140% fertility.

![RimTerra terrain conversions, fertility, material costs per tile, and moisture pump routes](https://github.com/KeirLoire/RimTerra/blob/master/Docs/Terraforming.png)

### Dig a pond

Choose **Terraforming → Shallow water** to dig a pond in one step. Each tile takes **1,600 work** and **no materials**.

- **Soils** include stony, regular, rich, lichen-covered, grassland, and glowforest soil.
- **Other eligible ground** includes stone (including both types of volcanic rock), sand, packed dirt, dry lake beds, fungal gravel, and existing mud.

Water tiles are ineligible. Wait for temporary floodwater to recede. Mud occurs naturally and has no build command. A vanilla moisture pump drains mud to regular soil and shallow water to stony soil.

### Match the surrounding landscape (Odyssey)

Select **Grassland soil** or **Glowforest soil** on stony soil, regular soil, or rich soil. Either finish costs **32 wood and 32 hay per tile**, the same as making regular soil.

Both soils have **100% fertility**. That raises stony soil from 70%, keeps regular soil at 100%, and lowers rich soil from 140%. You can upgrade either soil to rich soil with 32 neutroamine.

## Terraforming research

Open **Options → Mod options → RimTerra** and choose the project your colony must finish before researching Terraforming. **Tree sowing** is the default. Search by project name, mod name, or `defName`. Projects that depend on Terraforming are excluded to prevent circular requirements.

Choose **No prerequisite** to start researching Terraforming immediately. Terraforming still costs 2,000 base research points. Stony soil still requires Stonecutting, and rich soil still requires Drug production.

Closing the settings window applies the choice to all colonies. If a colony is already researching Terraforming and lacks the new prerequisite, research pauses. You can select Terraforming again after completing the prerequisite without losing progress. Completed research stays complete.

If a selected project becomes unavailable, RimTerra falls back to Tree sowing until the project is available again or you select another option.

## Building
Requires MSBuild with .NET Framework 4.8.0 SDK (for versions 1.5 and 1.6) or .NET 10 SDK (for version 1.7) to compile the assemblies.