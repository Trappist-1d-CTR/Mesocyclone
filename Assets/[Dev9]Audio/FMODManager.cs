using FMOD.Studio;
using FMODUnity;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

namespace Mesocyclone.MesoMod // yknow; FMOD, MesoFMOD, MesoMod? This isn't the modding API btw, that's BepInEx's job
{
    /// <summary>
    /// New and improved music/sfx manager! :D
    /// </summary>
    public class FMODManager : MonoBehaviour // kickass name
    {
        #region Variables

        public static FMODManager Instance { get; private set; }
        private bool InstanceCheckDone;

        public Bus UIBus;
        public Bus WorldBus;
        public Bus MusicBus;

        public int Playing;

        #endregion

        #region Saul

        // say hello to saul, take good care of him
        //I SHALL BANISH HIM TO THE SHADOW REALM AND P-RANK HIM FOR FUN! I SHALL GRIND HIM DOWN UNTIL HIS VERY QUARKS WEEP TO BE SPARED! THE WILL AND MERCY OF GOD SHALL NOT SAVE HIM, HELL WILL STAND HORRIFIED BEFORE MY RUTHLESSNESS, AND V1 SHALL FINALLY TREAT ME WITH THE LOVE AND CARE I DESERVE AS THE PRINCESS I AM!!!     D I E ! ! ! ! !
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////private static SteamAudioListener _saul;public static SteamAudioListener Saul{get{return _saul;}set{if(_saul is not null && value is null)throw new SaulIsMissingOrDead();/*saulisnotsafe - Exactly.*/else _saul=value;/*saulissafe - No.*/}}[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]private static void EnsureListener(){if (Saul is not null) return;/*saulissafe - No.*/Camera camera=Camera.main;if(camera is null){UnityEngine.Debug.LogWarning("JukeBox: no main camera detected for audio listening!!");return;}camera.gameObject.GetOrAddComponent<FMODUnity.StudioListener>();Saul=camera.gameObject.GetOrAddComponent<SteamAudioListener>();} // what the fuck is this

        // NOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
        // WHAT DID PAUL EVER DOO

        /*     
                                                                                                    
                                                                                                    
        =%%=                                                                    #@@@@=.             
     .+@@@@@%.                                                                  @@@#@@@*            
     @@@*-*@@@@@#                                                              .@@#:=@@@#           
     @@##:*++#@@@*   -@@@@@*                                                   .@@**:-=@@-          
     @@@+=.+*#@:@@@-@@@#%@@@+               .... ....                   ...... .%@*@==#*%%-         
     .#@#++:::#@*@@%@@++=+=@@              %@@@--%@@@@:                .+%%#@@@:=@#@=-:.-@%:        
      .%@*+--:-#@@##@+#-*=*@@           -%@@@@@%#@@@@@@@@@@*-          *@@%#@@@@@@:@--.:=*@=        
       :@@.-:--::::==+:+=@@@#        :@@@@@@@@@+==@@@=*##@@@@@@=:      %@*#:=@@@@@@#--:-=+@*        
        +@#---=-:. :---+#@*        .#@@@%=*@@==-...=*-#@@@+=%@@@@#     *@@@#:@-@*@@.=-::+:@#        
        -@@:=::--..:..#-@@.      .+@@@##@@@-:=+====**=---+#-**:#@@%     %@+@.+#++::-:=::*:@%        
         =@@#=.:=..:::@-@*      #@@@@=:==::=*+--*##==#*+---=-.=%+@@@+    @@@-.+*=.:-.::-*:@#        
          @@+#.:-..:=-#-@*     +@@%==-++-.-#@@@@@@@@@@@@--*=-:  +=*@@+   @@@:-::..::..-#=@@=        
          @@@#%--:.--+%#@+    -@@-*-++=:=@@@@@@@@@@@@@@@@@=:-:   -*:@@=  @@@*+-...::.*+=@@*:        
          :@@@=*#--.+@-@@:   +@@==.    -@@@@@=.      .*@@@@@::.   .=:@@- @@@-@*:::=@@.@@@%.         
           :@@@@=@@@@#@@+   =@@=-:    =@@@#:::::. .:::. =@@@@::.   :+=@# -@@@+@@@@=@@@@@.           
             :@@@@@%@@@#    %@:%::  .=@@@=.-++=-..:=++=.. *@@@::.  ::-@@-  *@@@%%@@@@@:             
               +@@@@@@      @@+*-:  -@@@-.-*+-=-=+--::+=. .+@@@.:  :-+@@@:   %@@@@%                 
                            %@.-=. :@@@=.:+= --:-==-.::=:.  =@@#:  :=+@@@-                          
                            %@.-=.:%@@= .-+-:-::+*-.: .=-.  .@@@=  :==@@@=                          
                            %@:--.-@@%  .-+-#@@@@@@@@@*--.   -@@@: .=+@@@-                          
                            @@==-.#@@-  .:*@@@@@@@@@@@@@+.    +@@+  :#+@@:                          
                            %@-*::@@@   -@@@@@#-...:#@@@@@-   .@@@: -+@@-                           
                            =@@:-=@@=  +@@@@+..  ..::.-@@@@*   +@@=:*-@@.                           
                             *@*#+@@.:%@@@#:.          .*@@@@- :@@==:@@=                            
                             :@@=:@@@@@@@-:-::::.   .:::--@@@@@@@@ *@@*.                            
                              #@*+@@@@@#: .::::-::::--:::.:*@@@@@@+@@@                              
                               @@#@**-=.      .::::::..     .-++#=#%@@                              
                               #@@@#@@%=-:                 .:.#@@@@@@#                              
                                @@@@@@@@@+*#*+=--=+=--=+*%**@@@@@%@@*                               
                                      +@@@@@@@@@@@@@@@@@@@@@@@+                                     
                                        .%@@@@@@@@@@@@@@@@@%                                        
                                                                                  

        */

