using Envimix.Scripts.Libs.Envimix;
using System.Collections.Immutable;

namespace Envimix.Scripts;

[Include(typeof(Loading))]
public class MainMenu : CManiaAppTitle, IContext
{
    public struct SUserInfo
    {
        public string Login;
        public string Nickname;
        public string Zone;
        public string AvatarUrl;
        public string Language;
        public string Description;
        public Vec3 Color;
        public string SteamUserId;
        public int FameStars;
        public float LadderPoints;
    }

    public struct STitleReleaseInfo
    {
        public string ReleasedAt;
        public string Key;
        public Dictionary<string, string> CampaignsReleasedAt;
    }

    public struct SAuthenticateUserRequest
    {
        public string Token;
        public SUserInfo User;
    }

    public struct SAuthenticateUserReponse
    {
        public string Login;
        public string Token;
        public bool IsAdmin;
        public bool CanAccessUnreleased;
        public string BanReason;
    }

    public struct SMapInfo
    {
        public string Name;
        public string Uid;
        public string Collection;
        public string AuthorLogin;
        public string AuthorNickname;
        public int Order;
        public string Campaign;
        public int AuthorTime;
        public int GoldTime;
        public int SilverTime;
        public int BronzeTime;
        public int Laps;
        public string DefaultCar;
        public int MedalPoints;
        public bool Secret;
        public bool SecretReward;
    }

    public struct SSubmitMapsRequest
    {
        public string TitleId;
        public IList<SMapInfo> Maps;
    }

    public struct SSubmitTitleRequest
    {
        public string TitleId;
        public string Name;
        public string Version;
    }

    public struct SRating
    {
        public float Difficulty;
        public float Quality;
    }

    public struct SStar
    {
        public string Login;
        public string Nickname;
    }

    public struct SValidationInfo
    {
        public string Login;
        public string Nickname;
        public string DrivenAt;
    }

    public struct SPlayerScore
    {
        public string L;
        public int S;
    }

    public struct SPlayerCompletion
    {
        public string L;
        public float S;
    }

    public struct SPlayerMedals
    {
        public string L;
        public int D;
        public int ST;
        public int SG;
        public int SS;
        public int SB;
        public int A;
        public int G;
        public int S;
        public int B;
    }

    public struct SCombinationStat
    {
        public string VL;
        public string VD;
        public float D;
        public float Q;
        public IList<int> S;
    }

    public struct STitleUserInfo
    {
        public string N;
        public string Z;
    }

    public struct SCombinationRecordCount
    {
        public int E;
        public int D;
        public int G;
    }

    public struct STitleGeneralStats
    {
        public Dictionary<string, STitleUserInfo> Players;
        public Dictionary<string, Dictionary<string, SCombinationStat>> Combinations;
        public Dictionary<string, Dictionary<string, string>> Stars;
    }

    public struct STitleSkillpointStats
    {
        public IList<SPlayerScore> EnvimixMostSkillpoints;
        public IList<SPlayerScore> DefaultCarMostSkillpoints;
        public IList<SPlayerScore> GlobalMostSkillpoints;
        public Dictionary<string, IList<SPlayerScore>> EnvimixCombinationMostSkillpoints;
        public Dictionary<string, IList<SPlayerScore>> DefaultCarCombinationMostSkillpoints;
        public Dictionary<string, IList<SPlayerScore>> GlobalCombinationMostSkillpoints;
        public Dictionary<string, IList<SPlayerScore>> CampaignMostSkillpoints;
        public Dictionary<string, IList<SPlayerScore>> MapMostSkillpoints;
    }

    public struct STitleCompletionStats
    {
        public float EnvimixCompletionPercentage;
        public float DefaultCarCompletionPercentage;
        public float GlobalCompletionPercentage;
        public Dictionary<string, float> EnvimixCompletionPercentages;
        public Dictionary<string, float> DefaultCarCompletionPercentages;
        public Dictionary<string, float> GlobalCompletionPercentages;
        public IList<SPlayerCompletion> EnvimixCompletion;
        public IList<SPlayerMedals> DefaultCarCompletion;
        public IList<SPlayerCompletion> GlobalCompletion;
        public Dictionary<string, SCombinationRecordCount> CombinationRecordCount;
        public Dictionary<string, IList<SPlayerCompletion>> EnvimixCombinationCompletion;
        public Dictionary<string, IList<SPlayerMedals>> DefaultCarCombinationCompletion;
        public Dictionary<string, IList<SPlayerCompletion>> GlobalCombinationCompletion;
    }

    public struct STitleActivityPointStats
    {
        public IList<SPlayerScore> EnvimixMostActivityPoints;
        public IList<SPlayerScore> DefaultCarMostActivityPoints;
        public IList<SPlayerScore> GlobalMostActivityPoints;
        public Dictionary<string, IList<SPlayerScore>> EnvimixCombinationMostActivityPoints;
        public Dictionary<string, IList<SPlayerScore>> DefaultCarCombinationMostActivityPoints;
        public Dictionary<string, IList<SPlayerScore>> GlobalCombinationMostActivityPoints;
        public Dictionary<string, IList<SPlayerScore>> CampaignMostActivityPoints;
        public Dictionary<string, IList<SPlayerScore>> MapMostActivityPoints;
    }

    public bool ManiaPlanetAuthenticationRequested;
    public required string ManiaPlanetAuthenticationToken;
    public CHttpRequest? UserTokenRequest;
    public int UserTokenRequestTimeout = -1;
    public int UserTokenFirstRequestTimeout = -1;
    public int UserTokenReceived = -1;
    [Local(LocalFor.LocalUser)] public string EnvimixTurboUserToken { get; set; } = "";
    [Local(LocalFor.LocalUser)] public bool EnvimixTurboUserIsAdmin { get; set; }
    [Local(LocalFor.LocalUser)] public bool EnvimixTurboUserCanAccessUnreleased { get; set; }
    [Local(LocalFor.LocalUser)] public string EnvimixTurboUserBanReason { get; set; } = "";
    // shown in the main menu like the ban reason, empty once the user token is received
    [Local(LocalFor.LocalUser)] public string EnvimixTurboUserTokenError { get; set; } = "";
    public int ManiaPlanetAuthReceivedAt = -1;

    // when the title pack releases (Unix seconds), empty until the release info is received, shown by the release countdown
    [Local(LocalFor.LocalUser)] public string TitleRelease { get; set; } = "";
    // the server reveals the key on release, the title pack stays locked without it
    [Local(LocalFor.LocalUser)] public string TitleKey { get; set; } = "";
    [Local(LocalFor.LocalUser)] public Dictionary<string, string> CampaignsReleasedAt { get; set; }
    // true only after the release info request succeeds and its response is parsed
    [Local(LocalFor.LocalUser)] public bool CampaignsReleaseChecked { get; set; }

    [Local(LocalFor.LocalUser)] public string EnvimixOpenMapUid { get; set; } = "";

    /*[Local(LocalFor.LocalUser)] public Dictionary<string, Dictionary<string, SRating>> TitleRatings { get; set; }
    [Local(LocalFor.LocalUser)] public Dictionary<string, Dictionary<string, SValidationInfo>> TitleValidations { get; set; }
    [Local(LocalFor.LocalUser)] public Dictionary<string, Dictionary<string, IList<int>>> TitleSkillpoints { get; set; }

    [Local(LocalFor.LocalUser)] public IList<SPlayerCompletion> EnvimixCompletion { get; set; }
    [Local(LocalFor.LocalUser)] public IList<SPlayerScore> EnvimixMostSkillpoints { get; set; }
    [Local(LocalFor.LocalUser)] public IList<SPlayerScore> EnvimixMostActivityPoints { get; set; }*/

    [Local(LocalFor.LocalUser)] public bool IntroEnded { get; set; }

    public CUILayer ReleaseLayer;
    public CUILayer MainMenuLayer;
    public CUILayer SoloMenuLayer;
    public CUILayer LoadingLayer;
    public CUILayer LeaderboardsLayer;
    public CUILayer LocalPlayMenuLayer;
    public CUILayer OnlinePlayMenuLayer;
    public CUILayer EditorsMenuLayer;

