// ============================================================
//  JupiterX | Mods/Important.cs
//  Copyright (c) 2026 Jupiterx (@NAuth). All rights reserved.
//
//  This software and its source code are the property of the
//  author. Unauthorized copying, redistribution, modification,
//  or reuse of any part of this project, in whole or in part,
//  without express written permission is strictly prohibited.
//
//  Version: 2.0.0 | By Silent/Ashley/Nova (@s1lnt)
// ============================================================

using ExitGames.Client.Photon;
using GorillaNetworking;
using JupiterX.Managers;
using JupiterX.Menu;
using JupiterX.Notifications;
using JupiterX.Patches;
using Photon.Pun;
using Photon.Realtime;
using PlayFab;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using UnityEngine;
using static JupiterX.Menu.Main;

namespace JupiterX.Mods
{
    public class Important
    {
        public static void QuitGame()
        {
            Prompt("Are you sure you want to exit the game?", () =>
            {
                AntiQuit.enabled = false;
                Application.Quit();
                Process.GetCurrentProcess().Kill();
            });
        }

        public static void AntiAFK()
        {
            if (!Utility.photonNetworkController)
                Utility.photonNetworkController.disableAFKKick = true;
        }

        public static void JoinDiscord()
        {
            Prompt("Would you like to join the JupiterX discord.", () =>
            {
                Application.OpenURL("https://novax.lol/d");
            });
        }

        public static void Reconnect()
        {
            PhotonNetwork.Disconnect();
            Utility.photonNetworkController.AttemptToJoinSpecificRoom(lastRoom);
        }

        public static void ConnectToRegion(string region)
        {
            string currentRegion = PhotonNetwork.CloudRegion;
            if (!string.IsNullOrEmpty(currentRegion))
                currentRegion = currentRegion.Replace("/*", "");
            if (currentRegion != region)
                PhotonNetwork.ConnectToRegion(region);
        }

        private static float lastTime;
        public static void CapFPS(int fps)
        {
            float targetDelta = 1f / fps;
            float elapsed = Time.realtimeSinceStartup - lastTime;

            if (elapsed < targetDelta)
            {
                int sleepMs = Mathf.FloorToInt((targetDelta - elapsed) * 1000);
                if (sleepMs > 0)
                    Thread.Sleep(sleepMs);
            }

            lastTime = Time.realtimeSinceStartup;
        }

        public static void UncapFPS()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = int.MaxValue;
        }

        public static void Leave() =>
            Utility.photonNetworkController.AttemptDisconnect();
        public static void Jrr() =>
            PhotonNetwork.JoinRandomRoom();
        public static void JoinCode(string code) =>
            Utility.photonNetworkController.AttemptToJoinSpecificRoom(code);

        public static void JoinCustomCode() =>
            KeyboardManager.Input("Enter a code you want to join.", s =>
            {
                Utility.photonNetworkController.AttemptToJoinSpecificRoom(s);
            });

        public static void LobbyHop()
        {
            if (PhotonNetwork.InRoom)
                PhotonNetwork.Disconnect();
            PhotonNetwork.JoinRandomRoom();
        }

        private class RoomConfig
        {
            public bool open;
            public string customRoomName;
            public bool maxplayers;
        }

        public static void CreateRoom()
        {
            RoomConfig roomconfig = new RoomConfig();
            prompts.Clear();

            void CreateRoom()
            {
                Hashtable roomprops = new Hashtable();
                roomprops.Add("gameMode", "forestDEFAULTDEFAULTINFECTIOINFECTION");
                RoomOptions roomoptions = new RoomOptions()
                {
                    PublishUserId = true,
                    IsVisible = roomconfig.open,
                    IsOpen = roomconfig.open,
                    MaxPlayers = (byte)(roomconfig.maxplayers ? 255 : 10),
                    CustomRoomProperties = roomprops
                };
                PhotonNetwork.CreateRoom(roomconfig.customRoomName);
            }

            void AskMaxPlayers()
            {
                Prompt("Would you like to use max players or keep default ?", () =>
                {
                    roomconfig.maxplayers = true;
                }, () =>
                {
                    roomconfig.maxplayers = false;
                });
            }

            Prompt("Would you like to create a room ?", () =>
            {
                Prompt("Would you like to use a custom room name ?", () =>
                {
                    KeyboardManager.Input("Enter room name", s =>
                    {
                        roomconfig.customRoomName = s;
                        AskMaxPlayers();
                    });
                }, () =>
                {
                    roomconfig.customRoomName = Generate(4);
                    AskMaxPlayers();
                });
            });
        }