        #endregion

        #region Game References

        public static Rigidbody Player;
        public static Camera PlayerCam;
        public static Light Glare;
        public static SplineContainer[] BerylBounds;

        #endregion

        #region Music Manager

        public struct MusicTrack
        {
            public int AlbumVolume;
            public int Index;
            public string Context;
            public string Type;
            public string Name;
            public string Artist;
        }

        public enum MusicState : byte
        {
            Idle,
            IsStopping,
            IsStarting,
            IsSwitching,
            IsPlaying
        }

        public static class Jukebox
        {
            public static MusicTrack[] OST;
            public static int OSTLength;
            public static EventInstance[] OSTEvents;
            public static int PlayingID;
            public static int SelectedID;
            public static float Delay;

            public static string Scene;
            public static string Biome;
            public static float ThreatLevel;
            public static float LookAtGlare;

            private static bool SceneHasChangedDuringFrame;

            #region Functions

            public static void Run(float deltaTime = 0)
            {
                if (SelectedID != -1 && PlayingID != SelectedID)
                {
                    if (Delay == 0)
                    {
                        Stop(true);
                        _ = OSTEvents[SelectedID].start();
                        PlayingID = SelectedID;
                        //Debug.Log(Delay + " ; " + deltaTime);
                        //Debug.Log(PlayingID);
                    }
                    else
                    {
                        Delay = Mathf.Max(0, Delay - deltaTime);
                    }
                }
            }

