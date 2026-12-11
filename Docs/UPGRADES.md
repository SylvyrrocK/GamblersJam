# Upgrade system (proposal)

## Categories
- Standard: reliable improvements such as damage, fire rate, movement, health, projectile count, or pickup range.
- Jackpot: rare, run-defining effects with exaggerated upside and a clear drawback or constraint where useful.
- Temporary modifiers: explicit duration and expiration behavior.

## Data and application

`UpgradeDefinition` assets hold a display name, description, stack cap, and stat modifiers. Asset identity identifies the upgrade for its stack cap. Runtime grants belong to the run. Supported stats are maximum health, movement speed, damage, fire rate, projectile speed, melee reach, reload speed, cash pickup radius, and projectile count.

The calculation is `(base + flat bonuses) × (1 + sum of additive percentages) × product of multipliers`. Use `0.2` for a 20% additive bonus and `1.2` for a 20% multiplier. A duration of zero lasts through the run. A positive duration counts consecutive arenas from the arena where the grant takes effect. Clear rewards take effect in the next arena.

The first clear grants **Loaded Chamber** once. It adds 1 damage for the run and 20% fire rate for the next arena. Merchant purchases and slot jackpot upgrades use the same reward path and target the next arena. The hub character immediately previews and uses that upcoming arena's stats, so a purchase can be tried before leaving. This does not advance temporary durations. If a purchase increases maximum health, it fills the new health slots while preserving the player's existing damage. The hub records the resulting health to prevent granting those slots again on transition. Maximum-health drawbacks clamp current health to the reduced capacity.

## Phase 5 content

The merchant now has eight standard definitions: Fleet Foot, High Roller, Hair Trigger, Fast Draw, Heavy Rounds, Long Reach, Quick Hands, and Scavenger. It still selects three distinct stat offers and includes Heavy Rounds as its fourth listing. Existing prices and definitions are preserved. The three additions cost $25 each and support up to three stacks.

| New standard upgrade | Effect |
| --- | --- |
| Long Reach | +25% melee reach |
| Quick Hands | +30% reload speed |
| Scavenger | +50% cash collection radius |

| Jackpot upgrade | Effect |
| --- | --- |
| Bullet Storm | +4 firearm projectiles per attack |
| Double Down | ×2 damage, ×0.75 maximum health |
| Glass Cannon | ×3 damage, ×0.5 maximum health |
| Time Thief | +75% attack speed, +10% movement |
| Royal Arsenal | +50% melee reach, +2 firearm projectiles, +50% reload speed |

The slot jackpot returns its cash plus one uniformly selected eligible upgrade. Each jackpot definition has one stack. Already owned definitions are excluded. Once all five are owned, the jackpot returns cash only. Upgrade selection occurs once before reveal and is shown with the result.

The stat enum appends AttackRange, ReloadSpeed, PickupRange, and ProjectileCount to preserve serialized values for existing assets. Damage and FireRate apply to every weapon. Melee ignores projectile-count bonuses. Pistol volleys consume one chamber round per attack, regardless of pellet bonuses. With both projectile jackpots, the pistol fires seven projectiles and the shotgun fires thirteen. Reach is capped at 4 units, projectiles at 24 per attack, fire rate at 20 attacks/second, and reload speed at ×5. Health and damage remain at least 1.
