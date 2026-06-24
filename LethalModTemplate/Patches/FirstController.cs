using GameNetcodeStuff;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace LethalModTemplate.Patches
{
    [HarmonyPatch(typeof(Terminal), "Update")]
    internal class FirstController
    {
        
    }
}