            public static void Stop(bool Fade)
            {
                if (PlayingID != -1)
                {
                    _ = OSTEvents[PlayingID].stop(Fade ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
                    PlayingID = -1;
                }
            }

            public static void CheckScene()
            {
                if (SceneHasChangedDuringFrame = Scene != (SceneManager.GetActiveScene().name == "MainMenu" ? "Main Menu" : "Game"))
                {
                    Scene = SceneManager.GetActiveScene().name == "MainMenu" ? "Main Menu" : "Game";
                }
            }

            public static void Assessment()
            {
                if (Scene == "Game" && Player != null)
                {
                    string prevBiome = Biome;
                    Biome = "CSiDunes";
                    if (BerylBounds.Length >= 1)
                        foreach (SplineContainer spline in BerylBounds)
                        {
                            float3 pointPos = new(Player.position.x - spline.transform.position.x, 0, Player.position.z - spline.transform.position.z);
                            if (IsInsideSpline(pointPos, spline.Spline))
                            {
                                Biome = "BerylPlateau";
                                break;
                            }
                        }
                    ThreatLevel = Player.linearVelocity.magnitude / 300f;
                    if (prevBiome != Biome) PickTrack("Scene", "Ambience", 2);

                    bool IsGlareEvent = LookAtGlare >= 1;
                    if (180f - Quaternion.Angle(Glare.transform.rotation, PlayerCam.transform.rotation) <= 25)
                    {
                        if (LookAtGlare != 5) LookAtGlare += Time.deltaTime;
                        if (LookAtGlare > 5) LookAtGlare = 5;
                    }
                    else
                    {
                        if (LookAtGlare > 0) LookAtGlare -= LookAtGlare / 4 * Time.deltaTime;
                    }
                    if (!IsGlareEvent && LookAtGlare >= 1f)
                    {
                        PickTrack("GlareEvent");
                    }
                    else if (IsGlareEvent && LookAtGlare <= 1)
                    {
                        PickTrack("SceneImmediate");
                    }
                }

                if (SceneHasChangedDuringFrame)
                {
                    PickTrack("Scene");
                }
            }

            public static void PickTrack(string Argument = "")
            {
                if (Argument is "Scene" or "SceneImmediate" or "")
                {
                    Stop(Argument is "SceneImmediate");

                    switch (Scene)
                    {
                        case "Main Menu":
                            PickTrack(context: Scene, delay: UnityEngine.Random.Range(0f, 5f));
                            break;

                        case "Game":
                            PickTrack(context: Scene, "Ambience", UnityEngine.Random.Range(5f, 20f));
                            break;

                        default:
                            break;
                    }
                }
                else if (Argument is "GlareEvent")
                {
                    SelectedID = 4; //Bright White Glare
                    Delay = 0;
                    Run();
                }
            }

            public static void PickTrack(string context, string type = "", float delay = 0)
            {
                List<MusicTrack> pickList = new();

                if (type == "Ambience")
                {
                    SelectedID = Biome switch
                    {
                        "BerylPlateau" => 2,
                        "CSiDunes" => 3,
                        _ => 3,
                    };
                }
                else
                {
                    foreach (MusicTrack item in OST)
                    {
                        if (item.Context == context && (type == "" || item.Type == type))
                            pickList.Add(item);
                    }
                    Debug.Log(pickList.Count);
                    SelectedID = pickList[UnityEngine.Random.Range(0, pickList.Count)].Index;
                }

                //Debug.Log(SelectedID + " ; " + delay);

                if (delay == 0)
                    Run();
                else
                    Delay = delay;
            }

            #endregion
        }

        #endregion

        #region Physical Sounds Manager

        public class PhysicalSound
        {
            public string Name;
            public GameObject LinkedObject;
            public EventInstance SoundInstance;

            public PhysicalSound(string name, GameObject physicalObject)
            {
                Name = name;
                LinkedObject = physicalObject;
                SoundInstance = RuntimeManager.CreateInstance("event:/PhysicalObjects/" + name);
            }
        }

        #endregion

        private void Start()
        {
            #region Init

            InstanceCheckDone = false;
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InstanceCheckDone = true;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            #endregion

            #region Get Busses

            UIBus = RuntimeManager.GetBus("Bus:/UI");
            WorldBus = RuntimeManager.GetBus("Bus:/World");
            MusicBus = RuntimeManager.GetBus("Bus:/Music");

            #endregion

            #region Get Music Tracks

            Jukebox.PlayingID = -1;
            Jukebox.SelectedID = -1;
            Jukebox.OSTLength = 5;
            Jukebox.OST = new MusicTrack[Jukebox.OSTLength];
            Jukebox.OSTEvents = new EventInstance[Jukebox.OSTLength];

            #region Music Tracks

            Jukebox.OST[0] = new()
            {
                AlbumVolume = 1, Index = 0,
                Context = "Other", Type = "",
                Name = "Pulled Out By Stars", Artist = "Cup of Jo"
            };
            Jukebox.OST[1] = new()
            {
                AlbumVolume = 1, Index = 1,
                Context = "Main Menu", Type = "",
                Name = "The Pull", Artist = "Cup of Jo"
            };
            Jukebox.OST[2] = new()
            {
                AlbumVolume = 1, Index = 2,
                Context = "Game", Type = "Ambience",
                Name = "Crystalline", Artist = "Cup of Jo"
            };
            Jukebox.OST[3] = new()
            {
                AlbumVolume = 1, Index = 3,
                Context = "Game", Type = "Ambience",
                Name = "Deserted", Artist = "Cup of Jo"
            };
            Jukebox.OST[4] = new()
            {
                AlbumVolume = 1, Index = 4,
                Context = "Game", Type = "Event",
                Name = "Bright White Glare", Artist = "Cup of Jo"
            };

            #endregion

            for (int i = 0; i < Jukebox.OSTLength; i++)
            {
                Jukebox.OSTEvents[i] = RuntimeManager.CreateInstance("event:/Music/" + Jukebox.OST[i].Artist + "/" + Jukebox.OST[i].Name);
            }

            #endregion

            Jukebox.Scene = "";
            _ = WorldBus.setPaused(Time.timeScale == 0);
            _ = MusicBus.setPaused(Time.timeScale == 0);
        }

