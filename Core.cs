using HarmonyLib;
using Il2Cpp;
using Il2CppGame._3rd_party.Kinematic2D.Implementation.Scripts.Character_Abilities.Item_Usage;
using Il2CppGame.Components.Attack;
using Il2CppLightbug.Kinematic2D.Core;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppTGK.Game.Components;
using Il2CppTGK.Game.Components.Abilities;
using Il2CppTGK.Game.Components.AlteredStates.Data;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Attack.Data;
using Il2CppTGK.Game.Components.Guilt;
using Il2CppTGK.Game.Components.Health;
using Il2CppTGK.Game.Components.Interactables;
using Il2CppTGK.Game.Components.Inventory;
using Il2CppTGK.Game.Components.Loot;
using Il2CppTGK.Game.Components.Misc;
using Il2CppTGK.Game.Components.Player;
using Il2CppTGK.Game.Components.StatsSystem;
using Il2CppTGK.Game.Components.StatsSystem.Data;
using Il2CppTGK.Game.Managers;
using Il2CppTGK.Game.WeaponMemory;
using Il2CppTGK.Inventory;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;



[assembly: MelonInfo(typeof(Blasphemous2Mod.Core), "Blasphemous2Mod", "1.0.6", "jw11-modder", null)]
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
        private static MelonPreferences_Entry<bool> configInfiniteWSkill;
        private static MelonPreferences_Entry<bool> configInfiniteBile;
        private static MelonPreferences_Entry<bool> configInfiniteJump;
        private static MelonPreferences_Entry<bool> configInfiniteDash;
        private static MelonPreferences_Entry<bool> configInfiniteItems;
        private static MelonPreferences_Entry<bool> configFreeUnlock;
        //private static MelonPreferences_Entry<bool> configAlwaysWarp;
        //private static MelonPreferences_Entry<bool> configShowMap;

        private static MelonPreferences_Entry<float> configPlayerDamageMultiplier;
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
        private static List<MelonPreferences_Category> CustomCategoryList = new List<MelonPreferences_Category>();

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
            configInfiniteWSkill = ToggleCategory.CreateEntry<bool>("configInfiniteWSkill", false, "Weapon skill charge is always full");
            configInfiniteBile = ToggleCategory.CreateEntry<bool>("configInfiniteBile", false, "Bile flasks are always full");
            configInfiniteJump = ToggleCategory.CreateEntry<bool>("configInfiniteJump", false, "Unlimited air jump");
            configInfiniteDash = ToggleCategory.CreateEntry<bool>("configInfiniteDash", false, "Unlimited dash");
            configFreeUnlock = ToggleCategory.CreateEntry<bool>("configFreeUnlock", false, "Free weapon memory unlock");
            //configInfiniteItems = ToggleCategory.CreateEntry<bool>("configInfiniteItems", false, "Items amount doesn't decrease");
            //configAlwaysWarp = ToggleCategory.CreateEntry<bool>("configAlwaysWarp", false, "Enable warp to any potential target");
            //configShowMap = ToggleCategory.CreateEntry<bool>("configShowMap", false, "Reveal area map on enter");

            configPlayerDamageMultiplier = MultiplierFloatCategory.CreateEntry<float>("configPlayerDamageMultiplier", 1f, "Player damage multiplier", validator: new ValueRange<float>(1f, 20f));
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
        // configPlayerDamageMultiplier

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), new Type[] { typeof(int) })]
        class ApplyDamagePatch1
        {
            static bool Prefix(ref HealthComponent __instance, ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerDamageMultiplier.Value <= 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)

                    damage = 0;

                if (__instance.stats != playerStats && configPlayerDamageMultiplier.Value > 1)

                    damage = Mathf.RoundToInt(damage * configPlayerDamageMultiplier.Value);

                return true;
            }
        }

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), new Type[] { typeof(AttackTypeID), typeof(int) })]
        class ApplyDamagePatch2
        {
            static bool Prefix(ref HealthComponent __instance, ref AttackTypeID attack, ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerDamageMultiplier.Value <= 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)

                    damage = 0;

                if (__instance.stats != playerStats && configPlayerDamageMultiplier.Value > 1)

                    damage = Mathf.RoundToInt(damage * configPlayerDamageMultiplier.Value);

                return true;
            }
        }

        [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.ApplyDamage), new Type[] { typeof(AlteredStatusTypeID), typeof(int) })]
        class ApplyDamagePatch3
        {
            static bool Prefix(ref HealthComponent __instance, ref AlteredStatusTypeID attack, ref int damage)
            {
                if (!configNoPlayerDamage.Value && configPlayerDamageMultiplier.Value <= 1)
                    return true;
                if (__instance.stats == playerStats && configNoPlayerDamage.Value)

                    damage = 0;

                if (__instance.stats != playerStats && configPlayerDamageMultiplier.Value > 1)

                    damage = Mathf.RoundToInt(damage * configPlayerDamageMultiplier.Value);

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

        [HarmonyPatch(typeof(AirJump), nameof(AirJump.PerformJump), new Type[] { typeof(int) })]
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

        [HarmonyPatch(typeof(WeaponMemoryManager), nameof(WeaponMemoryManager.CanAffordWeaponMemory), new Type[] { typeof(WeaponMemoryID), typeof(bool) })]
        class WeaponMemoryManagerPatch1
        {
            static void Postfix(ref WeaponMemoryManager __instance, ref WeaponMemoryID id, ref bool __result)
            {
                if (!configFreeUnlock.Value)
                    return;
                __result = true;
            }
        }
        [HarmonyPatch(typeof(WeaponMemoryManager), nameof(WeaponMemoryManager.CanAffordWeaponMemory), new Type[] { typeof(int), typeof(bool) })]
        class WeaponMemoryManagerPatch2
        {
            static void Postfix(ref WeaponMemoryManager __instance, ref int id, ref bool __result)
            {
                if (!configFreeUnlock.Value)
                    return;
                __result = true;
            }
        }

        // configPlayerMovementMultiplier

        [HarmonyPatch(typeof(CharacterMotor<CharacterBody2DComponent, CharacterBody2DImpl, CharacterCollisions2D>), nameof(CharacterMotor<CharacterBody2DComponent, CharacterBody2DImpl, CharacterCollisions2D>.Move), new Type[] { typeof(Vector3), typeof(float), typeof(bool), typeof(bool) })]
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
            static bool Prefix(ref LootCreationComponent __instance)
            {
                if (configTearsMultiplier.Value <= 1 && configPlayerExperienceMultiplier.Value <= 1)
                    return true;
                if (configPlayerExperienceMultiplier.Value > 1)
                {
                    __instance.rewardData?.orbsReward = Mathf.RoundToInt(__instance.orbsReward * configPlayerExperienceMultiplier.Value);
                    __instance.rewardData?.orbsXpReward = Mathf.RoundToInt(__instance.orbsXpReward * configPlayerExperienceMultiplier.Value);
                    __instance.rewardData?.familiarsExpReward = Mathf.RoundToInt(__instance.familiarExpReward * configPlayerExperienceMultiplier.Value);
                }
                if (configTearsMultiplier.Value > 1)
                    __instance.rewardData?.tearsReward = Mathf.RoundToInt(__instance.tearsReward * configTearsMultiplier.Value);
                return true;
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

            if (Event.current != null)
                if ((Event.current.keyCode == (configMenuToggle.Value)) && (Event.current.type == EventType.KeyDown))
                    SwitchMenu();
        }

        public override void OnGUI()
        {
            ShowMenu();
        }

        public static void SwitchMenu()
        {
            if (!showCheatsPopup)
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
                    SwitchMenu();
                }

                GUI.EndGroup();
            }
        }

        public static void ShowBoolMenu(ref int xAxis, ref int yAxis, ref MelonPreferences_Category cat)
        {
            foreach (MelonPreferences_Entry<bool> toggle in cat.Entries)
            {
                toggle.Value = GUI.Toggle(new Rect(xAxis, yAxis, 800, 20), toggle.Value, toggle.DisplayName, JModStyleT);
                xAxis = 20;
                yAxis += 35;
            }
        }

        public static void ShowFloatMenu(ref int xAxis, ref int yAxis, ref MelonPreferences_Category cat)
        {
            foreach (MelonPreferences_Entry<float> mult in cat.Entries)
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
            foreach (MelonPreferences_Entry<int> mult in cat.Entries)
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