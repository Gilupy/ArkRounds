using System.Reflection;
using BepInEx;
using UnboundLib;
using UnboundLib.Cards;
using UnityEngine;

namespace ArkRounds
{
    // ------------------------------------------------------------------
    //  PLUGIN
    // ------------------------------------------------------------------
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInPlugin(ModId, ModName, Version)]
    [BepInProcess("Rounds.exe")]
    public class ArkRoundsPlugin : BaseUnityPlugin
    {
        public const string ModId = "com.gilupy.rounds.arkrounds";
        public const string ModName = "ArkRounds";
        public const string Version = "1.5.0";
        public const string ModInitials = "ARK";

        private void Awake()
        {
            // Nothing to patch yet - kept for future Harmony patches.
        }

        private void Start()
        {
            // Registers each card with UnboundLib so it shows up in the card pool.

            // --- Original set ---
            CustomCard.BuildCard<SilverAshTruesilverSlash>();
            CustomCard.BuildCard<ExusiaiApplePie>();
            CustomCard.BuildCard<SariaCalcification>();
            CustomCard.BuildCard<SurtrTwilight>();
            CustomCard.BuildCard<MyrtleGoldenApples>();

            // --- Second set ---
            CustomCard.BuildCard<ChenChiXiao>();
            CustomCard.BuildCard<EyjafjallaVolcanicSparks>();
            CustomCard.BuildCard<HoshigumaOnisResolve>();
            CustomCard.BuildCard<SkadiAbyssalHunt>();
            CustomCard.BuildCard<TexasSicilianRush>();
            CustomCard.BuildCard<WChaoticBounce>();
            CustomCard.BuildCard<SpecterUnchainedReturn>();
            CustomCard.BuildCard<NearlRadiantKnight>();

            // --- Third set ---
            CustomCard.BuildCard<LapplandInsatiableWolf>();
            CustomCard.BuildCard<MudrockRockbreaker>();
            CustomCard.BuildCard<BlazeChainsawCharge>();
            CustomCard.BuildCard<PtilopsisSerenity>();
            CustomCard.BuildCard<AmiyaArcaneEcho>();
            CustomCard.BuildCard<RosmontisMemoryStorm>();
            CustomCard.BuildCard<MostimaTimeLock>();
            CustomCard.BuildCard<KaltsitMedicalProtocol>();
            CustomCard.BuildCard<HellagurDuelistsCrescendo>();

            // --- Fourth set ---
            CustomCard.BuildCard<UlpianusNaturalHoldfast>();
            CustomCard.BuildCard<SkadiCorruptingGnawingTide>();
            CustomCard.BuildCard<GladiiaUndertow>();

            // --- Fifth set ---
            CustomCard.BuildCard<SchwarzBlackArrow>();
            CustomCard.BuildCard<SuzuranFoxfireHaze>();
            CustomCard.BuildCard<AngelinaAntiGravity>();
            CustomCard.BuildCard<KroosDoubleShot>();
            CustomCard.BuildCard<ThornsDestreza>();
            CustomCard.BuildCard<SiegeSkullbreaker>();
            CustomCard.BuildCard<ShiningCreedField>();
            CustomCard.BuildCard<ProjektRedWolfPounce>();
            CustomCard.BuildCard<MountainSweepingStance>();
            CustomCard.BuildCard<GravelShadowAssault>();
            CustomCard.BuildCard<JessicaSpareMagazines>();
            CustomCard.BuildCard<NianTemperedSteel>();
        }
    }

    // ------------------------------------------------------------------
    //  SHARED BASE CLASS (inherits CustomCard)
    //  Provides default no-op OnAddCard / OnRemoveCard, no card art,
    //  and the mod name shown on the card.
    // ------------------------------------------------------------------
    public abstract class ArknightsCard : CustomCard
    {
        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data,
                                       HealthHandler health, Gravity gravity, Block block,
                                       CharacterStatModifiers characterStats) { }

        public override void OnRemoveCard() { }

        protected override GameObject GetCardArt() => null;

        public override string GetModName() => ArkRoundsPlugin.ModInitials;
    }

    // ------------------------------------------------------------------
    //  1. SILVERASH - TRUESILVER SLASH  (Rare)
    //  +100% damage, +100% bullet speed, +50% block cooldown, -30% move speed
    // ------------------------------------------------------------------
    public class SilverAshTruesilverSlash : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 2.0f;               // +100% damage
            gun.projectileSpeed = 2.0f;      // +100% bullet travel speed
            block.cdMultiplier = 1.5f;       // +50% block cooldown (longer = worse)
            statModifiers.movementSpeed = 0.7f; // -30% movement speed
        }

        protected override string GetTitle() => "SilverAsh - Truesilver Slash";
        protected override string GetDescription() =>
            "The Lord of Karlan's blade reaches far and cuts deep, but demands your full commitment.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.TechWhite;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",          amount = "+100%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Bullet Speed",    amount = "+100%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Block Cooldown",  amount = "+50%",  simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed",  amount = "-30%",  simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  2. EXUSIAI - APPLE PIE!  (Uncommon)
    //  +150% attack speed, +4 max ammo, -40% damage
    // ------------------------------------------------------------------
    public class ExusiaiApplePie : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            // gun.attackSpeed is the delay between shots, so +150% fire rate = 1 / 2.5
            gun.attackSpeed = 1f / 2.5f;
            gun.ammo = 4;                    // +4 max ammo
            gun.damage = 0.6f;               // -40% damage
        }

        protected override string GetTitle() => "Exusiai - Apple Pie!";
        protected override string GetDescription() =>
            "Fire first, deliver later. A relentless stream of small-caliber rounds.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.FirepowerYellow;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Attack Speed", amount = "+150%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Max Ammo",     amount = "+4",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",       amount = "-40%",  simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  3. SARIA - CALCIFICATION  (Rare)
    //  +80% max health, +1 block charge, -25% move speed
    // ------------------------------------------------------------------
    public class SariaCalcification : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.8f;          // +80% max health
            block.additionalBlocks = 1;           // +1 block charge
            statModifiers.movementSpeed = 0.75f;  // -25% movement speed
        }

        protected override string GetTitle() => "Saria - Calcification";
        protected override string GetDescription() =>
            "Stand like a wall. Nothing gets through, and nothing gets past quickly.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DefensiveBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",         amount = "+80%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Block Charges",  amount = "+1",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  4. SURTR - TWILIGHT  (Rare)
    //  +200% damage, +30% bullet size, drains 5% max health every second.
    // ------------------------------------------------------------------
    public class SurtrTwilight : ArknightsCard
    {
        private TwilightDrain drain;

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 3.0f;       // +200% damage
            gun.size = 0.3f;         // +30% bullet size (additive in ROUNDS)
            cardInfo.allowMultiple = false; // the drain component isn't stackable
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data,
                                       HealthHandler health, Gravity gravity, Block block,
                                       CharacterStatModifiers characterStats)
        {
            drain = player.gameObject.GetComponent<TwilightDrain>();
            if (drain == null)
            {
                drain = player.gameObject.AddComponent<TwilightDrain>();
            }
        }

        public override void OnRemoveCard()
        {
            if (drain != null)
            {
                Destroy(drain);
                drain = null;
            }
        }

        protected override string GetTitle() => "Surtr - Twilight";
        protected override string GetDescription() =>
            "Burn everything, including yourself. The flame consumes its wielder.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DestructiveRed;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",      amount = "+200%",  simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Bullet Size",  amount = "+30%",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health Drain", amount = "5%/s",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    /// <summary>
    /// Attached to the player by Surtr's card. Once per second, deals damage equal
    /// to 5% of the player's max health. Only ticks while the player is alive and
    /// in an active round.
    /// </summary>
    public class TwilightDrain : MonoBehaviour
    {
        public const float DrainFraction = 0.05f; // 5% of max health
        public const float Interval = 1f;         // every second
        public const bool CanKillOwner = false;   // true = the drain can finish you off

        private CharacterData data;
        private HealthHandler health;
        private float timer;

        // CharacterData's max-health member isn't named the same in every build of ROUNDS,
        // so it's looked up by reflection. If it can't be found, the highest health seen
        // this session is used as the max instead.
        private FieldInfo maxHealthField;
        private PropertyInfo maxHealthProp;
        private float peakHealth;

        private void Start()
        {
            data = GetComponent<CharacterData>();
            health = GetComponent<HealthHandler>();
            FindMaxHealthMember();
        }

        private void FindMaxHealthMember()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (string name in new[] { "maxHealth", "MaxHealth" })
            {
                maxHealthField = typeof(CharacterData).GetField(name, flags);
                if (maxHealthField != null) return;
                maxHealthProp = typeof(CharacterData).GetProperty(name, flags);
                if (maxHealthProp != null) return;
            }
            Debug.LogWarning("[ArkRounds] Couldn't find CharacterData max health; Twilight will use peak health instead.");
        }

        private float GetMaxHealth()
        {
            try
            {
                if (maxHealthField != null) return System.Convert.ToSingle(maxHealthField.GetValue(data));
                if (maxHealthProp != null) return System.Convert.ToSingle(maxHealthProp.GetValue(data, null));
            }
            catch { /* fall through to the fallback below */ }

            peakHealth = Mathf.Max(peakHealth, data.health);
            return peakHealth;
        }

        private void Update()
        {
            if (data == null || health == null) return;

            // Don't drain while dead or between points / during card picks.
            if (data.dead || !data.isPlaying)
            {
                timer = 0f;
                return;
            }

            timer += Time.deltaTime;
            if (timer < Interval) return;
            timer -= Interval;

            float amount = GetMaxHealth() * DrainFraction;

            if (!CanKillOwner)
            {
                // Leave the player at 1 HP at minimum.
                amount = Mathf.Min(amount, data.health - 1f);
            }
            if (amount <= 0f) return;

            // healthRemoval = true so blocking / shields don't negate the self-damage.
            health.TakeDamage(Vector2.up * amount, (Vector2)transform.position,
                              Color.red, null, null, true);
        }
    }

    // ------------------------------------------------------------------
    //  5. MYRTLE - GOLDEN APPLES  (Common)
    //  -40% block cooldown, +15% move speed, -20% damage
    // ------------------------------------------------------------------
    public class MyrtleGoldenApples : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            block.cdMultiplier = 0.6f;            // -40% block cooldown
            statModifiers.movementSpeed = 1.15f;  // +15% movement speed
            gun.damage = 0.8f;                    // -20% damage
        }

        protected override string GetTitle() => "Myrtle - Golden Apples";
        protected override string GetDescription() =>
            "Quick on your feet and quicker to recover. Not built for a straight fight.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.NatureBrown;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Block Cooldown",  amount = "-40%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Movement Speed",  amount = "+15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",          amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ==================================================================
    //  SECOND SET
    // ==================================================================

    // ------------------------------------------------------------------
    //  6. CH'EN - CHI XIAO  (Rare)
    //  +40% attack speed, +25% damage, +25% reload time
    // ------------------------------------------------------------------
    public class ChenChiXiao : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.attackSpeed = 1f / 1.4f;   // +40% fire rate (attackSpeed is a delay)
            gun.damage = 1.25f;            // +25% damage
            gun.reloadTime = 1.25f;        // +25% reload time (longer = worse)
        }

        protected override string GetTitle() => "Ch'en - Chi Xiao";
        protected override string GetDescription() =>
            "A flurry of precise cuts, then a moment to steady the blade.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.EvilPurple;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Attack Speed", amount = "+40%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Damage",       amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Reload Time",  amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  7. EYJAFJALLA - VOLCANIC SPARKS  (Uncommon)
    //  +1 bullet, -30% damage, wider spread
    // ------------------------------------------------------------------
    public class EyjafjallaVolcanicSparks : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.numberOfProjectiles = 1;   // +1 bullet per shot (additive)
            gun.spread = 0.1f;             // wider spread (additive)
            gun.damage = 0.7f;             // -30% damage per bullet
        }

        protected override string GetTitle() => "Eyjafjalla - Volcanic Sparks";
        protected override string GetDescription() =>
            "Sheep-shaped sparks scatter in every direction. Some of them will hit.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.MagicPink;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Bullets", amount = "+1",       simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",  amount = "-30%",     simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Spread",  amount = "Increased", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  8. HOSHIGUMA - ONI'S RESOLVE  (Rare)
    //  +50% max health, +50% knockback, -15% move speed
    // ------------------------------------------------------------------
    public class HoshigumaOnisResolve : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.5f;          // +50% max health
            gun.knockback = 1.5f;                 // +50% bullet knockback
            statModifiers.movementSpeed = 0.85f;  // -15% movement speed
        }

        protected override string GetTitle() => "Hoshiguma - Oni's Resolve";
        protected override string GetDescription() =>
            "An immovable shield and a heavy hand. Anything that touches you gets pushed back.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DefensiveBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",         amount = "+50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Knockback",      amount = "+50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  9. SKADI - ABYSSAL HUNT  (Rare)
    //  +60% damage, +20% lifesteal, +30% reload time
    // ------------------------------------------------------------------
    public class SkadiAbyssalHunt : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 1.6f;                 // +60% damage
            statModifiers.lifeSteal = 0.2f;    // +20% lifesteal (additive)
            gun.reloadTime = 1.3f;             // +30% reload time (longer = worse)
        }

        protected override string GetTitle() => "Skadi - Abyssal Hunt";
        protected override string GetDescription() =>
            "The sea takes, and the sea gives back. Every wound you deal feeds the hunt.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.ColdBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",      amount = "+60%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Lifesteal",   amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Reload Time", amount = "+30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  10. TEXAS - SICILIAN RUSH  (Uncommon)
    //  +25% move speed, +1 jump, -15% max health
    // ------------------------------------------------------------------
    public class TexasSicilianRush : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.movementSpeed = 1.25f;  // +25% movement speed
            statModifiers.numberOfJumps = 1;      // +1 extra jump (additive)
            statModifiers.health = 0.85f;         // -15% max health
        }

        protected override string GetTitle() => "Texas - Sicilian Rush";
        protected override string GetDescription() =>
            "In and out before they can blink. Just don't get caught.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.TechWhite;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Movement Speed", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Jumps",          amount = "+1",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",         amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  11. W - CHAOTIC BOUNCE  (Uncommon)
    //  +2 bounces, +20% bullet speed, -15% damage
    // ------------------------------------------------------------------
    public class WChaoticBounce : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.reflects = 2;              // +2 wall bounces (additive)
            gun.projectileSpeed = 1.2f;    // +20% bullet speed
            gun.damage = 0.85f;            // -15% damage
        }

        protected override string GetTitle() => "W - Chaotic Bounce";
        protected override string GetDescription() =>
            "Why aim when the walls will do it for you? Hope you like surprises.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DestructiveRed;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Bounces",      amount = "+2",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Bullet Speed", amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",       amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  12. SPECTER - UNCHAINED RETURN  (Rare)
    //  +1 respawn, -25% max health, -10% damage
    // ------------------------------------------------------------------
    public class SpecterUnchainedReturn : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.respawns = 1;       // +1 respawn (additive)
            statModifiers.health = 0.75f;     // -25% max health
            gun.damage = 0.9f;                // -10% damage
        }

        protected override string GetTitle() => "Specter - Unchained Return";
        protected override string GetDescription() =>
            "The Abyssal Hunter doesn't stay down. A frailer body, but a second chance.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.EvilPurple;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Respawns", amount = "+1",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",   amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",   amount = "-10%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  13. NEARL - RADIANT KNIGHT  (Common)
    //  +15% max health, +2 HP/s regeneration, -10% damage
    //  NOTE: regen is a flat additive value - tune it in-game if it feels off.
    // ------------------------------------------------------------------
    public class NearlRadiantKnight : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.15f;     // +15% max health
            statModifiers.regen = 2f;         // passive regeneration (additive)
            gun.damage = 0.9f;                // -10% damage
        }

        protected override string GetTitle() => "Nearl - Radiant Knight";
        protected override string GetDescription() =>
            "A knight's light mends wounds as fast as they come. Not much bite, though.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.TechWhite;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",       amount = "+15%",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Regeneration", amount = "+2 HP/s", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",       amount = "-10%",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ==================================================================
    //  THIRD SET
    // ==================================================================

    // ------------------------------------------------------------------
    //  14. LAPPLAND - INSATIABLE WOLF  (Uncommon)
    //  Inspired by "Stay Hungry" from Root Cards: damage grows with every
    //  shot and resets when you hit someone.
    // ------------------------------------------------------------------
    public class LapplandInsatiableWolf : ArknightsCard
    {
        private HungryStreak streak;

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = false; // the streak component isn't stackable
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data,
                                       HealthHandler health, Gravity gravity, Block block,
                                       CharacterStatModifiers characterStats)
        {
            streak = player.gameObject.GetComponent<HungryStreak>();
            if (streak == null)
            {
                streak = player.gameObject.AddComponent<HungryStreak>();
            }
        }

        public override void OnRemoveCard()
        {
            if (streak != null)
            {
                Destroy(streak);
                streak = null;
            }
        }

        protected override string GetTitle() => "Lappland - Insatiable Wolf";
        protected override string GetDescription() =>
            "Every miss only sharpens the appetite. The longer the chase, the harder the bite.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DestructiveRed;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage per Shot", amount = "+8%",          simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage Bonus",    amount = "Resets on hit", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    /// <summary>
    /// Attached to the player by Lappland's card. Each shot fired raises gun.damage
    /// by GrowthPerShot (multiplicatively, capped at MaxBonus). Landing a hit on an
    /// opponent removes the accumulated bonus. The bonus also clears when the round
    /// ends or the player dies, so it never carries into the next point.
    ///
    /// Only the bonus this component added is ever removed, so it doesn't fight with
    /// other cards that change gun.damage.
    /// </summary>
    public class HungryStreak : MonoBehaviour
    {
        public const float GrowthPerShot = 0.08f;  // +8% damage per shot
        public const float MaxMultiplier = 3f;     // stop growing at 3x (+200%)
        public const float MinShotGap = 0.05f;     // seconds; multi-bullet shots count as one shot

        private CharacterData data;
        private Gun gun;
        private float appliedMultiplier = 1f;
        private float lastGrowTime = -1f;
        private bool subscribed;

        private void Start()
        {
            data = GetComponent<CharacterData>();
            if (data == null) return;

            gun = data.weaponHandler != null ? data.weaponHandler.gun : null;
            if (gun == null) return;

            // NOTE: these two hooks are the ROUNDS API surface to check if this fails to
            // compile against your Assembly-CSharp:
            //   Gun.ShootPojectileAction          : Action<GameObject>   (sic - the typo is in the game)
            //   CharacterStatModifiers.DealtDamageAction : Action<Vector2, bool>
            gun.ShootPojectileAction += OnShoot;
            data.stats.DealtDamageAction += OnDealtDamage;
            subscribed = true;
        }

        private void OnShoot(GameObject projectile)
        {
            if (gun == null) return;
            if (Time.time - lastGrowTime < MinShotGap) return; // shotgun blasts count once
            lastGrowTime = Time.time;

            float next = Mathf.Min(appliedMultiplier * (1f + GrowthPerShot), MaxMultiplier);
            float step = next / appliedMultiplier;
            if (step <= 1f) return; // already capped

            gun.damage *= step;
            appliedMultiplier = next;
        }

        private void OnDealtDamage(Vector2 damage, bool selfDamage)
        {
            if (selfDamage) return;
            ResetBonus();
        }

        private void ResetBonus()
        {
            if (gun != null && appliedMultiplier > 0f && appliedMultiplier != 1f)
            {
                gun.damage /= appliedMultiplier;
            }
            appliedMultiplier = 1f;
        }

        private void Update()
        {
            if (data == null) return;

            // Clear the streak between points and on death.
            if ((data.dead || !data.isPlaying) && appliedMultiplier != 1f)
            {
                ResetBonus();
            }
        }

        private void OnDestroy()
        {
            ResetBonus();

            if (!subscribed) return;
            if (gun != null) gun.ShootPojectileAction -= OnShoot;
            if (data != null && data.stats != null) data.stats.DealtDamageAction -= OnDealtDamage;
            subscribed = false;
        }
    }

    // ------------------------------------------------------------------
    //  15. MUDROCK - ROCKBREAKER  (Rare)
    //  +70% max health, +30% damage, -30% move speed
    // ------------------------------------------------------------------
    public class MudrockRockbreaker : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.7f;          // +70% max health
            gun.damage = 1.3f;                    // +30% damage
            statModifiers.movementSpeed = 0.7f;   // -30% movement speed
        }

        protected override string GetTitle() => "Mudrock - Rockbreaker";
        protected override string GetDescription() =>
            "Plant your feet and swing. The ground will move before you do.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.NatureBrown;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",         amount = "+70%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Damage",         amount = "+30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  16. BLAZE - CHAINSAW CHARGE  (Uncommon)
    //  +50% damage, +20% max health, -20% attack speed
    // ------------------------------------------------------------------
    public class BlazeChainsawCharge : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 1.5f;             // +50% damage
            statModifiers.health = 1.2f;   // +20% max health
            gun.attackSpeed = 1.25f;       // 25% longer delay between shots = -20% fire rate
        }

        protected override string GetTitle() => "Blaze - Chainsaw Charge";
        protected override string GetDescription() =>
            "Revs up slowly, then goes through everything in the way.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.FirepowerYellow;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",       amount = "+50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Health",       amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Attack Speed", amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  17. PTILOPSIS - SERENITY  (Common)
    //  -20% reload time, -20% block cooldown, -15% damage
    // ------------------------------------------------------------------
    public class PtilopsisSerenity : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.reloadTime = 0.8f;         // -20% reload time (shorter = better)
            block.cdMultiplier = 0.8f;     // -20% block cooldown
            gun.damage = 0.85f;            // -15% damage
        }

        protected override string GetTitle() => "Ptilopsis - Serenity";
        protected override string GetDescription() =>
            "Calm hands, steady rhythm. Always ready for the next moment.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.TechWhite;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Reload Time",    amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Block Cooldown", amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",         amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  18. AMIYA - ARCANE ECHO  (Common)
    //  +25% bullet speed, +10% attack speed, -10% max health
    // ------------------------------------------------------------------
    public class AmiyaArcaneEcho : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.projectileSpeed = 1.25f;   // +25% bullet speed
            gun.attackSpeed = 1f / 1.1f;   // +10% fire rate (attackSpeed is a delay)
            statModifiers.health = 0.9f;   // -10% max health
        }

        protected override string GetTitle() => "Amiya - Arcane Echo";
        protected override string GetDescription() =>
            "A young leader's arts, quick and bright. Still learning how much it costs.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.MagicPink;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Bullet Speed", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Attack Speed", amount = "+10%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",       amount = "-10%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  19. ROSMONTIS - MEMORY STORM  (Rare)
    //  +3 max ammo, +20% bullet size, -15% max health
    // ------------------------------------------------------------------
    public class RosmontisMemoryStorm : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.ammo = 3;                  // +3 max ammo (additive)
            gun.size = 0.2f;               // +20% bullet size (additive in ROUNDS)
            statModifiers.health = 0.85f;  // -15% max health
        }

        protected override string GetTitle() => "Rosmontis - Memory Storm";
        protected override string GetDescription() =>
            "Too many memories to hold, so she lets them fly. Fragile, but never short on ammunition.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.PoisonGreen;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Max Ammo",    amount = "+3",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Bullet Size", amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",      amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  20. MOSTIMA - TIME LOCK  (Rare)
    //  -50% block cooldown, +1 block charge, -25% damage
    // ------------------------------------------------------------------
    public class MostimaTimeLock : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            block.cdMultiplier = 0.5f;     // -50% block cooldown
            block.additionalBlocks = 1;    // +1 block charge
            gun.damage = 0.75f;            // -25% damage
        }

        protected override string GetTitle() => "Mostima - Time Lock";
        protected override string GetDescription() =>
            "She would rather stop the fight than win it. Always has another moment in reserve.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.EvilPurple;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Block Cooldown", amount = "-50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Block Charges",  amount = "+1",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",         amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  21. KAL'TSIT - MEDICAL PROTOCOL  (Rare)
    //  +25% max health, +3 HP/s regeneration, -20% attack speed
    //  NOTE: regen is a flat additive value - tune it in-game if it feels off.
    // ------------------------------------------------------------------
    public class KaltsitMedicalProtocol : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.25f;  // +25% max health
            statModifiers.regen = 3f;      // passive regeneration (additive)
            gun.attackSpeed = 1.25f;       // 25% longer delay between shots = -20% fire rate
        }

        protected override string GetTitle() => "Kal'tsit - Medical Protocol";
        protected override string GetDescription() =>
            "Precise, unhurried, and always three steps ahead of the wound.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DefensiveBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",       amount = "+25%",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Regeneration", amount = "+3 HP/s", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Attack Speed", amount = "-20%",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  22. HELLAGUR - DUELIST'S CRESCENDO  (Rare, no downside)
    //  Stay Hungry-style scaling without the reset: damage grows with every
    //  shot and keeps growing even when you hit. Clears at the end of each point.
    //  (ROUNDS only has Common / Uncommon / Rare - this is the top tier.)
    // ------------------------------------------------------------------
    public class HellagurDuelistsCrescendo : ArknightsCard
    {
        private CrescendoGrowth growth;

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = false; // the growth component isn't stackable
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data,
                                       HealthHandler health, Gravity gravity, Block block,
                                       CharacterStatModifiers characterStats)
        {
            growth = player.gameObject.GetComponent<CrescendoGrowth>();
            if (growth == null)
            {
                growth = player.gameObject.AddComponent<CrescendoGrowth>();
            }
        }

        public override void OnRemoveCard()
        {
            if (growth != null)
            {
                Destroy(growth);
                growth = null;
            }
        }

        protected override string GetTitle() => "Hellagur - Duelist's Crescendo";
        protected override string GetDescription() =>
            "Every swing builds on the last. The duel only ends when someone is left standing.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.FirepowerYellow;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true, stat = "Damage per Shot", amount = "+7%",   simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true, stat = "Damage Cap",      amount = "None", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    /// <summary>
    /// Attached to the player by Hellagur's card. Each shot fired raises gun.damage by
    /// GrowthPerShot (multiplicatively, with no cap). Unlike HungryStreak,
    /// landing a hit does NOT reset the bonus. It clears when the point ends or the
    /// player dies, unless PersistAcrossPoints is true.
    ///
    /// Only the bonus this component added is ever removed, so it doesn't fight with
    /// other cards that change gun.damage.
    /// </summary>
    public class CrescendoGrowth : MonoBehaviour
    {
        public const float GrowthPerShot = 0.07f;      // +7% damage per shot
        public const float MinShotGap = 0.05f;         // seconds; multi-bullet shots count as one shot
        public const bool PersistAcrossPoints = false; // true = keep the bonus for the whole match

        private CharacterData data;
        private Gun gun;
        private float appliedMultiplier = 1f;
        private float lastGrowTime = -1f;
        private bool subscribed;

        private void Start()
        {
            data = GetComponent<CharacterData>();
            if (data == null) return;

            gun = data.weaponHandler != null ? data.weaponHandler.gun : null;
            if (gun == null) return;

            // Same API note as HungryStreak: Gun.ShootPojectileAction (sic) is Action<GameObject>.
            gun.ShootPojectileAction += OnShoot;
            subscribed = true;
        }

        private void OnShoot(GameObject projectile)
        {
            if (gun == null) return;
            if (Time.time - lastGrowTime < MinShotGap) return; // shotgun blasts count once
            lastGrowTime = Time.time;

            float step = 1f + GrowthPerShot;
            gun.damage *= step;
            appliedMultiplier *= step;
        }

        private void ResetBonus()
        {
            if (gun != null && appliedMultiplier > 0f && appliedMultiplier != 1f)
            {
                gun.damage /= appliedMultiplier;
            }
            appliedMultiplier = 1f;
        }

        private void Update()
        {
            if (PersistAcrossPoints || data == null) return;

            // Clear the bonus between points and on death.
            if ((data.dead || !data.isPlaying) && appliedMultiplier != 1f)
            {
                ResetBonus();
            }
        }

        private void OnDestroy()
        {
            ResetBonus();

            if (!subscribed) return;
            if (gun != null) gun.ShootPojectileAction -= OnShoot;
            subscribed = false;
        }
    }

    // ==================================================================
    //  FOURTH SET
    // ==================================================================

    // ------------------------------------------------------------------
    //  23. ULPIANUS - NATURAL HOLDFAST  (Rare)
    //  +50% max health, +2 HP/s regeneration, +15% damage, -25% move speed
    //  NOTE: regen is a flat additive value - tune it in-game if it feels off.
    // ------------------------------------------------------------------
    public class UlpianusNaturalHoldfast : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.5f;          // +50% max health
            statModifiers.regen = 2f;             // passive regeneration (additive)
            gun.damage = 1.15f;                   // +15% damage
            statModifiers.movementSpeed = 0.75f;  // -25% movement speed
        }

        protected override string GetTitle() => "Ulpianus - Natural Holdfast";
        protected override string GetDescription() =>
            "Hold the line, and let the wounds close behind you. The Consul does not give ground.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.ColdBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",         amount = "+50%",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Regeneration",   amount = "+2 HP/s", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Damage",         amount = "+15%",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-25%",    simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  24. SKADI THE CORRUPTING HEART - GNAWING TIDE  (Rare)
    //  +30% lifesteal, +25% attack speed, -30% max health
    //  (Separate from the original Skadi - Abyssal Hunt card.)
    // ------------------------------------------------------------------
    public class SkadiCorruptingGnawingTide : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.lifeSteal = 0.3f;    // +30% lifesteal (additive)
            gun.attackSpeed = 1f / 1.25f;      // +25% fire rate (attackSpeed is a delay)
            statModifiers.health = 0.7f;       // -30% max health
        }

        protected override string GetTitle() => "Skadi the Corrupting Heart - Gnawing Tide";
        protected override string GetDescription() =>
            "A body that gives itself to the tide, and feeds on every wound it opens.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DestructiveRed;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Lifesteal",    amount = "+30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Attack Speed", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",       amount = "-30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  25. GLADIIA - UNDERTOW  (Uncommon)
    //  +25% bullet size, -25% reload time, -15% damage
    // ------------------------------------------------------------------
    public class GladiiaUndertow : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.size = 0.25f;              // +25% bullet size (additive in ROUNDS)
            gun.reloadTime = 0.75f;        // -25% reload time (shorter = better)
            gun.damage = 0.85f;            // -15% damage
        }

        protected override string GetTitle() => "Gladiia - Undertow";
        protected override string GetDescription() =>
            "The current drags everything closer, one wide, heavy wave after another.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.ColdBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Bullet Size", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Reload Time", amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",      amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ==================================================================
    //  FIFTH SET
    // ==================================================================

    // ------------------------------------------------------------------
    //  26. SCHWARZ - BLACK ARROW  (Rare)
    //  +75% damage, +50% bullet speed, -30% attack speed
    // ------------------------------------------------------------------
    public class SchwarzBlackArrow : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 1.75f;                     // +75% damage
            gun.projectileSpeed = 1.5f;             // +50% bullet speed
            gun.attackSpeed = 1f / 0.7f;            // -30% fire rate (attackSpeed is a delay)
        }

        protected override string GetTitle() => "Schwarz - Black Arrow";
        protected override string GetDescription() =>
            "One arrow, one target. There is no need to rush.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.EvilPurple;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",       amount = "+75%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Bullet Speed", amount = "+50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Attack Speed", amount = "-30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  27. SUZURAN - FOXFIRE HAZE  (Uncommon)
    //  +30% slow on hit, -15% damage
    // ------------------------------------------------------------------
    public class SuzuranFoxfireHaze : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.slow = 0.3f;                        // bullets slow on hit (additive)
            gun.damage = 0.85f;                     // -15% damage
        }

        protected override string GetTitle() => "Suzuran - Foxfire Haze";
        protected override string GetDescription() =>
            "A gentle glow that makes every step feel heavier.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.MagicPink;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Slow on Hit", amount = "+30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",      amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  28. ANGELINA - ANTI-GRAVITY  (Uncommon)
    //  -50% bullet drop, +25% jump height, -10% damage
    // ------------------------------------------------------------------
    public class AngelinaAntiGravity : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.gravity = 0.5f;                     // -50% bullet drop
            statModifiers.jump = 1.25f;             // +25% jump height
            gun.damage = 0.9f;                      // -10% damage
        }

        protected override string GetTitle() => "Angelina - Anti-Gravity";
        protected override string GetDescription() =>
            "Delivery by air. Everything floats a little longer around her.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.ColdBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Bullet Drop", amount = "-50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Jump Height", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",      amount = "-10%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  29. KROOS - DOUBLE SHOT  (Uncommon)
    //  +1 shot per burst, -30% damage
    // ------------------------------------------------------------------
    public class KroosDoubleShot : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.bursts = 1;                         // +1 shot per burst (additive)
            gun.timeBetweenBullets = 0.1f;          // delay inside the burst
            gun.damage = 0.7f;                      // -30% damage
        }

        protected override string GetTitle() => "Kroos - Double Shot";
        protected override string GetDescription() =>
            "Why fire once when your finger is already there?";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.NatureBrown;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Burst",  amount = "+1", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage", amount = "-30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  30. THORNS - DESTREZA  (Rare)
    //  +20% damage, +20% attack speed, +1 HP/s regeneration, -20% movement speed
    // ------------------------------------------------------------------
    public class ThornsDestreza : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.damage = 1.2f;                      // +20% damage
            gun.attackSpeed = 1f / 1.2f;            // +20% fire rate
            statModifiers.regen = 1f;               // passive regeneration (additive)
            statModifiers.movementSpeed = 0.8f;     // -20% movement speed
        }

        protected override string GetTitle() => "Thorns - Destreza";
        protected override string GetDescription() =>
            "Calculated, patient, and very hard to argue with.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.PoisonGreen;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Damage",         amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Attack Speed",   amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Regeneration",   amount = "+1 HP/s", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  31. SIEGE - SKULLBREAKER  (Uncommon)
    //  +80% knockback, +20% damage, +20% reload time
    // ------------------------------------------------------------------
    public class SiegeSkullbreaker : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.knockback = 1.8f;                   // +80% knockback
            gun.damage = 1.2f;                      // +20% damage
            gun.reloadTime = 1.2f;                  // +20% reload time (longer = worse)
        }

        protected override string GetTitle() => "Siege - Skullbreaker";
        protected override string GetDescription() =>
            "The hammer lands, and the other side of the room hears about it.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.FirepowerYellow;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Knockback",   amount = "+80%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Damage",      amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Reload Time", amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  32. SHINING - CREED FIELD  (Common)
    //  +2 HP/s regeneration, -25% block cooldown, -20% damage
    // ------------------------------------------------------------------
    public class ShiningCreedField : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.regen = 2f;               // passive regeneration (additive)
            block.cdMultiplier = 0.75f;             // -25% block cooldown
            gun.damage = 0.8f;                      // -20% damage
        }

        protected override string GetTitle() => "Shining - Creed Field";
        protected override string GetDescription() =>
            "Her blade stays sheathed. Her light does the work.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.TechWhite;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Regeneration",   amount = "+2 HP/s", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Block Cooldown", amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",         amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  33. PROJEKT RED - WOLF POUNCE  (Common)
    //  +30% movement speed, +20% jump height, -20% health
    // ------------------------------------------------------------------
    public class ProjektRedWolfPounce : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.movementSpeed = 1.3f;     // +30% movement speed
            statModifiers.jump = 1.2f;              // +20% jump height
            statModifiers.health = 0.8f;            // -20% max health
        }

        protected override string GetTitle() => "Projekt Red - Wolf Pounce";
        protected override string GetDescription() =>
            "Red hunts. Red is quick. Red would like to touch your tail.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DestructiveRed;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Movement Speed", amount = "+30%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Jump Height",    amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Health",         amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  34. MOUNTAIN - SWEEPING STANCE  (Uncommon)
    //  +20% health, +15% lifesteal, -25% bullet speed
    // ------------------------------------------------------------------
    public class MountainSweepingStance : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 1.2f;            // +20% max health
            statModifiers.lifeSteal = 0.15f;        // +15% lifesteal (additive)
            gun.projectileSpeed = 0.75f;            // -25% bullet speed
        }

        protected override string GetTitle() => "Mountain - Sweeping Stance";
        protected override string GetDescription() =>
            "Keeps swinging, keeps standing.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Uncommon;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.NatureBrown;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",       amount = "+20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Lifesteal",    amount = "+15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Bullet Speed", amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  35. GRAVEL - SHADOW ASSAULT  (Common)
    //  -25% player size, +10% movement speed, -20% damage
    // ------------------------------------------------------------------
    public class GravelShadowAssault : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.sizeMultiplier = 0.75f;   // -25% body size
            statModifiers.movementSpeed = 1.1f;     // +10% movement speed
            gun.damage = 0.8f;                      // -20% damage
        }

        protected override string GetTitle() => "Gravel - Shadow Assault";
        protected override string GetDescription() =>
            "Small, slippery, and gone before you take aim.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.EvilPurple;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Player Size",    amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Movement Speed", amount = "+10%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",         amount = "-20%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  36. JESSICA - SPARE MAGAZINES  (Common)
    //  +5 max ammo, -15% reload time, -15% damage
    // ------------------------------------------------------------------
    public class JessicaSpareMagazines : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            gun.ammo = 5;                           // +5 max ammo (additive)
            gun.reloadTime = 0.85f;                 // -15% reload time (shorter = better)
            gun.damage = 0.85f;                     // -15% damage
        }

        protected override string GetTitle() => "Jessica - Spare Magazines";
        protected override string GetDescription() =>
            "Nervous, so she packed extra. Then packed extra again.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.ColdBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Max Ammo",    amount = "+5", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = true,  stat = "Reload Time", amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Damage",      amount = "-15%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }

    // ------------------------------------------------------------------
    //  37. NIAN - TEMPERED STEEL  (Rare)
    //  +100% health, -25% movement speed, -25% attack speed
    // ------------------------------------------------------------------
    public class NianTemperedSteel : ArknightsCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats,
                                       CharacterStatModifiers statModifiers, Block block)
        {
            statModifiers.health = 2.0f;            // +100% max health
            statModifiers.movementSpeed = 0.75f;    // -25% movement speed
            gun.attackSpeed = 1f / 0.75f;           // -25% fire rate
        }

        protected override string GetTitle() => "Nian - Tempered Steel";
        protected override string GetDescription() =>
            "Forged, reforged, and in absolutely no hurry.";
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Rare;
        protected override CardThemeColor.CardThemeColorType GetTheme() =>
            CardThemeColor.CardThemeColorType.DefensiveBlue;

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true,  stat = "Health",         amount = "+100%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Movement Speed", amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Attack Speed",   amount = "-25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }
}
