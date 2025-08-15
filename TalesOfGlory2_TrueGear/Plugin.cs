using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using Bhaptics.Tact.Unity;
using HarmonyLib;
using HeathenEngineering.Tools;
using MyTrueGear;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using static UnityEngine.ParticleSystem.PlaybackState;

namespace TalesOfGlory2_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    private static TrueGearMod _TrueGear = null;

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }


    [HarmonyPostfix, HarmonyPatch(typeof(BangGrenadeScript), "Cook")]
    private static void BangGrenadeScript_Cook_Postfix(BangGrenadeScript __instance)
    {
        if (__instance.isRight)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("RightHandGrenadeCook");
            _TrueGear.Play("RightHandGrenadeCook");
        }
        else
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHandGrenadeCook");
            _TrueGear.Play("LeftHandGrenadeCook");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(BangGrenadeScript), "Throw")]
    private static void BangGrenadeScript_Throw_Prefix(BangGrenadeScript __instance)
    {
        if (!__instance.isPinIn && !__instance.isCoroutStarted)
        {
            if (__instance.inputControl)
            {
                if (__instance.isRight)
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("RightHandGrenadeThrow");
                    _TrueGear.Play("RightHandGrenadeThrow");
                }
                else
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("LeftHandGrenadeThrow");
                    _TrueGear.Play("LeftHandGrenadeThrow");
                }
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(SmokeGrenadeScript), "Cook")]
    private static void SmokeGrenadeScript_Cook_Postfix(SmokeGrenadeScript __instance)
    {
        if (__instance.isRight)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("RightHandGrenadeCook");
            _TrueGear.Play("RightHandGrenadeCook");
        }
        else
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHandGrenadeCook");
            _TrueGear.Play("LeftHandGrenadeCook");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(SmokeGrenadeScript), "Throw")]
    private static void SmokeGrenadeScript_Throw_Prefix(SmokeGrenadeScript __instance)
    {
        if (!__instance.isPinIn && !__instance.isCoroutStarted)
        {
            if (__instance.inputControl)
            {
                if (__instance.isRight)
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("RightHandGrenadeThrow");
                    _TrueGear.Play("RightHandGrenadeThrow");
                }
                else
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("LeftHandGrenadeThrow");
                    _TrueGear.Play("LeftHandGrenadeThrow");
                }
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(GrenadeScript), "Cook")]
    private static void GrenadeScript_Cook_Postfix(GrenadeScript __instance)
    {
        if (__instance.isRight)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("RightHandGrenadeCook");
            _TrueGear.Play("RightHandGrenadeCook");
        }
        else
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHandGrenadeCook");
            _TrueGear.Play("LeftHandGrenadeCook");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(GrenadeScript), "Throw")]
    private static void GrenadeScript_Throw_Prefix(GrenadeScript __instance)
    {
        if (!__instance.isPinIn && !__instance.isCoroutStarted)
        {
            if (__instance.inputControl)
            {
                if (__instance.isRight)
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("RightHandGrenadeThrow");
                    _TrueGear.Play("RightHandGrenadeThrow");
                }
                else
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("LeftHandGrenadeThrow");
                    _TrueGear.Play("LeftHandGrenadeThrow");
                }
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetLeftHandGrab")]
    private static void EquipmentController_SetLeftHandGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("LeftHandGrabItem");
        _TrueGear.Play("LeftHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetRightHandGrab")]
    private static void EquipmentController_SetRightHandGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("RightHandGrabItem");
        _TrueGear.Play("RightHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetLeftHandBodyGrab")]
    private static void EquipmentController_SetLeftHandBodyGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("LeftHandGrabItem");
        _TrueGear.Play("LeftHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetRightHandBodyGrab")]
    private static void EquipmentController_SetRightHandBodyGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("RightHandGrabItem");
        _TrueGear.Play("RightHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetLeftHandWorldGrab")]
    private static void EquipmentController_SetLeftHandWorldGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("LeftHandGrabItem");
        _TrueGear.Play("LeftHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetRightHandWorldGrab")]
    private static void EquipmentController_SetRightHandWorldGrab_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("RightHandGrabItem");
        _TrueGear.Play("RightHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetLeftHandClosed",new Type[] { typeof(Transform) })]
    private static void EquipmentController_SetLeftHandClosed_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("LeftHandGrabItem");
        _TrueGear.Play("LeftHandGrabItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EquipmentController), "SetRightHandClosed", new Type[] { typeof(Transform) })]
    private static void EquipmentController_SetRightHandClosed_Postfix(EquipmentController __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("RightHandGrabItem");
        _TrueGear.Play("RightHandGrabItem");
    }

    //[HarmonyPostfix, HarmonyPatch(typeof(GrenadeSlotScript), "OnTriggerStay")]
    //private static void GrenadeSlotScript_OnTriggerStay_Postfix(GrenadeSlotScript __instance, Collider other)
    //{
    //    if (other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist)
    //    {
    //        if (__instance.inputControl.RightController.gripPressed && __instance.nbGre > 0)
    //        {
    //            Logger.LogInfo("---------------------------------------------");
    //            switch (__instance.sType)
    //            {
    //                case GrenadeSlotType.Smoke:
    //                    Logger.LogInfo("RightShoulderSlotOutputItem");
    //                    break;
    //                case GrenadeSlotType.Claymore:
    //                    Logger.LogInfo("RightShoulderSlotOutputItem");
    //                    break;
    //                case GrenadeSlotType.Bang:
    //                    Logger.LogInfo("RightShoulderSlotOutputItem");
    //                    break;
    //                case GrenadeSlotType.Frag:
    //                    Logger.LogInfo("LeftShoulderSlotOutputItem");
    //                    break;
    //            }
    //        }
    //    }
    //    else if (other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && __instance.inputControl.LeftController.gripPressed && __instance.nbGre > 0)
    //    {
    //        switch (__instance.sType)
    //        {
    //            case GrenadeSlotType.Smoke:
    //                Logger.LogInfo("RightShoulderSlotOutputItem");
    //                break;
    //            case GrenadeSlotType.Claymore:
    //                Logger.LogInfo("RightShoulderSlotOutputItem");
    //                break;
    //            case GrenadeSlotType.Bang:
    //                Logger.LogInfo("RightShoulderSlotOutputItem");
    //                break;
    //            case GrenadeSlotType.Frag:
    //                Logger.LogInfo("LeftShoulderSlotOutputItem");
    //                break;
    //        }
    //    }
    //}

    [HarmonyPrefix, HarmonyPatch(typeof(HandGrabScript), "OnCollisionEnter")]
    private static void HandGrabScript_OnCollisionEnter_Prefix(HandGrabScript __instance, UnityEngine.Collision collision)
    {
        if (__instance.isR)
        {
            if (collision.collider.gameObject.layer == 12 || collision.collider.gameObject.layer == 14)
            {
                if (__instance.LastPunch < Time.time && __instance.inputControl.RightController.Velocity.magnitude > 2f && (__instance.inputControl.equipControl.isRightHandFist || __instance.inputControl.equipControl.isRightHandFull) && (!__instance.inputControl.equipControl.RightHandObj || (__instance.inputControl.equipControl.RightHandObj && !__instance.inputControl.equipControl.RightHandObj.CompareTag("Knife"))))
                {
                    Logger.LogInfo("---------------------------------------------");
                    Logger.LogInfo("RightHandGrabItem");
                    _TrueGear.Play("RightHandGrabItem");
                }
            }
        }
        else if (collision.collider.gameObject.layer == 12 || collision.collider.gameObject.layer == 14)
        {
            if (__instance.LastPunch < Time.time && __instance.inputControl.LeftController.Velocity.magnitude > 2f && (__instance.inputControl.equipControl.isLeftHandFist || __instance.inputControl.equipControl.isLeftHandFull) && (!__instance.inputControl.equipControl.LeftHandObj || (__instance.inputControl.equipControl.LeftHandObj && !__instance.inputControl.equipControl.LeftHandObj.CompareTag("Knife"))))
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("LeftHandGrabItem");
                _TrueGear.Play("LeftHandGrabItem");
            }
        }
    }

    [HarmonyTranspiler, HarmonyPatch(typeof(HandGrabScript), "OnCollisionStay")]
    public static IEnumerable<CodeInstruction> HandGrabScriptOnCollisionStayTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        var vibrateHitLeftMethod = typeof(ControllerInput).GetMethod("vibrateHitLeft");
        var vibrateHitRightMethod = typeof(ControllerInput).GetMethod("vibrateHitRight");

        var leftHandBlockMethod = typeof(Plugin).GetMethod("LeftHandGrabStay");
        var rightHandBlockMethod = typeof(Plugin).GetMethod("RightHandGrabStay");

        for (int i = 0; i < codes.Count; i++)
        {
            // 检查当前指令是否是调用PlayHapticFeedback的方法
            if (codes[i].opcode == OpCodes.Callvirt && codes[i].operand == vibrateHitLeftMethod)
            {
                // 插入你的方法调用
                codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, leftHandBlockMethod));
                i += 1; // 跳过我们刚刚插入的指令
            }
            else if (codes[i].opcode == OpCodes.Callvirt && codes[i].operand == vibrateHitRightMethod)
            {
                // 插入你的方法调用
                codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, rightHandBlockMethod));
                i += 1; // 跳过我们刚刚插入的指令
            }
        }
        return codes.AsEnumerable();
    }
    public static void LeftHandGrabStay()
    {
        Logger.LogInfo("--------------------------------------------------");
        Logger.LogInfo("LeftHandGrabItem");
        _TrueGear.Play("LeftHandGrabItem");
    }
    public static void RightHandGrabStay()
    {
        Logger.LogInfo("--------------------------------------------------");
        Logger.LogInfo("RightHandGrabItem");
        _TrueGear.Play("RightHandGrabItem");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(KnifeScript), "OnCollisionEnter")]
    private static void KnifeScript_OnCollisionEnter_Prefix(KnifeScript __instance, UnityEngine.Collision collision)
    {
        if (!__instance.isStabbing)
        {
            if (collision.collider.gameObject.layer == 12 || collision.collider.gameObject.layer == 14)
            {
                if (__instance.isThrown || (Vector3.Dot(collision.relativeVelocity.normalized * -1f, __instance.transform.forward) > 0.8f && Vector3.Dot((collision.collider.transform.position - collision.GetContact(0).point).normalized, __instance.transform.forward) > -0.1f && __instance.transform.GetComponent<Rigidbody>().velocity.magnitude > 0.1f && !__instance.isStabbing && __instance.LastHit < Time.time))
                {
                    if (!__instance.isThrown)
                    {
                        if (__instance.isRight)
                        {
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("RightHandKnifeCollision");
                            _TrueGear.Play("RightHandMeleeHit");
                        }
                        else
                        {
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandKnifeCollision");
                            _TrueGear.Play("LeftHandMeleeHit");
                        }
                    }
                }
                if (!__instance.isStabbing && __instance.transform.GetComponent<Rigidbody>().velocity.magnitude > 1f && __instance.LastHit < Time.time)
                {
                    if (__instance.isRight)
                    {
                        Logger.LogInfo("--------------------------------------------------");
                        Logger.LogInfo("RightHandKnifeCollision");
                        _TrueGear.Play("RightHandMeleeHit");
                        return;
                    }
                    Logger.LogInfo("--------------------------------------------------");
                    Logger.LogInfo("LeftHandKnifeCollision");
                    _TrueGear.Play("LeftHandMeleeHit");
                }
            }
        }
    }


    [HarmonyPrefix, HarmonyPatch(typeof(KnifeScript), "Update")]
    private static void KnifeScript_Update_Prefix(KnifeScript __instance)
    {
        if (__instance.isStabbing)
        {
            if (__instance.j != null && __instance.isHeld)
            {
                if (__instance.transform.InverseTransformPoint(__instance.j.connectedBody.transform.TransformPoint(__instance.j.connectedAnchor)).z > __instance.GetComponent<BoxCollider>().size.z / 2f + __instance.GetComponent<BoxCollider>().center.z)
                {
                    if (__instance.isRight)
                    {
                        Logger.LogInfo("--------------------------------------------------");
                        Logger.LogInfo("RightHandKnifeUpdate");
                    }
                    else
                    {
                        Logger.LogInfo("--------------------------------------------------");
                        Logger.LogInfo("LeftHandKnifeUpdate");
                    }
                }
            }
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(MeleeWepScript), "OnCollisionEnter")]
    private static void MeleeWepScript_OnCollisionEnter_Prefix(MeleeWepScript __instance, UnityEngine.Collision collision)
    {
        if (collision.collider.gameObject.layer == 12 || collision.collider.gameObject.layer == 14)
        {
            if (__instance.transform.GetComponent<Rigidbody>().velocity.magnitude > 0.1f && __instance.LastHit < Time.time)
            {
                if (__instance.transform.GetComponent<Rigidbody>().velocity.magnitude > 2.5f)
                {
                    if (__instance.isRight)
                    {
                        Logger.LogInfo("--------------------------------------------------");
                        Logger.LogInfo("RightHandMeleeWeaponCollision");
                        _TrueGear.Play("RightHandMeleeHit");
                    }
                    else
                    {
                        Logger.LogInfo("--------------------------------------------------");
                        Logger.LogInfo("LeftHandMeleeWeaponCollision");
                        _TrueGear.Play("LeftHandMeleeHit");
                    }
                }
            }
        }
    }

    [HarmonyTranspiler, HarmonyPatch(typeof(WeaponGrabScript), "OnTriggerStay")]
    public static IEnumerable<CodeInstruction> WeaponGrabScriptOnTriggerStayTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        var vibrateHitLeftMethod = typeof(ControllerInput).GetMethod("vibrateHitLeft");
        var vibrateHitRightMethod = typeof(ControllerInput).GetMethod("vibrateHitRight");

        var leftHandBlockMethod = typeof(Plugin).GetMethod("LeftHandWeaponGrabStay");
        var rightHandBlockMethod = typeof(Plugin).GetMethod("RightHandWeaponGrabStay");

        for (int i = 0; i < codes.Count; i++)
        {
            // 检查当前指令是否是调用PlayHapticFeedback的方法
            if (codes[i].opcode == OpCodes.Callvirt && codes[i].operand == vibrateHitLeftMethod)
            {
                // 插入你的方法调用
                codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, leftHandBlockMethod));
                i += 1; // 跳过我们刚刚插入的指令
            }
            else if (codes[i].opcode == OpCodes.Callvirt && codes[i].operand == vibrateHitRightMethod)
            {
                // 插入你的方法调用
                codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, rightHandBlockMethod));
                i += 1; // 跳过我们刚刚插入的指令
            }
        }
        return codes.AsEnumerable();
    }
    public static void LeftHandWeaponGrabStay()
    {
        Logger.LogInfo("--------------------------------------------------");
        Logger.LogInfo("LeftHandWeaponGrabStay");
    }
    public static void RightHandWeaponGrabStay()
    {
        Logger.LogInfo("--------------------------------------------------");
        Logger.LogInfo("RightHandWeaponGrabStay");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(WeaponScript), "FireRound")]
    private static void WeaponScript_FireRound_Prefix(WeaponScript __instance)
    {
        if (__instance.LastBulletTime < Time.time)
        {
            if (__instance.AmmoLeft > 0 && __instance.isCocked)
            {
                if (__instance.isDualHanded)
                {
                    switch (__instance.Audio_Type)
                    {
                        case ObjectPool.ObjectType.ShotGun:
                        case ObjectPool.ObjectType.Sniper:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandShotgunShoot");
                            Logger.LogInfo("RightHandShotgunShoot");
                            _TrueGear.Play("LeftHandShotgunShoot");
                            _TrueGear.Play("RightHandShotgunShoot");
                            break;
                        case ObjectPool.ObjectType.Rifle:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandRifleShoot");
                            Logger.LogInfo("RightHandRifleShoot");
                            _TrueGear.Play("LeftHandRifleShoot");
                            _TrueGear.Play("RightHandRifleShoot");
                            break;
                        case ObjectPool.ObjectType.Smg:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandSMGShoot");
                            Logger.LogInfo("RightHandSMGShoot");
                            _TrueGear.Play("LeftHandSMGShoot");
                            _TrueGear.Play("RightHandSMGShoot");
                            break;
                        default:
                        case ObjectPool.ObjectType.Pistol:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandPistolShoot");
                            Logger.LogInfo("RightHandPistolShoot");
                            _TrueGear.Play("LeftHandPistolShoot");
                            _TrueGear.Play("RightHandPistolShoot");
                            break;
                    }
                }
                else if (__instance.isRight)
                {
                    switch (__instance.Audio_Type)
                    {
                        case ObjectPool.ObjectType.ShotGun:
                        case ObjectPool.ObjectType.Sniper:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("RightHandShotgunShoot");
                            _TrueGear.Play("RightHandShotgunShoot");
                            break;
                        case ObjectPool.ObjectType.Rifle:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("RightHandRifleShoot");
                            _TrueGear.Play("RightHandRifleShoot");
                            break;
                        case ObjectPool.ObjectType.Smg:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("RightHandSMGShoot");
                            _TrueGear.Play("RightHandSMGShoot");
                            break;
                        default:
                        case ObjectPool.ObjectType.Pistol:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("RightHandPistolShoot");
                            _TrueGear.Play("RightHandPistolShoot");
                            break;
                    }
                }
                else if (!__instance.isRight)
                {
                    switch (__instance.Audio_Type)
                    {
                        case ObjectPool.ObjectType.ShotGun:
                        case ObjectPool.ObjectType.Sniper:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandShotgunShoot");
                            _TrueGear.Play("LeftHandShotgunShoot");
                            break;
                        case ObjectPool.ObjectType.Rifle:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandRifleShoot");
                            _TrueGear.Play("LeftHandRifleShoot");
                            break;
                        case ObjectPool.ObjectType.Smg:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandSMGShoot");
                            _TrueGear.Play("LeftHandSMGShoot");
                            break;
                        default:
                        case ObjectPool.ObjectType.Pistol:
                            Logger.LogInfo("--------------------------------------------------");
                            Logger.LogInfo("LeftHandPistolShoot");
                            _TrueGear.Play("LeftHandPistolShoot");
                            break;
                    }
                }
                Logger.LogInfo(__instance.Audio_Type);
            }
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(WeaponSlotScript), "OnTriggerStay")]
    private static void WeaponScript_OnTriggerStay_Prefix(WeaponSlotScript __instance, Collider other)
    {
        if (__instance.isWeaponInslot && other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist && ((!__instance.isGrabLatch && __instance.inputControl.RightController.gripPressed) || (__instance.isGrabLatch && __instance.inputControl.RightController.gripPressed && !__instance.inputControl.RightController.wasGripPressed)) && __instance.Weapon.gameObject.activeInHierarchy)
        {
            Logger.LogInfo("--------------------------------------------------");
            Logger.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
            if (__instance.name.Contains("Main"))
            {
                Logger.LogInfo("BellySlotOutputItem");
                _TrueGear.Play("BellySlotOutputItem");
            }
            else if(__instance.name.Contains("Sec"))
            {
                Logger.LogInfo("RightHipSlotOutputItem");
                _TrueGear.Play("RightHipSlotOutputItem");
            }
        }
        if (__instance.isWeaponInslot && other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && ((!__instance.isGrabLatch && __instance.inputControl.LeftController.gripPressed) || (__instance.isGrabLatch && __instance.inputControl.LeftController.gripPressed && !__instance.inputControl.LeftController.wasGripPressed)) && __instance.Weapon.gameObject.activeInHierarchy)
        {
            Logger.LogInfo("--------------------------------------------------");
            Logger.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
            if (__instance.name.Contains("Main"))
            {
                Logger.LogInfo("BellySlotOutputItem");
                _TrueGear.Play("BellySlotOutputItem");
            }
            else if (__instance.name.Contains("Sec"))
            {
                Logger.LogInfo("RightHipSlotOutputItem");
                _TrueGear.Play("RightHipSlotOutputItem");
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(WeaponScript), "SetUnHeld")]
    private static void WeaponScript_SetUnHeld_Postfix(WeaponScript __instance)
    {
        Logger.LogInfo("--------------------------------------------------");
        if (__instance.OrigSlot.GetComponent<WeaponSlotScript>().name.Contains("Main"))
        {
            Logger.LogInfo("BellySlotInputItem");
            _TrueGear.Play("BellySlotInputItem");
        }
        else if (__instance.OrigSlot.GetComponent<WeaponSlotScript>().name.Contains("Sec"))
        {
            Logger.LogInfo("RightHipSlotInputItem");
            _TrueGear.Play("RightHipSlotInputItem");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(WeaponScript), "SetPartialUnHeld")]
    private static void WeaponScript_SetPartialUnHeld_Postfix(WeaponScript __instance)
    {
        Logger.LogInfo("--------------------------------------------------");
        if (__instance.OrigSlot.GetComponent<WeaponSlotScript>().name.Contains("Main"))
        {
            Logger.LogInfo("BellySlotInputItem");
            _TrueGear.Play("BellySlotInputItem");
        }
        else if (__instance.OrigSlot.GetComponent<WeaponSlotScript>().name.Contains("Sec"))
        {
            Logger.LogInfo("RightHipSlotInputItem");
            _TrueGear.Play("RightHipSlotInputItem");
        }
    }

    //[HarmonyPrefix, HarmonyPatch(typeof(WepReGrab), "OnTriggerStay")]
    //private static void WepReGrab_OnTriggerStay_Prefix(WepReGrab __instance, Collider other)
    //{
    //    if (__instance.wp && __instance.wp.isPartialHeld)
    //    {
    //        if (other.CompareTag("HandRight") && !__instance.wp.inputControl.equipControl.GripLatchR && __instance.wp.inputControl.equipControl.isRightHandFree && !__instance.wp.inputControl.equipControl.isRightHandFist && ((!__instance.wp.inputControl.config.isGrabLatch && __instance.wp.inputControl.RightController.gripPressed) || (__instance.wp.inputControl.config.isGrabLatch && __instance.wp.inputControl.RightController.gripPressed && !__instance.wp.inputControl.RightController.wasGripPressed)))
    //        {
    //            Logger.LogInfo("--------------------------------------------------");
    //            Logger.LogInfo("RightHandWepReGrab");
    //        }
    //        if (other.CompareTag("HandLeft") && !__instance.wp.inputControl.equipControl.GripLatchL && __instance.wp.inputControl.equipControl.isLeftHandFree && !__instance.wp.inputControl.equipControl.isLeftHandFist && ((!__instance.wp.inputControl.config.isGrabLatch && __instance.wp.inputControl.LeftController.gripPressed) || (__instance.wp.inputControl.config.isGrabLatch && __instance.wp.inputControl.LeftController.gripPressed && !__instance.wp.inputControl.LeftController.wasGripPressed)))
    //        {
    //            Logger.LogInfo("--------------------------------------------------");
    //            Logger.LogInfo("LeftHandWepReGrab");
    //        }
    //    }
    //}

    [HarmonyPostfix, HarmonyPatch(typeof(ControllerInput), "vibrateHitRight")]
    private static void ControllerInput_vibrateHitRight_Postfix(ControllerInput __instance, float St, float dur)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("RightHandShake");
        _TrueGear.Play("RightHandShake");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(ControllerInput), "vibrateHitLeft")]
    private static void ControllerInput_vibrateHitLeft_Postfix(ControllerInput __instance, float St, float dur)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("LeftHandShake");
        _TrueGear.Play("LeftHandShake");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(FirstAidSlotScript), "OnTriggerStay")]
    private static void FirstAidSlotScript_OnTriggerStay_Prefix(FirstAidSlotScript __instance, Collider other)
    {
        if (other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist)
        {
            if (__instance.inputControl.RightController.gripPressed)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("LeftHipSlotOutputItem");
                _TrueGear.Play("LeftHipSlotOutputItem");
            }
        }
        else if (other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && __instance.inputControl.LeftController.gripPressed)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHipSlotOutputItem");
            _TrueGear.Play("LeftHipSlotOutputItem");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(GrenadeSlotScript), "OnTriggerStay")]
    private static void GrenadeSlotScript_OnTriggerStay_Prefix(GrenadeSlotScript __instance, Collider other)
    {
        if (other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist)
        {
            if (__instance.inputControl.RightController.gripPressed && __instance.nbGre > 0)
            {
                Logger.LogInfo("---------------------------------------------");
                switch (__instance.sType)
                {
                    case GrenadeSlotType.Smoke:
                        Logger.LogInfo("RightShoulderSlotOutputItem");
                        _TrueGear.Play("RightShoulderSlotOutputItem");
                        break;
                    case GrenadeSlotType.Claymore:
                        Logger.LogInfo("RightShoulderSlotOutputItem");
                        _TrueGear.Play("RightShoulderSlotOutputItem");
                        break;
                    case GrenadeSlotType.Bang:
                        Logger.LogInfo("RightShoulderSlotOutputItem");
                        _TrueGear.Play("RightShoulderSlotOutputItem");
                        break;
                    case GrenadeSlotType.Frag:
                        Logger.LogInfo("LeftShoulderSlotOutputItem");
                        _TrueGear.Play("LeftShoulderSlotOutputItem");
                        break;
                }
            }
        }
        else if (other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && __instance.inputControl.LeftController.gripPressed && __instance.nbGre > 0)
        {
            Logger.LogInfo("---------------------------------------------");
            switch (__instance.sType)
            {
                case GrenadeSlotType.Smoke:
                    Logger.LogInfo("RightShoulderSlotOutputItem");
                    _TrueGear.Play("RightShoulderSlotOutputItem");
                    break;
                case GrenadeSlotType.Claymore:
                    Logger.LogInfo("RightShoulderSlotOutputItem");
                    _TrueGear.Play("RightShoulderSlotOutputItem");
                    break;
                case GrenadeSlotType.Bang:
                    Logger.LogInfo("RightShoulderSlotOutputItem");
                    _TrueGear.Play("RightShoulderSlotOutputItem");
                    break;
                case GrenadeSlotType.Frag:
                    Logger.LogInfo("LeftShoulderSlotOutputItem");
                    _TrueGear.Play("LeftShoulderSlotOutputItem");
                    break;
            }
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(KnifeSlotScript), "OnTriggerStay")]
    private static void KnifeScript_OnTriggerStay_Prefix(KnifeSlotScript __instance, Collider other)
    {
        if (other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist)
        {
            if (__instance.inputControl.RightController.gripPressed)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("RightShoulderSlotOutputItem");
                _TrueGear.Play("RightShoulderSlotOutputItem");
            }
        }
        else if (other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && __instance.inputControl.LeftController.gripPressed)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("RightShoulderSlotOutputItem");
            _TrueGear.Play("RightShoulderSlotOutputItem");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(MagazineSlotScript), "OnTriggerStay")]
    private static void MagazineSlotScript_OnTriggerStay_Prefix(MagazineSlotScript __instance, Collider other)
    {
        if (other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && !__instance.inputControl.equipControl.isRightHandFist)
        {
            if (__instance.inputControl.RightController.gripPressed)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("LeftHipSlotOutputItem");
                _TrueGear.Play("LeftHipSlotOutputItem");
            }
        }
        else if (other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && !__instance.inputControl.equipControl.isLeftHandFist && __instance.inputControl.LeftController.gripPressed)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHipSlotOutputItem");
            _TrueGear.Play("LeftHipSlotOutputItem");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(TabletSlotScript), "OnTriggerStay")]
    private static void TabletSlotScript_OnTriggerStay_Prefix(TabletSlotScript __instance, Collider other)
    {
        if (__instance.isWeaponInslot && other.CompareTag("HandRight") && !__instance.inputControl.equipControl.GripLatchR && __instance.inputControl.equipControl.isRightHandFree && __instance.inputControl.RightController.gripPressed)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("RightHandGrabItem");
            Logger.LogInfo("HipBackSlotOutputItem");
            _TrueGear.Play("RightHandGrabItem");
            _TrueGear.Play("HipBackSlotOutputItem");
        }
        if (__instance.isWeaponInslot && other.CompareTag("HandLeft") && !__instance.inputControl.equipControl.GripLatchL && __instance.inputControl.equipControl.isLeftHandFree && __instance.inputControl.LeftController.gripPressed)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("LeftHandGrabItem");
            Logger.LogInfo("HipBackSlotOutputItem");
            _TrueGear.Play("LeftHandGrabItem");
            _TrueGear.Play("HipBackSlotOutputItem");
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(TabletScript), "SetUnHeld")]
    private static void TabletScript_SetUnHeld_Prefix(TabletScript __instance)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("HipBackSlotInputItem");
        _TrueGear.Play("HipBackSlotInputItem");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(KickImpact), "OnCollisionEnter")]
    private static void KickImpact_OnCollisionEnter_Prefix(KickImpact __instance, UnityEngine.Collision collision)
    {
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("KickImpact");
        if (collision.collider.gameObject.layer == 12 || collision.collider.gameObject.layer == 14)
        {
            if (__instance.lastHit < Time.time)
            {
                Logger.LogInfo("1");
                _TrueGear.Play("KickImpact");
            }
        }
        else if (collision.collider.gameObject.layer == 0 && collision.collider.CompareTag("Door") && __instance.lastHit < Time.time)
        {
            Logger.LogInfo("2");
            _TrueGear.Play("KickImpact");
        }
    }

    private static int playerHealth = 400;

    [HarmonyPrefix, HarmonyPatch(typeof(NpcAi), "Update")]
    private static void NpcAi_Update_Prefix(NpcAi __instance)
    {
        if (__instance.isPlayer)
        {
            if (__instance.Health <= 0 && playerHealth > 0)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("PlayerDeath");
                _TrueGear.Play("PlayerDeath");
                playerHealth = __instance.Health;
                return;
            }
            if (__instance.Health < playerHealth)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("DefaultDamage");
                _TrueGear.Play("DefaultDamage");
            }
            if (__instance.Health > playerHealth + 10)
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("Healing");
                _TrueGear.Play("Healing");
            }
            playerHealth = __instance.Health;
            //Logger.LogInfo(__instance.Health);
        }
    }

    private static bool isPlayerJump = false;

    [HarmonyPostfix, HarmonyPatch(typeof(VRCharController), "LateUpdate")]
    private static void VRCharController_LateUpdate_Postfix(VRCharController __instance)
    {
        if(!isPlayerJump && __instance.isJumping)
        {
            Logger.LogInfo("---------------------------------------------");
            Logger.LogInfo("Jump");
            _TrueGear.Play("Jump");
        }
        isPlayerJump = __instance.isJumping;
    }

}
