using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BrutalAPI;
using UnityEngine;
using MonoMod.RuntimeDetour;

namespace sinnersSymphony
{
    public static class AttackSlotsErrorHook
    {
        public static void selectThisMove(Action<AttackListLayout, int, bool> orig, AttackListLayout self, int attackID, bool playSound)
        {
            if (self.CurrentAttackSelected >= self._attackSlots.Length)
            {
                Debug.Log("ITS FUCKED");
                return;
            }
            if (attackID >= self._attackSlots.Length)
            {
                Debug.Log("ITS FUCKED");
                return;
            }
            orig(self, attackID, playSound);
        }
        public static void Add()
        {
            IDetour HOOKAAA = (IDetour)new Hook((MethodBase)typeof(AttackListLayout).GetMethod("SelectAttack", ~BindingFlags.Default), typeof(AttackSlotsErrorHook).GetMethod("selectThisMove", ~BindingFlags.Default));
        }
    }
}