    public CHttpRequest? SubmitMapsRequest;
    public CHttpRequest? SubmitTitleRequest;
    public CHttpRequest? TotdRequest;
    public CHttpRequest? StatsGeneralRequest;
    public CHttpRequest? StatsSkillpointsRequest;
    public CHttpRequest? StatsActivityPointsRequest;
    public CHttpRequest? StatsCompletionRequest;
    public int StatsRequestedAt = -1;
    public bool LeaderboardsOpen;
    public Dictionary<string, Dictionary<string, CHttpRequest>> LeaderboardRequests;
    public CHttpRequest? RestoreRecordsRequest;
    public CHttpRequest? TitleReleaseRequest;

    public string ScoreContextPrefix = "";
    public string ScoreContextSuffix = "";
    // Campaigns come in sets of one campaign per score context: the map's default car, if the distribution offers it, and every car
    public int CampaignSetSize = 12;

    public ImmutableArray<string> Cars;

    public const string EnvimixWebAPI = "https://api.envimix.gbx.tools";

    public const int OfflineHttpCode = 10006;

    // The title pack unlocks once the server reveals this key, it has to be set to the same value there
    public const string ExpectedTitleKey = "ICiXc0l-v4jwygNxrn5LftccMectIs_tXIcxQuhDTcg";

    public void Main()
    {        
        CampaignsReleaseChecked = false;
        EnvimixTurboUserTokenError = "";
        Cars = new() { "CanyonCar", "StadiumCar", "ValleyCar", "LagoonCar", "TrafficCar", "DesertCar", "SnowCar", "RallyCar", "IslandCar", "BayCar", "CoastCar" };

        ManiaPlanetAuthenticationRequested = true;
        Authentication_GetToken(null, "Envimix");

        var preloadLayer = UILayerCreate();
        preloadLayer.ManialinkPage = "file://Media/Manialinks/PreloadThumbnails.xml";

        Yield();
        while (preloadLayer.IsLocalPageScriptRunning)
        {
            Yield();
        }

        UILayerDestroy(preloadLayer);

        var introLayer = UILayerCreate();
        introLayer.ManialinkPage = "file://Media/Manialinks/Intro.xml";

        WaitForRelease();

        MainMenuLayer = UILayerCreate();
        MainMenuLayer.ManialinkPage = "file://Media/Manialinks/MainMenu.xml";

        SoloMenuLayer = UILayerCreate();
        SoloMenuLayer.ManialinkPage = "file://Media/Manialinks/SoloMenu.xml";

        LeaderboardsLayer = UILayerCreate();
        LeaderboardsLayer.ManialinkPage = "file://Media/Manialinks/Leaderboards.xml";

        LoadingLayer = UILayerCreate();
        LoadingLayer.Type = CUILayer.EUILayerType.LoadingScreen;

        LocalPlayMenuLayer = UILayerCreate();
        LocalPlayMenuLayer.ManialinkPage = "file://Media/Manialinks/LocalPlayMenu.xml";

        OnlinePlayMenuLayer = UILayerCreate();
        OnlinePlayMenuLayer.ManialinkPage = "file://Media/Manialinks/OnlinePlayMenu.xml";

        EditorsMenuLayer = UILayerCreate();
        EditorsMenuLayer.ManialinkPage = "file://Media/Manialinks/EditorsMenu.xml";

        if (ManiaPlanetAuthReceivedAt != -1)
        {
            // the token came during the release countdown, the online menu gets it once its script runs
            Yield();
            LayerCustomEvent(OnlinePlayMenuLayer, "Authenticate", new[] { ManiaPlanetAuthenticationToken });
        }

        RequestTotd();
        RequestTitleRelease();
    }

    private static SUserInfo CreateUserInfo(CUser user)
    {
        SUserInfo userInfo = new()
        {
            Login = user.Login,
            Nickname = user.Name,
            Zone = user.ZonePath,
            AvatarUrl = user.AvatarUrl,
            Language = user.Language,
            Description = user.Description,
            Color = user.Color,
            SteamUserId = user.SteamUserId,
            FameStars = user.FameStars,
            LadderPoints = user.LadderPoints
        };

        return userInfo;
    }

