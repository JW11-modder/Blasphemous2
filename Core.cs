using HarmonyLib;
using Il2Cpp;
using Il2CppFMOD;
using Il2CppGame._3rd_party.Kinematic2D.Implementation.Scripts.Character_Abilities.Item_Usage;
using Il2CppGame.Components.Attack;
using Il2CppHutongGames.PlayMaker.Actions;
using Il2CppInterop.Runtime;
using Il2CppLightbug.Kinematic2D.Core;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppMono.CSharp;
using Il2CppSystem;
using Il2CppTGK.Audio;
using Il2CppTGK.Game.Components;
using Il2CppTGK.Game.Components.Abilities;
using Il2CppTGK.Game.Components.AlteredStates.Data;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Attack.Data;
using Il2CppTGK.Game.Components.Audio.Players;
using Il2CppTGK.Game.Components.Beads;
using Il2CppTGK.Game.Components.Guilt;
using Il2CppTGK.Game.Components.Health;
using Il2CppTGK.Game.Components.Interactables;
using Il2CppTGK.Game.Components.Inventory;
using Il2CppTGK.Game.Components.Loot;
using Il2CppTGK.Game.Components.Misc;
using Il2CppTGK.Game.Components.Player;
using Il2CppTGK.Game.Components.Projectiles.MotionTypes;
using Il2CppTGK.Game.Components.StatsSystem;
using Il2CppTGK.Game.Components.StatsSystem.Data;
using Il2CppTGK.Game.Loot;
using Il2CppTGK.Game.Managers;
using Il2CppTGK.Game.Managers.UISound;
using Il2CppTGK.Game.PopupMessages;
using Il2CppTGK.Game.Systems;
using Il2CppTGK.Game.WeaponMemory;
using Il2CppTGK.Inventory;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Playables;
using static Unity.Burst.Intrinsics.X86.Avx;



[assembly: MelonInfo(typeof(Blasphemous2Mod.Core), "Blasphemous2Mod", "1.0.11", "jw11-modder", null)]
[assembly: MelonGame("The Game Kitchen", "Blasphemous 2")]

namespace Blasphemous2Mod
{
    public class Core : MelonMod
    {
        public static MelonMod Instance { get; private set; }
        private static MelonPreferences_Category MultiplierFloatCategory;
        private static MelonPreferences_Category MultiplierIntCategory;
        private static MelonPreferences_Category ToggleCategory;

        private static MelonPreferences_Entry<bool> configNoPlayerDamage;
        private static MelonPreferences_Entry<bool> configInfiniteFervor;
        private static MelonPreferences_Entry<bool> configNoGuilt;
        private static MelonPreferences_Entry<bool> configInfiniteWSkill;
        private static MelonPreferences_Entry<bool> configInfiniteBile;
        private static MelonPreferences_Entry<bool> configInfiniteJump;
        private static MelonPreferences_Entry<bool> configInfiniteDash;
        private static MelonPreferences_Entry<bool> configInfiniteItems;
        private static MelonPreferences_Entry<bool> configFreeUnlock;
        private static MelonPreferences_Entry<bool> configFreezeTimer;
        //private static MelonPreferences_Entry<bool> configAlwaysWarp;
        //private static MelonPreferences_Entry<bool> configShowMap;

        private static MelonPreferences_Entry<float> configPlayerDDamageMultiplier;
        private static MelonPreferences_Entry<float> configPlayerRDamageMultiplier;
        private static MelonPreferences_Entry<float> configPlayerMovementMultiplier;
        private static MelonPreferences_Entry<float> configTearsMultiplier;
        private static MelonPreferences_Entry<float> configPlayerExperienceMultiplier;
        private static MelonPreferences_Entry<float> configParryWindowMultiplier;

        private static GuiltComponent playerGuilt;
        private static InventoryComponent playerInventory;
        private static StatsComponent playerStats;
        private static InteractorComponent playerInteractor;
        private static CharacterController2D playerController;


        private static MelonPreferences_Entry<KeyCode> configMenuToggle;

        private static MelonPreferences_Category ModConfCategory;
        private static List<MelonPreferences_Entry<KeyCode>> confHotKeys = [];
        private static MelonPreferences_Entry<bool> configUseHotkeys;
        private static List<MelonPreferences_Category> CustomCategoryList = [];

        public static bool showCheatsPopup = false;

        private static GUIStyle JModStyleT = new();
        private static GUIStyle JModStyleH = new();
        private static GUIStyle JModStyleP = new();
        private static GUIStyle JModStylePV = new();
        private static GUIStyle JModStyleB = new();

        private static Color JModColor = new(0.0f, 0.85f, 0.85f);

        private static Rect jModWindowRect;

