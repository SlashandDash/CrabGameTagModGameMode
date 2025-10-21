using BepInEx;
using BepInEx.IL2CPP;
using BepInEx.IL2CPP.Utils;
using BepInEx.Logging;
using CustomGameModes;
using HarmonyLib;
using SteamworksNative;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameModeInverted
{

    public sealed class CustomGameModeTagMod : CustomGameModes.CustomGameMode
    {


        #region Fields and Properties

        internal static CustomGameModeTagMod Instance;
        //internal static GameModeTag Tag;

        internal Harmony patches;

        public CustomGameModeTagMod() : base
        (
            name: "TagMod",
            description: "• It's tag\n\n• But with less waiting time\n\n• Good luck :)",
            gameModeType: GameModeType.Tag,
            vanillaGameModeType: GameModeType.Tag,
            waitForRoundOverToDeclareSoloWinner: true,

            shortModeTime: 40,
            mediumModeTime: 40,
            longModeTime: 40,

            compatibleMapNames: [
                "Small Beach",
                "Small Containers",
                "Tiny Town",
                "Tiny Town 2",
                "Mini Monke",
            ],

            smallMapPlayers: 5,
            mediumAndSmallMapPlayers: 5,
            largeAndMediumMapPlayers: 5,
            largeMapPlayers: 5
        )
            => Instance = this;


        public override void PreInit()
        {
            patches = Harmony.CreateAndPatchAll(GetType());

        }
        #endregion

        #region Harmony Patches

        static float elapsed;
        static bool roundOver;
        static bool oneUse;

        [HarmonyPatch(typeof(GameMode), nameof(GameMode.Init))]
        [HarmonyPostfix]
        public static void GameModeInitPost(GameMode __instance)
        {
            if (!SteamManager.Instance.IsLobbyOwner() && LobbyManager.Instance.gameMode.modeName.ToString() != "TagMod")
                return;

            roundOver = false;
            oneUse = true;
            elapsed = 0f;
            __instance.freezeTimer.Method_Public_Void_Single_0(3);
        }

        [HarmonyPatch(typeof(GameMode), nameof(GameMode.Update))]
        [HarmonyPostfix]
        public static void GameModeUpdate(GameMode __instance)
        {
            if (!SteamManager.Instance.IsLobbyOwner() && LobbyManager.Instance.gameMode.modeName.ToString() != "TagMod")
                return;

            if (roundOver && oneUse)
            {
                elapsed += Time.deltaTime;

                if (elapsed > 1f && oneUse)
                {
                    oneUse = false;
                    ServerSend.SendGameModeTimer(0.001f, (int)GameManager.Instance.gameMode.modeState);
                }
            }

        }

        [HarmonyPatch(typeof(GameMode), nameof(GameMode.EndRound))]
        [HarmonyPostfix]
        public static void GameModeEnd(GameMode __instance)
        {
            if (!SteamManager.Instance.IsLobbyOwner() && LobbyManager.Instance.gameMode.modeName.ToString() != "TagMod")
                return;

            roundOver = true;
        }


        [HarmonyPatch(typeof(GameServer), nameof(GameServer.ForceGiveWeapon))]
        [HarmonyPrefix]
        public static bool GameServerForceGiveWeapon(int param_1)
        {
            if (LobbyManager.Instance.gameMode.modeName.ToString() == "TagMod")
                return false;

            return true;
        }


        #endregion
        #region Player Utilities
        public static List<ulong> GetAlivePlayers()
        {
            List<ulong> list = new();
            foreach (var player in GameManager.Instance.activePlayers)
            {
                if (player == null || player.Value.dead) continue;
                list.Add(player.Key);
            }
            return list;
        }

        #endregion
    }
}