    public void Loop()
    {
        // antilag weirdness when needing to request multiple leaderboards
        // events cannot use yield inside, so we collect lb request and process it after event loop
        var lbRequestMapUid = "";
        var lbRequestLaps = 0;
        var lbRequestZone = "World";
        ImmutableArray<string> lbRequestCars = new();

        foreach (var e in PendingEvents)
        {
            switch (e.Type)
            {
                case CManiaAppEvent.EType.LayerCustomEvent:
                    switch (e.CustomEventType)
                    {
                        case "MenuSolo":
                            Log("Switching to Solo Menu...");
                            LayerCustomEvent(SoloMenuLayer, "AnimateOpen", new[] { "" });
                            LayerCustomEvent(MainMenuLayer, "AnimateClose", new[] { "" });
                            LayerCustomEvent(MainMenuLayer, "PlayMenuChanged", new[] { "" });
                            LayerCustomEvent(LocalPlayMenuLayer, "AnimateClose", new[] { "" });
                            LayerCustomEvent(OnlinePlayMenuLayer, "AnimateClose", new[] { "" });
                            LayerCustomEvent(EditorsMenuLayer, "AnimateClose", new[] { "" });
                            break;
                        case "MenuLocal":
                            SwitchToPlayMenu("Local");
                            break;
                        case "MenuLocalLegacy":
                            LoadingLayer.IsVisible = false;
                            Menu_Local();
                            break;
                        case "MenuInternet":
                            SwitchToPlayMenu("Online");
                            break;
                        case "MenuInternetLegacy":
                            LoadingLayer.IsVisible = false;
                            Menu_Internet();
                            break;
                        case "MenuEditor":
                            SwitchToPlayMenu("Editors");
                            break;
                        case "MenuEditorLegacy":
                            LoadingLayer.IsVisible = false;
                            Menu_Editor();
                            break;
                        case "MainMenu":
                            SwitchToMainMenu();
                            break;
                        case "Leaderboards":
                            SwitchToLeaderboards();
                            break;
                        case "Quit":
                            Menu_Quit();
                            break;
                        case "PlayMap":
                            var playMapGroupNum = TextLib.ToInteger(e.CustomEventData[0]);
                            var playMapInfoNum = TextLib.ToInteger(e.CustomEventData[1]);
                            PlayMap(playMapGroupNum, playMapInfoNum);
                            break;
                        case "ExploreMap":
                            var exploreMapGroupNum = TextLib.ToInteger(e.CustomEventData[0]);
                            var exploreMapInfoNum = TextLib.ToInteger(e.CustomEventData[1]);
                            ExploreMap(exploreMapGroupNum, exploreMapInfoNum);
                            break;
                        case "SubmitCampaignMaps":
                            SubmitCampaignMaps();
                            break;
                        case "SubmitTitle":
                            SubmitTitle();
                            break;
                        case "Totd":
                            RequestTotd();
                            break;
                        case "Stats":
                            RequestStats();
                            RequestTitleRelease();
                            break;
                        case "RestoreRecords":
                            RestoreRecords();
                            break;
                        case "LoadLeaderboards":
                            lbRequestMapUid = e.CustomEventData[0];
                            lbRequestLaps = TextLib.ToInteger(e.CustomEventData[1]);
                            lbRequestCars.FromJson(e.CustomEventData[2]);
                            lbRequestZone = "World";
                            if (e.CustomEventData.Count > 3 && e.CustomEventData[3] != "")
                            {
                                lbRequestZone = e.CustomEventData[3];
                            }
                            break;
                        case "Quickplay":
                            ImmutableArray<string> unlockedMapUids = new();
                            if (e.CustomEventData.Count == 1 && unlockedMapUids.FromJson(e.CustomEventData[0]))
                            {
                                Quickplay(unlockedMapUids);
                            }
                            break;
                        case "PlayLocalMap":
                            PlayLocalMap(e.CustomEventData[0]);
                            break;
                        case "ExploreLocalMap":
                            ExploreLocalMap(e.CustomEventData[0]);
                            break;
                        case "ViewGhost":
                            var viewGhostGroupNum = TextLib.ToInteger(e.CustomEventData[0]);
                            var viewGhostInfoNum = TextLib.ToInteger(e.CustomEventData[1]);
                            var car = e.CustomEventData[2];
                            var ghostUrl = e.CustomEventData[3];
                            ViewGhost(viewGhostGroupNum, viewGhostInfoNum, car, ghostUrl);
                            break;
                        case "EditReplay":
                            ImmutableArray<string> replayPaths = new();
                            if (e.CustomEventData.Count == 1 && replayPaths.FromJson(e.CustomEventData[0]))
                            {
                                EditReplay(replayPaths);
                            }
                            break;
                        case "EditMap":
                            EditMap(e.CustomEventData[0]);
                            break;
                        case "NewMap":
                            if (TitleControl.IsReady)
                            {
                                TitleControl.EditNewMap(e.CustomEventData[0], "", "", "", "", "", "");
                            }
                            break;
                        case "InterfaceDesigner":
                            if (TitleControl.IsReady)
                            {
                                TitleControl.OpenEditor(CTitleControl.EEditorType.InterfaceDesigner);
                            }
                            break;
                    }
                    break;
            }
        }

        if (lbRequestMapUid != "")
        {
            RequestLeaderboards(lbRequestMapUid, lbRequestLaps, lbRequestCars, lbRequestZone);
        }

        if (LeaderboardsOpen)
        {
            RequestStatsIfOutdated();
        }

        CheckToken();

        // so that there's a chance to refresh the token before trying to open the next map
        // must run after CheckToken()
        if (!ManiaPlanetAuthenticationRequested && Now - ManiaPlanetAuthReceivedAt < 1800000 && UserTokenRequest is null)
        {
            TryOpenRequestedMap();
        }

        if (SubmitMapsRequest is not null && SubmitMapsRequest.IsCompleted)
        {
            if (SubmitMapsRequest.StatusCode == 200)
            {
                Log("Campaign maps submitted successfully (200).");
            }
            else
            {
                Log($"Campaign maps submission failed ({SubmitMapsRequest.StatusCode}).");
            }
            Http.Destroy(SubmitMapsRequest);
            SubmitMapsRequest = null;
        }

        if (SubmitTitleRequest is not null && SubmitTitleRequest.IsCompleted)
        {
            if (SubmitTitleRequest.StatusCode == 200)
            {
                Log("Title submitted successfully (200).");
            }
            else
            {
                Log($"Title submission failed ({SubmitTitleRequest.StatusCode}).");
            }
            Http.Destroy(SubmitTitleRequest);
            SubmitTitleRequest = null;
        }

        if (TotdRequest is not null && TotdRequest.IsCompleted)
        {
            if (TotdRequest.StatusCode == 200)
            {
                Log("TOTD received (200).");
                LayerCustomEvent(MainMenuLayer, "Totd", new[] { TotdRequest.Result });
            }
            else
            {
                Log($"TOTD request failed ({TotdRequest.StatusCode}).");
                if (TotdRequest.StatusCode == OfflineHttpCode)
                {
                    LayerCustomEvent(MainMenuLayer, "TotdError", new[] { "in offline mode" });
                }
                else
                {
                    LayerCustomEvent(MainMenuLayer, "TotdError", new[] { $"(error code: {TotdRequest.StatusCode})" });
                }
                // TODO: retry?
            }
            Http.Destroy(TotdRequest);
            TotdRequest = null;
        }

        if (StatsGeneralRequest is not null && StatsGeneralRequest.IsCompleted)
        {
            if (StatsGeneralRequest.StatusCode == 200)
            {
                Log("General stats received (200).");

                STitleGeneralStats stats = new();
                stats.FromJson(StatsGeneralRequest.Result);
                Yield();
                ProcessTitleGeneralStats(stats);
            }
            else
            {
                Log($"General stats request failed ({StatsGeneralRequest.StatusCode}).");
            }
            Http.Destroy(StatsGeneralRequest);
            StatsGeneralRequest = null;
        }

        if (StatsSkillpointsRequest is not null && StatsSkillpointsRequest.IsCompleted)
        {
            if (StatsSkillpointsRequest.StatusCode == 200)
            {
                Log("Skillpoint stats received (200).");
                STitleSkillpointStats stats = new();
                stats.FromJson(StatsSkillpointsRequest.Result);
                Yield();
                ProcessTitleSkillpointStats(stats);
            }
            else
            {
                Log($"Skillpoint stats request failed ({StatsSkillpointsRequest.StatusCode}).");
            }
            Http.Destroy(StatsSkillpointsRequest);
            StatsSkillpointsRequest = null;
        }

        if (StatsActivityPointsRequest is not null && StatsActivityPointsRequest.IsCompleted)
        {
            if (StatsActivityPointsRequest.StatusCode == 200)
            {
                Log("Activity point stats received (200).");
                STitleActivityPointStats stats = new();
                stats.FromJson(StatsActivityPointsRequest.Result);
                Yield();
                ProcessTitleActivityPointStats(stats);
            }
            else
            {
                Log($"Activity point stats request failed ({StatsActivityPointsRequest.StatusCode}).");
            }
            Http.Destroy(StatsActivityPointsRequest);
            StatsActivityPointsRequest = null;
        }

        if (StatsCompletionRequest is not null && StatsCompletionRequest.IsCompleted)
        {
            if (StatsCompletionRequest.StatusCode == 200)
            {
                Log("Completion stats received (200).");
                STitleCompletionStats stats = new();
                stats.FromJson(StatsCompletionRequest.Result);
                Yield();
                ProcessTitleCompletionStats(stats);
            }
            else
            {
                Log($"Completion stats request failed ({StatsCompletionRequest.StatusCode}).");
            }
            Http.Destroy(StatsCompletionRequest);
            StatsCompletionRequest = null;
        }

        if (TitleReleaseRequest is not null && TitleReleaseRequest.IsCompleted)
        {
            CampaignsReleaseChecked = false;
            if (TitleReleaseRequest.StatusCode == 200)
            {
                STitleReleaseInfo releaseInfo = new();
                CampaignsReleaseChecked = releaseInfo.FromJson(TitleReleaseRequest.Result);
                if (!CampaignsReleaseChecked)
                {
                    Log("Title release info JSON not parsed entirely, there could be some problems.");
                }
                else
                {
                    CampaignsReleasedAt = releaseInfo.CampaignsReleasedAt;
                }
            }
            else
            {
                Log($"Title release info request failed ({TitleReleaseRequest.StatusCode}).");
            }
            Http.Destroy(TitleReleaseRequest);
            TitleReleaseRequest = null;
        }

        if (RestoreRecordsRequest is not null && RestoreRecordsRequest.IsCompleted)
        {
            if (RestoreRecordsRequest.StatusCode == 200)
            {
                Log("Restoring records began (200).");
            }
            else
            {
                Log($"Restoring records request failed ({RestoreRecordsRequest.StatusCode}).");
            }
            Http.Destroy(RestoreRecordsRequest);
            RestoreRecordsRequest = null;
        }

        ImmutableArray<string> requestKeysToRemove = new();

        foreach (var (requestKey, requests) in LeaderboardRequests)
        {
            ImmutableArray<string> lbRequestsToRemove = new();
            IList<string> requestKeyParts = TextLib.Split("@", requestKey);
            var mapUid = requestKeyParts[0];
            var zone = "World";
            if (requestKeyParts.Count > 1)
            {
                zone = requestKeyParts[1];
            }

            foreach (var (car, request) in requests)
            {
                if (!request.IsCompleted)
                {
                    continue;
                }

                if (request.StatusCode == 200)
                {
                    Log($"Leaderboard from map {mapUid} for car {car} in zone {zone} received (200).");
                    LayerCustomEvent(SoloMenuLayer, "LeaderboardData", new[] { mapUid, car, request.Result, zone });
                }
                else
                {
                    Log($"Leaderboard request from map {mapUid} for car {car} in zone {zone} failed ({request.StatusCode}).");
                    LayerCustomEvent(SoloMenuLayer, "LeaderboardError", new[] { mapUid, car, request.StatusCode.ToString(), zone });
                }

                Http.Destroy(request);
                lbRequestsToRemove.Add(car);
            }

            foreach (var car in lbRequestsToRemove)
            {
                LeaderboardRequests[requestKey].Remove(car);
            }

            if (LeaderboardRequests[requestKey].Count == 0)
            {
                requestKeysToRemove.Add(requestKey);
            }
        }

        foreach (var requestKey in requestKeysToRemove)
        {
            LeaderboardRequests.Remove(requestKey);
        }
    }

