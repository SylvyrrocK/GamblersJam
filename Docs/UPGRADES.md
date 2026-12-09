# Upgrade system (proposal)

## Categories
- Standard: reliable improvements such as damage, fire rate, movement, health, projectile count, or pickup range.
- Jackpot: rare, run-defining effects with exaggerated upside and a clear drawback or constraint where useful.
- Temporary modifiers: explicit duration and expiration behavior.

## Data and application
Represent static upgrade definitions as ScriptableObjects: stable ID, display name/description, rarity/category, price or reward weight, target stat/effect, magnitude, stacking rule, and duration if temporary. Runtime stacks and timers belong to run state, never in the shared asset. Preview effects before a purchase.

## Rules to settle during implementation
Define additive versus multiplicative stacking per effect, caps (if needed), duplicate handling, and whether upgrades are offered once or repeatedly. Apply each accepted reward exactly once. Make the zero-currency path viable; upgrades are optional progression.