        public void LogHandler(string log, LogType level)
        {
            switch (level)
            {
                case LogType.Log:
                    base.LoggerInstance.Msg(log);
                    return;
                case LogType.Warning:
                case LogType.Assert:
                    base.LoggerInstance.Warning(log);
                    return;
                case LogType.Exception:
                case LogType.Error:
                    base.LoggerInstance.Error(log);
                    return;
            }
        }
        public static void Log(object message)
            => Log(message, LogType.Log);

        public static void LogWarning(object message)
            => Log(message, LogType.Warning);

        public static void LogError(object message)
            => Log(message, LogType.Error);

        internal static void Log(object message, LogType logType)
        {
            string log = message?.ToString() ?? "";

            switch (logType)
            {
                case LogType.Log:
                case LogType.Assert:
                    Instance.LoggerInstance.Msg(log); break;

                case LogType.Warning:
                    Instance.LoggerInstance.Warning(log); break;

                case LogType.Error:
                case LogType.Exception:
                    Instance.LoggerInstance.Error(log); break;
            }
        }
        public override void OnInitializeMelon()
        {
            Instance = this;
            MultiplierFloatCategory = MelonPreferences.CreateCategory("FloatMultipliers");
            MultiplierIntCategory = MelonPreferences.CreateCategory("IntMultipliers");
            ToggleCategory = MelonPreferences.CreateCategory("Toggles");

            configNoPlayerDamage = ToggleCategory.CreateEntry<bool>("configNoPlayerDamage", false, "Disable damage to player");
            configInfiniteFervor = ToggleCategory.CreateEntry<bool>("configInfiniteFervor", false, "Fervor is always full");
            configNoGuilt = ToggleCategory.CreateEntry<bool>("configNoGuilt", false, "No guilt accumulation");
            configInfiniteWSkill = ToggleCategory.CreateEntry<bool>("configInfiniteWSkill", false, "Weapon skill charge is always full");
            configInfiniteBile = ToggleCategory.CreateEntry<bool>("configInfiniteBile", false, "Bile flasks are always full");
            configInfiniteJump = ToggleCategory.CreateEntry<bool>("configInfiniteJump", false, "Unlimited air jump");
            configInfiniteDash = ToggleCategory.CreateEntry<bool>("configInfiniteDash", false, "Unlimited dash");
            configFreeUnlock = ToggleCategory.CreateEntry<bool>("configFreeUnlock", false, "Free weapon memory unlock");
            //configFreezeTimer = ToggleCategory.CreateEntry<bool>("configFreezeTimer", false, "Freeze internal game timer (for Sentinel achievement)");
            //configInfiniteItems = ToggleCategory.CreateEntry<bool>("configInfiniteItems", false, "Items amount doesn't decrease");
            //configAlwaysWarp = ToggleCategory.CreateEntry<bool>("configAlwaysWarp", false, "Enable warp to any potential target");
            //configShowMap = ToggleCategory.CreateEntry<bool>("configShowMap", false, "Reveal area map on enter");

            configPlayerDDamageMultiplier = MultiplierFloatCategory.CreateEntry<float>("configPlayerDDamageMultiplier", 1f, "Dealt damage multiplier", validator: new ValueRange<float>(1f, 20f));
            configPlayerRDamageMultiplier = MultiplierFloatCategory.CreateEntry<float>("configPlayerRDamageMultiplier", 1f, "Received damage multiplier", validator: new ValueRange<float>(0f, 1f));
            configPlayerMovementMultiplier = MultiplierFloatCategory.CreateEntry<float>("configPlayerMovementMultiplier", 1f, "Player movement speed multiplier", validator: new ValueRange<float>(1f, 5f));
            configTearsMultiplier = MultiplierFloatCategory.CreateEntry<float>("configTearsMultiplier", 1f, "Tears gain multiplier", validator: new ValueRange<float>(1f, 20f));
            configPlayerExperienceMultiplier = MultiplierFloatCategory.CreateEntry<float>("configPlayerExperienceMultiplier", 1f, "Experience (orbs) gain multiplier", validator: new ValueRange<float>(1f, 20f));
            configParryWindowMultiplier = MultiplierFloatCategory.CreateEntry<float>("configParryWindowMultiplier", 1f, "Parry window multiplier", validator: new ValueRange<float>(1f, 5f));

            JModStyleH.alignment = TextAnchor.MiddleCenter;
            JModStyleH.fontSize = 20;
            JModStyleH.fontStyle = FontStyle.Bold;
            JModStyleH.normal.textColor = JModColor;

            JModStyleP.fontSize = 16;
            JModStyleP.normal.textColor = JModColor;

            JModStylePV.fontSize = 16;
            JModStylePV.fontStyle = FontStyle.Bold;
            JModStylePV.normal.textColor = JModColor;
            JModStylePV.alignment = TextAnchor.MiddleCenter;

            ModConfCategory = MelonPreferences.CreateCategory("JModConfiguration");
            configMenuToggle = ModConfCategory.CreateEntry("ToggleKey", KeyCode.F7, "Main Menu Toggle Key");

            configUseHotkeys = ModConfCategory.CreateEntry<bool>("configUseHotkeys", false, "Enable use of hotkeys to toggle options");
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey1", KeyCode.F1, "Disable damage to player"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey2", KeyCode.F2, "Fervor is always full"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey3", KeyCode.F3, "No guilt accumulation"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey4", KeyCode.F4, "Weapon skill charge is always full"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey5", KeyCode.F5, "Bile flasks are always full"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey6", KeyCode.F6, "Unlimited air jump"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey7", KeyCode.F8, "Unlimited dash"));
            confHotKeys.Add(ModConfCategory.CreateEntry("configHotKey8", KeyCode.F9, "Free weapon memory unlock"));

            CustomCategoryList.Clear();
            foreach (var category in MelonPreferences.Categories)
            {
                switch (category.Identifier)
                {
                    case "FloatMultipliers":
                        {
                            MultiplierFloatCategory = category;
                            Log("Float Multipliers loaded!");
                            break;
                        }
                    case "IntMultipliers":
                        {
                            MultiplierIntCategory = category;
                            Log("Int Multipliers loaded!");
                            break;
                        }
                    case "Toggles":
                        {
                            ToggleCategory = category;
                            Log("Toggles loaded!");
                            break;
                        }
                    case "JModConfiguration":
                        break;
                    default:
                        {
                            CustomCategoryList.Add(category);
                            Log("Custom category: " + category.DisplayName + " loaded!");
                            break;
                        }

                }
            }

            Log("Menu key: " + configMenuToggle.Value.ToString());

            Log("Blasphemous 2 Miracle's Grace Initialized.");
        }