    private void RequestUserToken()
    {
        SAuthenticateUserRequest userRequest = new()
        {
            Token = ManiaPlanetAuthenticationToken,
            User = CreateUserInfo(LocalUser)
        };

        Log("Requesting user token...");

        UserTokenRequest = Http.CreatePost($"{EnvimixWebAPI}/users", userRequest.ToJson(), "Content-Type: application/json");
    }

    private void ResetUserTokenState()
    {
        UserTokenRequestTimeout = -1;
        UserTokenFirstRequestTimeout = -1;
        UserTokenReceived = -1;
    }

    private void CheckToken()
    {
        // Zpracování odpovědi na požadavek ManiaPlanet tokenu
        if (ManiaPlanetAuthenticationRequested && Authentication_GetTokenResponseReceived)
        {
            ManiaPlanetAuthenticationRequested = false;

            if (Authentication_ErrorCode == 0)
            {
                Log("ManiaPlanet authentication token received.");
                ManiaPlanetAuthenticationToken = Authentication_Token;
                ManiaPlanetAuthReceivedAt = Now;
                // the menus don't exist yet during the release countdown
                if (OnlinePlayMenuLayer is not null)
                {
                    LayerCustomEvent(OnlinePlayMenuLayer, "Authenticate", new[] { ManiaPlanetAuthenticationToken });
                }
                RequestUserToken();
            }
            else
            {
                Log($"ManiaPlanet authentication token not received (error {Authentication_ErrorCode}).");
                if (LocalUser.IsConnectedToMasterServer)
                {
                    EnvimixTurboUserTokenError = $"Authentication failed: ManiaPlanet token not received (error {Authentication_ErrorCode}).";
                }
            }
        }

        // Periodické obnovení ManiaPlanet tokenu (např. každých 30 min)
        if (ManiaPlanetAuthReceivedAt != -1 && Now - ManiaPlanetAuthReceivedAt >= 1800000 && !ManiaPlanetAuthenticationRequested)
        {
            Log("Refreshing ManiaPlanet authentication token...");
            ManiaPlanetAuthenticationRequested = true;
            Authentication_GetToken(null, "Envimix");
        }

        // Retry uživatelského tokenu po chybě (10 s)
        if (UserTokenRequestTimeout != -1 && Now - UserTokenRequestTimeout >= 10000)
        {
            // Pokud už 30 min bez úspěchu – start od nuly (včetně reauth)
            if (Now - UserTokenFirstRequestTimeout >= 1800000)
            {
                ResetUserTokenState();
                ManiaPlanetAuthenticationRequested = true;
                Authentication_GetToken(null, "Envimix");
                return;
            }

            RequestUserToken();
            UserTokenRequestTimeout = -1;
        }

        // HTTP odpověď
        if (UserTokenRequest is not null && UserTokenRequest.IsCompleted)
        {
            if (UserTokenRequest.StatusCode != 200)
            {
                if (UserTokenRequest.StatusCode == 429)
                {
                    // should retry much later lol, weird to implement here though
                    Log("User token request rate limited (429). Retry in 10 seconds.");
                }
                else
                {
                    Log($"User token request failed ({UserTokenRequest.StatusCode}). Retry in 10 seconds.");
                }
                if (UserTokenRequest.StatusCode != OfflineHttpCode)
                {
                    EnvimixTurboUserTokenError = $"Authentication failed: Envimix token not received ({UserTokenRequest.StatusCode}), retrying...";
                }
                Http.Destroy(UserTokenRequest);
                UserTokenRequest = null;
                UserTokenRequestTimeout = Now;

                if (UserTokenFirstRequestTimeout == -1)
                    UserTokenFirstRequestTimeout = Now;

                return;
            }

            if (EnvimixTurboUserToken == "")
            {
                Log("User token created (200).");
            }
            else
            {
                Log("User token refreshed (200).");
            }

            SAuthenticateUserReponse response = new();
            if (!response.FromJson(UserTokenRequest.Result))
            {
                Log($"User token creation has a JSON issue.");
            }
            
            if (response.Login != LocalUser.Login)
            {
                Log($"User token creation failed (login mismatch, local: {LocalUser.Login} != server: {response.Login}).");
                EnvimixTurboUserTokenError = "Authentication failed: Envimix token not received (login mismatch).";
            }
            else
            {
                EnvimixTurboUserIsAdmin = response.IsAdmin;
                if (response.IsAdmin)
                {
                    Log("Admin detected! Extra features have been enabled.");
                }

                EnvimixTurboUserCanAccessUnreleased = response.CanAccessUnreleased;

                EnvimixTurboUserBanReason = response.BanReason!;

                EnvimixTurboUserToken = response.Token!;
                EnvimixTurboUserTokenError = "";
                if (UserTokenReceived == -1)
                    UserTokenReceived = Now;

                // token can be used immediately
            }

            Http.Destroy(UserTokenRequest);
            UserTokenRequest = null;
        }

        // Periodické obnovení uživatelského tokenu (bez ztráty session)
        // (20 min - 30 min, po 30 min už se refreshuje celej maniaplanet token)
        if (UserTokenReceived != -1 && Now - UserTokenReceived >= 1200000 && Now - UserTokenReceived < 1800000 && UserTokenRequest is null)
        {
            Log("Running user token refresh...");
            ResetUserTokenState();
            RequestUserToken();
        }
    }

    // Keeps the release countdown on the screen instead of the menus until the title pack releases and the server reveals its key
    // Users who can access unreleased content skip it as soon as their user token is received
    // A release seen once is remembered, so the title pack stays playable offline and doesn't wait for the server anymore
    private void WaitForRelease()
    {
        var persistent_EnvimixNationsReleased = Persistent<bool>.For(LocalUser);
        if (persistent_EnvimixNationsReleased.Get())
        {
            return;
        }

        ReleaseLayer = UILayerCreate();
        ReleaseLayer.ManialinkPage = "file://Media/Manialinks/Release.xml";

        TitleRelease = "";
        TitleKey = "";
        var requestedAt = -1;
        var waitTime = 0;
        var countdownShown = false;
        var releaseDatePassed = false;
        var released = false;

        while (!released && !EnvimixTurboUserCanAccessUnreleased)
        {
            if (requestedAt == -1 || Now - requestedAt >= waitTime)
            {
                var headers = "";
                if (EnvimixTurboUserToken != "")
                {
                    headers = $"Authorization: Bearer {EnvimixTurboUserToken}";
                }

                // the release date can change, so it's requested again every 30 seconds
                var releaseRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/release", false, headers);
                Wait(() => releaseRequest.IsCompleted);
                requestedAt = Now;
                waitTime = 30000;

                if (releaseRequest.StatusCode == 200)
                {
                    STitleReleaseInfo releaseInfo = new();
                    if (!releaseInfo.FromJson(releaseRequest.Result))
                    {
                        Log("Title release info JSON not parsed entirely, there could be some problems.");
                    }
                    TitleRelease = releaseInfo.ReleasedAt;
                    TitleKey = releaseInfo.Key;
                }
                else
                {
                    Log($"Title release info request failed ({releaseRequest.StatusCode}). Retry in 10 seconds. You can press ESC to escape.");
                    waitTime = 10000;
                }
                Http.Destroy(releaseRequest);
            }

            var wasReleaseDatePassed = releaseDatePassed;
            releaseDatePassed = TitleRelease != "" && TimeLib.Compare(TimeLib.GetCurrent(), TitleRelease) >= 0;
            released = releaseDatePassed && TitleKey == ExpectedTitleKey;

            if (releaseDatePassed && !released)
            {
                if (!wasReleaseDatePassed)
                {
                    Log("Release date reached, waiting for the title key...");
                }
                // the key is expected anytime now, failed requests keep their longer wait
                if (waitTime == 30000)
                {
                    waitTime = 2000;
                }
            }

            if (!released)
            {
                if (!countdownShown && IntroEnded)
                {
                    LayerCustomEvent(ReleaseLayer, "Show", new[] { "" });
                    countdownShown = true;
                }
                CheckToken();
                Yield();
            }
        }

        if (released)
        {
            Log("Title has been released!");
            persistent_EnvimixNationsReleased.Set(true);
        }
        else
        {
            // not remembered, the access to unreleased content can be taken away
            Log("Skipping the release countdown, the user can access unreleased content.");
        }

        if (countdownShown)
        {
            if (released)
            {
                // leaves the message of the finished countdown on the screen for a moment
                Sleep(2000);
            }
            LayerCustomEvent(ReleaseLayer, "Hide", new[] { "" });
        }
    }

