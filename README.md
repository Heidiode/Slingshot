# Slingshot

A V Rising server mod that turns the Bone Crossbow into a slingshot you keep for the whole game.

- **Primary attack:** shoots your current ammunition, 1 per shot. No ammunition, no shot.
- **Q (A on AZERTY):** throws a sticky bomb. Uses 1 Minor Explosive, 5 second cooldown.
- **Experience:** kill enemies and V Bloods with the slingshot in hand to level it up, up to level 100.
- **Evolution:** every 10 levels, evolve it to a new ammunition with more power.

Server-side only: players have nothing to install.

## Tiers

Each tier has the power and the level of the matching crossbow. The level stops at the end of a tier until you evolve, and experience earned meanwhile is lost.

| Tier | From level | Ammunition | Power of | Evolution cost |
|---|---|---|---|---|
| 1 | 0 | Stone | Bone | - |
| 2 | 10 | Stone Brick | Reinforced Bone | 4 Planks, 128 Stones |
| 3 | 20 | Copper Ore | Copper | 16 Copper Ingots, 8 Planks |
| 4 | 30 | Copper Ingot | Merciless Copper | 2 Crude Topaz, 12 Whetstones, 4 Leather |
| 5 | 40 | Iron Ore | Iron | 12 Iron Ingots, 8 Planks |
| 6 | 50 | Iron Ingot | Merciless Iron | 1 Regular Topaz, 4 Greater Blood Essence, 4 Reinforced Planks |
| 7 | 60 | Silver Ore | Dark Silver | 12 Dark Silver Ingots, 8 Reinforced Planks, 1 Primal Blood Essence |
| 8 | 70 | Dark Silver Ingot | Sanguine | 1 Flawless Topaz, 12 Gold Ingots |
| 9 | 80 | Emery | Shadow Matter | 24 Dark Silver Ingots, 12 Reinforced Planks |
| 10 | 90 | Ember Glass | Legendary | 16 Ember Glass |

## Commands

- `.slingshot info`: your level, tier and experience
- `.slingshot evolve`: evolve your slingshot to its next tier
- `.slingshot help`: list the commands

## Good to know

- **Every** Bone Crossbow on the server becomes a slingshot. Its recipe and the other crossbows are unchanged.
- The item keeps the name, look and tooltip of the Bone Crossbow. The extra power is real but only shows in your character stats.
- After evolving, switch weapons once to get the new power.
- Progress belongs to the player, not to the item. It is saved in `BepInEx/config/Slingshot/progress.json`.
- Without the mod, slingshots are normal Bone Crossbows again.

## Installation

1. Install [BepInExPack V Rising](https://thunderstore.io/c/v-rising/p/BepInEx/BepInExPack_V_Rising/) and [VampireCommandFramework](https://thunderstore.io/c/v-rising/p/deca/VampireCommandFramework/) on the server.
2. Put `Slingshot.dll` in `BepInEx/plugins`.
3. Restart the server.

## Credits

- Icon: [Slingshot](https://game-icons.net/1x1/delapouite/slingshot.html) by Delapouite, [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/), resized on a white background. It is not covered by the MIT license of the code.