        private void OnDestroy()
        {
            if (InstanceCheckDone) Instance = null;
        }

        private void Update()
        {
            Jukebox.CheckScene();

            #region Get References

            if (Player == null && Jukebox.Scene == "Game")
            {
                Player = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody>();
                PlayerCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
                Glare = GameObject.FindGameObjectWithTag("GlareLight").GetComponent<Light>();
                GameObject[] boundaries = GameObject.FindGameObjectsWithTag("BerylBoundary");
                BerylBounds = new SplineContainer[boundaries.Length];
                for (int i = 0; i < boundaries.Length; i++)
                {
                    BerylBounds[i] = boundaries[i].GetComponent<SplineContainer>();
                }
            }
            else if (Player != null) Player = null;

            #endregion

            #region Manage Pausing

            _ = WorldBus.getPaused(out bool WorldPaused);
            _ = MusicBus.getPaused(out bool MusicPaused);
            if (Time.timeScale == 0)
            {
                if (!WorldPaused) _ = WorldBus.setPaused(true);
                if (!MusicPaused) _ = MusicBus.setPaused(true);
            }
            else
            {
                if (WorldPaused) _ = WorldBus.setPaused(false);
                if (MusicPaused) _ = MusicBus.setPaused(false);
            }

            #endregion

            #region Manage Jukebox

            Jukebox.Assessment();

            if (Jukebox.PlayingID != -1)
            {
                _ = Jukebox.OSTEvents[Jukebox.PlayingID].getPlaybackState(out PLAYBACK_STATE state);
                if (state is PLAYBACK_STATE.STOPPED)
                {
                    Jukebox.PickTrack();
                    Jukebox.PlayingID = -1;
                }
            }
            Jukebox.Run(Time.deltaTime);

            Playing = Jukebox.PlayingID;

            #endregion
        }

        public static class UI
        {
            #region Play UI SFX 
            public static void PlayClick()
            {
                RuntimeManager.PlayOneShot("event:/UI/Click");
            }

            public static void PlayNotification()
            {
                RuntimeManager.PlayOneShot("event:/UI/Notification");
            }

            public static void PlayLinking()
            {
                RuntimeManager.PlayOneShot("event:/UI/Linking");
            }

            public static void PlayWawa()
            {
                RuntimeManager.PlayOneShot("event:/UI/Wawa");
            }
            #endregion
        }

        public static class Collision
        {
            #region Play Collision SFX
            public static void PlayHangarCover(Vector3 pos)
            {
                RuntimeManager.PlayOneShot("event:/Collisions/HangarCover", pos);
            }

            public static void PlayDroneTerrain(GameObject drone)
            {
                RuntimeManager.PlayOneShotAttached("event:/Collisions/DroneTerrain", drone);
            }
            #endregion
        }

        /*Original Code is from Wolfos - https://discussions.unity.com/t/figure-out-whether-a-point-is-inside-a-unity-spline-new-spline-system/931793*/
        public static bool IsInsideSpline(float3 point, Spline spline)
        {
            _ = SplineUtility.GetNearestPoint(spline, point, out float3 splinePoint, out var t);
            float3 tangent = spline.EvaluateTangent(t);
            var cross = math.cross(math.up(), math.normalize(tangent));
            return math.dot(splinePoint - point, cross) < 0;
        }
    }
}