    private void SwitchToMainMenu()
    {
        Log("Switching to Main Menu...");
        LeaderboardsOpen = false;
        LayerCustomEvent(SoloMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(LeaderboardsLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(MainMenuLayer, "AnimateOpen", new[] { "" });
        LayerCustomEvent(MainMenuLayer, "PlayMenuChanged", new[] { "" });
        LayerCustomEvent(LocalPlayMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(OnlinePlayMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(EditorsMenuLayer, "AnimateClose", new[] { "" });
    }

    private void SwitchToPlayMenu(string menu)
    {
        if (menu == "Local")
            LayerCustomEvent(LocalPlayMenuLayer, "AnimateOpen", new[] { "" });
        else
            LayerCustomEvent(LocalPlayMenuLayer, "AnimateClose", new[] { "" });

        if (menu == "Online")
        {
            LayerCustomEvent(OnlinePlayMenuLayer, "Authenticate", new[] { ManiaPlanetAuthenticationToken });
            LayerCustomEvent(OnlinePlayMenuLayer, "AnimateOpen", new[] { "" });
        }
        else
        {
            LayerCustomEvent(OnlinePlayMenuLayer, "AnimateClose", new[] { "" });
        }

        if (menu == "Editors")
            LayerCustomEvent(EditorsMenuLayer, "AnimateOpen", new[] { "" });
        else
            LayerCustomEvent(EditorsMenuLayer, "AnimateClose", new[] { "" });

        LayerCustomEvent(MainMenuLayer, "PlayMenuChanged", new[] { menu });
    }

    private void RequestStats()
    {
        StatsRequestedAt = Now;
        StatsGeneralRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/stats/general");
        StatsSkillpointsRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/stats/skillpoints");
        StatsActivityPointsRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/stats/activity-points");
        StatsCompletionRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/stats/completion");
    }

    // the solo menu may refresh the stats too, so they are only requested when they are older than a minute
    private void RequestStatsIfOutdated()
    {
        if (StatsRequestedAt == -1 || Now - StatsRequestedAt > 60000)
        {
            RequestStats();
        }
    }

    private void SwitchToLeaderboards()
    {
        Log("Switching to Leaderboards...");
        LeaderboardsOpen = true;
        LayerCustomEvent(MainMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(MainMenuLayer, "PlayMenuChanged", new[] { "" });
        LayerCustomEvent(LeaderboardsLayer, "AnimateOpen", new[] { "" });
        LayerCustomEvent(LocalPlayMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(OnlinePlayMenuLayer, "AnimateClose", new[] { "" });
        LayerCustomEvent(EditorsMenuLayer, "AnimateClose", new[] { "" });

        RequestStatsIfOutdated();
    }

    public bool PlayMapInProgress;

    // Distribution branches decide here which campaigns of their solo menu can be played yet
    private bool IsCampaignAccessible(CCampaign campaign)
    {
        return true;
    }

    private void PlayMap(CCampaign campaign, CMapInfo mapInfo)
    {
        if (PlayMapInProgress || !IsCampaignAccessible(campaign))
        {
            return;
        }

        PlayMapInProgress = true;

        LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(mapInfo, System.CurrentLocalDateText);
        LoadingLayer.IsVisible = true;

        if (TitleControl.IsReady)
        {
            TitleControl.PlayCampaign(campaign, mapInfo, "", "");
        }

        PlayMapInProgress = false;
    }

    // Distribution branches return here the campaign selected in their solo menu
    private CCampaign GetCampaignForMaps()
    {
        var soloCampaignIndex = Local<int>.For(SoloMenuLayer.LocalPage);
        var campaignIndex = soloCampaignIndex.Get();
        if (campaignIndex < 0 || campaignIndex >= DataFileMgr.Campaigns.Count || campaignIndex % CampaignSetSize != 0)
        {
            return DataFileMgr.Campaigns[0];
        }
        return DataFileMgr.Campaigns[campaignIndex];
    }

    private void PlayMap(int mapGroupNum, int mapInfoNum)
    {
        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var campaign = GetCampaignForMaps();
        var mapInfo = campaign.MapGroups[mapGroupNum].MapInfos[mapInfoNum];

        PlayMap(campaign, mapInfo);
    }

    private void PlayLocalMap(string filePath)
    {
        if (PlayMapInProgress)
        {
            return;
        }

        PlayMapInProgress = true;

        IList<string> splitPath = TextLib.Split("\\", filePath);
        splitPath.RemoveAt(splitPath.Count - 1);
        var joinedPath = TextLib.Join("\\", (string[])splitPath);

        var mapInfoInList = DataFileMgr.Map_GetGameList(joinedPath, false);
        Wait(() => !mapInfoInList.IsProcessing);

        foreach (var mapInfo in mapInfoInList.MapInfos)
        {
            if (mapInfo.FileName == filePath)
            {
                LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(mapInfo, System.CurrentLocalDateText);
                LoadingLayer.IsVisible = true;

                DataFileMgr.TaskResult_Release(mapInfoInList.Id);
                break;
            }
        }

        if (TitleControl.IsReady)
        {
            TitleControl.PlayMap(filePath, "", "");
        }

        PlayMapInProgress = false;
    }

    private void EditReplay(IList<string> filePaths)
    {
        if (filePaths.Count == 0 || PlayMapInProgress)
        {
            return;
        }

        PlayMapInProgress = true;

        var filePath = filePaths[0];

        IList<string> splitPath = TextLib.Split("\\", filePath);
        splitPath.RemoveAt(splitPath.Count - 1);
        var joinedPath = TextLib.Join("\\", (string[])splitPath);

        var replayInfoInList = DataFileMgr.Replay_GetGameList(joinedPath, false);
        Wait(() => !replayInfoInList.IsProcessing);

        var mapFound = false;
        foreach (var replayInfo in replayInfoInList.ReplayInfos)
        {
            if (replayInfo.FileName == filePath)
            {
                foreach (var mapInfo in DataFileMgr.Campaigns)
                {
                    foreach (var mapGroup in mapInfo.MapGroups)
                    {
                        foreach (var map in mapGroup.MapInfos)
                        {
                            if (map.MapUid == replayInfo.MapUid)
                            {
                                LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(map, System.CurrentLocalDateText);
                                LoadingLayer.IsVisible = true;
                                mapFound = true;
                                break;
                            }
                        }

                        if (mapFound)
                        {
                            break;
                        }
                    }

                    if (mapFound)
                    {
                        break;
                    }
                }

                if (!mapFound)
                {
                    LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(replayInfo.MapUid, System.CurrentLocalDateText);
                    LoadingLayer.IsVisible = true;
                }

                DataFileMgr.TaskResult_Release(replayInfoInList.Id);
                break;
            }
        }

        if (TitleControl.IsReady)
        {
            TitleControl.EditReplay((string[])filePaths);
        }

        PlayMapInProgress = false;
    }

    private void EditMap(string filePath)
    {
        if (PlayMapInProgress)
        {
            return;
        }

        PlayMapInProgress = true;

        IList<string> splitPath = TextLib.Split("\\", filePath);
        splitPath.RemoveAt(splitPath.Count - 1);
        var joinedPath = TextLib.Join("\\", (string[])splitPath);

        var mapInfoInList = DataFileMgr.Map_GetGameList(joinedPath, false);
        Wait(() => !mapInfoInList.IsProcessing);

        foreach (var mapInfo in mapInfoInList.MapInfos)
        {
            if (mapInfo.FileName == filePath)
            {
                LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(mapInfo, System.CurrentLocalDateText);
                LoadingLayer.IsVisible = true;

                DataFileMgr.TaskResult_Release(mapInfoInList.Id);
                break;
            }
        }

        if (TitleControl.IsReady)
        {
            TitleControl.EditMap(filePath, "", "");
        }

        PlayMapInProgress = false;
    }

    private void ExploreMapInfo(CMapInfo mapInfo)
    {
        LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(mapInfo, System.CurrentLocalDateText);
        LoadingLayer.IsVisible = true;

        Wait(() => TitleControl.IsReady);
        Log("Exploring map: " + mapInfo.FileName);
        TitleControl.EditNewMapFromBaseMap(mapInfo.FileName, ModNameOrUrl: "", PlayerModel: "", "EnvimixExplore.Script.txt", "Explore.Script.txt", $"<settings><setting name=\"S_OriginalMapName\" type=\"text\" value=\"{mapInfo.Name}\"/><setting name=\"S_OriginalMapUid\" type=\"text\" value=\"{mapInfo.MapUid}\"/><setting name=\"S_OriginalAuthorNickName\" type=\"text\" value=\"{mapInfo.AuthorNickName}\"/></settings>");
    }

    private void ExploreMap(int mapGroupNum, int mapInfoNum)
    {
        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var campaign = GetCampaignForMaps();
        if (!IsCampaignAccessible(campaign))
        {
            return;
        }
        ExploreMapInfo(campaign.MapGroups[mapGroupNum].MapInfos[mapInfoNum]);
    }

    private void ExploreLocalMap(string filePath)
    {
        IList<string> splitPath = TextLib.Split("\\", filePath);
        splitPath.RemoveAt(splitPath.Count - 1);
        var joinedPath = TextLib.Join("\\", (string[])splitPath);

        var mapInfoInList = DataFileMgr.Map_GetGameList(joinedPath, false);
        Wait(() => !mapInfoInList.IsProcessing);

        foreach (var mapInfo in mapInfoInList.MapInfos)
        {
            if (mapInfo.FileName == filePath)
            {
                ExploreMapInfo(mapInfo);
                break;
            }
        }

        DataFileMgr.TaskResult_Release(mapInfoInList.Id);
    }

    private void ViewGhost(int mapGroupNum, int mapInfoNum, string car, string ghostUrl)
    {
        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var campaign = GetCampaignForMaps();
        if (!IsCampaignAccessible(campaign))
        {
            return;
        }
        var mapInfo = campaign.MapGroups[mapGroupNum].MapInfos[mapInfoNum];

        LoadingLayer.ManialinkPage = Loading.GetLoadingManialink(mapInfo, System.CurrentLocalDateText);
        LoadingLayer.IsVisible = true;

        Wait(() => TitleControl.IsReady);
        TitleControl.PlayMap(mapInfo.FileName, "Modes/TrackMania/ViewGhost.Script.txt", $"<mode_script_settings><setting name=\"S_Car\" type=\"text\" value=\"{car}\"/><setting name=\"S_GhostUrl\" type=\"text\" value=\"{ghostUrl}\"/></mode_script_settings>");
    }

    private void TryOpenRequestedMap()
    {
        if (EnvimixOpenMapUid == "")
        {
            return;
        }

        Log("Trying to open requested map UID: " + EnvimixOpenMapUid);

        var campaignIndex = 0;
        while (campaignIndex < DataFileMgr.Campaigns.Count)
        {
            var campaign = DataFileMgr.Campaigns[campaignIndex];
            foreach (var mapGroup in campaign.MapGroups)
            {
                for (var i = 0; i < mapGroup.MapInfos.Count; i++)
                {
                    var mapInfo = mapGroup.MapInfos[i];
                    if (mapInfo.MapUid == EnvimixOpenMapUid)
                    {
                        EnvimixOpenMapUid = "";
                        PlayMap(campaign, mapInfo);
                        return;
                    }
                }
            }
            campaignIndex += CampaignSetSize;
        }

        Log("Requested map UID not found: " + EnvimixOpenMapUid);
        EnvimixOpenMapUid = "";
    }

    private void SubmitTitle()
    {
        SSubmitTitleRequest request = new()
        {
            TitleId = LoadedTitle.TitleId,
            Name = LoadedTitle.Name,
            Version = LoadedTitle.TitleVersion
        };

        SubmitTitleRequest = Http.CreatePost($"{EnvimixWebAPI}/titles", request.ToJson(), $"Authorization: Bearer {EnvimixTurboUserToken}\nContent-Type: application/json");
    }

    private string GetDefaultCar(CMapInfo mapInfo)
    {
        var mapDefaultCars = Local<Dictionary<string, string>>.For(LocalUser);
        if (mapDefaultCars.Get().ContainsKey(mapInfo.MapUid))
        {
            return mapDefaultCars.Get()[mapInfo.MapUid];
        }

        // Maps without explicit metadata retain the legacy collection default.
        return $"{mapInfo.CollectionName}Car";
    }

    private bool IsDefaultCar(CMapInfo mapInfo, string car)
    {
        return car == GetDefaultCar(mapInfo);
    }

    // Distribution branches return here the score context the records of the car on the map are stored in
    private string GetScoreContext(CMapInfo mapInfo, string car)
    {
        if (IsDefaultCar(mapInfo, car))
        {
            return $"{ScoreContextPrefix}{ScoreContextSuffix}";
        }
        return $"{ScoreContextPrefix}{car}{ScoreContextSuffix}";
    }

    // Distribution branches list here the campaigns of their solo menu whose maps are submitted
    private ImmutableArray<CCampaign> GetSubmittedCampaigns()
    {
        ImmutableArray<CCampaign> campaigns = new();
        var campaignIndex = 0;
        while (campaignIndex < DataFileMgr.Campaigns.Count)
        {
            campaigns.Add(DataFileMgr.Campaigns[campaignIndex]);
            campaignIndex += CampaignSetSize;
        }
        return campaigns;
    }

    // Distribution branches name here the submitted campaigns, the main campaign has an empty name
    // The names match the campaign keys of the solo menu, in the order of the title pack's campaign sets
    private string GetCampaignName(CCampaign campaign)
    {
        ImmutableArray<string> campaignNames = new() { "TMNF", "TMN", "Stadium", "TMUF", "StarTrack", "ChaseAttack", "Chase" };
        for (var i = 0; i < campaignNames.Length; i++)
        {
            var campaignIndex = i * CampaignSetSize;
            if (campaignIndex < DataFileMgr.Campaigns.Count && campaign == DataFileMgr.Campaigns[campaignIndex])
            {
                return campaignNames[i];
            }
        }

        return "";
    }

    // Distribution branches add here their own metadata to a submitted map
    // An empty DefaultCar in the result cancels the submission
    private SMapInfo AddDistributionMapMetadata(SMapInfo mapInfo)
    {
        return mapInfo;
    }

    private void SubmitCampaignMaps()
    {
        SSubmitMapsRequest request = new()
        {
            TitleId = LoadedTitle.TitleId,
        };

        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var campaigns = GetSubmittedCampaigns();

        foreach (var campaign in campaigns)
        {
            var campaignName = GetCampaignName(campaign);
            var order = 0;
            foreach (var group in campaign.MapGroups)
            {
                foreach (var map in group.MapInfos)
                {
                    SMapInfo mapInfo = new()
                    {
                        Name = map.Name,
                        Uid = map.MapUid,
                        Collection = map.CollectionName,
                        AuthorLogin = map.AuthorLogin,
                        AuthorNickname = map.AuthorNickName,
                        Order = order,
                        Campaign = campaignName,
                        AuthorTime = map.TMObjective_AuthorTime,
                        GoldTime = map.TMObjective_GoldTime,
                        SilverTime = map.TMObjective_SilverTime,
                        BronzeTime = map.TMObjective_BronzeTime,
                        DefaultCar = GetDefaultCar(map),
                        MedalPoints = 0,
                    };
                    mapInfo = AddDistributionMapMetadata(mapInfo);
                    if (mapInfo.DefaultCar == "")
                    {
                        Log($"Campaign submission cancelled: missing car or medal points for {mapInfo.Uid}.");
                        return;
                    }
                    if (map.TMObjective_IsLapRace)
                    {
                        mapInfo.Laps = map.TMObjective_NbLaps;
                    }
                    else 
                    {
                        mapInfo.Laps = 1;
                    }
                    request.Maps!.Add(mapInfo);
                    order += 1;
                }
            }
        }

        SubmitMapsRequest = Http.CreatePost($"{EnvimixWebAPI}/maps", request.ToJson(), $"Authorization: Bearer {EnvimixTurboUserToken}\nContent-Type: application/json");
    }

    // Distribution branches return here the Track of the Day URL their API expects
    private string GetTotdUrl()
    {
        return $"{EnvimixWebAPI}/totd/{LoadedTitle.TitleId}";
    }

    private void RequestTotd()
    {
        TotdRequest = Http.CreateGet(GetTotdUrl());
    }

    private void RequestTitleRelease()
    {
        if (TitleReleaseRequest is not null)
        {
            return;
        }

        TitleReleaseRequest = Http.CreateGet($"{EnvimixWebAPI}/titles/{LoadedTitle.TitleId}/release");
    }

    private void RestoreRecords()
    {
        RestoreRecordsRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/restore-records", "", $"Authorization: Bearer {EnvimixTurboUserToken}");
    }

    // Distribution branches return here when the campaigns starting at index campaignSetNum * CampaignSetSize were released (Unix seconds)
    // An empty result falls back to the title pack release of the car in EvaluateOfflinePoints
    private string GetCampaignReleasedAt(int campaignSetNum)
    {
        var campaignName = GetCampaignName(DataFileMgr.Campaigns[campaignSetNum * CampaignSetSize]);
        if (CampaignsReleasedAt.ContainsKey(campaignName))
        {
            return CampaignsReleasedAt[campaignName];
        }
        return "";
    }

    // Distribution branches return here when validations of the car start earning extra activity points (Unix seconds), by default the release of its campaign or title pack
    private string GetActivityPointsReleasedAt(string car, string releasedAt)
    {
        if (car == "TrafficCar")
        {
            return "1797008400"; // 2026-12-11 17:00 UTC
        }
        return releasedAt;
    }

    private void EvaluateOfflinePoints(STitleGeneralStats stats)
    {
        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var skillpointsTotal = 0;
        var activityPointsTotal = 0;

        var campaignCount = (DataFileMgr.Campaigns.Count + CampaignSetSize - 1) / CampaignSetSize;
        for (var i = 0; i < campaignCount; i++)
        {
            var campaign = DataFileMgr.Campaigns[i * CampaignSetSize];

            var campaignReleaseAt = GetCampaignReleasedAt(i);
            // same as in EnvimixSolo and the solo menu, the webapi gives no points for a disabled default car
            var defaultCarDisabled = GetCampaignName(campaign) == "Stadium";

            foreach (var mapGroup in campaign.MapGroups)
            {
                Yield();
                foreach (var mapInfo in mapGroup.MapInfos)
                {
                    foreach (var car in Cars)
                    {
                        var scoreContext = GetScoreContext(mapInfo, car);
                        var isDefaultCar = IsDefaultCar(mapInfo, car);

                        if (isDefaultCar && defaultCarDisabled)
                        {
                            continue;
                        }

                        var pbTime = ScoreMgr.Map_GetRecord(null, mapInfo.MapUid, scoreContext);

                        if (pbTime == -1)
                        {
                            continue;
                        }

                        var combinationKey = $"{car}_0";

                        if (!stats.Combinations.ContainsKey(mapInfo.MapUid) || !stats.Combinations[mapInfo.MapUid].ContainsKey(combinationKey))
                        {
                            continue;
                        }

                        var combination = stats.Combinations[mapInfo.MapUid][combinationKey];
                        var skillpoints = combination.S;

                        var pbCounting = true;
                        var pbRankCounter = 0;
                        var pbSkillpointRankCounter = 0;
                        var totalRecCount = 0;

                        for (var j = 0; j < skillpoints.Count / 2; j++)
                        {
                            var time = skillpoints[j * 2];
                            var count = skillpoints[j * 2 + 1];

                            totalRecCount += count;

                            if (pbCounting)
                            {
                                pbSkillpointRankCounter += count;
                            }

                            // should be just ==, however in cases where some offline recs are not synced with envimania, this works better
                            if (time >= pbTime)
                            {
                                pbCounting = false;
                                continue;
                            }

                            if (pbCounting)
                            {
                                pbRankCounter += count;
                            }
                        }

                        if (pbSkillpointRankCounter == 0)
                        {
                            pbSkillpointRankCounter = 1; // avoid div by 0
                        }
                        var skillpointsReal = (totalRecCount - pbSkillpointRankCounter) * 100f / pbSkillpointRankCounter;
                        int ceilingSkillpoints;
                        if (skillpointsReal == MathLib.TruncInteger(skillpointsReal))
                        {
                            ceilingSkillpoints = MathLib.TruncInteger(skillpointsReal);
                        }
                        else
                        {
                            ceilingSkillpoints = MathLib.CeilingInteger(skillpointsReal);
                        }

                        skillpointsTotal += ceilingSkillpoints;

                        var wr = pbTime;
                        if (skillpoints.Count > 0)
                        {
                            wr = skillpoints[0]; // first from time+count pair
                        }
                        var wrPb = wr * 1f / pbTime;
                        var activityPointsReal = 1000 * MathLib.Exp(totalRecCount * (wrPb - 1));
                        var activityPoints = MathLib.NearestInteger(activityPointsReal);

                        var validationLogin = combination.VL;
                        var validationTimestampInSeconds = combination.VD;

                        // Campaigns without their own release fall back to the title pack release, like in EnvimixSolo
                        var releasedAt = campaignReleaseAt;
                        if (releasedAt == "")
                        {
                            releasedAt = "1531663200"; // 2018-07-15 14:00 UTC
                        }
                        releasedAt = GetActivityPointsReleasedAt(car, releasedAt);

                        if (!isDefaultCar && validationLogin == LocalUser.Login && validationTimestampInSeconds != "" && releasedAt != "")
                        {
                            var campaignReleaseTimestampInSeconds = releasedAt;
                            var validationAge = TimeLib.GetDelta(validationTimestampInSeconds, campaignReleaseTimestampInSeconds);
                            var extraActivityPointsReal = 100 + validationAge / 86400f * 10;
                            var extraActivityPointsInt = MathLib.NearestInteger(extraActivityPointsReal);
                            activityPoints += extraActivityPointsInt;
                        }

                        activityPointsTotal += activityPoints;
                    }
                }
            }
        }

        LayerCustomEvent(SoloMenuLayer, "SetPoints", new[] { skillpointsTotal.ToString(), activityPointsTotal.ToString() });
    }

    private void ProcessTitleGeneralStats(STitleGeneralStats stats)
    {
        var titleStars = Local<Dictionary<string, Dictionary<string, string>>>.For(SoloMenuLayer.LocalPage);
        titleStars.Set(stats.Stars);

        var titleCombinations = Local<Dictionary<string, Dictionary<string, SCombinationStat>>>.For(SoloMenuLayer.LocalPage);
        titleCombinations.Set(stats.Combinations);

        var leaderboardsUserInfos = Local<Dictionary<string, STitleUserInfo>>.For(LeaderboardsLayer.LocalPage);
        leaderboardsUserInfos.Set(stats.Players);

        var soloUserInfos = Local<Dictionary<string, STitleUserInfo>>.For(SoloMenuLayer.LocalPage);
        soloUserInfos.Set(stats.Players);

        LayerCustomEvent(SoloMenuLayer, "GeneralStats", new[] { "" });
        LayerCustomEvent(LeaderboardsLayer, "UserInfos", new[] { "" });
        EvaluateOfflinePoints(stats);
    }

    private void ProcessTitleCompletionStats(STitleCompletionStats stats)
    {
        var envimixCompletion = Local<IList<SPlayerCompletion>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarCompletion = Local<IList<SPlayerMedals>>.For(LeaderboardsLayer.LocalPage);
        var globalCompletion = Local<IList<SPlayerCompletion>>.For(LeaderboardsLayer.LocalPage);

        envimixCompletion.Set(stats.EnvimixCompletion);
        defaultCarCompletion.Set(stats.DefaultCarCompletion);
        globalCompletion.Set(stats.GlobalCompletion);

        var combinationRecordCount = Local<Dictionary<string, SCombinationRecordCount>>.For(LeaderboardsLayer.LocalPage);
        combinationRecordCount.Set(stats.CombinationRecordCount);

        var envimixCombinationCompletion = Local<Dictionary<string, IList<SPlayerCompletion>>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarCombinationCompletion = Local<Dictionary<string, IList<SPlayerMedals>>>.For(LeaderboardsLayer.LocalPage);
        var globalCombinationCompletion = Local<Dictionary<string, IList<SPlayerCompletion>>>.For(LeaderboardsLayer.LocalPage);

        envimixCombinationCompletion.Set(stats.EnvimixCombinationCompletion);
        defaultCarCombinationCompletion.Set(stats.DefaultCarCombinationCompletion);
        globalCombinationCompletion.Set(stats.GlobalCombinationCompletion);

        LayerCustomEvent(LeaderboardsLayer, "CompletionStats", new[] { stats.EnvimixCompletionPercentage.ToString(), stats.DefaultCarCompletionPercentage.ToString(), stats.GlobalCompletionPercentage.ToString(), stats.EnvimixCompletionPercentages.ToJson(), stats.DefaultCarCompletionPercentages.ToJson(), stats.GlobalCompletionPercentages.ToJson() });

        foreach (var playerCompletion in stats.EnvimixCompletion)
        {
            if (playerCompletion.L == LocalUser.Login)
            {
                LayerCustomEvent(SoloMenuLayer, "Completion", new[] { (playerCompletion.S * 100).ToString() });
                break;
            }
        }
    }

    // Points of the local player in each area, keyed by campaign name or map UID like the scores
    private Dictionary<string, int> GetLocalPlayerPoints(Dictionary<string, IList<SPlayerScore>> areaScores)
    {
        Dictionary<string, int> points = new();
        foreach (var (area, scores) in areaScores)
        {
            foreach (var playerScore in scores)
            {
                if (playerScore.L == LocalUser.Login)
                {
                    points[area] = playerScore.S;
                    break;
                }
            }
        }
        return points;
    }

    private void ProcessTitleSkillpointStats(STitleSkillpointStats stats)
    {
        var envimixMostSkillpoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarMostSkillpoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);
        var globalMostSkillpoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);

        envimixMostSkillpoints.Set(stats.EnvimixMostSkillpoints);
        defaultCarMostSkillpoints.Set(stats.DefaultCarMostSkillpoints);
        globalMostSkillpoints.Set(stats.GlobalMostSkillpoints);

        var envimixCombinationMostSkillpoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarCombinationMostSkillpoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);
        var globalCombinationMostSkillpoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);

        envimixCombinationMostSkillpoints.Set(stats.EnvimixCombinationMostSkillpoints);
        defaultCarCombinationMostSkillpoints.Set(stats.DefaultCarCombinationMostSkillpoints);
        globalCombinationMostSkillpoints.Set(stats.GlobalCombinationMostSkillpoints);

        LayerCustomEvent(LeaderboardsLayer, "SkillpointStats", new[] { "" });

        var campaignSkillpoints = Local<Dictionary<string, int>>.For(SoloMenuLayer.LocalPage);
        campaignSkillpoints.Set(GetLocalPlayerPoints(stats.CampaignMostSkillpoints));
        var mapSkillpoints = Local<Dictionary<string, int>>.For(SoloMenuLayer.LocalPage);
        mapSkillpoints.Set(GetLocalPlayerPoints(stats.MapMostSkillpoints));
        LayerCustomEvent(SoloMenuLayer, "SkillpointBreakdown", new[] { "" });

        foreach (var playerScore in stats.GlobalMostSkillpoints)
        {
            if (playerScore.L == LocalUser.Login)
            {
                LayerCustomEvent(SoloMenuLayer, "Skillpoints", new[] { playerScore.S.ToString() });
                break;
            }
        }
    }

    private void ProcessTitleActivityPointStats(STitleActivityPointStats stats)
    {
        var envimixMostActivityPoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarMostActivityPoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);
        var globalMostActivityPoints = Local<IList<SPlayerScore>>.For(LeaderboardsLayer.LocalPage);

        envimixMostActivityPoints.Set(stats.EnvimixMostActivityPoints);
        defaultCarMostActivityPoints.Set(stats.DefaultCarMostActivityPoints);
        globalMostActivityPoints.Set(stats.GlobalMostActivityPoints);

        var envimixCombinationMostActivityPoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);
        var defaultCarCombinationMostActivityPoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);
        var globalCombinationMostActivityPoints = Local<Dictionary<string, IList<SPlayerScore>>>.For(LeaderboardsLayer.LocalPage);