        // Mouse cursor fix 

        [HarmonyPatch(typeof(MouseCursorVisibilityController), nameof(MouseCursorVisibilityController.Update))]
        class MouseCursorVisibilityControllerPatch1
        {
            static bool Prefix(ref MouseCursorVisibilityController __instance)
            {
                if (showCheatsPopup)
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.SetCursor(null, CursorMode.Auto);
                    return false;
                }
                else
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.SetCursor(__instance.hiddenTexture, CursorMode.ForceSoftware);
                }
                return true;
            }

        }

        // Player Init

        [HarmonyPatch(typeof(InitPlayerRefs), nameof(InitPlayerRefs.Awake))]
        class InitPlayerRefsPatch1
        {
            static void Postfix(ref InitPlayerRefs __instance)
            {
                playerGuilt = __instance.guilt;
                playerInteractor = __instance.interactor;
                playerInventory = __instance.inventory;
                playerStats = __instance.stats;
                playerController = playerInteractor?.characterController2D;
            }
        }

        // configNoPlayerDamage

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), [typeof(int)])]
        class ApplyDamagePatch1
        {
            static bool Prefix(ref HealthComponent __instance, ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerRDamageMultiplier.Value == 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)
                    damage = 0;
                else if (__instance.stats == playerStats && 0 < configPlayerRDamageMultiplier.Value && configPlayerRDamageMultiplier.Value < 1)
                    damage = Mathf.RoundToInt(damage * configPlayerRDamageMultiplier.Value);
                return true;
            }
        }

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), [typeof(AttackTypeID), typeof(int)])]
        class ApplyDamagePatch2
        {
            static bool Prefix(ref HealthComponent __instance,  ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerRDamageMultiplier.Value == 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)
                    damage = 0;
                else if (__instance.stats == playerStats && 0 < configPlayerRDamageMultiplier.Value && configPlayerRDamageMultiplier.Value < 1)
                    damage = Mathf.RoundToInt(damage * configPlayerRDamageMultiplier.Value);
                return true;
            }
        }

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), [typeof(AlteredStatusTypeID), typeof(int)])]
        class ApplyDamagePatch3
        {
            static bool Prefix(ref HealthComponent __instance, ref AlteredStatusTypeID attack, ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerRDamageMultiplier.Value == 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)
                    damage = 0;
                else if (__instance.stats == playerStats && 0 < configPlayerRDamageMultiplier.Value && configPlayerRDamageMultiplier.Value < 1)
                    damage = Mathf.RoundToInt(damage * configPlayerRDamageMultiplier.Value);
                return true;
            }
        }

        // configInfiniteFervor

        [HarmonyPatch(typeof(UIFervourBar), nameof(UIFervourBar.UpdateValues))]
        class UIFervourBarPatch1
        {
            static void Postfix(ref UIFervourBar __instance)
            {
                if (!configInfiniteFervor.Value)
                    return;
                playerStats.SetCurrentToMax(__instance.fervourStat);
            }
        }

        // configNoGuilt

        [HarmonyPatch(typeof(UIGuiltIconWidget), nameof(UIGuiltIconWidget.UpdateLevel))]
        class UIGuiltBarPatch1
        {
            static void Postfix(ref UIGuiltIconWidget __instance)
            {
                if (!configNoGuilt.Value)
                    return;
                playerStats.SetCurrentValue(__instance.guiltStat, 0);
            }
        }

        //configInfiniteWSkill

        [HarmonyPatch(typeof(RapierTrueSkillFiller), nameof(RapierTrueSkillFiller.OnUpdate))]
        class RapierTrueSkillPatch1
        {
            static void Postfix(ref RapierTrueSkillFiller __instance)
            {
                int TSMax = (int)__instance?.GetCurrentTSMaxValue();
                WeaponID weaponID = Il2CppTGK.Game.CoreCache.EquipmentManager?.GetCurrentWeapon();
                if (!configInfiniteWSkill.Value || weaponID.name != "Rapier")
                    return;
                __instance?.SetCurrentTrueSkill(TSMax);
            }
        }
        [HarmonyPatch(typeof(WhipCoreIgnitionModeFiller), nameof(WhipCoreIgnitionModeFiller.Update))]
        class WhipCoreIgnitionPatch1
        {
            static void Postfix(ref WhipCoreIgnitionModeFiller __instance)
            {
                WeaponID weaponID = Il2CppTGK.Game.CoreCache.EquipmentManager?.GetCurrentWeapon();
                if (!configInfiniteWSkill.Value || weaponID.name != "Whip")
                    return;
                __instance?.ForceFill();
            }
        }
        [HarmonyPatch(typeof(BladeBerserkModeFiller), nameof(BladeBerserkModeFiller.DoUltimateAttackConsumption))]
        class BloodPactPatch1
        {
            static bool Prefix(ref BladeBerserkModeFiller __instance, ref float consumptionPercentage)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                consumptionPercentage = 0;
                return true;
            }
        }
        [HarmonyPatch(typeof(BladeBerserkModeActivator), nameof(BladeBerserkModeActivator.OnAbilityEnabled))]
        class BloodPactActivatorPatch1
        {
            static bool Prefix(ref BladeBerserkModeActivator __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                __instance?.HpDrainPercentage = 0;
                return true;
            }
        }
        [HarmonyPatch(typeof(BladeBerserkModeFiller), nameof(BladeBerserkModeFiller.ConsumeBerserkModeOverTime))]
        class BloodPactPatch2
        {
            static bool Prefix(ref BladeBerserkModeFiller __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                int maxBM = __instance.stats.GetMaxValue(__instance.berserkModeStatID);
                if (__instance.stats.GetCurrentValue(__instance.berserkModeStatID) < maxBM)
                {
                    __instance.ForceFill();
                }
                __instance?.berserkModeConsumption = 0;
                return true;
            }
        }
        [HarmonyPatch(typeof(MeaCulpaBerserkModeActivator), nameof(MeaCulpaBerserkModeActivator.OnUpdate))]
        class MeaCulpaBerserkModeActivatorPatch1
        {
            static bool Prefix(ref MeaCulpaBerserkModeActivator __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                if (__instance.berserkModeTimeleft > 0)
                    __instance.berserkModeTimeleft = __instance.berserkModeDuration;
                return true;
            }
        }
        [HarmonyPatch(typeof(MeaCulpaSwordProjectileMotion), nameof(MeaCulpaSwordProjectileMotion.FixedUpdate))]
        class MeaCulpaSwordProjectileMotionPatch1
        {
            static bool Prefix(ref MeaCulpaSwordProjectileMotion __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                if (__instance.delayLeft > 0f)
                    __instance.delayLeft = 0f;
                return true;
            }
        }
        [HarmonyPatch(typeof(MeaCulpaPhantomTeleportAbility), nameof(MeaCulpaPhantomTeleportAbility.OnUpdate))]
        class MeaCulpaPhantomTeleportAbilityPatch1
        {
            static bool Prefix(ref MeaCulpaPhantomTeleportAbility __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                if (__instance.projectileSpawnerAttackCooldownLeft > 0f)
                    __instance.projectileSpawnerAttackCooldownLeft = 0.0001f;
                return true;
            }
        }
        [HarmonyPatch(typeof(MeaCulpaBerserkModeFiller), nameof(MeaCulpaBerserkModeFiller.Update))]
        class MeaCulpaBerserkModePatch1
        {
            static bool Prefix(ref MeaCulpaBerserkModeFiller __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return true;
                __instance?.dropPerSecond = 0;
                __instance?.cooldown = 0;
                __instance?.coolDownTimeleft = 0;
                __instance?.guiltPunishAmount = 0;
                int maxBM = __instance.statsComponent.GetMaxValue(__instance.berserkStat);
                if (__instance.statsComponent.GetCurrentValue(__instance.berserkStat) < maxBM)
                {
                    __instance.ForceFill();
                }
                return true;
            }
            static void Postfix(ref MeaCulpaBerserkModeFiller __instance)
            {
                if (!configInfiniteWSkill.Value)
                    return;
                int maxBM = __instance.statsComponent.GetMaxValue(__instance.berserkStat);
                if (__instance.statsComponent.GetCurrentValue(__instance.berserkStat) < maxBM)
                {
                    __instance.ForceFill();
                }
                __instance?.dropPerSecond = 0;
                __instance?.cooldown = 0;
                __instance?.coolDownTimeleft = 0;
                __instance?.guiltPunishAmount = 0;
            }
        }

        // configInfiniteBile

        [HarmonyPatch(typeof(FlaskConsumptionLogic), nameof(FlaskConsumptionLogic.ConsumeFlask))]
        class ConsumeFlaskPatch1
        {
            static void Postfix(ref FlaskConsumptionLogic __instance)
            {
                if (!configInfiniteBile.Value)
                    return;
                __instance.flaskUseAbility.RecoverLastFlask();
            }
        }

        // configInfiniteJump

        [HarmonyPatch(typeof(AirJump), nameof(AirJump.PerformJump), new System.Type[] { typeof(int) })]
        class PerformJumpPatch2
        {
            static void Postfix(ref AirJump __instance)
            {
                if (!configInfiniteJump.Value)
                    return;
                __instance.canJump = true;
            }
        }

        // configInfiniteDash

        [HarmonyPatch(typeof(AirDash), nameof(AirDash.ProcessDash))]
        class AirDashPatch1
        {
            static void Postfix(ref AirDash __instance)
            {
                if (!configInfiniteDash.Value)
                    return;
                if (__instance.stats == playerStats)
                    __instance.ResetAvailableDashes();
            }
        }

        [HarmonyPatch(typeof(Dash), nameof(Dash.OnFixedUpdate))]
        class DashPatch2
        {
            static void Postfix(ref Dash __instance)
            {
                if (!configInfiniteDash.Value)
                    return;
                if (playerController != null)
                    __instance.currentCoolDown = 0f;
            }
        }

        // configInfiniteItems

        [HarmonyPatch(typeof(InventoryComponent), nameof(InventoryComponent.RemoveStackItem))]
        class RemoveStackItemPatch1
        {
            static bool Prefix(ref InventoryComponent __instance, ref int stack)
            {
                if (!configInfiniteItems.Value)
                    return true;
                stack = 0;
                //Log("No items removed from inventory");
                return true;
            }
        }

        [HarmonyPatch(typeof(InventoryComponent), nameof(InventoryComponent.ConsumeItem))]
        class ConsumeItemPatch1
        {
            static bool Prefix(ref InventoryComponent __instance, ref ConsumableItemID itemID)
            {
                if (!configInfiniteItems.Value)
                    return true;
                
                //Log("Consumed item ID: " + itemID.caption);
                __instance.AddItemAsync(itemID);
                return true;
            }
        }

        // configFreeUnlock

        [HarmonyPatch(typeof(WeaponMemoryManager), nameof(WeaponMemoryManager.CanAffordWeaponMemory), new System.Type[] { typeof(WeaponMemoryID), typeof(bool) })]
        class WeaponMemoryManagerPatch1
        {
            static void Postfix(ref WeaponMemoryManager __instance, ref WeaponMemoryID id, ref bool __result)
            {
                if (!configFreeUnlock.Value)
                    return;
                __result = true;
            }
        }
        [HarmonyPatch(typeof(WeaponMemoryManager), nameof(WeaponMemoryManager.CanAffordWeaponMemory), new System.Type[] { typeof(int), typeof(bool) })]
        class WeaponMemoryManagerPatch2
        {
            static void Postfix(ref WeaponMemoryManager __instance, ref int id, ref bool __result)
            {
                if (!configFreeUnlock.Value)
                    return;
                __result = true;
            }
        }

        // configPlayerDamageMultiplier
        class OrigDamage
        {
            public Il2CppSystem.Collections.Generic.Dictionary<int, int> pDamage = new();
            public Il2CppSystem.Collections.Generic.Dictionary<int, int> eDamage = new();
        }

        [HarmonyPatch(typeof(AttackResolutionSystem), nameof(AttackResolutionSystem.BuildAttackInfo))]
        class AttackResolutionSystemPatch1
        {
            static bool Prefix(AttackHit attackHit, CharacterController2D owner, out OrigDamage __state)
            {
                __state = new();
                if (configPlayerDDamageMultiplier.Value <= 1)
                    return true;
                if (owner == playerController && attackHit.attackInfo.attackHits.Count > 0)
                    for (int i = 0; i < attackHit.attackInfo.attackHits.Count; i++)
                    {
                        if (attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources.Count > 0)
                            for (int j = 0; j < attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources.Count; j++)
                            {
                                __state.pDamage.Add(j, attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources[j].baseDamage);
                                PhysicalAttackSource pas;
                                pas = attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources[j];
                                pas.baseDamage = Mathf.RoundToInt(__state.pDamage[j] * configPlayerDDamageMultiplier.Value);
                                attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources[j] = pas;
                            }
                        if (attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources.Count > 0)
                            for (int j = 0; j < attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources.Count; j++)
                            {
                                __state.eDamage.Add(j, attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources[j].baseDamage);
                                ElementalAttackSource eas;
                                eas = attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources[j];
                                eas.baseDamage = Mathf.RoundToInt(__state.eDamage[j] * configPlayerDDamageMultiplier.Value);
                                attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources[j] = eas;
                            }
                    }
                return true;
            }
            static void Postfix(AttackHit attackHit, CharacterController2D owner, OrigDamage __state)
            {
                if (configPlayerDDamageMultiplier.Value <= 1)
                    return;
                if (owner == playerController && attackHit.attackInfo.attackHits.Count > 0)
                    for (int i = 0; i < attackHit.attackInfo.attackHits.Count; i++)
                    {
                        if (attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources.Count > 0)
                            for (int j = 0; j < attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources.Count; j++)
                            {
                                PhysicalAttackSource pas;
                                pas = attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources[j];
                                pas.baseDamage = __state.pDamage[j];
                                attackHit.attackInfo.attackHits[i].attackDamage.physicalAttackSources[j] = pas;
                            }
                        if (attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources.Count > 0)
                            for (int j = 0; j < attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources.Count; j++)
                            {
                                ElementalAttackSource eas;
                                eas = attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources[j];
                                eas.baseDamage = __state.eDamage[j];
                                attackHit.attackInfo.attackHits[i].attackDamage.elementalAttackSources[j] = eas;
                            }
                    }
            }
        }

        // configPlayerMovementMultiplier

        [HarmonyPatch(typeof(CharacterMotor<CharacterBody2DComponent, CharacterBody2DImpl, CharacterCollisions2D>), nameof(CharacterMotor<CharacterBody2DComponent, CharacterBody2DImpl, CharacterCollisions2D>.Move), new System.Type[] { typeof(Vector3), typeof(float), typeof(bool), typeof(bool) })]
        class CharacterMotorPatch4
        {
            static bool Prefix(ref Vector3 deltaPosition, float deltaTime, bool groundedMovement, bool updateData, ref CharacterMotor2D __instance)
            {
                if (configPlayerMovementMultiplier.Value <= 1)
                    return true;
                if (__instance == playerController?.characterMotor)
                    deltaPosition.x *= configPlayerMovementMultiplier.Value;
                return true;
            }
        }

        // configTearsMultiplier 
        // configPlayerExperienceMultiplier

        [HarmonyPatch(typeof(LootCreationComponent), nameof(LootCreationComponent.GiveReward))]
        class GiveRewardPatch1
        {
            static EnemyRewardData origRewardData;
            static bool Prefix(ref LootCreationComponent __instance)
            {
                origRewardData = new()
                {
                    orbsReward = __instance.rewardData.orbsReward,
                    orbsXpReward = __instance.rewardData.orbsXpReward,
                    familiarsExpReward = __instance.rewardData.familiarsExpReward,
                    tearsReward = __instance.rewardData.tearsReward
                };

                if (configPlayerExperienceMultiplier.Value > 1)
                {
                    __instance.rewardData?.orbsReward = Mathf.RoundToInt(__instance.rewardData.orbsReward * configPlayerExperienceMultiplier.Value);
                    __instance.rewardData?.orbsXpReward = Mathf.RoundToInt(__instance.rewardData.orbsXpReward * configPlayerExperienceMultiplier.Value);
                    __instance.rewardData?.familiarsExpReward = Mathf.RoundToInt(__instance.rewardData.familiarsExpReward * configPlayerExperienceMultiplier.Value);
                }
                if (configTearsMultiplier.Value > 1)
                    __instance.rewardData?.tearsReward = Mathf.RoundToInt(__instance.rewardData.tearsReward * configTearsMultiplier.Value);
                return true;
            }
            static void Postfix(ref LootCreationComponent __instance)
            {
                if (origRewardData != null)
                {
                    __instance.rewardData.orbsReward = origRewardData.orbsReward;
                    __instance.rewardData.orbsXpReward = origRewardData.orbsXpReward;
                    __instance.rewardData.familiarsExpReward = origRewardData.familiarsExpReward;
                    __instance.rewardData.tearsReward = origRewardData.tearsReward;
                }
            }
        }

        // configParryWindowMultiplier

        [HarmonyPatch(typeof(BladeParryAbility), nameof(BladeParryAbility.Awake))]
        class BladeParryAbilityPatch1
        {
            static void Postfix(ref BladeParryAbility __instance)
            {
                if (configParryWindowMultiplier.Value <= 1)
                    return;
                __instance.parryCounterTime *= configParryWindowMultiplier.Value;
                __instance.ParryDefaultWindow *= configParryWindowMultiplier.Value;
                __instance.perfectParryCounterTime *= configParryWindowMultiplier.Value;
                __instance.guardSlideWindowTime *= configParryWindowMultiplier.Value;
                __instance.guardSlideInvencibilityExtraTime *= configParryWindowMultiplier.Value;
                __instance.parryCounterInvencibilityExtraTime *= configParryWindowMultiplier.Value;
            }
        }
        [HarmonyPatch(typeof(RapierParryAbility), nameof(RapierParryAbility.Awake))]
        class RapierParryAbilityPatch1
        {
            static void Postfix(ref RapierParryAbility __instance)
            {
                if (configParryWindowMultiplier.Value <= 1)
                    return;
                __instance.parryCounterTime *= configParryWindowMultiplier.Value;
                __instance.ParryDefaultWindow *= configParryWindowMultiplier.Value;
                __instance.guardSlideWindowTime *= configParryWindowMultiplier.Value;
                __instance.guardSlideInvencibilityExtraTime *= configParryWindowMultiplier.Value;
                __instance.parryCounterInvencibilityExtraTime *= configParryWindowMultiplier.Value;
            }
        }

        // MAIN MOD CLASSES

        public override void OnUpdate()
        {

            if (UnityEngine.Event.current != null)
                if (UnityEngine.Event.current.type == EventType.KeyDown)
                {
                    if (UnityEngine.Event.current.keyCode == configMenuToggle.Value)
                        SwitchMenu(false);
                    if (UnityEngine.Event.current.keyCode == KeyCode.Escape && showCheatsPopup)
                        SwitchMenu(true);
                    if (configUseHotkeys.Value)
                        for (int i = 0; i < confHotKeys.Count; i++)
                            if (UnityEngine.Event.current.keyCode == confHotKeys[i].Value)
                                ToggleOption(i);
                }
        }

        public static void ToggleOption(int i)
        {
            switch (i)
            {
                case 0:
                    ToggleNotification(configNoPlayerDamage);
                    break;
                case 1:
                    ToggleNotification(configInfiniteFervor);
                    break;
                case 2:
                    ToggleNotification(configNoGuilt);
                    break;
                case 3:
                    ToggleNotification(configInfiniteWSkill);
                    break;
                case 4:
                    ToggleNotification(configInfiniteBile);
                    break;
                case 5:
                    ToggleNotification(configInfiniteJump);
                    break;
                case 6:
                    ToggleNotification(configInfiniteDash);
                    break;
                case 7:
                    ToggleNotification(configFreeUnlock);
                    break;

            }
        }

        public static void ToggleNotification(MelonPreferences_Entry<bool> toggle)
        {
            AudioManager audioManager = Il2CppTGK.Game.CoreCache.AudioManager;
            UISoundManager soundManager = Il2CppTGK.Game.CoreCache.UISoundManager;
            //UINavigationHelper uiHelper = Il2CppTGK.Game.CoreCache.UINavigationHelper;
            toggle.Value = !toggle.Value;
            string val = toggle.Value ? " On" : " Off";
            int aeId = toggle.Value ? 3 : 28;
            audioManager.currentWrapper?.PlayOneShot(soundManager.config.soundEvents[aeId].audioEvent.GetEventID());
            //uiHelper.ShowPopup("Option toggled", toggle.DisplayName + val);
        }

        public override void OnGUI()
        {
            ShowMenu();
        }

        public static void SwitchMenu(bool isEscape)
        {
            if (!showCheatsPopup && !isEscape)
                showCheatsPopup = !showCheatsPopup;
            else
            {
                MelonPreferences.Save();
                showCheatsPopup = !showCheatsPopup;
            }
        }

        public static void ShowMenu()
        {
            if (showCheatsPopup)
            {
                JModStyleT = GUI.skin.GetStyle("toggle");
                JModStyleT.fontSize = 16;
                JModStyleT.normal.textColor = new Color(0.6f, 0.6f, 0.6f);
                JModStyleT.onNormal.textColor = JModColor;

                JModStyleB = GUI.skin.GetStyle("box");
                JModStyleB.alignment = TextAnchor.UpperCenter;
                JModStyleB.fontSize = 24;
                JModStyleB.fontStyle = FontStyle.Bold;
                JModStyleB.normal.textColor = JModColor;

                jModWindowRect = new Rect(Screen.width / 2 - 425, Screen.height / 2 - 425, 850, 850);

                GUI.BeginGroup(jModWindowRect);
                for (int i = 0; i < 5; i++)
                    GUI.Box(new Rect(0, 0, 850, 850), "", JModStyleB);

                GUI.Box(new Rect(0, 0, 850, 850), "MOD OPTIONS", JModStyleB);

                var yAxis = 40;
                var xAxis = 20;
                GUI.Label(new Rect(xAxis, yAxis, 810, 20), "Toggle Mod Options", JModStyleH);
                yAxis += 35;
                ShowBoolMenu(ref xAxis, ref yAxis, ref ToggleCategory);
                yAxis += 10;
                GUI.Label(new Rect(xAxis, yAxis, 810, 20), "Multipliers", JModStyleH);
                yAxis += 45;
                ShowFloatMenu(ref xAxis, ref yAxis, ref MultiplierFloatCategory);
                ShowIntMenu(ref xAxis, ref yAxis, ref MultiplierIntCategory);
                yAxis += 15;

                if (GUI.Button(new Rect(325, 810, 200, 35), "Save settings and close"))
                {
                    SwitchMenu(false);
                }

                GUI.EndGroup();
            }
        }

        public static void ShowBoolMenu(ref int xAxis, ref int yAxis, ref MelonPreferences_Category cat)
        {
            int i = 0;
            foreach (MelonPreferences_Entry<bool> toggle in cat.Entries.Cast<MelonPreferences_Entry<bool>>())
            {
                string displayName = toggle.DisplayName;
                if (configUseHotkeys.Value)
                    displayName += " (" + confHotKeys[i].Value.ToString() + ")";
                toggle.Value = GUI.Toggle(new Rect(xAxis, yAxis, 800, 20), toggle.Value, displayName, JModStyleT);
                xAxis = 20;
                yAxis += 35;
                i++;
            }
        }

        public static void ShowFloatMenu(ref int xAxis, ref int yAxis, ref MelonPreferences_Category cat)
        {
            foreach (MelonPreferences_Entry<float> mult in cat.Entries.Cast<MelonPreferences_Entry<float>>())
            {
                string multLabel = mult.DisplayName;
                ValueRange<float> range;
                if (mult.Validator != null)
                    range = (ValueRange<float>)mult.Validator;
                else
                    range = new ValueRange<float>(1f, 20f);
                float step;
                if (range.MaxValue < 10)
                    step = 0.1f;
                else
                    step = 0.5f;
                multLabel += " (" + range.MinValue.ToString() + " - " + range.MaxValue.ToString() + ")";
                GUI.Label(new Rect(xAxis, yAxis, 680, 20), multLabel, JModStyleP);

                if (GUI.Button(new Rect(xAxis + 680, yAxis, 40, 20), " - "))
                {
                    if (mult.Value > range.MinValue)
                        mult.Value -= step;
                }
                GUI.Label(new Rect(xAxis + 730, yAxis, 40, 20), mult.Value.ToString("0.0"), JModStylePV);
                if (GUI.Button(new Rect(xAxis + 780, yAxis, 40, 20), " + "))
                {
                    if (mult.Value < range.MaxValue)
                        mult.Value += step;
                }

                yAxis += 35;
            }
        }
        public static void ShowIntMenu(ref int xAxis, ref int yAxis, ref MelonPreferences_Category cat)
        {
            foreach (MelonPreferences_Entry<int> mult in cat.Entries.Cast<MelonPreferences_Entry<int>>())
            {
                string multLabel = mult.DisplayName;
                ValueRange<int> range;
                if (mult.Validator != null)
                    range = (ValueRange<int>)mult.Validator;
                else
                    range = new ValueRange<int>(1, 20);
                multLabel += " (" + range.MinValue + " - " + range.MaxValue + ")";
                GUI.Label(new Rect(xAxis, yAxis, 680, 20), multLabel, JModStyleP);
                if (GUI.Button(new Rect(xAxis + 680, yAxis, 40, 20), " - "))
                {
                    if (mult.Value > range.MinValue)
                        mult.Value -= 1;
                }
                GUI.Label(new Rect(xAxis + 730, yAxis, 40, 20), mult.Value.ToString(), JModStylePV);
                if (GUI.Button(new Rect(xAxis + 780, yAxis, 40, 20), " + "))
                {
                    if (mult.Value < range.MaxValue)
                        mult.Value += 1;
                }
                yAxis += 35;
            }
        }
    }
}