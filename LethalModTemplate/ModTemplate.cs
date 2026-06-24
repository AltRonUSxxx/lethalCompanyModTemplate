using BepInEx;
using BepInEx.Logging;
using GameNetcodeStuff;
using HarmonyLib;
using LethalModTemplate.Patches;
using System;
using UnityEngine;

namespace LethalModTemplate
{
    [BepInPlugin(modGUID, modName, modVersion)]
    public class ModTemplate : BaseUnityPlugin
    {
        private const string modGUID = "altran.template";
        private const string modName = "Mod template";
        private const string modVersion = "1.0.0.0";

        private readonly Harmony harmony = new Harmony(modGUID);

        private static ModTemplate Instance;

        public static ManualLogSource mls;

        public static void log(string message)
        {
            mls.LogInfo($"[{modName}]{message}");
        }

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            mls = BepInEx.Logging.Logger.CreateLogSource(modGUID);

            log("Loaded");

            harmony.PatchAll(typeof(ModTemplate));
            harmony.PatchAll(typeof(FirstController));
        }

    }
}