        public static string RandomRoomName(bool bigroomname = false)
        {
            while (true)
            {
                string text = Generate(bigroomname ? 22 : 4);
                if (GorillaComputer.instance.CheckAutoBanListForName(text))
                    return text;
            }
        }

        private static readonly System.Random Random = new System.Random();
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string Generate(int length)
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length));
            StringBuilder result = new StringBuilder(length);
            for (int i = 0; i < length; i++)
                result.Append(Characters[Random.Next(Characters.Length)]);
            return result.ToString();
        }

        public static void DisableNetworkTriggers(bool disable)
        {
            GameObject mountainsBetaTriggers = GameObject.Find("NetworkTriggers/Networking Trigger");
            GameObject hallandspringNetworkTriggers = GameObject.Find("Global/NetworkTriggers/Networking Trigger");
            if (mountainsBetaTriggers != null)
                mountainsBetaTriggers.SetActive(!disable);
            if (hallandspringNetworkTriggers != null)
                hallandspringNetworkTriggers.SetActive(!disable);
        }

        public static void Turning()
        {
            Vector2 axis = Utility.RightJoystickAxis;
            if (axis.x > 0.6f)
                Turn(6f);
            if (axis.x < -0.6f)
                Turn(-6f);
        }

        private static void Turn(float degrees)
        {
            var playerType = Type.GetType("GorillaLocomotion.Player, Assembly-CSharp") ?? Type.GetType("GLocomotion.Player, Assembly-CSharp");
            if (playerType == null)
                return;
            var playerField = playerType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            object playerInstance = playerField?.GetValue(null);
            if (playerInstance == null)
                return;
            var turnMethod = playerType.GetMethod("Turn", BindingFlags.Public | BindingFlags.Instance);
            if (turnMethod == null)
                return;
            turnMethod.Invoke(playerInstance, new object[] { degrees });
        }

        public static void GetTitleData()
        {
            string url = $"https://{PlayFabSettings.TitleId}.playfabapi.com/Client/GetTitleData";
            WebWrapper.PlayFabSend(url, null, new System.Collections.Generic.Dictionary<string, string>()
            {
                { "X-Authorization", PlayFabSettings.staticPlayer.ClientSessionTicket }
            }, callback =>
            {
                if (callback == null || !callback.IsSuccess || string.IsNullOrEmpty(callback.Body))
                {
                    NotificationManager.SendNotification($"GetTitleData failed ({callback?.StatusCode}): {callback?.Error ?? callback?.Body}");
                    return;
                }
                string file = Path.Combine(Utility.MainPath, "PlayFab", "TitleData.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file, callback.Body);
                NotificationManager.SendNotification($"Saved title data to {file}");
            });
        }

        public static void GetCloudscriptFunction(string functionName)
        {
            string url = $"https://{PlayFabSettings.TitleId}.playfabapi.com/Client/ExecuteCloudScript";
            WebWrapper.PlayFabSend(url, new System.Collections.Generic.Dictionary<string, object>()
            {
                { "FunctionName", functionName },
                { "FunctionParameter", new System.Collections.Generic.Dictionary<string, object>() },
                { "GeneratePlayStreamEvent", false }
            }, new System.Collections.Generic.Dictionary<string, string>()
            {
                { "X-Authorization", PlayFabSettings.staticPlayer.ClientSessionTicket }
            }, callback =>
            {
                if (callback == null || !callback.IsSuccess || string.IsNullOrEmpty(callback.Body))
                {
                    NotificationManager.SendNotification($"CloudScript '{functionName}' failed ({callback?.StatusCode}): {callback?.Error ?? callback?.Body}");
                    return;
                }

                if (callback.Body.Contains("\"Error\"") && callback.Body.Contains("\"FunctionName\""))
                    NotificationManager.SendNotification($"'{functionName}' returned an error, saving the response anyway");

                string file = Path.Combine(Utility.MainPath, "PlayFab", "Cloudscripts", $"{functionName}.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file, callback.Body);
                NotificationManager.SendNotification($"Saved response of {functionName} to {file}");
            });
        }
    }
}