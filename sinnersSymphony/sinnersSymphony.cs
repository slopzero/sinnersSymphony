using System;
using System.IO;
using System.Xml;
using System.Reflection;
using System.Collections.Generic;
using BepInEx;
using System.Linq;
using BrutalAPI;
using UnityEngine;
using MonoMod.RuntimeDetour;
using BepInEx.Bootstrap;
using Utility.SerializableCollection;
using static SpecialBackgroundsDataBaseSO;
using Tools;
using Album;
using FMODUnity;

namespace sinnersSymphony
{

    
    [BepInDependency("Bones404.BrutalAPI", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("Bones404.Album", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("ArtistZero.sinnersSymphony", "Sinner's Symphony", "1.10.4")]

    public class sinnersSymphony : BaseUnityPlugin
    {
        public int DianHeal;
        public int DianHeal1;
        public int DianHeal2;
        public int DianHeal3;
        public static ManaColorSO Oil;
        public static ManaColorSO bball;
        public static AssetBundle assetBundle;
        public static AssetBundle assetBundle2;
        public static AssetBundle assetBundle3;
        public RuntimeAnimatorController characterAnimator;
        public static StatusEffectInfoSO Infection = ScriptableObject.CreateInstance<StatusEffectInfoSO>();
        public static StatusEffectInfoSO Bless = ScriptableObject.CreateInstance<StatusEffectInfoSO>();
        public static IntentInfoBasic InfectionIntent = new IntentInfoBasic();
        public static IntentInfoBasic BlessIntent = new IntentInfoBasic();
        public static IntentInfoBasic DevourIntent = new IntentInfoBasic();
        public static IntentInfoBasic StunIntent = new IntentInfoBasic();
        public static IntentInfoBasic MaxIntent = new IntentInfoBasic();
        public static bool AddItems = true;
        public static bool AddFools = true;
        public static bool AddEnemies = true;
        public static bool AddSnatcher = false;

        private static void AddInfectionStatusEffect(Action<CombatManager> orig, CombatManager self)
        {
            orig(self);
            sinnersSymphony.Infection.name = "Infection";
            sinnersSymphony.Infection.icon = ResourceLoader.LoadSprite("InfectionIcon.png", 32, null);
            sinnersSymphony.Infection._statusName = "Infection";
            sinnersSymphony.Infection.statusEffectType = (StatusEffectType)82364;
            sinnersSymphony.Infection._description = "Any damage received will be increased by 1 for each Infection, this applies to both direct and indirect damage.\nInfection increases by 1 at the start of each turn. All infection is lost upon receiving damage.";
            sinnersSymphony.Infection._applied_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Ruptured]._applied_SE_Event;
            sinnersSymphony.Infection._removed_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Ruptured].RemovedSoundEvent;
            sinnersSymphony.Infection._updated_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Ruptured]._updated_SE_Event;
            sinnersSymphony.Infection._special01_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Scars].AppliedSoundEvent;
            sinnersSymphony.Infection._special02_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Scars].AppliedSoundEvent;
            StatusEffectInfoSO x;
            self._stats.statusEffectDataBase.TryGetValue((StatusEffectType)82364, out x);
            bool flag = x == null;
            if (flag)
            {
                self._stats.statusEffectDataBase.Add((StatusEffectType)82364, sinnersSymphony.Infection);
            }
        }

        private static void AddBlessStatusEffect(Action<CombatManager> orig, CombatManager self)
        {
            orig(self);
            sinnersSymphony.Bless.name = "Bless";
            sinnersSymphony.Bless.icon = ResourceLoader.LoadSprite("BlessIcon.png", 32, null);
            sinnersSymphony.Bless._statusName = "Bless";
            sinnersSymphony.Bless.statusEffectType = (StatusEffectType)71953;
            sinnersSymphony.Bless._description = "At the start of each turn, heal this party member 2 health. \nBless is lost upon taking damage.";
            sinnersSymphony.Bless._applied_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.DivineProtection]._applied_SE_Event;
            sinnersSymphony.Bless._removed_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.DivineProtection].RemovedSoundEvent;
            sinnersSymphony.Bless._updated_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.DivineProtection]._updated_SE_Event;
            sinnersSymphony.Bless._special01_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Ruptured].AppliedSoundEvent;
            sinnersSymphony.Bless._special02_SE_Event = self._stats.statusEffectDataBase[StatusEffectType.Ruptured].AppliedSoundEvent;
            StatusEffectInfoSO x;
            self._stats.statusEffectDataBase.TryGetValue((StatusEffectType)71953, out x);
            bool flag = x == null;
            if (flag)
            {
                self._stats.statusEffectDataBase.Add((StatusEffectType)71953, sinnersSymphony.Bless);
            }
        }

        private static void addInfectionIntent(Action<IntentHandlerSO> orig, IntentHandlerSO self)
        {
            orig(self);
            sinnersSymphony.InfectionIntent._type = (IntentType)82364;
            sinnersSymphony.InfectionIntent._sprite = ResourceLoader.LoadSprite("InfectionIcon.png", 32, null);
            sinnersSymphony.InfectionIntent._color = Color.white;
            sinnersSymphony.InfectionIntent._sound = self._intentDB[IntentType.Field_Constricted]._sound;
            sinnersSymphony.InfectionIntent._sound = self._intentDB[IntentType.Status_Ruptured]._sound;
            IntentInfo intentInfo;
            self._intentDB.TryGetValue((IntentType)82364, out intentInfo);
            bool flag = intentInfo == null;
            if (flag)
            {
                self._intentDB.Add((IntentType)82364, sinnersSymphony.InfectionIntent);
            }
        }

        private static void addBlessIntent(Action<IntentHandlerSO> orig, IntentHandlerSO self)
        {
            orig(self);
            sinnersSymphony.BlessIntent._type = (IntentType)71953;
            sinnersSymphony.BlessIntent._sprite = ResourceLoader.LoadSprite("BlessIcon.png", 32, null);
            sinnersSymphony.BlessIntent._color = Color.white;
            sinnersSymphony.BlessIntent._sound = self._intentDB[IntentType.Field_Constricted]._sound;
            sinnersSymphony.BlessIntent._sound = self._intentDB[IntentType.Status_Ruptured]._sound;
            IntentInfo intentInfo;
            self._intentDB.TryGetValue((IntentType)71953, out intentInfo);
            bool flag = intentInfo == null;
            if (flag)
            {
                self._intentDB.Add((IntentType)71953, sinnersSymphony.BlessIntent);
            }
        }

        private static void addDevourIntent(Action<IntentHandlerSO> orig, IntentHandlerSO self)
        {
            orig(self);
            sinnersSymphony.DevourIntent._type = (IntentType)33034;
            sinnersSymphony.DevourIntent._sprite = ResourceLoader.LoadSprite("DevourIntent.png", 32, null);
            sinnersSymphony.DevourIntent._color = Color.white;
            sinnersSymphony.DevourIntent._sound = self._intentDB[IntentType.Field_Constricted]._sound;
            sinnersSymphony.DevourIntent._sound = self._intentDB[IntentType.Status_Ruptured]._sound;
            IntentInfo intentInfo;
            self._intentDB.TryGetValue((IntentType)33034, out intentInfo);
            bool flag = intentInfo == null;
            if (flag)
            {
                self._intentDB.Add((IntentType)33034, sinnersSymphony.DevourIntent);
            }
        }

        private static void addStunIntent(Action<IntentHandlerSO> orig, IntentHandlerSO self)
        {
            orig(self);
            sinnersSymphony.StunIntent._type = (IntentType)570434;
            sinnersSymphony.StunIntent._sprite = ResourceLoader.LoadSprite("StunnedIntent.png", 32, null);
            sinnersSymphony.StunIntent._color = Color.white;
            sinnersSymphony.StunIntent._sound = self._intentDB[IntentType.Field_Constricted]._sound;
            sinnersSymphony.StunIntent._sound = self._intentDB[IntentType.Status_Ruptured]._sound;
            IntentInfo intentInfo;
            self._intentDB.TryGetValue((IntentType)570434, out intentInfo);
            bool flag = intentInfo == null;
            if (flag)
            {
                self._intentDB.Add((IntentType)570434, sinnersSymphony.StunIntent);
            }
        }

        private static void addMaxIntent(Action<IntentHandlerSO> orig, IntentHandlerSO self)
        {
            orig(self);
            sinnersSymphony.MaxIntent._type = (IntentType)36748727;
            sinnersSymphony.MaxIntent._sprite = ResourceLoader.LoadSprite("MaxHealthUpIntent.png", 32, null);
            sinnersSymphony.MaxIntent._color = Color.white;
            sinnersSymphony.MaxIntent._sound = self._intentDB[IntentType.Field_Constricted]._sound;
            sinnersSymphony.MaxIntent._sound = self._intentDB[IntentType.Status_Ruptured]._sound;
            IntentInfo intentInfo;
            self._intentDB.TryGetValue((IntentType)36748727, out intentInfo);
            bool flag = intentInfo == null;
            if (flag)
            {
                self._intentDB.Add((IntentType)36748727, sinnersSymphony.MaxIntent);
            }
        }

        public static void GenerateCombatEnvironment(Action<CombatManager, string, string> orig, CombatManager self, string environmentName, string specialEnvironment)
        {
            CombatEnvironmentHandler component = (CombatEnvironmentHandler)null;
           
            if (specialEnvironment == "SaturnEnvo")
            {
                component = sinnersSymphony.assetBundle.LoadAsset<GameObject>("Assets/Saturn/SaturnArena.prefab").GetComponent<CombatEnvironmentHandler>();
                self._combatEnvHandler = UnityEngine.Object.Instantiate<CombatEnvironmentHandler>(component);
            }
            else if (specialEnvironment == "BillionEnvo")
            {
                component = sinnersSymphony.assetBundle.LoadAsset<GameObject>("Assets/Billion/BillionArena.prefab").GetComponent<CombatEnvironmentHandler>();
                self._combatEnvHandler = UnityEngine.Object.Instantiate<CombatEnvironmentHandler>(component);
            }
            else if (specialEnvironment == "SergeantEnvo")
            {
                component = sinnersSymphony.assetBundle.LoadAsset<GameObject>("Assets/Sergeant/SergeantArena.prefab").GetComponent<CombatEnvironmentHandler>();
                self._combatEnvHandler = UnityEngine.Object.Instantiate<CombatEnvironmentHandler>(component);
            }
            else
            {
                orig(self, environmentName, specialEnvironment);
            }
        }

        public static void CreateSoundBankFile(string resourceName, bool onlyIfNotExist = false)
        {
            CreateResourceFile(resourceName, Application.dataPath + "/StreamingAssets", resourceName + ".bank", onlyIfNotExist);
            //call this like, CreateSoundBankFile("FunnyGuyHitNoise");
        }

        public static void CreateResourceFile(string resourceName, string path, string outputName, bool onlyIfNotExist = false)
        {
            byte[] resource = new byte[0] { };
            try
            {
                resource = ResourceLoader.ResourceBinary(resourceName);
            }
            catch (Exception ex)
            {

            }
            if (resource.Length > 0 && !(onlyIfNotExist && File.Exists(path + "/" + outputName)))
            {
                File.WriteAllBytes(path + "/" + outputName, resource);
            }
        }

        public void Awake()
        {
            
            #region Config
            if (!Directory.Exists(Paths.BepInExRootPath + "/plugins/SinnersConfig/"))
            {
                Directory.CreateDirectory(Paths.BepInExRootPath + "/plugins/SinnersConfig/");
            }

            if (!File.Exists(Paths.BepInExRootPath + "/plugins/SinnersConfig/SinnersSymphony.config"))
            {
                StreamWriter streamWriter = File.CreateText(Paths.BepInExRootPath + "/plugins/SinnersConfig/SinnersSymphony.config");
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml("<config BossUnlocks='true' EnableEnemies='true' EnableFools='true' EnableSnatcher='false'> </config>");
                xmlDocument.Save(streamWriter);
                streamWriter.Close();
            }

            if (File.Exists(Paths.BepInExRootPath + "/plugins/SinnersConfig/SinnersSymphony.config"))
            {
                FileStream fileStream = File.Open(Paths.BepInExRootPath + "/plugins/SinnersConfig/SinnersSymphony.config", FileMode.Open);
                XmlDocument xmlDocument2 = new XmlDocument();
                xmlDocument2.Load(fileStream);
                try
                {
                    AddItems = bool.Parse(xmlDocument2.GetElementsByTagName("config")[0].Attributes["BossUnlocks"].Value);
                }
                catch
                {
                    Debug.LogError("SINNERS SYMPHONY CONFIG ERROR | Delete your config for this mod so it can generate an up to date one!!!");
                }
                try
                {
                    AddEnemies = bool.Parse(xmlDocument2.GetElementsByTagName("config")[0].Attributes["EnableEnemies"].Value);
                }
                catch
                {
                    Debug.LogError("SINNERS SYMPHONY CONFIG ERROR | Delete your config for this mod so it can generate an up to date one!!!");
                }
                try
                {
                    AddFools = bool.Parse(xmlDocument2.GetElementsByTagName("config")[0].Attributes["EnableFools"].Value);
                }
                catch
                {
                    Debug.LogError("SINNERS SYMPHONY CONFIG ERROR | Delete your config for this mod so it can generate an up to date one!!!");
                }
                try
                {
                    AddSnatcher = bool.Parse(xmlDocument2.GetElementsByTagName("config")[0].Attributes["EnableSnatcher"].Value);
                }
                catch
                {
                    Debug.LogError("SINNERS SYMPHONY CONFIG ERROR | Delete your config for this mod so it can generate an up to date one!!!");
                }
                fileStream.Close();
            }
            #endregion
            if (AddItems)
            {
                FoolBossUnlockSystem.Setup();
            }
            AttackSlotsErrorHook.Add();
            foreach (var plugin in Chainloader.PluginInfos)
            {
                var metadata = plugin.Value.Metadata;
                if (metadata.GUID == "Bones404.Album")
                {

                    break;
                }
            }
            sinnersSymphony.assetBundle = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("animmungod"));
            sinnersSymphony.assetBundle2 = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("sinnersgibs"));
            sinnersSymphony.assetBundle3 = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("digibundle"));
            IDetour MainOnStartIDetour = (IDetour)new Hook((MethodBase)typeof(OverworldManagerBG).GetMethod("Awake", ~BindingFlags.Default), typeof(sinnersSymphony).GetMethod("OWAwake", ~BindingFlags.Default));
            new ModDescription("ArtistZero.sinnersSymphony", "A mod adding 17 assholes and a sweet ride. Credits to Marmo for help with Testing and Code");
            UnityEngine.Debug.Log("ModDesc Added");
            UnityEngine.Debug.Log("Voids Awoken");
            CreateSoundBankFile("SinnersSymphonySounds");
            CreateSoundBankFile("SinnersSymphonySounds.strings");
            FMODUnity.RuntimeManager.LoadBank("SinnersSymphonySounds", true);
            FMODUnity.RuntimeManager.LoadBank("SinnersSymphonySounds.strings", true);
            if (AddFools)
            {
                Add();
            }
            IDetour detourS = (IDetour)new Hook((MethodBase)(typeof(CombatManager).GetMethod("GenerateCombatEnvironment", ~BindingFlags.Default)), typeof(sinnersSymphony).GetMethod("GenerateCombatEnvironment", ~BindingFlags.Default));
            IDetour detour = new Hook(typeof(CombatManager).GetMethod("InitializeCombat", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("AddInfectionStatusEffect", (BindingFlags)(-1)));
            IDetour detour2 = new Hook(typeof(IntentHandlerSO).GetMethod("Initialize", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("addInfectionIntent", (BindingFlags)(-1)));
            IDetour detour4 = new Hook(typeof(CombatManager).GetMethod("InitializeCombat", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("AddBlessStatusEffect", (BindingFlags)(-1)));
            IDetour detour5 = new Hook(typeof(IntentHandlerSO).GetMethod("Initialize", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("addBlessIntent", (BindingFlags)(-1)));
            IDetour detour3 = new Hook(typeof(IntentHandlerSO).GetMethod("Initialize", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("addDevourIntent", (BindingFlags)(-1)));
            IDetour detour6 = new Hook(typeof(IntentHandlerSO).GetMethod("Initialize", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("addStunIntent", (BindingFlags)(-1)));
            IDetour detour7 = new Hook(typeof(IntentHandlerSO).GetMethod("Initialize", (BindingFlags)(-1)), typeof(sinnersSymphony).GetMethod("addMaxIntent", (BindingFlags)(-1)));
            if (AddFools)
            {
                PastAndFuture.Add();
                Chambara.Add();
                Flesh.Add();
                Simon.Add();
            }
            if (AddEnemies)
            {
                Mauler.Add();
                Mauler.create();
                Saturn.Add();
                Offspring.Add();
                SaturnEncounter.Add();
            }
            if (AddItems)
            {
                SinnersItems.Add();
            }
            if (AddEnemies)
            {
                Mungod.Add();
                MungodEncounter.Add();
                Scrundreigon.Add();
                LostChild.Add();
                ScrundreigonEncounter.Add();
                VoyagerOfWar.Add();
                VoyagerEncounter.Add();
            }
            if (AddFools)
            {
                LoadedAssetsHandler.LoadedCharacters["Chambara_CH"].characterAnimator = sinnersSymphony.assetBundle3.LoadAsset<RuntimeAnimatorController>("Assets/Prototype/Mods/AnimationBaseData/BigAnimController.overrideController");

            }
            if (AddEnemies)
            {
                Harbinger.Add();
                HowlingAvian.Add();
                Drummer.Add();
                Scuttlerunt.Add();
                HarbingerEncounters.Add();
                HowlingAvianEncounters.Add();
                DrummerEncounters.Add();
                ScuttleruntEncounters.Add();
                Lurchin.Add();
                FesteringFaction.Add();
                Lion.Add();
                Billion.Add();
                Pulser.Add();
                Gordo.Add();
                Goliath.Add();
                Sergeant.Add();
                LurchinEncounters.Add();
                FactionEncounters.Add();
                BillionEncounter.Add();
                PulserEncounters.Add();
                GordoEncounters.Add();
                GoliathEncounters.Add();
                SergeantEncounter.Add();
            }

            if (AddFools)
            {
                LoadedAssetsHandler.LoadedCharacters["Grumbo_CH"].dxSound = "";
            }
            Logger.LogInfo("sinnersSymphony loaded successfully!");
            Debug.Log("Hi there.");
            Debug.Log("If you're accustomed to sinners by now, you'll be pleasantly surprised to find I've left some extra debug logs here.");
            Debug.Log("If it hadn't already been made pretty clear, this is intended to be the final sinners update.");
            Debug.Log("Like REAL final, not fake final like the bounce update was.");
            Debug.Log("But hey, this is a pretty good update.");
            Debug.Log("Did you see the new Far Shore Boss yet? It has MUSIC!");
            Debug.Log("Isn't that cool? I didn't make the music, that credit goes to my friend Meddie.");
            Debug.Log("While I'm giving credits, I should probably commend Salt, Tair and Marmo for all putting up with my bullshit.");
            Debug.Log("They all have awesome mods out, if you haven't played them by now for some reason, go do that, they're arguably better than what you're about to play.");
            Debug.Log("Anyways, if you're reading this expecting some special info, you're out of luck.");
            Debug.Log("I guess I'll let you know now all the best unlocks are on Bounce.");
            Debug.Log("But if you know me at all, that's not a surpirse.");
            Debug.Log("Anyways, I might come back to sinners way far down the ways when custom areas and all that are about.");
            Debug.Log("In case I forget to delete these come then, I'm writing these just as 1.10.0 is coming out.");
            Debug.Log("So like Mid September 2023");
            Debug.Log("Wrapping things up...");
            Debug.Log("Thanks for playing Sinners Symphony.");
            Debug.Log("I've got a cool BO related project in the works atm so you can look forward to that.");
            Debug.Log("Or maybe if you're lucky, you don't have to look forward to it and its already out.");
            Debug.Log("If that's the case, you should check here: www.youtube.com/channel/UCsS4UoHgGt0UN3NZjWoHjeQ");
            Debug.Log("Well I think that about covers it.");
            Debug.Log("Enjoy the Mod.");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&####/##%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@(***************************(%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%****************************************%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@(******************,,,,,,,***********************&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*********,,,,,,,,,,,,,,******,,,,,*********************#@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%****,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,*************************/%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@(**********,,,,,,,,,.,,..,,,,,,,,,,,,,,,,,,*********************((@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("&&&&&&&&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@/*****************,,,,,,,..........,.,,,,,,,,,*********************/(#@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("&%&&&@@@@@@@@@@@@@&&&&%%&&&&@&@&&%&@@@@@@@@@***************************,,,,,.,....,.,,,,,,,,,,,,******************((&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("########################################&@**********************************,****,,,,,,,,,,,,,,,*******************(((@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("%###########%%%%%%%%%%&&@@@@@@@@@@@@&&&&&********************************,******************,***********************/((@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("######%##%%%%%%&@@@@@@@@@@@@@@@@@@@@@@@@,,,,******************************,******************************************(((@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("#########%%%%%@@@@@@@@@@@@@@@@@@@@@@@@@**,,,,....,,*****************,,,,,,*************************************/*(((((((#@@@@@@@@&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("##########%%%%%&@@@@@@@@@@@@@@@@@@@@@@#***,,,...........,,**********,,,**************************************/((((((((((#&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("#############%%%%%@@@@@@@@@@@@@@@@@@@@***,,,,,,,,.............,,,,********************************************/(((((((((##@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@##############%%%%%&@@@@@@@@@@@@@@@@**,,,,,,,,,,,..................,,,,,,***********************************/(((((((((##@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("%&@@@@######(########%%%%&@@@@@@@@@@@%****,,,,,,,,,,,,........................,,,,,****************************(((((((((##@@@@@@@@@@@@@&@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@%%@@@@%#####(#(###########&@@@@@@%(((/**,,,,,,...,..................................,,********************/((/((((((#%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("&&&&@&&&&%&@@@@%#######((##(((#####%@@#((((((/**,,,,,...................................,,,,,,,,,,,,**********/((((((((##%&####@&&@&@@@@@@@@@@@@%@@@@@@@@@@@@@@@");
            Debug.Log("@@%%%&%%%%%%%%%%@@@@&(##(##(((((((((####((#((((((((/***,,....................,,,,,,,,,,,,,,,,,,,,,,,,,,,************((((#&@@@&%%#####@&@@@@@@@@@@@@@@@@@@@@@@@@@"); 
            Debug.Log("@@@@@@@%%&@%%%%%%%%%#%@@@@%(#(((((((((((((((((((((((((((((****,.............,.,,,,,,,,,,****,**********************((((#%@@@@@@@@@&%%#####%@&@@&@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@&%%%&%%%%%%%%%##&@@@&((((((/****/(///(((((((((((((((((/***,,,,,,,,,,,,,,,,,,,,,,*********************((((##%@@@@@@@@@@@@@@@&%%#####%@&@@@&@@@@@@@@@@"); 
            Debug.Log("@@@@@@@@@@@@@@@@@@@#%%&%%%%%%%%%###@@@@&*(((*(/*****(***((((((((((((((((((((*****,,,,,,,***********************(((((##%@@@@@@@@@@@@@@@@@@@@%%%#######@%@@@%@@@@@"); 
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@%##&%%%%%%%%%%########/*(/*/(/***//(((((((((#####(((((((((((((/**********************(((((##&@@@@@@@@@@@@@@@@@@@@@@@@%%%########@@&@@@&"); 
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@###&%#%%%%######(######/*((((((***/((((((((##########((((((((((((((((((((((((((((#%%@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%##%##%##@@&@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@###%############((###(##(*((((((((((((((#((((#######################%#%%%%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%%#%#####%%%@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%##(########################(((((((##((((####################%%%%%&@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%%%%%%#######%%%");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%#####(#(###########################(#########(#################%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%######%######%#");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%%#######((((########################%###%%###########################%#########################%##########%##%");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%#######((###(#(##################%%%%%%%%%%%&@@@@&&%###%%######%%%%%#########################%%%%%##%#%#");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%%%%%########################%%#%%%%%%%%%%%@@@@@@@%%%%%@@@@@@@@@@@@@%%#######%%%%%%%#%%%%%%%######%@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%%%%%%%%%%%%%%%%%%%%%%%%%%@@@&%%%%&@@&@@@@@@@@@@@@@@@@@@@@&&%%%%%&&@@@@@@@@@@@@@@@@@@@@@@@&&%%%");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&&@&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%%&@@@@&@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&%%%%%%%%%&@@@@@@@&@@@@@&&@@@@@@&&&@@");
            Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            if(AddItems == false)
            {
                Debug.Log("Wow. You disabled items? Like all those unlocks? Dude there's like OVER 50. Come ON man.");
            }
            if (AddEnemies == false)
            {
                Debug.Log("Disabled all those enemies? Was it a skill issue? Was the little funny urchin too hard for you? Loser. Piss baby. That's you.");
            }
            if (AddFools == false)
            {
                Debug.Log("You're trolling right? You disabled FOOLS? You know what mod this is right? Dude check your ego at the door.");
            }
            if (AddItems == false && AddEnemies == false && AddFools == false)
            {
                Debug.Log("You disabled EVERYTHING? WHY DO YOU EVEN HAVE THE MOD? WHAT ARE YOU DOING?");
            }
            if (AddSnatcher == true)
            {
                Debug.Log("The snatcher is loose.");
            }

        }

        public static void findVsDatabase()
        {
            Debug.Log("siracha");
            foreach (VSAnimationsDataBaseSO THEDATABASE in UnityEngine.Resources.FindObjectsOfTypeAll<VSAnimationsDataBaseSO>())
            {
                Debug.Log("found one!");
                Debug.Log(THEDATABASE.name);
                Debug.Log("vs datas");
                foreach (BossType type in THEDATABASE._vsData.Keys)
                {
                    Debug.Log(type);
                    Debug.Log(THEDATABASE.GetData(type));
                }
                Debug.Log("DONE");
                //add something like, 
                if (THEDATABASE.GetData((BossType)55983) == null)
                {
                    //THEDATABASE.Add(bossType, VsSplash)
                    THEDATABASE._vsData.Add((BossType)55983, new VsBossData());
                    Debug.Log("pretend we added something");
                }
            }
            Debug.Log("ddd done ...");
            foreach (SpecialBackgroundsDataBaseSO backgrounds in UnityEngine.Resources.FindObjectsOfTypeAll<SpecialBackgroundsDataBaseSO>())
            {
                Debug.Log("found one!");
                Debug.Log(backgrounds.name);
                Debug.Log("backgrounds ");
                foreach (BossBackgroundData dataa in backgrounds._bossData)
                {
                    Debug.Log(dataa.bossType);
                    Debug.Log(dataa.background.name);
                }
                if (backgrounds.GetBackground((BossType)55983) == null)
                {
                    //THEDATABASE.Add(bossType, VsSplash)

                    List<BossBackgroundData> bossDatas = new List<BossBackgroundData>();
                    foreach (BossBackgroundData data in backgrounds._bossData)
                    {
                        bossDatas.Add(data);
                    }
                    BossBackgroundData thisData = new BossBackgroundData();
                    thisData.bossType = (BossType)55983;
                    thisData.background = ResourceLoader.LoadSprite("SaturnPortal.png", 32); //it's a sprite.
                    bossDatas.Add(thisData);
                    backgrounds._bossData = bossDatas.ToArray();

                    Debug.Log("preted we addd it");
                }
                else if (backgrounds.GetBackground((BossType)413411) == null)
                {
                    //THEDATABASE.Add(bossType, VsSplash)

                    List<BossBackgroundData> bossDatas = new List<BossBackgroundData>();
                    foreach (BossBackgroundData data in backgrounds._bossData)
                    {
                        bossDatas.Add(data);
                    }
                    BossBackgroundData thisData = new BossBackgroundData();
                    thisData.bossType = (BossType)413411;
                    thisData.background = ResourceLoader.LoadSprite("LionPortal.png", 32); //it's a sprite.
                    bossDatas.Add(thisData);
                    backgrounds._bossData = bossDatas.ToArray();

                    Debug.Log("preted we addd it");
                }
                else if (backgrounds.GetBackground((BossType)8364638) == null)
                {
                    //THEDATABASE.Add(bossType, VsSplash)

                    List<BossBackgroundData> bossDatas = new List<BossBackgroundData>();
                    foreach (BossBackgroundData data in backgrounds._bossData)
                    {
                        bossDatas.Add(data);
                    }
                    BossBackgroundData thisData = new BossBackgroundData();
                    thisData.bossType = (BossType)8364638;
                    thisData.background = ResourceLoader.LoadSprite("SergeantPortal.png", 32); //it's a sprite.
                    bossDatas.Add(thisData);
                    backgrounds._bossData = bossDatas.ToArray();

                    Debug.Log("preted we addd it");
                }
            }
        }

        public static void OWAwake(Action<OverworldManagerBG> orig, OverworldManagerBG self)
        {
            orig(self);
            findVsDatabase();
        }
        public void Update()
        {
        }
        public void Add()
        {
            const BindingFlags AllFlags = (BindingFlags)(-1);
            IDetour AddCBurnoutStoredValueNameHook = new Hook(
                            typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
                            typeof(sinnersSymphony).GetMethod("AddPaymentValue", AllFlags),
                            typeof(sinnersSymphony).GetMethod("AddStoredValue", AllFlags));

            Oil = (ScriptableObject.CreateInstance(typeof(ManaColorSO)) as ManaColorSO);
            Oil.canGenerateMana = true;
            Oil.dealsCostDamage = true;
            Oil.pigmentType = (PigmentType)64;
            Oil.manaSprite = ResourceLoader.LoadSprite("OilMana", 32, null);
            Oil.manaUsedSprite = ResourceLoader.LoadSprite("OilUsed", 1, null);
            Oil.manaCostSelectedSprite = ResourceLoader.LoadSprite("OilManaCostSelected", 1, null);
            Oil.manaCostSprite = ResourceLoader.LoadSprite("OilManaCostUnselected", 1, null);
            Oil.manaSoundEvent = Pigments.Red.manaSoundEvent;
            Oil.healthSprite = ResourceLoader.LoadSprite("OilHealth", 1, null);

            bball = (ScriptableObject.CreateInstance(typeof(ManaColorSO)) as ManaColorSO);
            bball.canGenerateMana = true;
            bball.dealsCostDamage = true;
            bball.pigmentType = (PigmentType)512;
            bball.manaSprite = ResourceLoader.LoadSprite("bballMana", 32, null);
            bball.manaUsedSprite = ResourceLoader.LoadSprite("bballUsed", 1, null);
            bball.manaCostSelectedSprite = ResourceLoader.LoadSprite("bballManaCostSelected", 1, null);
            bball.manaCostSprite = ResourceLoader.LoadSprite("bballManaCostUnselected", 1, null);
            bball.manaSoundEvent = Pigments.Red.manaSoundEvent;
            bball.healthSprite = ResourceLoader.LoadSprite("OilHealth", 1, null);

            DamageEffect indirect = ScriptableObject.CreateInstance<DamageEffect>();
            indirect._indirect = true;

            PerformEffectPassiveAbility leaking = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            leaking._passiveName = "Leaking";
            Debug.Log("Leaking Initialised");
            leaking.passiveIcon = ResourceLoader.LoadSprite("Leaking");
            Debug.Log("Leaking Imaged");
            leaking.type = (PassiveAbilityTypes)80208;
            Debug.Log("Leaking Id");
            leaking._enemyDescription = "At the start of every turn, this enemy will produce one oil.";
            leaking._characterDescription = "At the start of every turn, this party member will produce one oil.";
            Debug.Log("Leaking Described");

            GenerateRandomManaBetweenEffect bettypigprod = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            bettypigprod.possibleMana = new ManaColorSO[1] { Oil };
        
            leaking.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(bettypigprod, 1, null, Slots.Self) });
      
            leaking._triggerOn = new TriggerCalls[1] { TriggerCalls.OnTurnStart };
         

            Character betty = new Character();
      

            betty.name = "Betty";
            betty.entityID = (EntityIDs)94945;
            betty.healthColor = Oil;
            betty.passives = new BasePassiveAbilitySO[3] { Passives.Inanimate, LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").passiveAbilities[0], leaking };
            betty.menuChar = true;
            betty.usesAllAbilities = true;
            betty.walksInOverworld = true;
            betty.usesBaseAbility = false;
            betty.isSupport = true;
            betty.isSecret = false;
            Debug.Log("Betty attributes loaded");

            betty.hurtSound = LoadedAssetsHandler.GetCharcater("Gospel_CH").damageSound;
            betty.deathSound = LoadedAssetsHandler.GetCharcater("Gospel_CH").deathSound;
            betty.frontSprite = ResourceLoader.LoadSprite("CarFront");  
            betty.backSprite = ResourceLoader.LoadSprite("CarBack");
            betty.overworldSprite = ResourceLoader.LoadSprite("CarOverworld", 32, new Vector2(0.5f, 0));
            betty.lockedSprite = ResourceLoader.LoadSprite("CarLocked");
            betty.unlockedSprite = ResourceLoader.LoadSprite("CarUnlocked");

            SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            SwapLeft._swapRight = false;

            SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            SwapRight._swapRight = true;

            Ability joyride = new Ability();
            joyride.name = "Unlicensed Joyride";
            joyride.sprite = ResourceLoader.LoadSprite("JoyrideIcon");
            joyride.description = "Move left or right four times, dealing increasing indirect damage to Opposing Enemy with each move. Deals 10 indirect 'fuel damage' to user.";
            joyride.cost = new ManaColorSO[2] { Oil, Oil };
            joyride.effects = new Effect[9];
            joyride.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            joyride.effects[1] = new Effect(indirect,
                3, IntentType.Damage_3_6, Slots.Front);
            joyride.effects[2] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            joyride.effects[3] = new Effect(indirect,
                6, IntentType.Damage_3_6, Slots.Front);
            joyride.effects[4] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            joyride.effects[5] = new Effect(indirect,
                9, IntentType.Damage_7_10, Slots.Front);
            joyride.effects[6] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            joyride.effects[7] = new Effect(indirect,
                12, IntentType.Damage_11_15, Slots.Front);
            joyride.effects[8] = new Effect(indirect,
                10, IntentType.Damage_7_10, Slots.Self);
            joyride.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Clotted_EN").abilities[2].ability.visuals;
            joyride.animationTarget = Slots.Self;
     

            Ability collision = new Ability();
            collision.name = "Head-On Collision";
            collision.sprite = ResourceLoader.LoadSprite("CollisionIcon");
            collision.description = "Deal 12 Damage to the Opposing Enemy and apply 2 Frail. Deals 10 indirect 'fuel damage' to user.";
            collision.cost = new ManaColorSO[1] { Oil };
            collision.effects = new Effect[3];
            collision.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            collision.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                2, IntentType.Status_Frail, Slots.Front);
            collision.effects[2] = new Effect(indirect,
                10, IntentType.Damage_7_10, Slots.Self);
            collision.visuals = LoadedAssetsHandler.GetEnemy("FlaMinGoa_EN").abilities[2].ability.visuals;
            collision.animationTarget = Slots.Front;
        

            Ability carexhaust = new Ability();
            carexhaust.name = "Flammable Exhaust";
            carexhaust.sprite = ResourceLoader.LoadSprite("ExhaustIcon");
            carexhaust.description = "Apply 3 Oil Slicked to Opposing Enemy and then 2 Fire to Opposing Enemy Position. Deals 10 indirect 'fuel damage' to user.";
            carexhaust.cost = new ManaColorSO[2] { Oil, Pigments.Red };
            carexhaust.effects = new Effect[3];
            carexhaust.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                3, IntentType.Status_OilSlicked, Slots.Front);
            carexhaust.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(),
                2, IntentType.Field_Fire, Slots.Front);
            carexhaust.effects[2] = new Effect(indirect,
                10, IntentType.Damage_7_10, Slots.Self);
            carexhaust.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            carexhaust.animationTarget = Slots.Front;

            betty.levels = new CharacterRankedData[1];
            betty.AddLevel(150, new Ability[3] { joyride, collision, carexhaust }, 0);
            betty.AddCharacter();

            CasterStoredValueChangeEffect paymentUp = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            paymentUp._minimumValue = 0;
            paymentUp._valueName = (UnitStoredValueNames)8088135;
            paymentUp._increase = true;

            CasterStoredValueChangeEffect paymentDown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            paymentDown._minimumValue = 0;
            paymentDown._valueName = (UnitStoredValueNames)8088135;
            paymentDown._increase = false;

            PaymentCheckStoredValueCondition paymentCondition = ScriptableObject.CreateInstance<PaymentCheckStoredValueCondition>();
            paymentCondition._valueName = (UnitStoredValueNames)8088135;

            CasterStoreValueCheckEffect paymentCheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            paymentCheck._valueName = (UnitStoredValueNames)8088135;

            PerformDoubleEffectPassiveAbility Timophilia = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            Timophilia._passiveName = "Timophilia";
            Timophilia.passiveIcon = ResourceLoader.LoadSprite("PaymentIcon", 1, null);
            Timophilia.type = (PassiveAbilityTypes)859976;
            Timophilia._enemyDescription = "This Shouldn't Have Happened";
            Timophilia._characterDescription = "This party member requires payment to remain in combat. Each turn their payment will decrease by 3. They start combat with 6 payment made in advance.";
            Timophilia.specialStoredValue = (UnitStoredValueNames)8088135;
            Timophilia.effects = ExtensionMethods.ToEffectInfoArray(new Effect[2]
            {
                new Effect(paymentDown, 3, null, Slots.Self, null),
                new Effect(ScriptableObject.CreateInstance<FleeTargetEffect>(), 1, null, Slots.Self, paymentCondition),
            });
            Timophilia._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnFinished
            };
            Timophilia._secondEffects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(ScriptableObject.CreateInstance<ShowPlayerCurrencyEffect>(), 1, null, Slots.Self, null),
                new Effect(paymentUp, 6, null, Slots.Self, null)
            });
            Timophilia._secondTriggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnCombatStart
            };

            SpecialGainPlayerCurrencyEffect Goldgain = ScriptableObject.CreateInstance<SpecialGainPlayerCurrencyEffect>();
            Goldgain._betweenEntyAndPrevious = true;

            PerformEffectPassiveAbility goldbricker = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            goldbricker._passiveName = "Goldbricker";
            goldbricker.passiveIcon = ResourceLoader.LoadSprite("GoldbrickerIcon", 1, null);
            goldbricker.type = (PassiveAbilityTypes)8998135;
            goldbricker._enemyDescription = "This Shouldn't Have Happened";
            goldbricker._characterDescription = "Whenever this party member successfully deals damage to an enemy, gain 0-3 coins.";
            goldbricker.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 0, null, Slots.Self, null),
                new Effect(Goldgain, 3, null, Slots.Self, null),
            });
            goldbricker._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDidApplyDamage
            };

            SpecialCasterStoredValueChangeEffect specpaymentUp = ScriptableObject.CreateInstance<SpecialCasterStoredValueChangeEffect>();
            specpaymentUp._minimumValue = 0;
            specpaymentUp._valueName = (UnitStoredValueNames)8088135;
            specpaymentUp._increase = true;
            specpaymentUp._usePrevious = true;

            Ability payup = new Ability();
            payup.name = "Pay Up";
            payup.sprite = ResourceLoader.LoadSprite("PayIcon");
            payup.description = "Pay 3 coins to this party member. Refresh this party member.";
            payup.cost = new ManaColorSO[0] { };
            payup.effects = new Effect[3];
            payup.effects[0] = new Effect(ScriptableObject.CreateInstance<LosePlayerCurrencyEffect>(),
                3, IntentType.Misc_Currency, Slots.Self);
            payup.effects[1] = new Effect(specpaymentUp,
                1, IntentType.Misc, Slots.Self);
            payup.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                3, IntentType.Other_Refresh, Slots.Self);
            payup.animationTarget = Slots.Self;

            Character grumbo = new Character();
            grumbo.name = "Grumbo";
            grumbo.entityID = (EntityIDs)747452;
            grumbo.healthColor = Pigments.Purple;
            grumbo.passives = new BasePassiveAbilitySO[2] { Timophilia, goldbricker }; 
            grumbo.menuChar = true;
            grumbo.usesAllAbilities = false;
            grumbo.walksInOverworld = true;
            grumbo.usesBaseAbility = true;
            grumbo.baseAbility = payup;
            grumbo.isSecret = false;
            grumbo.isSupport = true;
            Debug.Log("Grumbo attributes loaded");
            grumbo.hurtSound = LoadedAssetsHandler.GetEnemy("Bronzo1_EN").damageSound;
            grumbo.deathSound = LoadedAssetsHandler.GetEnemy("Bronzo1_EN").deathSound;
            grumbo.frontSprite = ResourceLoader.LoadSprite("GrumboFront");
            grumbo.backSprite = ResourceLoader.LoadSprite("GrumboBack");
            grumbo.overworldSprite = ResourceLoader.LoadSprite("GrumboOverworld", 32, new Vector2(0.5f, 0));
            grumbo.lockedSprite = ResourceLoader.LoadSprite("GrumboLocked");
            grumbo.unlockedSprite = ResourceLoader.LoadSprite("GrumboUnlocked");

            PreviousEffectCondition prevsucc = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevsucc.wasSuccessful = true;

            PreviousEffectCondition prevfail = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevfail.wasSuccessful = false;

            SpecialPreviousEffectCondition prevfiveor = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevfiveor.previousAmountHigherThan = true;
            prevfiveor.amountcheck = 4;

            SpecialPreviousEffectCondition prevsixor = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevsixor.previousAmountHigherThan = true;
            prevsixor.amountcheck = 5;

            SpecialPreviousEffectCondition prevsevenor = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevsevenor.previousAmountHigherThan = true;
            prevsevenor.amountcheck = 6;

            SpecialPreviousEffectCondition preveightor = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            preveightor.previousAmountHigherThan = true;
            preveightor.amountcheck = 7;

            DamageWithNoPigEffect randomdry = ScriptableObject.CreateInstance<DamageWithNoPigEffect>();
            randomdry._betweenPreviousAndEntry = true;

            Ability jackpot = new Ability();
            jackpot.name = "Cheap Jackpot";
            jackpot.sprite = ResourceLoader.LoadSprite("JackpotIcon");
            jackpot.description = "Deal 1-5 Damage to the opposing enemy. If this attack deals 5 damage or higher, gain 3 coins.";
            jackpot.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            jackpot.effects = new Effect[3];
            jackpot.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Self);
            jackpot.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            jackpot.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                3, IntentType.Misc_Currency, Slots.Self, null);
            ((MoneyIfOverThresholdEffect)jackpot.effects[2]._effect)._DamageThreshold = 5;
            jackpot.visuals = LoadedAssetsHandler.GetEnemy("Bronzo2_EN").abilities[1].ability.visuals;
            jackpot.animationTarget = Slots.Front;

            Ability jackpot1 = new Ability();
            jackpot1.name = "Moderate Jackpot";
            jackpot1.sprite = ResourceLoader.LoadSprite("JackpotIcon");
            jackpot1.description = "Deal 1-7 Damage to the opposing enemy. If this attack deals 6 damage or higher, gain 3 coins.";
            jackpot1.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            jackpot1.effects = new Effect[3];
            jackpot1.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Self);
            jackpot1.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            jackpot1.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                3, IntentType.Misc_Currency, Slots.Self, null);
            ((MoneyIfOverThresholdEffect)jackpot1.effects[2]._effect)._DamageThreshold = 6;
            jackpot1.visuals = LoadedAssetsHandler.GetEnemy("Bronzo2_EN").abilities[1].ability.visuals;
            jackpot1.animationTarget = Slots.Front;

            Ability jackpot2 = new Ability();
            jackpot2.name = "Tempting Jackpot";
            jackpot2.sprite = ResourceLoader.LoadSprite("JackpotIcon");
            jackpot2.description = "Deal 1-9 Damage to the opposing enemy. If this attack deals 7 damage or higher, gain 3 coins.";
            jackpot2.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            jackpot2.effects = new Effect[3];
            jackpot2.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Self);
            jackpot2.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            jackpot2.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                3, IntentType.Misc_Currency, Slots.Self, null);
            ((MoneyIfOverThresholdEffect)jackpot2.effects[2]._effect)._DamageThreshold = 7;
            jackpot2.visuals = LoadedAssetsHandler.GetEnemy("Bronzo2_EN").abilities[1].ability.visuals;
            jackpot2.animationTarget = Slots.Front;

            Ability jackpot3 = new Ability();
            jackpot3.name = "Incredible Jackpot";
            jackpot3.sprite = ResourceLoader.LoadSprite("JackpotIcon");
            jackpot3.description = "Deal 1-11 Damage to the opposing enemy. If this attack deals 8 damage or higher, gain 3 coins.";
            jackpot3.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            jackpot3.effects = new Effect[3];
            jackpot3.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Self);
            jackpot3.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            jackpot3.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                 3, IntentType.Misc_Currency, Slots.Self, null);
            ((MoneyIfOverThresholdEffect)jackpot3.effects[2]._effect)._DamageThreshold = 8;
            jackpot3.visuals = LoadedAssetsHandler.GetEnemy("Bronzo2_EN").abilities[1].ability.visuals;
            jackpot3.animationTarget = Slots.Front;

            Ability bailout = new Ability();
            bailout.name = "Sloppy Bailout";
            bailout.sprite = ResourceLoader.LoadSprite("BailoutIcon");
            bailout.description = "Completely remove all this party member's payment. Refresh this party member's abilities and apply spotlight to this party member.";
            bailout.cost = new ManaColorSO[1] { Pigments.Yellow };
            bailout.effects = new Effect[3];
            bailout.effects[0] = new Effect(paymentDown,
                999, IntentType.Misc, Slots.Self);
            bailout.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            bailout.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(),
                1, IntentType.Status_Spotlight, Slots.Self);
            bailout.animationTarget = Slots.Self;

            Ability bailout1 = new Ability();
            bailout1.name = "Easy Bailout";
            bailout1.sprite = ResourceLoader.LoadSprite("BailoutIcon");
            bailout1.description = "Completely remove all this party member's payment. Refresh this party member's abilities and apply spotlight to this party member. Gain 2 coins.";
            bailout1.cost = new ManaColorSO[1] { Pigments.Yellow };
            bailout1.effects = new Effect[4];
            bailout1.effects[0] = new Effect(paymentDown,
                999, IntentType.Misc, Slots.Self);
            bailout1.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            bailout1.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(),
                1, IntentType.Status_Spotlight, Slots.Self);
            bailout1.effects[3] = new Effect(ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>(),
                2, IntentType.Misc_Currency, Slots.Self);
            bailout1.animationTarget = Slots.Self;

            Ability bailout2 = new Ability();
            bailout2.name = "Careful Bailout";
            bailout2.sprite = ResourceLoader.LoadSprite("BailoutIcon");
            bailout2.description = "Completely remove all this party member's payment. Refresh this party member's abilities and apply spotlight to this party member. Gain 4 coins.";
            bailout2.cost = new ManaColorSO[1] { Pigments.Yellow };
            bailout2.effects = new Effect[4];
            bailout2.effects[0] = new Effect(paymentDown,
                999, IntentType.Misc, Slots.Self);
            bailout2.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            bailout2.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(),
                1, IntentType.Status_Spotlight, Slots.Self);
            bailout2.effects[3] = new Effect(ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>(),
                4, IntentType.Misc_Currency, Slots.Self);
            bailout2.animationTarget = Slots.Self;

            Ability bailout3 = new Ability();
            bailout3.name = "Remarkable Bailout";
            bailout3.sprite = ResourceLoader.LoadSprite("BailoutIcon");
            bailout3.description = "Completely remove all this party member's payment. Refresh this party member's abilities and apply spotlight to this party member. Gain 6 coins.";
            bailout3.cost = new ManaColorSO[1] { Pigments.Yellow };
            bailout3.effects = new Effect[4];
            bailout3.effects[0] = new Effect(paymentDown,
                999, IntentType.Misc, Slots.Self);
            bailout3.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            bailout3.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(),
                1, IntentType.Status_Spotlight, Slots.Self);
            bailout3.effects[3] = new Effect(ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>(),
                6, IntentType.Misc_Currency, Slots.Self);
            bailout3.animationTarget = Slots.Self;

            Ability scuffle = new Ability();
            scuffle.name = "Scrawny Scuffle";
            scuffle.sprite = ResourceLoader.LoadSprite("ScuffleIcon");
            scuffle.description = "Deal 0-5 damage to the left and right enemies. If the combined damage of the attacks is greater than or equal to 7, gain 4 coins.";
            scuffle.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            scuffle.effects = new Effect[3];
            scuffle.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.LeftRight);
            scuffle.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                5, IntentType.Damage_3_6, Slots.LeftRight);
            scuffle.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                4, IntentType.Misc_Currency, Slots.Self);
            ((MoneyIfOverThresholdEffect)scuffle.effects[2]._effect)._DamageThreshold = 7;
            scuffle.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[2].ability.visuals;
            scuffle.animationTarget = Slots.LeftRight;

            SpecialPreviousEffectCondition prevtenorhigher = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevtenorhigher.previousAmountHigherThan = true;
            prevtenorhigher.amountcheck = 11;

            Ability scuffle1 = new Ability();
            scuffle1.name = "Scrappy Scuffle";
            scuffle1.sprite = ResourceLoader.LoadSprite("ScuffleIcon");
            scuffle1.description = "Deal 0-7 damage to the left and right enemies. If the combined damage of the attacks is greater than or equal to 10, gain 4 coins.";
            scuffle1.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            scuffle1.effects = new Effect[3];
            scuffle1.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.LeftRight);
            scuffle1.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                7, IntentType.Damage_7_10, Slots.LeftRight);
            scuffle1.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                 4, IntentType.Misc_Currency, Slots.Self);
            ((MoneyIfOverThresholdEffect)scuffle1.effects[2]._effect)._DamageThreshold = 10;
            scuffle1.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[2].ability.visuals;
            scuffle1.animationTarget = Slots.LeftRight;

            SpecialPreviousEffectCondition prevthirorhigher = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevthirorhigher.previousAmountHigherThan = true;
            prevthirorhigher.amountcheck = 14;

            Ability scuffle2 = new Ability();
            scuffle2.name = "Stubborn Scuffle";
            scuffle2.sprite = ResourceLoader.LoadSprite("ScuffleIcon");
            scuffle2.description = "Deal 0-9 damage to the left and right enemies. If the combined damage of the attacks is greater than or equal to 13, gain 4 coins.";
            scuffle2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            scuffle2.effects = new Effect[3];
            scuffle2.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.LeftRight);
            scuffle2.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                9, IntentType.Damage_7_10, Slots.LeftRight);
            scuffle2.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                4, IntentType.Misc_Currency, Slots.Self);
            ((MoneyIfOverThresholdEffect)scuffle2.effects[2]._effect)._DamageThreshold = 13;
            scuffle2.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[2].ability.visuals;
            scuffle2.animationTarget = Slots.LeftRight;

            SpecialPreviousEffectCondition prevsixtorhigher = ScriptableObject.CreateInstance<SpecialPreviousEffectCondition>();
            prevsixtorhigher.previousAmountHigherThan = true;
            prevsixtorhigher.amountcheck = 17;

            Ability scuffle3 = new Ability();
            scuffle3.name = "Superb Scuffle";
            scuffle3.sprite = ResourceLoader.LoadSprite("ScuffleIcon");
            scuffle3.description = "Deal 0-11 damage to the left, right and opposing enemies. If the combined damage of the attacks is greater than or equal to 25, gain 4 coins.";
            scuffle3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            scuffle3.effects = new Effect[3];
            scuffle3.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.FrontLeftRight);
            scuffle3.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                11, IntentType.Damage_11_15, Slots.FrontLeftRight);
            scuffle3.effects[2] = new Effect(ScriptableObject.CreateInstance<MoneyIfOverThresholdEffect>(),
                 4, IntentType.Misc_Currency, Slots.Self);
            ((MoneyIfOverThresholdEffect)scuffle3.effects[2]._effect)._DamageThreshold = 25;
            scuffle3.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[2].ability.visuals;
            scuffle3.animationTarget = Slots.LeftRight;

            grumbo.levels = new CharacterRankedData[4];
            grumbo.AddLevel(6, new Ability[3] { jackpot, bailout, scuffle }, 0);
            grumbo.AddLevel(7, new Ability[3] { jackpot1, bailout1, scuffle1 }, 1);
            grumbo.AddLevel(8, new Ability[3] { jackpot2, bailout2, scuffle2 }, 2);
            grumbo.AddLevel(9, new Ability[3] { jackpot3, bailout3, scuffle3 }, 3);
            grumbo.AddCharacter();

            PerformEffectPassiveAbility ravenous = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            ravenous._passiveName = "Ravenous";
            ravenous.passiveIcon = ResourceLoader.LoadSprite("RavenousEffect");
            ravenous.type = (PassiveAbilityTypes)44733;
            ravenous._enemyDescription = "Whenever this enemy takes damage, they will consume one random pigment.";
            ravenous._characterDescription = "Whenever this party member takes damage, they will consume one random pigment.";
            ConsumeRandomManaEffect consume = ScriptableObject.CreateInstance<ConsumeRandomManaEffect>();
            ravenous.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(consume, 1, null, Slots.Self) });
            ravenous._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDamaged };
      

            Character hart = new Character();
            hart.name = "Hart";
            hart.entityID = (EntityIDs)557333;
            hart.healthColor = Pigments.Purple;
            hart.passives = new BasePassiveAbilitySO[1] { ravenous };
            hart.menuChar = true;
            hart.usesAllAbilities = false;
            hart.walksInOverworld = true;
            hart.isSecret = false;
            hart.isSupport = true;
            Debug.Log("Hart attributes loaded");
            hart.hurtSound = LoadedAssetsHandler.GetEnemy("InHerImage_EN").damageSound;
            hart.deathSound = LoadedAssetsHandler.GetEnemy("InHerImage_EN").deathSound;
            hart.frontSprite = ResourceLoader.LoadSprite("HartFront");
            hart.backSprite = ResourceLoader.LoadSprite("HartBack");
            hart.overworldSprite = ResourceLoader.LoadSprite("HartOverworld", 32, new Vector2(0.5f, 0));
            hart.lockedSprite = ResourceLoader.LoadSprite("HartLocked");
            hart.unlockedSprite = ResourceLoader.LoadSprite("HartUnlocked");
  

            Ability sacrifice = new Ability();
            sacrifice.name = "Redundant Sacrifice";
            sacrifice.sprite = ResourceLoader.LoadSprite("SacrificeIcon");
            sacrifice.description = "Move to the right and heal your left ally for 6. Apply 3 shield to current position.";
            sacrifice.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            sacrifice.effects = new Effect[3];
            sacrifice.effects[0] = new Effect(SwapRight,
                1, IntentType.Swap_Right, Slots.Self);
            sacrifice.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                6, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { -1 }, true));
            sacrifice.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                3, IntentType.Field_Shield, Slots.Self);
            sacrifice.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            sacrifice.animationTarget = Slots.Right;

            Ability sacrifice1 = sacrifice.Duplicate();
            sacrifice1.name = "Longing Sacrifice";
            sacrifice1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Yellow, Pigments.Purple) };
            sacrifice1.description = "Move to the right and heal your left ally for 8. Apply 4 shield to current position.";
            sacrifice1.effects[1]._entryVariable = 8;
            sacrifice1.effects[2]._entryVariable = 4;

            Ability sacrifice2 = sacrifice.Duplicate();
            sacrifice2.name = "Urgent Sacrifice";
            sacrifice2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Yellow, Pigments.Purple) };
            sacrifice2.description = "Move to the right and heal your left ally for 10. Apply 5 shield to current position.";
            sacrifice2.effects[1]._entryVariable = 10;
            sacrifice2.effects[2]._entryVariable = 5;


            Ability sacrifice3 = sacrifice.Duplicate();
            sacrifice3.name = "Romantic Sacrifice";
            sacrifice3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Yellow, Pigments.Purple) };
            sacrifice3.description = "Move to the right and heal your left ally for 12. Apply 6 shield to current position.";
            sacrifice3.effects[1]._entryVariable = 12;
            sacrifice3.effects[2]._entryVariable = 6;

            Ability cleanse = new Ability();
            cleanse.name = "Sinful Cleansing";
            cleanse.sprite = ResourceLoader.LoadSprite("CleanseIcon");
            cleanse.description = "Remove all status effects from this party member and right ally.";
            cleanse.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            cleanse.effects = new Effect[1];
            cleanse.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(),
                1, IntentType.Rem_Status_Cursed, Slots.SlotTarget(new int[2] { 0, 1 }, true));
            cleanse.visuals = LoadedAssetsHandler.GetEnemy("InHerImage_EN").abilities[1].ability.visuals;
            cleanse.animationTarget = Slots.SlotTarget(new int[2] { 0, 1 }, true);

            Ability cleanse1 = new Ability();
            cleanse1.name = "Indulgent Cleansing";
            cleanse1.sprite = ResourceLoader.LoadSprite("CleanseIcon");
            cleanse1.description = "Remove all status effects from this party member, the left and right allies. Heal all affected party members for 1.";
            cleanse1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Red, Pigments.Purple) };
            cleanse1.effects = new Effect[2];
            cleanse1.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(),
                1, IntentType.Rem_Status_Cursed, Slots.SlotTarget(new int[3] { -1, 0, 1 }, true));
            cleanse1.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                1, IntentType.Heal_1_4, Slots.SlotTarget(new int[3] { -1, 0, 1 }, true));
            cleanse1.visuals = LoadedAssetsHandler.GetEnemy("InHerImage_EN").abilities[1].ability.visuals;
            cleanse1.animationTarget = Slots.SlotTarget(new int[3] { -1, 0, 1 }, true);

            Ability cleanse2 = new Ability();
            cleanse2.name = "Intimate Cleansing";
            cleanse2.sprite = ResourceLoader.LoadSprite("CleanseIcon");
            cleanse2.description = "Remove all status effects from this party member, the left, right and far right allies. Heal all affected party members for 1.";
            cleanse2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Red, Pigments.Purple) };
            cleanse2.effects = new Effect[2];
            cleanse2.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(),
                1, IntentType.Rem_Status_Cursed, Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true));
            cleanse2.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                1, IntentType.Heal_1_4, Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true));
            cleanse2.visuals = LoadedAssetsHandler.GetEnemy("InHerImage_EN").abilities[1].ability.visuals;
            cleanse2.animationTarget = Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true);

            Ability cleanse3 = new Ability();
            cleanse3.name = "Passionate Cleansing";
            cleanse3.sprite = ResourceLoader.LoadSprite("CleanseIcon");
            cleanse3.description = "Remove all status effects from this party member, the far left, left, right and far right allies. Heal all affected party members for 2.";
            cleanse3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Red, Pigments.Purple) };
            cleanse3.effects = new Effect[2];
            cleanse3.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(),
                1, IntentType.Rem_Status_Cursed, Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true));
            cleanse3.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true));
            cleanse3.visuals = LoadedAssetsHandler.GetEnemy("InHerImage_EN").abilities[1].ability.visuals;
            cleanse3.animationTarget = Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true);

            GenerateRandomManaBetweenEffect hartexpul = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            hartexpul.possibleMana = new ManaColorSO[1] { Pigments.Purple };

            Ability expulsion = new Ability();
            expulsion.name = "Uncontrolled Expulsion";
            expulsion.sprite = ResourceLoader.LoadSprite("ExpulsionIcon");
            expulsion.description = "Heal self and all allies for 2. Produce 2 Purple Pigment.";
            expulsion.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Blue, Pigments.Blue };
            expulsion.effects = new Effect[3];
            expulsion.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.Self);
            expulsion.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.SlotTarget(new int[8] { -4, -3, -2, -1, 1, 2, 3, 4 }, true));
            expulsion.effects[2] = new Effect(hartexpul,
                2, IntentType.Mana_Generate, Slots.Self);
            expulsion.visuals = LoadedAssetsHandler.GetEnemy("Spoggle_Resonant_EN").abilities[2].ability.visuals;
            expulsion.animationTarget = Slots.SlotTarget(new int[8] { -4, -3, -2, -1, 1, 2, 3, 4 }, true);

            Ability expulsion1 = expulsion.Duplicate();
            expulsion1.name = "Rapid Expulsion";
            expulsion1.description = "Heal self and all allies for 3. Produce 2 Purple Pigment.";
            expulsion1.effects[0]._entryVariable = 3;
            expulsion1.effects[1]._entryVariable = 3;


            Ability expulsion2 = expulsion.Duplicate();
            expulsion2.name = "Pouring Expulsion";
            expulsion2.description = "Heal self and all allies for 4. Produce 1 Purple Pigment.";
            expulsion2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            expulsion2.effects[0]._entryVariable = 4;
            expulsion2.effects[1]._entryVariable = 4;
            expulsion2.effects[2]._entryVariable = 1;


            Ability expulsion3 = expulsion.Duplicate();
            expulsion3.name = "Tsunami Expulsion";
            expulsion3.description = "Heal self and all allies for 5. Produce 1 Purple Pigment.";
            expulsion3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            expulsion3.effects[0]._entryVariable = 5;
            expulsion3.effects[1]._entryVariable = 5;
            expulsion3.effects[2]._entryVariable = 1;

            hart.levels = new CharacterRankedData[4];
            hart.AddLevel(11, new Ability[3] { sacrifice, cleanse, expulsion }, 0);
            hart.AddLevel(13, new Ability[3] { sacrifice1, cleanse1, expulsion1 }, 1);
            hart.AddLevel(15, new Ability[3] { sacrifice2, cleanse2, expulsion2 }, 2);
            hart.AddLevel(17, new Ability[3] { sacrifice3, cleanse3, expulsion3 }, 3);
            hart.AddCharacter();

            PerformEffectPassiveAbility depression = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            depression._passiveName = "Depression";

            depression.passiveIcon = ResourceLoader.LoadSprite("Depressed");

            depression.type = (PassiveAbilityTypes)87035;

            depression._enemyDescription = "Upon using any ability, this enemy produces one blue pigment.";
            depression._characterDescription = "Upon using any ability, this party member produces one blue pigment.";


            GenerateRandomManaBetweenEffect cryblue = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            cryblue.possibleMana = new ManaColorSO[1] { Pigments.Blue };

            depression.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(cryblue, 1, null, Slots.Self) });

            depression._triggerOn = new TriggerCalls[1] { TriggerCalls.OnAbilityUsed };

            StatusEffectAplicationDetectionEffectorCondition noGutted = new StatusEffectAplicationDetectionEffectorCondition();
            noGutted._statusEffectChecks = new StatusEffectType[]
            {
                StatusEffectType.Gutted
            };
            StatusEffectApplicationFalseSetterPassive hollowPassive = ScriptableObject.CreateInstance<StatusEffectApplicationFalseSetterPassive>();
            hollowPassive._passiveName = "Hollow";
            hollowPassive.passiveIcon = ResourceLoader.LoadSprite("HollowIcon", 1, null);
            hollowPassive.type = (PassiveAbilityTypes)64738;
            hollowPassive._enemyDescription = "";
            hollowPassive._characterDescription = "This party member is immune to Gutted";
            hollowPassive.conditions = new EffectorConditionSO[]
            {
                noGutted
            };
            hollowPassive._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.CanApplyStatusEffect
            };

            Character johnson = new Character();
            johnson.name = "Johnson";
            johnson.entityID = (EntityIDs)444924;
            johnson.healthColor = Pigments.Blue;
            johnson.passives = new BasePassiveAbilitySO[2] { Passives.Delicate, hollowPassive };
            johnson.menuChar = true;
            johnson.usesAllAbilities = false;
            johnson.walksInOverworld = true;
            johnson.isSecret = false;
            johnson.isSupport = true;
            Debug.Log("Johnson attributes loaded");
            johnson.hurtSound = LoadedAssetsHandler.GetEnemy("HickoryFuel_BOSS").damageSound;
            johnson.deathSound = LoadedAssetsHandler.GetEnemy("HickoryFuel_BOSS").deathSound;
            johnson.frontSprite = ResourceLoader.LoadSprite("JohnsonFront");
            johnson.backSprite = ResourceLoader.LoadSprite("JohnsonBack");
            johnson.overworldSprite = ResourceLoader.LoadSprite("JohnsonOverworld", 32, new Vector2(0.5f, 0));
            johnson.lockedSprite = ResourceLoader.LoadSprite("JohnsonLocked");
            johnson.unlockedSprite = ResourceLoader.LoadSprite("JohnsonUnlocked");

            ChangeMaxHealthEffect encouragehpmax = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            encouragehpmax._increase = false;

            Ability encourage = new Ability();
            encourage.name = "False Encouragement";
            encourage.sprite = ResourceLoader.LoadSprite("EncourageIcon");
            encourage.description = "Heal Left Ally for 7 and decrease their maximum health by 2.";
            encourage.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            encourage.effects = new Effect[2];
            encourage.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                9, IntentType.Heal_1_4, Slots.SlotTarget(new int[1] { -1 }, true));
            encourage.effects[1] = new Effect(encouragehpmax,
                2, IntentType.Other_MaxHealth, Slots.SlotTarget(new int[1] { -1 }, true));
            encourage.visuals = LoadedAssetsHandler.GetCharcater("Arnold_CH").rankedData[0].rankAbilities[1].ability.visuals;
            encourage.animationTarget = Slots.SlotTarget(new int[1] { -1 }, true);

            Ability encourage1 = encourage.Duplicate();
            encourage1.name = "Scripted Encouragement";
            encourage1.description = "Heal Left Ally for 9 and decrease their maximum health by 2.";
            encourage1.effects[0]._entryVariable = 9;
            encourage1.effects[1]._entryVariable = 2;

            Ability encourage2 = encourage.Duplicate();
            encourage2.name = "Fabricated Encouragement";
            encourage2.description = "Heal Left Ally for 11 and decrease their maximum health by 2.";
            encourage2.effects[0]._entryVariable = 11;
            encourage2.effects[1]._entryVariable = 2;

            Ability encourage3 = encourage.Duplicate();
            encourage3.name = "Deceptive Encouragement";
            encourage3.description = "Heal Left Ally for 13 and decrease their maximum health by 3.";
            encourage3.effects[0]._entryVariable = 13;
            encourage3.effects[1]._entryVariable = 3;

            ChangeMaxHealthEffect johnsonhpmin = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            johnsonhpmin._increase = true;

            Ability perpetuate = new Ability();
            perpetuate.name = "Lethargically Perpetuate";
            perpetuate.sprite = ResourceLoader.LoadSprite("PerpetuateIcon");
            perpetuate.description = "Heal this party member for 3 and increase max hp by 1";
            perpetuate.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            perpetuate.effects = new Effect[2];
            perpetuate.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                3, IntentType.Heal_1_4, Slots.Self);
            perpetuate.effects[1] = new Effect(johnsonhpmin,
                1, (IntentType)36748727, Slots.Self);
            perpetuate.visuals = LoadedAssetsHandler.GetCharcater("Cranes_CH").rankedData[0].rankAbilities[1].ability.visuals;
            perpetuate.animationTarget = Slots.Self;

            Ability perpetuate1 = perpetuate.Duplicate();
            perpetuate1.name = "Soullessly Perpetuate";
            perpetuate1.description = "Heal this party member for 4 and increase max hp by 3";
            perpetuate1.effects[0]._entryVariable = 4;
            perpetuate1.effects[1]._entryVariable = 3;

            Ability perpetuate2 = perpetuate.Duplicate();
            perpetuate2.name = "Despicably Perpetuate";
            perpetuate2.description = "Heal this party member for 5 and increase max hp by 3";
            perpetuate2.effects[0]._entryVariable = 5;
            perpetuate2.effects[1]._entryVariable = 3;

            Ability perpetuate3 = perpetuate.Duplicate();
            perpetuate3.name = "Remorselessly Perpetuate";
            perpetuate3.description = "Heal this party member for 6 and increase max hp by 4";
            perpetuate3.effects[0]._entryVariable = 6;
            perpetuate3.effects[1]._entryVariable = 4;

            Ability smokebreak = new Ability();
            smokebreak.name = "Brief Smoke-Break";
            smokebreak.sprite = ResourceLoader.LoadSprite("SmokeBreakIcon");
            smokebreak.description = "Remove all status effects from this party member and right ally. Apply 1 Gutted and heal 2 health to all effected.";
            smokebreak.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            smokebreak.effects = new Effect[3];
            smokebreak.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(),
                1, IntentType.Rem_Status_Cursed, Slots.SlotTarget(new int[2] { 0, 1 }, true));
            smokebreak.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyGuttedEffect>(),
                1, IntentType.Status_Gutted, Slots.SlotTarget(new int[2] { 0, 1 }, true));
            smokebreak.effects[2] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.SlotTarget(new int[2] { 0, 1 }, true));
            smokebreak.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            smokebreak.animationTarget = Slots.SlotTarget(new int[2] { 0, 1 }, true);

            Ability smokebreak1 = smokebreak.Duplicate();
            smokebreak1.name = "Scheduled Smoke-Break";
            smokebreak1.description = "Remove all status effects from this party member, the right and far right allies. Apply 1 Gutted and heal 2 health to all effected.";
            smokebreak1.effects[0]._target = Slots.SlotTarget(new int[3] { 0, 1, 2 }, true);
            smokebreak1.effects[1]._target = Slots.SlotTarget(new int[3] { 0, 1, 2 }, true);
            smokebreak1.effects[2]._entryVariable = 2;
            smokebreak1.effects[2]._target = Slots.SlotTarget(new int[3] { 0, 1, 2 }, true);
            smokebreak1.animationTarget = Slots.SlotTarget(new int[3] { 0, 1, 2 }, true);

            Ability smokebreak2 = smokebreak.Duplicate();
            smokebreak2.name = "Mandated Smoke-Break";
            smokebreak2.description = "Remove all status effects from this party member, the left, right and far right allies. Apply 2 Gutted and heal 3 health to all effected.";
            smokebreak2.effects[0]._target = Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true);
            smokebreak2.effects[1]._target = Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true);
            smokebreak2.effects[2]._entryVariable = 3;
            smokebreak2.effects[2]._target = Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true);
            smokebreak2.animationTarget = Slots.SlotTarget(new int[4] { -1, 0, 1, 2 }, true);

            Ability smokebreak3 = smokebreak.Duplicate();
            smokebreak3.name = "Luxurious Smoke-Break";
            smokebreak3.description = "Remove all status effects from this party member, the far left, left, right and far right allies. Apply 2 Gutted and heal 3 health to all effected.";
            smokebreak3.effects[0]._target = Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true);
            smokebreak3.effects[1]._target = Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true);
            smokebreak3.effects[2]._entryVariable = 3;
            smokebreak3.effects[2]._target = Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true);
            smokebreak3.animationTarget = Slots.SlotTarget(new int[5] { -2, -1, 0, 1, 2 }, true);

            johnson.levels = new CharacterRankedData[4];
            johnson.AddLevel(8, new Ability[3] { encourage, perpetuate, smokebreak }, 0);
            johnson.AddLevel(8, new Ability[3] { encourage1, perpetuate1, smokebreak1 }, 1);
            johnson.AddLevel(10, new Ability[3] { encourage2, perpetuate2, smokebreak2 }, 2);
            johnson.AddLevel(10, new Ability[3] { encourage3, perpetuate3, smokebreak3 }, 3);
            johnson.AddCharacter();

            PerformEffectPassiveAbility chained = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            chained._passiveName = "Chained";

            chained.passiveIcon = ResourceLoader.LoadSprite("ChainedIcon");

            chained.type = (PassiveAbilityTypes)98723;

            chained._enemyDescription = "At the start of each round, this enemy will become constricted";
            chained._characterDescription = "At the start of each round, this party member will become constricted";


            ApplyConstrictedSlotEffect chainedcon = ScriptableObject.CreateInstance<ApplyConstrictedSlotEffect>();

            chained.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(chainedcon, 1, null, Slots.Self) });

            chained._triggerOn = new TriggerCalls[1] { TriggerCalls.OnTurnStart };


            Character norman = new Character();


            norman.name = "Norman";
            norman.entityID = (EntityIDs)800665;
            norman.healthColor = Pigments.Red;
            norman.passives = new BasePassiveAbilitySO[0] {  };
            norman.menuChar = true;
            norman.usesAllAbilities = true;
            norman.usesBaseAbility = false;
            norman.walksInOverworld = true;
            norman.isSecret = false;
            norman.isSupport = false;
            Debug.Log("Norman attributes loaded");

            norman.hurtSound = LoadedAssetsHandler.GetEnemy("OsmanSinnoks_BOSS").damageSound;
            norman.deathSound = LoadedAssetsHandler.GetEnemy("OsmanSinnoks_BOSS").deathSound;


            norman.frontSprite = ResourceLoader.LoadSprite("NormanFront");

            norman.backSprite = ResourceLoader.LoadSprite("NormanBack");

            norman.overworldSprite = ResourceLoader.LoadSprite("NormanOverworld", 32, new Vector2(0.5f, 0));

            norman.lockedSprite = ResourceLoader.LoadSprite("NormanLocked");

            norman.unlockedSprite = ResourceLoader.LoadSprite("NormanUnlocked");


            Ability ball = new Ability();
            ball.name = "Fight the Restraints";
            ball.sprite = ResourceLoader.LoadSprite("BallIcon");
            ball.description = "Move to the left. Deal 6 Damage to opposing enemy and Apply 5 Shield to new position.";
            ball.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            ball.effects = new Effect[3];
            ball.effects[0] = new Effect(SwapLeft,
                1, IntentType.Swap_Left, Slots.Self);
            ball.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            ball.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                5, IntentType.Field_Shield, Slots.Self);
            ball.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[2].ability.visuals;
            ball.animationTarget = Slots.SlotTarget(new int[1] { 0 }, true);

            Ability wrath = new Ability();
            wrath.name = "Unleash the Wrath";
            wrath.sprite = ResourceLoader.LoadSprite("WrathIcon");
            wrath.description = "Attack Opposing enemy for 12. Deal 3 Damage to Self";
            wrath.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            wrath.effects = new Effect[2];
            wrath.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_7_10, Slots.Front);
            wrath.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_3_6, Slots.Self);
            wrath.visuals = LoadedAssetsHandler.GetEnemy("OsmanSinnoks_BOSS").abilities[1].ability.visuals;
            wrath.animationTarget = Slots.Front;

            Ability swing = new Ability();
            swing.name = "Swing the Chain";
            swing.sprite = ResourceLoader.LoadSprite("SwingIcon");
            swing.description = "Move to the right. Deal 6 Damage to opposing enemy and Apply 5 Shield to new position.";
            swing.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            swing.effects = new Effect[3];
            swing.effects[0] = new Effect(SwapRight,
                1, IntentType.Swap_Right, Slots.Self);
            swing.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            swing.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                5, IntentType.Field_Shield, Slots.Self);
            swing.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[2].ability.visuals;
            swing.animationTarget = Slots.SlotTarget(new int[1] { 0 }, true);

            Ability tighten1 = ball.Duplicate();
            tighten1.name = "Fight the Frame";
            tighten1.description = "Move to the left. Deal 7 Damage to opposing enemy and Apply 6 Shield to new position.";
            tighten1.effects[1]._entryVariable = 7;
            tighten1.effects[2]._entryVariable = 6;

            Ability tighten2 = ball.Duplicate();
            tighten2.name = "Fight the Burden";
            tighten2.description = "Move to the left. Deal 8 Damage to opposing enemy and Apply 7 Shield to new position.";
            tighten2.effects[1]._entryVariable = 8;
            tighten2.effects[2]._entryVariable = 7;

            Ability tighten3 = ball.Duplicate();
            tighten3.name = "Fight Obstruction";
            tighten3.description = "Move to the left. Deal 9 Damage to opposing enemy and Apply 8 Shield to new position.";
            tighten3.effects[1]._entryVariable = 9;
            tighten3.effects[2]._entryVariable = 8;

            Ability wrath1 = wrath.Duplicate();
            wrath1.name = "Unleash the Fury";
            wrath1.description = "Attack Opposing enemy for 15. Deal 3 Damage to Self";
            wrath1.effects[0]._entryVariable = 15;
            wrath1.effects[1]._entryVariable = 3;

            Ability wrath2 = wrath.Duplicate();
            wrath2.name = "Unleash the Frustration";
            wrath2.description = "Attack Opposing enemy for 18. Deal 4 Damage to Self";
            wrath2.effects[0]._entryVariable = 18;
            wrath2.effects[1]._entryVariable = 4;

            Ability wrath3 = wrath.Duplicate();
            wrath3.name = "Unleash the Monster";
            wrath3.description = "Attack Opposing enemy for 21. Deal 4 Damage to Self";
            wrath3.effects[0]._entryVariable = 21;
            wrath3.effects[1]._entryVariable = 4;

            Ability swing1 = swing.Duplicate();
            swing1.name = "Thrust the Chains";
            swing1.description = "Move to the right. Deal 7 Damage to opposing enemy and Apply 6 Shield to new position.";
            swing1.effects[1]._entryVariable = 7;
            swing1.effects[2]._entryVariable = 6;

            Ability swing2 = swing.Duplicate();
            swing2.name = "Hurl the Chains";
            swing2.description = "Move to the right. Deal 8 Damage to opposing enemy and Apply 7 Shield to new position.";
            swing2.effects[1]._entryVariable = 8;
            swing2.effects[2]._entryVariable = 7;

            Ability swing3 = swing.Duplicate();
            swing3.name = "Lash the Chains";
            swing3.description = "Move to the right. Deal 9 Damage to opposing enemy and Apply 8 Shield to new position.";
            swing3.effects[1]._entryVariable = 9;
            swing3.effects[2]._entryVariable = 8;


            norman.levels = new CharacterRankedData[4];
            norman.AddLevel(16, new Ability[3] { ball, wrath, swing }, 0);
            norman.AddLevel(20, new Ability[3] { tighten1, wrath1, swing1 }, 1);
            norman.AddLevel(24, new Ability[3] { tighten2, wrath2, swing2 }, 2);
            norman.AddLevel(28, new Ability[3] { tighten3, wrath3, swing3 }, 3);
            norman.AddCharacter();

            PerformEffectPassiveAbility reapertouch = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            reapertouch._passiveName = "Reaper Touch";
            reapertouch.passiveIcon = ResourceLoader.LoadSprite("ReapersTouchIcon");
            reapertouch.type = (PassiveAbilityTypes)59044;
            reapertouch._enemyDescription = "Upon taking direct damage, this enemy will apply 1 frail to the opposing.";
            reapertouch._characterDescription = "Upon taking direct damage, this party member will apply 1 frail to the Opposing Enemy";

            ApplyFrailEffect frailtouch = ScriptableObject.CreateInstance<ApplyFrailEffect>();
            reapertouch.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(frailtouch, 2, null, Slots.Front) });
            reapertouch._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDirectDamaged };


            Character pake = new Character();


            pake.name = "Pake";
            pake.entityID = (EntityIDs)577324;
            pake.healthColor = Pigments.Gray;
            pake.passives = new BasePassiveAbilitySO[2] { Passives.Enfeebled, reapertouch };
            pake.menuChar = true;
            pake.usesAllAbilities = false;
            pake.walksInOverworld = true;
            pake.isSecret = false;
            pake.isSupport = true;
            Debug.Log("Pake attributes loaded");

            pake.hurtSound = LoadedAssetsHandler.GetEnemy("Charcarrion_Corpse_BOSS").damageSound;
            pake.deathSound = LoadedAssetsHandler.GetEnemy("Charcarrion_Corpse_BOSS").deathSound;


            pake.frontSprite = ResourceLoader.LoadSprite("PakeFront");

            pake.backSprite = ResourceLoader.LoadSprite("PakeBack");

            pake.overworldSprite = ResourceLoader.LoadSprite("PakeOverworld", 32, new Vector2(0.5f, 0));

            pake.lockedSprite = ResourceLoader.LoadSprite("PakeLocked");

            pake.unlockedSprite = ResourceLoader.LoadSprite("PakeUnlocked");


            Ability scratches = new Ability();
            scratches.name = "Puny Scratches";
            scratches.sprite = ResourceLoader.LoadSprite("ScratchesIcon");
            scratches.description = "Apply 1 frail to opposing enemy and deal 2 indirect damage.";
            scratches.cost = new ManaColorSO[1] { Pigments.Blue };
            scratches.effects = new Effect[2];
            scratches.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                1, IntentType.Status_Frail, Slots.Front);
            scratches.effects[1] = new Effect(indirect,
                2, IntentType.Damage_1_2, Slots.Front);
            scratches.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
            scratches.animationTarget = Slots.Front;


            Ability dust = new Ability();
            dust.name = "Return to Dust";
            dust.sprite = ResourceLoader.LoadSprite("DustIcon");
            dust.description = "Apply 1 frail to left and right enemies.";
            dust.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Blue };
            dust.effects = new Effect[1];
            dust.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                1, IntentType.Status_Frail, Slots.LeftRight);
            dust.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
            dust.animationTarget = Slots.LeftRight;


            Ability mutual = new Ability();
            mutual.name = "Watch them Crumble";
            mutual.sprite = ResourceLoader.LoadSprite("MutualIcon");
            mutual.description = "Apply 2 frail to Opposing enemy. Apply 1 Constricted to Opposing enemy Position.";
            mutual.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            mutual.effects = new Effect[2];
            mutual.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                2, IntentType.Status_Frail, Slots.Front);
            mutual.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyConstrictedSlotEffect>(),
                1, IntentType.Field_Constricted, Slots.Front);
            mutual.visuals = LoadedAssetsHandler.GetEnemy("UnfinishedHeir_BOSS").abilities[1].ability.visuals;
            mutual.animationTarget = Slots.Front;


            Ability scratches1 = scratches.Duplicate();
            scratches1.name = "Crusty Scratches";
            scratches1.description = "Apply 2 frail to opposing enemy and deal 3 indirect damage.";
            scratches1.effects[0]._entryVariable = 2;
            scratches1.effects[1]._entryVariable = 3;


            Ability scratches2 = scratches.Duplicate();
            scratches2.name = "Scraping Scratches";
            scratches2.description = "Apply 2 frail to opposing enemy and deal 4 indirect damage.";
            scratches2.effects[0]._entryVariable = 2;
            scratches2.effects[1]._entryVariable = 4;


            Ability scratches3 = scratches.Duplicate();
            scratches3.name = "Cutting Scratches";
            scratches3.description = "Apply 3 frail to opposing enemy and deal 5 indirect damage.";
            scratches3.effects[0]._entryVariable = 3;
            scratches3.effects[1]._entryVariable = 5;

            Ability dust1 = dust.Duplicate();
            dust1.name = "Return to Molecules";
            dust1.description = "Apply 2 frail to left and right enemies.";
            dust1.effects[0]._entryVariable = 2;

            Ability dust2 = dust.Duplicate();
            dust2.name = "Return to Mortality";
            dust2.description = "Apply 2 frail to left, right and opposing enemies.";
            dust2.effects[0]._entryVariable = 2;
            dust2.effects[0]._target = Slots.FrontLeftRight;

            Ability dust3 = dust.Duplicate();
            dust3.name = "Return to Nothing";
            dust3.description = "Apply 3 frail to left, right and opposing enemies.";
            dust3.effects[0]._entryVariable = 3;
            dust3.effects[0]._target = Slots.FrontLeftRight;


            Ability mutual1 = new Ability();
            mutual1.name = "Watch them Collapse";
            mutual1.sprite = ResourceLoader.LoadSprite("MutualIcon");
            mutual1.description = "Apply 2 frail to Opposing enemy. Apply 1 Constricted to Opposing enemy Position. Heal this party member 2.";
            mutual1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            mutual1.effects = new Effect[3];
            mutual1.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                2, IntentType.Status_Frail, Slots.Front);
            mutual1.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyConstrictedSlotEffect>(),
                1, IntentType.Field_Constricted, Slots.Front);
            mutual1.effects[2] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.Self);
            mutual1.visuals = LoadedAssetsHandler.GetEnemy("UnfinishedHeir_BOSS").abilities[1].ability.visuals;
            mutual1.animationTarget = Slots.Front;

            Ability mutual2 = mutual1.Duplicate();
            mutual2.name = "Watch them Decay";
            mutual2.description = "Apply 3 frail to Opposing enemy. Apply 2 Constricted to Opposing enemy Position. Heal this party member 4.";
            mutual2.effects[0]._entryVariable = 3;
            mutual2.effects[1]._entryVariable = 2;
            mutual2.effects[2]._entryVariable = 4;

            Ability mutual3 = mutual1.Duplicate();
            mutual3.name = "Watch them Disintegrate";
            mutual3.description = "Apply 3 frail to Opposing enemy. Apply 3 Constricted to Opposing enemy Position. Heal this party member 6.";
            mutual3.effects[0]._entryVariable = 3;
            mutual3.effects[1]._entryVariable = 3;
            mutual3.effects[2]._entryVariable = 6;

            pake.levels = new CharacterRankedData[4];
            pake.AddLevel(11, new Ability[3] { scratches, dust, mutual }, 0);
            pake.AddLevel(15, new Ability[3] { scratches1, dust1, mutual1 }, 1);
            pake.AddLevel(19, new Ability[3] { scratches2, dust2, mutual2 }, 2);
            pake.AddLevel(23, new Ability[3] { scratches3, dust3, mutual3 }, 3);
            pake.AddCharacter();

            Character rodrigues = new Character();

            rodrigues.name = "Rodrigues";
            rodrigues.entityID = (EntityIDs)677034;
            rodrigues.healthColor = Pigments.Purple;
            rodrigues.passives = new BasePassiveAbilitySO[0] {  };
            rodrigues.menuChar = true;
            rodrigues.usesAllAbilities = false;
            rodrigues.walksInOverworld = true;
            rodrigues.isSecret = false;
            rodrigues.isSupport = false;
            Debug.Log("Rodrigues attributes loaded");

            rodrigues.hurtSound = LoadedAssetsHandler.GetCharcater("Arnold_CH").damageSound;
            rodrigues.deathSound = LoadedAssetsHandler.GetCharcater("Arnold_CH").damageSound;


            rodrigues.frontSprite = ResourceLoader.LoadSprite("RodriguesFront");
            
            rodrigues.backSprite = ResourceLoader.LoadSprite("RodriguesBack");

            rodrigues.overworldSprite = ResourceLoader.LoadSprite("RodriguesOverworld", 32, new Vector2(0.5f, 0));

            rodrigues.lockedSprite = ResourceLoader.LoadSprite("RodriguesLocked");

            rodrigues.unlockedSprite = ResourceLoader.LoadSprite("RodriguesUnlocked");


            Ability duel = new Ability();
            duel.name = "Precarious Duel";
            duel.sprite = ResourceLoader.LoadSprite("SixshooterIcon");
            duel.description = "Deal 6 Damage to Opposing enemy.";
            duel.cost = new ManaColorSO[2] { Pigments.Red, Pigments.SplitPigment(Pigments.Red, Pigments.Yellow) };
            duel.effects = new Effect[1];
            duel.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            duel.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[0].ability.visuals;
            duel.animationTarget = Slots.Front; ;


            Ability duel1 = duel.Duplicate();
            duel1.name = "Shakey Duel";
            duel1.description = "Deal 8 Damage to Opposing enemy.";
            duel1.effects[0]._entryVariable = 8;

            Ability duel2 = duel.Duplicate();
            duel2.name = "Climactic Duel";
            duel2.description = "Deal 10 Damage to Opposing enemy.";
            duel2.effects[0]._entryVariable = 10;

            Ability duel3 = duel.Duplicate();
            duel3.name = "Fated Duel";
            duel3.description = "Deal 12 Damage to Opposing enemy.";
            duel3.effects[0]._entryVariable = 12;

            AddPassiveEffect addconfuse = ScriptableObject.CreateInstance<AddPassiveEffect>();
            addconfuse._passiveToAdd = Passives.Confusion;


            Ability blade = new Ability();
            blade.name = "Panicked Blade";
            blade.sprite = ResourceLoader.LoadSprite("BladeIcon");
            blade.description = "Deal 1-4 Damage to Opposing enemy. Apply 0-2 Scars to Opposing enemy. Move Left or Right.";
            blade.cost = new ManaColorSO[3] { Pigments.SplitPigment(Pigments.Red, Pigments.Yellow), Pigments.SplitPigment(Pigments.Red, Pigments.Yellow), Pigments.Red };
            blade.effects = new Effect[5];
            blade.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Front);
            blade.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                4, IntentType.Damage_3_6, Slots.Front);
            blade.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(),
                1, IntentType.Status_Scars, Slots.Front, Conditions.Chance(33));
            blade.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(),
                1, null, Slots.Front, Conditions.Chance(33));
            blade.effects[4] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            blade.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[1].ability.visuals;
            blade.animationTarget = Slots.Front;


            Ability blade1 = blade.Duplicate();
            blade1.name = "Unexpected Blade";
            blade1.description = "Deal 2-7 Damage to Opposing enemy. Apply 0-2 Scars to Opposing enemy. Move Left or Right.";
            blade1.effects[0]._entryVariable = 2;
            blade1.effects[1]._entryVariable = 7;
            blade1.effects[1]._intent = IntentType.Damage_7_10;

            Ability blade2 = blade.Duplicate();
            blade2.name = "Risky Blade";
            blade2.description = "Deal 3-10 Damage to Opposing enemy. Apply 1-2 Scars to Opposing enemy. Move Left or Right.";
            blade2.effects[0]._entryVariable = 3;
            blade2.effects[1]._entryVariable = 10;
            blade2.effects[2]._condition = Conditions.Chance(100);
            blade2.effects[3]._condition = Conditions.Chance(50);
            blade2.effects[1]._intent = IntentType.Damage_7_10;

            Ability blade3 = blade.Duplicate();
            blade3.name = "Piercing Blade";
            blade3.description = "Deal 4-13 Damage to Opposing enemy. Apply 1-2 Scars to Opposing enemy. Move Left or Right.";
            blade1.effects[0]._entryVariable = 4;
            blade3.effects[1]._entryVariable = 13;
            blade3.effects[2]._condition = Conditions.Chance(100);
            blade3.effects[3]._condition = Conditions.Chance(50);
            blade3.effects[1]._intent = IntentType.Damage_11_15;

            Ability gambit = new Ability();
            gambit.name = "Nomad's Gambit";
            gambit.sprite = ResourceLoader.LoadSprite("GambitIcon");
            gambit.description = "Move Left or Right. 70% to attack Opposing enemy for 10.";
            gambit.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            gambit.effects = new Effect[2];
            gambit.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            gambit.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_11_15, Slots.Front, Conditions.Chance(70));
            gambit.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[2].ability.visuals;
            gambit.animationTarget = Slots.Front;


            Ability gambit1 = gambit.Duplicate();
            gambit1.name = "Ranger's Gambit";
            gambit1.description = "Move Left or Right. 75% to attack Opposing enemy for 13.";
            gambit1.effects[1]._entryVariable = 13;
            gambit1.effects[1]._condition = Conditions.Chance(75);


            Ability gambit2 = gambit.Duplicate();
            gambit2.name = "Pistolero's Gambit";
            gambit2.description = "Move Left or Right. 80% to attack Opposing enemy for 16.";
            gambit2.effects[1]._entryVariable = 16;
            gambit2.effects[1]._intent = IntentType.Damage_16_20;
            gambit2.effects[1]._condition = Conditions.Chance(80);


            Ability gambit3 = gambit2.Duplicate();
            gambit3.name = "Deadeye's Gambit";
            gambit3.description = "Move Left or Right. 85% to attack Opposing enemy for 19.";
            gambit3.effects[1]._entryVariable = 19;
            gambit3.effects[1]._intent = IntentType.Damage_16_20;
            gambit3.effects[1]._condition = Conditions.Chance(85);

            rodrigues.levels = new CharacterRankedData[4];
            rodrigues.AddLevel(15, new Ability[3] { duel, blade, gambit }, 0);
            rodrigues.AddLevel(17, new Ability[3] { duel1, blade1, gambit1 }, 1);
            rodrigues.AddLevel(19, new Ability[3] { duel2, blade2, gambit2 }, 2);
            rodrigues.AddLevel(21, new Ability[3] { duel3, blade3, gambit3 }, 3);
            rodrigues.AddCharacter();

            Character dian = new Character();

            dian.name = "Dian";
            dian.entityID = (EntityIDs)344760;
            dian.healthColor = Pigments.Purple;
            dian.passives = new BasePassiveAbilitySO[1] { LoadedAssetsHandler.GetCharcater("MiniMordrake_CH").passiveAbilities[0] };
            dian.menuChar = true;
            dian.usesAllAbilities = false;
            dian.walksInOverworld = true;
            dian.isSecret = false;
            dian.isSupport = false;
            dian.usesBaseAbility = true;
            Debug.Log("Dian attributes loaded");

            dian.hurtSound = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").damageSound;
            dian.deathSound = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").deathSound;


            dian.frontSprite = ResourceLoader.LoadSprite("DianFront");

            dian.backSprite = ResourceLoader.LoadSprite("DianBack");

            dian.overworldSprite = ResourceLoader.LoadSprite("DianOverworld", 32, new Vector2(0.5f, 0));

            dian.lockedSprite = ResourceLoader.LoadSprite("DianLocked");

            dian.unlockedSprite = ResourceLoader.LoadSprite("DianUnlocked");


            AddPassiveEffect infest = ScriptableObject.CreateInstance<AddPassiveEffect>();
            infest._passiveToAdd = LoadedAssetsHandler.GetCharcater("MiniMordrake_CH").passiveAbilities[0];

            RemovePassiveEffect uninfest = ScriptableObject.CreateInstance<RemovePassiveEffect>();
            uninfest._passiveToRemove = PassiveAbilityTypes.Infestation;

            ChangeToRandomHealthColorEffect healthchange = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            healthchange._healthColors = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Purple, Pigments.Yellow };

            RandomHealBetweenPreviousAndEntryEffect dianheal = ScriptableObject.CreateInstance<RandomHealBetweenPreviousAndEntryEffect>();
            dianheal._directHeal = true;

            Ability vaccine = new Ability();
            vaccine.name = "Untested Vaccination";
            vaccine.sprite = ResourceLoader.LoadSprite("VaccineIcon");
            vaccine.description = "Heal the left ally 0-3 health, add 1 infestation. Randomize their health colour.";
            vaccine.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Blue, Pigments.Blue };
            vaccine.effects = new Effect[4];
            vaccine.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null , Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine.effects[1] = new Effect(dianheal,
                3, IntentType.Heal_1_4, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine.effects[2] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine.effects[3] = new Effect(healthchange,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[2].ability.visuals;
            vaccine.animationTarget = Slots.SlotTarget(new int[1] { 0 }, true);


            Ability infect = new Ability();
            infect.name = "Unwieldy Infection";
            infect.sprite = ResourceLoader.LoadSprite("InfectIcon");
            infect.description = "Attack the Opposing enemy for 3 Damage twice. Remove all infestation from the Opposing enemy.";
            infect.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Blue };
            infect.effects = new Effect[3];
            infect.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_1_2, Slots.Front);
            infect.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_1_2, Slots.Front);
            infect.effects[2] = new Effect(uninfest,
                1, IntentType.Misc, Slots.Front);
            infect.visuals = LoadedAssetsHandler.GetEnemy("Wringle_EN").abilities[1].ability.visuals;
            infect.animationTarget = Slots.Front;


            Ability incubate = new Ability();
            incubate.name = "Hostile Incubation";
            incubate.sprite = ResourceLoader.LoadSprite("IncubateIcon");
            incubate.description = "Attack the Opposing enemy for 5 damage. Adds 1-2 infestation to the opposing enemy.";
            incubate.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Yellow };
            incubate.effects = new Effect[3];
            incubate.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            incubate.effects[1] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.Front);
            incubate.effects[2] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.Front);
            incubate.effects[2]._condition = Conditions.Chance(50);
            incubate.visuals = LoadedAssetsHandler.GetEnemy("Zeitgeist_EN").abilities[0].ability.visuals;
            incubate.animationTarget = Slots.Front;


            Ability vaccine1 = vaccine.Duplicate();
            vaccine1.name = "Makeshift Vaccine";
            vaccine1.description = "Heal the left ally 0-5 health, add 1 infestation. Randomize their health colour.";
            vaccine1.effects[1]._entryVariable = 5;

            Ability vaccine2 = new Ability();
            vaccine2.name = "Effective Vaccine";
            vaccine2.sprite = ResourceLoader.LoadSprite("VaccineIcon");
            vaccine2.description = "Heal the left ally 0-7 health, add 2 infestation. Randomize their health colour.";
            vaccine2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            vaccine2.effects = new Effect[5];
            vaccine2.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine2.effects[1] = new Effect(dianheal,
                3, IntentType.Heal_1_4, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine2.effects[2] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine2.effects[3] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine2.effects[4] = new Effect(healthchange,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[1] { -1 }, true));
            vaccine2.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[2].ability.visuals;
            vaccine2.animationTarget = Slots.SlotTarget(new int[1] { 0 }, true);

            Ability vaccine3 = vaccine2.Duplicate();
            vaccine3.name = "Perfected Vaccine";
            vaccine3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Blue };
            vaccine3.description = "Heal the left ally 0-9 health, add 2 infestation. Randomize their health colour.";
            vaccine3.effects[1]._entryVariable = 9;
            vaccine3.effects[2]._entryVariable = 1;

            Ability infect1 = infect.Duplicate();
            infect1.name = "Spontaneous Infection";
            infect1.description = "Attack the Opposing enemy for 4 Damage twice. Remove any infestation from the Opposing.";
            infect1.effects[0]._entryVariable = 4;
            infect1.effects[1]._entryVariable = 4;

            Ability infect2 = infect.Duplicate();
            infect2.name = "Harmful Infection";
            infect2.description = "Attack the Opposing enemy for 5 Damage twice. Remove any infestation from the Opposing.";
            infect2.effects[0]._entryVariable = 5;
            infect2.effects[1]._entryVariable = 5;

            Ability infect3 = infect.Duplicate();
            infect3.name = "Unstable Infection";
            infect3.description = "Attack the Opposing enemy for 6 Damage twice. Remove any infestation from the Opposing.";
            infect3.effects[0]._entryVariable = 6;
            infect3.effects[1]._entryVariable = 6;

            Ability incubate1 = incubate.Duplicate();
            incubate1.name = "Fertile Incubation";
            incubate1.description = "Attack the Opposing enemy for 7 damage. Adds 1-2 infestation to the opposing enemy.";
            incubate1.effects[0]._entryVariable = 7;
            incubate1.effects[2]._condition = Conditions.Chance(50);

            Ability incubate2 = incubate.Duplicate();
            incubate2.name = "Optimal Incubation";
            incubate2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            incubate2.description = "Attack the Opposing enemy for 9 damage. Adds 2 infestation to the opposing enemy.";
            incubate2.effects[0]._entryVariable = 9;
            incubate2.effects[2]._condition = Conditions.Chance(100);

            Ability incubate3 = incubate.Duplicate();
            incubate3.name = "Ideal Incubation";
            incubate3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            incubate3.description = "Attack the Opposing enemy for 11 damage. Adds 2-3 infestation to the opposing enemy.";
            incubate3.effects[0]._entryVariable = 11;
            incubate3.effects[1]._entryVariable = 2;
            incubate3.effects[2]._condition = Conditions.Chance(50);


            dian.levels = new CharacterRankedData[4];
            dian.AddLevel(16, new Ability[3] { vaccine, infect, incubate }, 0);
            dian.AddLevel(19, new Ability[3] { vaccine1, infect1, incubate1 }, 1);
            dian.AddLevel(22, new Ability[3] { vaccine2, infect2, incubate2 }, 2);
            dian.AddLevel(25, new Ability[3] { vaccine3, infect3, incubate3 }, 3);
            dian.AddCharacter();

            GenerateRandomManaBetweenEffect leahmix = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            leahmix.possibleMana = new ManaColorSO[1] { Pigments.Purple };

            Ability mix = new Ability();
            mix.name = "Mix the Hues";
            mix.sprite = ResourceLoader.LoadSprite("MixIcon");
            mix.description = "Produce 2 Purple Pigment. 75% chance to Refresh this party member's ability usage.";
            mix.cost = new ManaColorSO[2] {Pigments.Red, Pigments.Blue };
            mix.effects = new Effect[2];
            mix.effects[0] = new Effect(leahmix,
                2, IntentType.Damage_3_6, Slots.Self);
            mix.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            mix.effects[1]._condition = Conditions.Chance(75);
            mix.visuals = LoadedAssetsHandler.GetEnemy("Spoggle_Resonant_EN").abilities[2].ability.visuals;
            mix.animationTarget = Slots.Self;

            
            Character leah = new Character();

            leah.name = "Leah";
            leah.entityID = (EntityIDs)445972;
            leah.healthColor = Pigments.Purple;
            leah.passives = new BasePassiveAbilitySO[1] { Passives.Leaky };
            leah.menuChar = true;
            leah.usesAllAbilities = false;
            leah.walksInOverworld = true;
            leah.isSecret = false;
            leah.isSupport = false;
            leah.baseAbility = mix;
            leah.usesBaseAbility = true;
            Debug.Log("Leah attributes loaded");

            leah.hurtSound = LoadedAssetsHandler.GetCharcater("Rags_CH").damageSound;
            leah.deathSound = LoadedAssetsHandler.GetCharcater("Rags_CH").deathSound;


            leah.frontSprite = ResourceLoader.LoadSprite("LeahFront");
            leah.backSprite = ResourceLoader.LoadSprite("LeahBack");
            leah.overworldSprite = ResourceLoader.LoadSprite("LeahOverworld", 32, new Vector2(0.5f, 0));
            leah.lockedSprite = ResourceLoader.LoadSprite("LeahLocked");
            leah.unlockedSprite = ResourceLoader.LoadSprite("LeahUnlocked");

            ChangeToRandomHealthColorEffect greenchange = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            greenchange._healthColors = new ManaColorSO[1] { Pigments.Green };

            Ability splatter = new Ability();
            splatter.name = "Reckless Splatter";
            splatter.sprite = ResourceLoader.LoadSprite("SplatterIcon");
            splatter.description = "Attack Opposing enemy for 7 Damage and attack left and right enemies for 3 indirect damage.";
            splatter.cost = new ManaColorSO[3] { Pigments.Purple, Pigments.Purple, Pigments.Red };
            splatter.effects = new Effect[2];
            splatter.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                7, IntentType.Damage_7_10, Slots.Front);
            splatter.effects[1] = new Effect(indirect,
                3, IntentType.Damage_3_6, Slots.LeftRight);
            splatter.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[2].ability.visuals;
            splatter.animationTarget = Slots.FrontLeftRight;

            Ability splatter1 = new Ability();
            splatter1.name = "Plentiful Splatter";
            splatter1.sprite = ResourceLoader.LoadSprite("SplatterIcon");
            splatter1.description = "Attack Opposing enemy for 8 Damage and attack left and right enemies for 4 indirect damage.";
            splatter1.cost = new ManaColorSO[3] { Pigments.Purple, Pigments.Purple, Pigments.Red };
            splatter1.effects = new Effect[2];
            splatter1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            splatter1.effects[1] = new Effect(indirect,
                4, IntentType.Damage_3_6, Slots.LeftRight);
            splatter1.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[2].ability.visuals;
            splatter1.animationTarget = Slots.FrontLeftRight;

            Ability splatter2 = new Ability();
            splatter2.name = "Precise Splatter";
            splatter2.sprite = ResourceLoader.LoadSprite("SplatterIcon");
            splatter2.description = "Attack Opposing enemy for 9 Damage and attack left and right enemies for 5 indirect damage.";
            splatter2.cost = new ManaColorSO[3] { Pigments.Purple, Pigments.Purple, Pigments.Red };
            splatter2.effects = new Effect[2];
            splatter2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                9, IntentType.Damage_7_10, Slots.Front);
            splatter2.effects[1] = new Effect(indirect,
                5, IntentType.Damage_3_6, Slots.LeftRight);
            splatter2.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[2].ability.visuals;
            splatter2.animationTarget = Slots.FrontLeftRight;

            Ability splatter3 = new Ability();
            splatter3.name = "Masterful Splatter";
            splatter3.sprite = ResourceLoader.LoadSprite("SplatterIcon");
            splatter3.description = "Attack Opposing enemy for 10 Damage and attack left and right enemies for 6 indirect damage.";
            splatter3.cost = new ManaColorSO[3] { Pigments.Purple, Pigments.SplitPigment(Pigments.Purple, Pigments.Red), Pigments.Red };
            splatter3.effects = new Effect[2];
            splatter3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            splatter3.effects[1] = new Effect(indirect,
                6, IntentType.Damage_3_6, Slots.LeftRight);
            splatter3.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[2].ability.visuals;
            splatter3.animationTarget = Slots.FrontLeftRight;

            ConsumeColorManaEffect Purplecon = ScriptableObject.CreateInstance<ConsumeColorManaEffect>();
            Purplecon.mana = Pigments.Purple;

            DamageEffect inspodam = ScriptableObject.CreateInstance<DamageEffect>();
            inspodam._usePreviousExitValue = true;
            inspodam._indirect = true;

            Ability inspire = new Ability();
            inspire.name = "Brief Inspiration";
            inspire.sprite = ResourceLoader.LoadSprite("BreatheIcon");
            inspire.description = "Deal 4 damage to the opposing enemy. Attempt to consume all Purple pigment from the pigment tray. Deal an additional 1 indirect damage for each pigment consumed.";
            inspire.cost = new ManaColorSO[2] { Pigments.SplitPigment(Pigments.Purple, Pigments.Yellow), Pigments.Yellow };
            inspire.effects = new Effect[3];
            inspire.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                4, IntentType.Damage_3_6, Slots.Front);
            inspire.effects[1] = new Effect(Purplecon,
                10, IntentType.Mana_Consume, Slots.Self);
            inspire.effects[2] = new Effect(inspodam,
                1, null, Slots.Front);
            inspire.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            inspire.animationTarget = Slots.Front;

            Ability inspire1 = new Ability();
            inspire1.name = "Quaint Inspiration";
            inspire1.sprite = ResourceLoader.LoadSprite("BreatheIcon");
            inspire1.description = "Deal 5 damage to the opposing enemy. Attempt to consume all Purple pigment from the pigment tray. Deal an additional 2 indirect damage for each pigment.";
            inspire1.cost = new ManaColorSO[2] { Pigments.SplitPigment(Pigments.Purple, Pigments.Yellow), Pigments.Yellow };
            inspire1.effects = new Effect[3];
            inspire1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            inspire1.effects[1] = new Effect(Purplecon,
                10, IntentType.Mana_Consume, Slots.Self);
            inspire1.effects[2] = new Effect(inspodam,
                2, null, Slots.Front);
            inspire1.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            inspire1.animationTarget = Slots.Front;

            Ability inspire2 = new Ability();
            inspire2.name = "Deep Inspiration";
            inspire2.sprite = ResourceLoader.LoadSprite("BreatheIcon");
            inspire2.description = "Deal 6 damage to the opposing enemy. Attempt to consume all Purple pigment from the pigment tray. Deal an additional 2 indirect damage for each pigment consumed.";
            inspire2.cost = new ManaColorSO[2] { Pigments.SplitPigment(Pigments.Purple, Pigments.Yellow), Pigments.Yellow };
            inspire2.effects = new Effect[3];
            inspire2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            inspire2.effects[1] = new Effect(Purplecon,
                10, IntentType.Mana_Consume, Slots.Self);
            inspire2.effects[2] = new Effect(inspodam,
                2, null, Slots.Front);
            inspire2.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            inspire2.animationTarget = Slots.Front;

            Ability inspire3 = new Ability();
            inspire3.name = "Fulfilling Inspiration";
            inspire3.sprite = ResourceLoader.LoadSprite("BreatheIcon");
            inspire3.description = "Deal 7 damage to the opposing enemy. Attempt to consume all Purple pigment from the pigment tray. Deal an additional 3 indirect damage for each pigment consumed.";
            inspire3.cost = new ManaColorSO[2] { Pigments.SplitPigment(Pigments.Purple, Pigments.Yellow), Pigments.Yellow };
            inspire3.effects = new Effect[3];
            inspire3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                7, IntentType.Damage_7_10, Slots.Front);
            inspire3.effects[1] = new Effect(Purplecon,
                10, IntentType.Mana_Consume, Slots.Self);
            inspire3.effects[2] = new Effect(inspodam,
                3, null, Slots.Front);
            inspire3.visuals = LoadedAssetsHandler.GetEnemy("Visage_Mother_EN").abilities[0].ability.visuals;
            inspire3.animationTarget = Slots.Front;

            ConsumeRandomManaEffect fullconsume = ScriptableObject.CreateInstance<ConsumeRandomManaEffect>();

            Ability wash = new Ability();
            wash.name = "Wash the Palette";
            wash.sprite = ResourceLoader.LoadSprite("WashIcon2");
            wash.description = "Consume all Pigment from the Pigment Tray. Apply 2 shield to all ally positions.";
            wash.cost = new ManaColorSO[2] { Pigments.Purple, Pigments.Blue };
            wash.effects = new Effect[2];
            wash.effects[0] = new Effect(fullconsume,
                20, IntentType.Mana_Consume, Slots.Self);
            wash.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                2, IntentType.Other_Refresh, Slots.SlotTarget(new int[9] { -4, -3, -2, -1, 0, 1, 2, 3, 4 }, true));
            wash.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            wash.animationTarget = Slots.Front;

            Ability wash1 = wash.Duplicate();
            wash1.name = "Cleanse the Palette";
            wash1.description = "Consume all Pigment from the Pigment Tray. Apply 3 shield to all ally positions";
            wash1.effects[1]._entryVariable = 3;

            Ability wash2 = wash.Duplicate();
            wash2.name = "Rinse the Palette";
            wash2.description = "Consume all Pigment from the Pigment Tray. Apply 4 shield to all ally positions";
            wash2.effects[1]._entryVariable = 4;

            Ability wash3 = wash.Duplicate();
            wash3.name = "Purify the Palette";
            wash3.description = "Consume all Pigment from the Pigment Tray. Apply 5 shield to all ally positions";
            wash3.effects[1]._entryVariable = 5;


            leah.levels = new CharacterRankedData[4];
            leah.AddLevel(16, new Ability[3] { splatter, inspire, wash }, 0);
            leah.AddLevel(19, new Ability[3] { splatter1, inspire1, wash1 }, 1);
            leah.AddLevel(22, new Ability[3] { splatter2, inspire2, wash2 }, 2);
            leah.AddLevel(25, new Ability[3] { splatter3, inspire3, wash3 }, 3);
            leah.AddCharacter();
            

            PerformEffectPassiveAbility OilEssenceDon = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            OilEssenceDon._passiveName = "Oil Essence";
            OilEssenceDon.passiveIcon = ResourceLoader.LoadSprite("OilEssence");
            OilEssenceDon.type = (PassiveAbilityTypes)94532;
            OilEssenceDon._enemyDescription = "This shouldn't be on an enemy.";
            OilEssenceDon._characterDescription = "Allows lucky pigment to be toggled to Oil.";

            OilEssenceDon.doesPassiveTriggerInformationPanel = false;

            LuckyBlueColorSetEffect OilEs = ScriptableObject.CreateInstance<LuckyBlueColorSetEffect>();
            OilEs._luckyColor = Oil;

            OilEssenceDon.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(OilEs, 1, null, Slots.Self) });
            OilEssenceDon._triggerOn = new TriggerCalls[1] { TriggerCalls.OnCombatStart };

            Ability lightup = new Ability();
            lightup.name = "Light it Up";
            lightup.sprite = ResourceLoader.LoadSprite("LightUpIcon");
            lightup.description = "Apply 1 fire and deal 2 indirect fire damage to the opposing enemy.";
            lightup.cost = new ManaColorSO[2] { Pigments.Red, Pigments.SplitPigment(Pigments.Red, Pigments.Yellow) };
            lightup.effects = new Effect[2];
            lightup.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(),
                1, IntentType.Field_Fire, Slots.Front);
            lightup.effects[1] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(),
                2, IntentType.Damage_3_6, Slots.Front);
            lightup.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Clotted_EN").abilities[2].ability.visuals;
            lightup.animationTarget = Slots.Front;


            Character donnie = new Character();

            donnie.name = "Donnie";
            donnie.entityID = (EntityIDs)963357;
            donnie.healthColor = Oil;
            donnie.passives = new BasePassiveAbilitySO[1] { OilEssenceDon };
            donnie.menuChar = true;
            donnie.usesAllAbilities = false;
            donnie.walksInOverworld = true;
            donnie.isSecret = false;
            donnie.isSupport = false;
            donnie.baseAbility = lightup;
            donnie.usesBaseAbility = true;
            Debug.Log("donnie attributes loaded");

            donnie.hurtSound = LoadedAssetsHandler.GetCharcater("Burnout_CH").damageSound;
            donnie.deathSound = LoadedAssetsHandler.GetCharcater("Burnout_CH").deathSound;

            donnie.frontSprite = ResourceLoader.LoadSprite("DonnieFront");
            donnie.backSprite = ResourceLoader.LoadSprite("DonnieBack");
            donnie.overworldSprite = ResourceLoader.LoadSprite("DonnieOverworld", 32, new Vector2(0.5f, 0));
            donnie.lockedSprite = ResourceLoader.LoadSprite("DonnieLocked");
            donnie.unlockedSprite = ResourceLoader.LoadSprite("DonnieUnlocked");


            Ability fingergun = new Ability();
            fingergun.name = "Slimy Fingerguns";
            fingergun.sprite = ResourceLoader.LoadSprite("FingerGunsIcon");
            fingergun.description = "Deal 2 indirect fire damage and apply 2 Oil-Slicked to Left and Right Enemies.";
            fingergun.cost = new ManaColorSO[3] { Oil, Oil, Pigments.Red };
            fingergun.effects = new Effect[2];
            fingergun.effects[0] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(),
                2, IntentType.Damage_3_6, Slots.LeftRight);
            fingergun.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.LeftRight);
            fingergun.visuals = LoadedAssetsHandler.GetCharcater("Anton_CH").rankedData[0].rankAbilities[0].ability.visuals;
            fingergun.animationTarget = Slots.LeftRight;

            Ability fingergun1 = fingergun.Duplicate();
            fingergun1.name = "Greasy Fingerguns";
            fingergun1.description = "Deal 3 indirect fire damage and apply 2 Oil-Slicked to Left and Right Enemies.";
            fingergun1.effects[0]._entryVariable = 3;

            Ability fingergun2 = fingergun.Duplicate();
            fingergun2.name = "Scummy Fingerguns";
            fingergun2.description = "Deal 4 indirect fire damage and apply 3 Oil-Slicked to Left and Right Enemies.";
            fingergun2.effects[0]._entryVariable = 4;
            fingergun2.effects[1]._entryVariable = 3;

            Ability fingergun3 = fingergun.Duplicate();
            fingergun3.name = "Dirtbag Fingerguns";
            fingergun3.description = "Deal 5 indirect fire damage and apply 3 Oil-Slicked to Left and Right Enemies.";
            fingergun3.effects[0]._entryVariable = 5;
            fingergun3.effects[1]._entryVariable = 3;

            Ability desire = new Ability();
            desire.name = "Smoking Desire";
            desire.sprite = ResourceLoader.LoadSprite("DesireIcon");
            desire.description = "Deal 5 Indirect Fire Damage to the opposing enemy. Apply 2 fire to this party member's current position.";
            desire.cost = new ManaColorSO[2] { Oil, Pigments.Red };
            desire.effects = new Effect[2];
            desire.effects[0] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            desire.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(),
                2, IntentType.Field_Fire, Slots.Self);
            desire.visuals = LoadedAssetsHandler.GetCharcater("Burnout_CH").rankedData[0].rankAbilities[1].ability.visuals;
            desire.animationTarget = Slots.Front;

            Ability desire1 = new Ability();
            desire1.name = "Enflamed Desire";
            desire1.sprite = ResourceLoader.LoadSprite("DesireIcon");
            desire1.description = "Deal 6 Indirect Fire Damage to the opposing enemy. 30% Chance to apply 2 Oil-Slicked to the opposing enemy. Apply 2 fire to this party member's current position.";
            desire1.cost = new ManaColorSO[2] { Pigments.SplitPigment(Oil, Pigments.Red), Pigments.Red };
            desire1.effects = new Effect[3];
            desire1.effects[0] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            desire1.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.Front, Conditions.Chance(30));
            desire1.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(),
                2, IntentType.Field_Fire, Slots.Self);
            desire1.visuals = LoadedAssetsHandler.GetCharcater("Burnout_CH").rankedData[0].rankAbilities[1].ability.visuals;
            desire1.animationTarget = Slots.Front;

            Ability desire2 = desire1.Duplicate();
            desire2.name = "Burning Desire";
            desire2.description = "Deal 7 Indirect Fire Damage to the opposing enemy. 40% Chance to apply 2 Oil-Slicked to the opposing enemy. Apply 2 fire to this party member's current position.";
            desire2.effects[1]._condition = Conditions.Chance(40);
            desire2.effects[0]._entryVariable = 7;
            desire2.effects[0]._intent = IntentType.Damage_7_10;
            desire2.effects[2]._entryVariable = 2;

            Ability desire3 = desire1.Duplicate();
            desire3.name = "Raging Desire";
            desire3.description = "Deal 8 Indirect Fire Damage to the opposing enemy. 50% Chance to apply 2 Oil-Slicked to the opposing enemy. Apply 2 fire to this party member's current position.";
            desire3.effects[1]._condition = Conditions.Chance(50);
            desire3.effects[0]._entryVariable = 8;
            desire3.effects[0]._intent = IntentType.Damage_7_10;
            desire3.effects[2]._entryVariable = 2;

            Ability drench = new Ability();
            drench.name = "Drench and Tap";
            drench.sprite = ResourceLoader.LoadSprite("DrenchIcon");
            drench.description = "Deal 2 indirect damage and Apply 2 Oil to the left, right and opposing enemies.";
            drench.cost = new ManaColorSO[2] { Oil, Oil };
            drench.effects = new Effect[2];
            drench.effects[0] = new Effect(indirect,
                2, IntentType.Damage_1_2, Slots.FrontLeftRight);
            drench.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.FrontLeftRight);
            drench.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            drench.animationTarget = Slots.Self;

            Ability drench1 = new Ability();
            drench1.name = "Drench and Hit";
            drench1.sprite = ResourceLoader.LoadSprite("DrenchIcon");
            drench1.description = "Deal 3 indirect damage and Apply 2 Oil to the left, right and opposing enemies.";
            drench1.cost = new ManaColorSO[2] { Oil, Pigments.SplitPigment(Oil, Pigments.Red) };
            drench1.effects = new Effect[2];
            drench1.effects[0] = new Effect(indirect,
                3, IntentType.Damage_3_6, Slots.FrontLeftRight);
            drench1.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.FrontLeftRight);
            drench1.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            drench1.animationTarget = Slots.Self;

            Ability drench2 = new Ability();
            drench2.name = "Drench and Stomp";
            drench2.sprite = ResourceLoader.LoadSprite("DrenchIcon");
            drench2.description = "Deal 4 indirect damage and Apply 2 Oil to the left, right and opposing enemies.";
            drench2.cost = new ManaColorSO[2] { Oil, Pigments.SplitPigment(Oil, Pigments.Red) };
            drench2.effects = new Effect[2];
            drench2.effects[0] = new Effect(indirect,
                4, IntentType.Damage_3_6, Slots.FrontLeftRight);
            drench2.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.FrontLeftRight);
            drench2.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            drench2.animationTarget = Slots.Self;

            Ability drench3 = new Ability();
            drench3.name = "Drench and Destroy";
            drench3.sprite = ResourceLoader.LoadSprite("DrenchIcon");
            drench3.description = "Deal 5 indirect damage and Apply 3 Oil to the left, right and opposing enemies.";
            drench3.cost = new ManaColorSO[2] { Oil, Pigments.SplitPigment(Oil, Pigments.Red) };
            drench3.effects = new Effect[2];
            drench3.effects[0] = new Effect(indirect,
                5, IntentType.Damage_3_6, Slots.FrontLeftRight);
            drench3.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                3, IntentType.Status_OilSlicked, Slots.FrontLeftRight);
            drench3.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
            drench3.animationTarget = Slots.Self;

            donnie.levels = new CharacterRankedData[4];
            donnie.AddLevel(15, new Ability[3] { fingergun, desire, drench }, 0);
            donnie.AddLevel(18, new Ability[3] { fingergun1, desire1, drench1 }, 1);
            donnie.AddLevel(19, new Ability[3] { fingergun2, desire2, drench2 }, 2);
            donnie.AddLevel(22, new Ability[3] { fingergun3, desire3, drench3 }, 3);
            donnie.AddCharacter();

            PerformEffectPassiveAbility BallinPassive = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            BallinPassive._passiveName = "Ballin";
            BallinPassive.passiveIcon = ResourceLoader.LoadSprite("BallinPassiveIcon");
            BallinPassive.type = (PassiveAbilityTypes)94992;
            BallinPassive._enemyDescription = "This shouldn't be on an enemy.";
            BallinPassive._characterDescription = "At the start of every turn, produce 1 basketball.";

            GenerateColorManaEffect ballmake = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
            ballmake.mana = bball;

            BallinPassive.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(ballmake, 1, null, Slots.Self) });
            BallinPassive._triggerOn = new TriggerCalls[1] { TriggerCalls.OnTurnStart };

            PerformEffectPassiveAbility CleanupPassive = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            CleanupPassive._passiveName = "Cleanup";
            CleanupPassive.passiveIcon = ResourceLoader.LoadSprite("CleanupPassiveIcon");
            CleanupPassive.type = (PassiveAbilityTypes)98992;
            CleanupPassive._enemyDescription = "This shouldn't be on an enemy.";
            CleanupPassive._characterDescription = "At the end of each turn, remove all basketballs ";

            ConsumeAllColorManaEffect ballunmake = ScriptableObject.CreateInstance<ConsumeAllColorManaEffect>();
            ballunmake._consumeMana = bball;

            CleanupPassive.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(ballunmake, 10, null, Slots.Self) });
            CleanupPassive._triggerOn = new TriggerCalls[1] { TriggerCalls.OnTurnFinished };

            PerformEffectPassiveAbility PuristPassive = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            PuristPassive._passiveName = "Purist";
            PuristPassive.passiveIcon = ResourceLoader.LoadSprite("PuristPassiveIcon");
            PuristPassive.type = (PassiveAbilityTypes)98111;
            PuristPassive._enemyDescription = "This shouldn't be on an enemy.";
            PuristPassive._characterDescription = "Upon using any wrong pigment, this party member will instantly die.";

            DirectDeathEffect purekill = ScriptableObject.CreateInstance<DirectDeathEffect>();

            PuristPassive.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(purekill, 1, null, Slots.Self) });
            PuristPassive._triggerOn = new TriggerCalls[1] { TriggerCalls.OnWillReceiveCostDamage };

            Character ballin = new Character();

            ballin.name = "Bounce";
            ballin.entityID = (EntityIDs)944537;
            ballin.healthColor = Pigments.Purple;
            ballin.passives = new BasePassiveAbilitySO[3] { BallinPassive, CleanupPassive, PuristPassive };
            ballin.menuChar = true;
            ballin.usesAllAbilities = true;
            ballin.walksInOverworld = true;
            ballin.isSecret = false;
            ballin.isSupport = false;
            ballin.usesBaseAbility = false;
            Debug.Log("Ballin attributes loaded");
            ballin.hurtSound = "event:/BounceDamage";
            ballin.deathSound = "event:/BounceDamage";
            ballin.frontSprite = ResourceLoader.LoadSprite("BounceFront");
            ballin.backSprite = ResourceLoader.LoadSprite("BounceBack");
            ballin.overworldSprite = ResourceLoader.LoadSprite("BounceOverworld", 32, new Vector2(0.5f, 0));
            ballin.lockedSprite = ResourceLoader.LoadSprite("BounceLocked");
            ballin.unlockedSprite = ResourceLoader.LoadSprite("BounceUnlocked");


            Ability backbounce = new Ability();
            backbounce.name = "Unreliable Backbounce";
            backbounce.sprite = ResourceLoader.LoadSprite("BackbounceIcon");
            backbounce.description = "Deal 4 damage to the Opposing Enemy. 50% chance to refresh this Party Member's ability usage. Returns your ball.";
            backbounce.cost = new ManaColorSO[1] { bball };
            backbounce.effects = new Effect[3];
            backbounce.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                4, IntentType.Damage_3_6, Slots.Front);
            backbounce.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(50));
            backbounce.effects[2] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self);

            Ability backbounce1 = new Ability();
            backbounce1.name = "Mischievous Backbounce";
            backbounce1.sprite = ResourceLoader.LoadSprite("BackbounceIcon");
            backbounce1.description = "Deal 5 damage to the Opposing Enemy. 55% chance to refresh this Party Member's ability usage. Returns your ball.";
            backbounce1.cost = new ManaColorSO[1] { bball };
            backbounce1.effects = new Effect[3];
            backbounce1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            backbounce1.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(55));
            backbounce1.effects[2] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self);

            Ability backbounce2 = new Ability();
            backbounce2.name = "Technical Backbounce";
            backbounce2.sprite = ResourceLoader.LoadSprite("BackbounceIcon");
            backbounce2.description = "Deal 6 damage to the Opposing Enemy. 60% chance to refresh this Party Member's ability usage. Returns your ball.";
            backbounce2.cost = new ManaColorSO[1] { bball };
            backbounce2.effects = new Effect[3];
            backbounce2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            backbounce2.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(60));
            backbounce2.effects[2] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self);

            Ability backbounce3 = new Ability();
            backbounce3.name = "Masterful Backbounce";
            backbounce3.sprite = ResourceLoader.LoadSprite("BackbounceIcon");
            backbounce3.description = "Deal 6 damage to the Opposing Enemy. 65% chance to refresh this Party Member's ability usage. Returns your ball.";
            backbounce3.cost = new ManaColorSO[1] { bball };
            backbounce3.effects = new Effect[3];
            backbounce3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                7, IntentType.Damage_7_10, Slots.Front);
            backbounce3.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(65));
            backbounce3.effects[2] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self);

            Ability slamdunk = new Ability();
            slamdunk.name = "Unremarkable Slamdunk";
            slamdunk.sprite = ResourceLoader.LoadSprite("SlamdunkIcon");
            slamdunk.description = "Move left, right or stay in this position. Deal 12 damage to the Opposing Enemy. Refresh this party member's ability usage. 10% chance to return your ball.";
            slamdunk.cost = new ManaColorSO[1] { bball };
            slamdunk.effects = new Effect[4];
            slamdunk.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self, Conditions.Chance(66));
            slamdunk.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            slamdunk.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            slamdunk.effects[3] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(10));

            Ability slamdunk1 = new Ability();
            slamdunk1.name = "Noticeable Slamdunk";
            slamdunk1.sprite = ResourceLoader.LoadSprite("SlamdunkIcon");
            slamdunk1.description = "Move left, right or stay in this position. Deal 14 damage to the Opposing Enemy. Refresh this party member's ability usage. 15% chance to return your ball.";
            slamdunk1.cost = new ManaColorSO[1] { bball };
            slamdunk1.effects = new Effect[4];
            slamdunk1.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self, Conditions.Chance(66));
            slamdunk1.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                14, IntentType.Damage_16_20, Slots.Front);
            slamdunk1.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            slamdunk1.effects[3] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(15));

            Ability slamdunk2 = new Ability();
            slamdunk2.name = "Infamous Slamdunk";
            slamdunk2.sprite = ResourceLoader.LoadSprite("SlamdunkIcon");
            slamdunk2.description = "Move left, right or stay in this position. Deal 16 damage to the Opposing Enemy. Refresh this party member's ability usage. 20% chance to return your ball.";
            slamdunk2.cost = new ManaColorSO[1] { bball };
            slamdunk2.effects = new Effect[4];
            slamdunk2.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self, Conditions.Chance(66));
            slamdunk2.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                16, IntentType.Damage_16_20, Slots.Front);
            slamdunk2.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            slamdunk2.effects[3] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(20));

            Ability slamdunk3 = new Ability();
            slamdunk3.name = "Notorious Slamdunk";
            slamdunk3.sprite = ResourceLoader.LoadSprite("SlamdunkIcon");
            slamdunk3.description = "Move left, right or stay in this position. Deal 18 damage to the Opposing Enemy. Refresh this party member's ability usage. 25% chance to return your ball.";
            slamdunk3.cost = new ManaColorSO[1] { bball };
            slamdunk3.effects = new Effect[4];
            slamdunk3.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self, Conditions.Chance(66));
            slamdunk3.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                18, IntentType.Damage_16_20, Slots.Front);
            slamdunk3.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self);
            slamdunk3.effects[3] = new Effect(ballmake,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(25));

            Ability refreshments = new Ability();
            refreshments.name = "Leftover Refreshments";
            refreshments.sprite = ResourceLoader.LoadSprite("RefreshmentIcon");
            refreshments.description = "Refresh this Party Member's Movement. 30% chance to refresh this party member's ability usage. Apply 3 oil-slicked to this party member.";
            refreshments.cost = new ManaColorSO[1] { Pigments.Blue };
            refreshments.effects = new Effect[3];
            refreshments.effects[0] = new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(),
                1, IntentType.Other_RestoreMovement, Slots.Self);
            refreshments.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(30));
            refreshments.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                3, IntentType.Status_OilSlicked, Slots.Self);

            Ability refreshments1 = new Ability();
            refreshments1.name = "Standard Refreshments";
            refreshments1.sprite = ResourceLoader.LoadSprite("RefreshmentIcon");
            refreshments1.description = "Refresh this Party Member's Movement. 40% chance to refresh this party member's ability usage. Apply 3 oil-slicked to this party member. Heal this party member for 1 health.";
            refreshments1.cost = new ManaColorSO[1] { Pigments.Blue };
            refreshments1.effects = new Effect[4];
            refreshments1.effects[0] = new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(),
                1, IntentType.Other_RestoreMovement, Slots.Self);
            refreshments1.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(30));
            refreshments1.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                3, IntentType.Status_OilSlicked, Slots.Self);
            refreshments1.effects[3] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                1, IntentType.Heal_1_4, Slots.Self);

            Ability refreshments2 = new Ability();
            refreshments2.name = "Refreshing Refreshments";
            refreshments2.sprite = ResourceLoader.LoadSprite("RefreshmentIcon");
            refreshments2.description = "Refresh this Party Member's Movement. 50% chance to refresh this party member's ability usage. Apply 2 oil-slicked to this party member. Heal this party member for 2 health.";
            refreshments2.cost = new ManaColorSO[1] { Pigments.Blue };
            refreshments2.effects = new Effect[4];
            refreshments2.effects[0] = new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(),
                1, IntentType.Other_RestoreMovement, Slots.Self);
            refreshments2.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(50));
            refreshments2.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.Self);
            refreshments2.effects[3] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.Self);

            Ability refreshments3 = new Ability();
            refreshments3.name = "Nutritious Refreshments";
            refreshments3.sprite = ResourceLoader.LoadSprite("RefreshmentIcon");
            refreshments3.description = "Refresh this Party Member's Movement. 60% chance to refresh this party member's ability usage. Apply 2 oil-slicked to this party member. Heal this party member for 3 health.";
            refreshments3.cost = new ManaColorSO[1] { Pigments.Blue };
            refreshments3.effects = new Effect[4];
            refreshments3.effects[0] = new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(),
                1, IntentType.Other_RestoreMovement, Slots.Self);
            refreshments3.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, Conditions.Chance(60));
            refreshments3.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(),
                2, IntentType.Status_OilSlicked, Slots.Self);
            refreshments3.effects[3] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                3, IntentType.Heal_1_4, Slots.Self);

            ballin.levels = new CharacterRankedData[4];
            ballin.AddLevel(13, new Ability[3] { backbounce, slamdunk, refreshments }, 0);
            ballin.AddLevel(15, new Ability[3] { backbounce1, slamdunk1, refreshments1 }, 1);
            ballin.AddLevel(17, new Ability[3] { backbounce2, slamdunk2, refreshments2 }, 2);
            ballin.AddLevel(19, new Ability[3] { backbounce3, slamdunk3, refreshments3 }, 3);
            ballin.AddCharacter();

            PerformEffectPassiveAbility hemochromia = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            hemochromia._passiveName = "Hemochromia";
            hemochromia.passiveIcon = ResourceLoader.LoadSprite("HemochromiaIcon");
            hemochromia.type = (PassiveAbilityTypes)78332;
            hemochromia._enemyDescription = "Upon receiving any kind of damage, randomize this enemy's health colour.";
            hemochromia._characterDescription = "Upon receiving any kind of damage, randomize this party member's health colour.";

            ChangeToRandomHealthColorEffect hemochromix = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            hemochromix._healthColors = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Yellow, Pigments.Purple };

            hemochromia.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(hemochromix, 1, null, Slots.Self) });
            hemochromia._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDamaged };

            Character mercury = new Character();

            mercury.name = "Mercury";
            mercury.entityID = (EntityIDs)837460;
            mercury.healthColor = Pigments.Gray;
            mercury.passives = new BasePassiveAbilitySO[2] { hemochromia, Passives.Dying };
            mercury.menuChar = true;
            mercury.usesAllAbilities = false;
            mercury.walksInOverworld = true;
            mercury.isSecret = false;
            mercury.isSupport = true;

            mercury.hurtSound = LoadedAssetsHandler.GetCharcater("Cranes_CH").damageSound;
            mercury.deathSound = LoadedAssetsHandler.GetCharcater("Cranes_CH").damageSound;

            mercury.frontSprite = ResourceLoader.LoadSprite("MercuryFront");
            mercury.backSprite = ResourceLoader.LoadSprite("MercuryBack");
            mercury.overworldSprite = ResourceLoader.LoadSprite("MercuryOverworld", 32, new Vector2(0.5f, 0));
            mercury.lockedSprite = ResourceLoader.LoadSprite("MercuryLocked");
            mercury.unlockedSprite = ResourceLoader.LoadSprite("MercuryUnlocked");

            GenerateCasterHealthManaEffect hemobleed = ScriptableObject.CreateInstance<GenerateCasterHealthManaEffect>();

            Ability abstain = new Ability();
            abstain.name = "Abstain from Demise";
            abstain.sprite = ResourceLoader.LoadSprite("AbstainIcon");
            abstain.description = "Apply 4 Shield to this party member's current position. 50% Chance to produce one pigment of this party member's health colour.";
            abstain.cost = new ManaColorSO[2] { Pigments.Gray, Pigments.Gray };
            abstain.effects = new Effect[2];
            abstain.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                4, IntentType.Field_Shield, Slots.Self);
            abstain.effects[1] = new Effect(hemobleed,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(50));
            abstain.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[0].ability.visuals;
            abstain.animationTarget = Slots.Self;

            Ability abstain1 = new Ability();
            abstain1.name = "Abstain from Destruction";
            abstain1.sprite = ResourceLoader.LoadSprite("AbstainIcon");
            abstain1.description = "Apply 6 Shield to this party member's current position. 40% Chance to produce one pigment of this party member's health colour.";
            abstain1.cost = new ManaColorSO[2] { Pigments.Gray, Pigments.Gray };
            abstain1.effects = new Effect[2];
            abstain1.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                6, IntentType.Field_Shield, Slots.Self);
            abstain1.effects[1] = new Effect(hemobleed,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(50));
            abstain1.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[0].ability.visuals;
            abstain1.animationTarget = Slots.Self;

            Ability abstain2 = new Ability();
            abstain2.name = "Abstain from Collapse";
            abstain2.sprite = ResourceLoader.LoadSprite("AbstainIcon");
            abstain2.description = "Apply 8 Shield to this party member's current position. 30% Chance to produce one pigment of this party member's health colour.";
            abstain2.cost = new ManaColorSO[2] { Pigments.Gray, Pigments.Gray };
            abstain2.effects = new Effect[2];
            abstain2.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                8, IntentType.Field_Shield, Slots.Self);
            abstain2.effects[1] = new Effect(hemobleed,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(50));
            abstain2.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[0].ability.visuals;
            abstain2.animationTarget = Slots.Self;

            Ability abstain3 = new Ability();
            abstain3.name = "Abstain from Oblivion";
            abstain3.sprite = ResourceLoader.LoadSprite("AbstainIcon");
            abstain3.description = "Apply 10 Shield to this party member's current position. 20% Chance to produce one pigment of this party member's health colour.";
            abstain3.cost = new ManaColorSO[2] { Pigments.Gray, Pigments.Gray };
            abstain3.effects = new Effect[2];
            abstain3.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(),
                10, IntentType.Field_Shield, Slots.Self);
            abstain3.effects[1] = new Effect(hemobleed,
                1, IntentType.Mana_Generate, Slots.Self, Conditions.Chance(50));
            abstain3.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[0].ability.visuals;
            abstain3.animationTarget = Slots.Self;

            Ability claw = new Ability();
            claw.name = "Decaying Claws";
            claw.sprite = ResourceLoader.LoadSprite("ClawIcon");
            claw.description = "Deal 3 indirect damage to the left and right enemies. Randomize this party member's health colour.";
            claw.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Gray };
            claw.effects = new Effect[2];
            claw.effects[0] = new Effect(indirect,
                3, IntentType.Damage_3_6, Slots.LeftRight);
            claw.effects[1] = new Effect(hemochromix,
                1, IntentType.Mana_Randomize, Slots.Self);
            claw.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
            claw.animationTarget = Slots.LeftRight;

            Ability claw1 = new Ability();
            claw1.name = "Sharp Claws";
            claw1.sprite = ResourceLoader.LoadSprite("ClawIcon");
            claw1.description = "Deal 4 indirect damage to the left and right enemies. Randomize this party member's health colour.";
            claw1.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Gray };
            claw1.effects = new Effect[2];
            claw1.effects[0] = new Effect(indirect,
                4, IntentType.Damage_3_6, Slots.LeftRight);
            claw1.effects[1] = new Effect(hemochromix,
                1, IntentType.Mana_Randomize, Slots.Self);
            claw1.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
            claw1.animationTarget = Slots.LeftRight;

            Ability claw2 = new Ability();
            claw2.name = "Scathing Claws";
            claw2.sprite = ResourceLoader.LoadSprite("ClawIcon");
            claw2.description = "Deal 5 indirect damage to the left and right enemies. Randomize this party member's health colour.";
            claw2.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Gray };
            claw2.effects = new Effect[2];
            claw2.effects[0] = new Effect(indirect,
                5, IntentType.Damage_3_6, Slots.LeftRight);
            claw2.effects[1] = new Effect(hemochromix,
                1, IntentType.Mana_Randomize, Slots.Self);
            claw2.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
            claw2.animationTarget = Slots.LeftRight;

            Ability claw3 = new Ability();
            claw3.name = "Spiteful Claws";
            claw3.sprite = ResourceLoader.LoadSprite("ClawIcon");
            claw3.description = "Deal 6 indirect damage to the left, right and opposing enemies. Randomize this party member's health colour.";
            claw3.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Gray };
            claw3.effects = new Effect[2];
            claw3.effects[0] = new Effect(indirect,
                6, IntentType.Damage_3_6, Slots.FrontLeftRight);
            claw3.effects[1] = new Effect(hemochromix,
                1, IntentType.Mana_Randomize, Slots.Self);
            claw3.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
            claw3.animationTarget = Slots.FrontLeftRight;

            ChangeHealthColorByCasterColorEffect hemospike = ScriptableObject.CreateInstance<ChangeHealthColorByCasterColorEffect>();

            Ability indoctrinate = new Ability();
            indoctrinate.name = "Minor Indoctrination";
            indoctrinate.sprite = ResourceLoader.LoadSprite("IndoctrinateIcon");
            indoctrinate.description = "Heal left and right allies 3 health and change their health colours to match this party member's. Deal 1 indirect damage to this party member.";
            indoctrinate.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Yellow };
            indoctrinate.effects = new Effect[3];
            indoctrinate.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                3, IntentType.Heal_1_4, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate.effects[1] = new Effect(hemospike,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate.effects[2] = new Effect(indirect,
                1, IntentType.Damage_1_2, Slots.Self);
            indoctrinate.visuals = LoadedAssetsHandler.GetCharcater("Rags_CH").rankedData[0].rankAbilities[1].ability.visuals;
            indoctrinate.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, true);

            Ability indoctrinate1 = new Ability();
            indoctrinate1.name = "Marking Indoctrination";
            indoctrinate1.sprite = ResourceLoader.LoadSprite("IndoctrinateIcon");
            indoctrinate1.description = "Heal left and right allies 4 health and change their health colours to match this party member's. Deal 1 indirect damage to this party member.";
            indoctrinate1.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Yellow };
            indoctrinate1.effects = new Effect[3];
            indoctrinate1.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                4, IntentType.Heal_1_4, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate1.effects[1] = new Effect(hemospike,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate1.effects[2] = new Effect(indirect,
                1, IntentType.Damage_1_2, Slots.Self);
            indoctrinate1.visuals = LoadedAssetsHandler.GetCharcater("Rags_CH").rankedData[0].rankAbilities[1].ability.visuals;
            indoctrinate1.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, true);

            Ability indoctrinate2 = new Ability();
            indoctrinate2.name = "Scarring Indoctrination";
            indoctrinate2.sprite = ResourceLoader.LoadSprite("IndoctrinateIcon");
            indoctrinate2.description = "Heal left and right allies 5 health and change their health colours to match this party member's. Deal 1 indirect damage to this party member.";
            indoctrinate2.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Yellow };
            indoctrinate2.effects = new Effect[3];
            indoctrinate2.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                5, IntentType.Heal_5_10, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate2.effects[1] = new Effect(hemospike,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate2.effects[2] = new Effect(indirect,
                1, IntentType.Damage_1_2, Slots.Self);
            indoctrinate2.visuals = LoadedAssetsHandler.GetCharcater("Rags_CH").rankedData[0].rankAbilities[1].ability.visuals;
            indoctrinate2.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, true);

            Ability indoctrinate3 = new Ability();
            indoctrinate3.name = "Hypnotic Indoctrination";
            indoctrinate3.sprite = ResourceLoader.LoadSprite("IndoctrinateIcon");
            indoctrinate3.description = "Heal left and right allies 6 health and change their health colours to match this party member's. Deal 1 indirect damage to this party member.";
            indoctrinate3.cost = new ManaColorSO[3] { Pigments.Gray, Pigments.Gray, Pigments.Yellow };
            indoctrinate3.effects = new Effect[3];
            indoctrinate3.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                6, IntentType.Heal_5_10, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate3.effects[1] = new Effect(hemospike,
                1, IntentType.Mana_Randomize, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            indoctrinate3.effects[2] = new Effect(indirect,
                1, IntentType.Damage_1_2, Slots.Self);
            indoctrinate3.visuals = LoadedAssetsHandler.GetCharcater("Rags_CH").rankedData[0].rankAbilities[1].ability.visuals;
            indoctrinate3.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, true);

            mercury.levels = new CharacterRankedData[4];
            mercury.AddLevel(35, new Ability[3] { abstain, claw, indoctrinate }, 0);
            mercury.AddLevel(40, new Ability[3] { abstain1, claw1, indoctrinate1 }, 1);
            mercury.AddLevel(45, new Ability[3] { abstain2, claw2, indoctrinate2 }, 2);
            mercury.AddLevel(50, new Ability[3] { abstain3, claw3, indoctrinate3 }, 3);
            mercury.AddCharacter();


            Debug.Log("Fuck you, Marmo <3");
        }

        public static string AddPaymentValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
        {
            string text = "";
            Color color = Color.blue;
            if (storedValue == ((UnitStoredValueNames)8088135))
            {
                if (value <= 0)
                {
                    return "";
                }
                text = "Current Balance:" + string.Format(" {0}", value); //Change the "+" to a "-" for negative effects
                color = self._rareSTColor; //You can change this to make the value red or blue
            }
            else
            {
                return (orig(self, storedValue, value));
            }
            string str = ColorUtility.ToHtmlStringRGB(color);
            string str2 = "<color=#" + str + ">";
            string str3 = "</color>";
            return str2 + text + str3;

        }
    }
}