        envimixCombinationMostActivityPoints.Set(stats.EnvimixCombinationMostActivityPoints);
        defaultCarCombinationMostActivityPoints.Set(stats.DefaultCarCombinationMostActivityPoints);
        globalCombinationMostActivityPoints.Set(stats.GlobalCombinationMostActivityPoints);

        LayerCustomEvent(LeaderboardsLayer, "ActivityPointStats", new[] { "" });

        var campaignActivityPoints = Local<Dictionary<string, int>>.For(SoloMenuLayer.LocalPage);
        campaignActivityPoints.Set(GetLocalPlayerPoints(stats.CampaignMostActivityPoints));
        var mapActivityPoints = Local<Dictionary<string, int>>.For(SoloMenuLayer.LocalPage);
        mapActivityPoints.Set(GetLocalPlayerPoints(stats.MapMostActivityPoints));
        LayerCustomEvent(SoloMenuLayer, "ActivityPointBreakdown", new[] { "" });

        foreach (var playerScore in stats.GlobalMostActivityPoints)
        {
            if (playerScore.L == LocalUser.Login)
            {
                LayerCustomEvent(SoloMenuLayer, "ActivityPoints", new[] { playerScore.S.ToString() });
                break;
            }
        }
    }

    // requests are keyed by "mapUid@zone" so leaderboards of different zones don't replace each other
    private void RequestLeaderboards(string mapUid, int laps, ImmutableArray<string> cars, string zone)
    {
        var requestKey = $"{mapUid}@{zone}";

        foreach (var car in cars)
        {
            if (car == "")
            {
                continue;
            }

            if (LeaderboardRequests.ContainsKey(requestKey) && LeaderboardRequests[requestKey].ContainsKey(car))
            {
                Http.Destroy(LeaderboardRequests[requestKey][car]);
            }

            if (!LeaderboardRequests.ContainsKey(requestKey))
            {
                LeaderboardRequests[requestKey] = new();
            }

            LeaderboardRequests[requestKey][car] = Http.CreateGet($"{EnvimixWebAPI}/envimania/records/{mapUid}/{car}?gravity=0&laps={laps}&zone={zone}");
            Yield(); // requesting more than 2 at once creates some lag
        }
    }

    // Plays a random map of the campaign selected in the solo menu
    // unlockedMapUids limits the choice to those maps, when the solo menu sends an empty list every map can be played
    // Distribution branches can replace this to match their solo menu
    private void Quickplay(IList<string> unlockedMapUids)
    {
        if (DataFileMgr.Campaigns.Count == 0)
        {
            return;
        }

        var campaign = GetCampaignForMaps();

        ImmutableArray<CMapInfo> mapInfos = new();

        foreach (var mapGroup in campaign.MapGroups)
        {
            foreach (var mapInfo in mapGroup.MapInfos)
            {
                if (unlockedMapUids.Count > 0 && !unlockedMapUids.Contains(mapInfo.MapUid))
                {
                    continue;
                }
                mapInfos.Add(mapInfo);
            }
        }

        if (mapInfos.Length == 0)
        {
            return;
        }

        var randomIndex = MathLib.Rand(0, mapInfos.Length - 1);
        var mapToPlay = mapInfos[randomIndex];

        PlayMap(campaign, mapToPlay);
    }
}
