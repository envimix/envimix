using Envimix.Scripts.Libs.BigBang1112;
using Envimix.Scripts.Libs.Envimix;
using System.Collections.Immutable;

namespace Envimix.Scripts.Modes.TrackMania;

[Include(typeof(Envimania))]
public class EnvimixSolo : Envimix
{
    public struct SGhostMetadata
    {
        public string FileName;
        public int Index;
        public string Nickname;
        public int Time;
    }

    public struct STargetGhost
    {
        public string Nickname;
        public string AvatarUrl;
        public string Car;
        public int Time;
        public IList<int> Checkpoints;
    }

    public struct SRatingClientRequest
    {
        public Envimania.SMapInfo Map;
        public string Car;
        public int Gravity;
        public Envimania.SRating Rating;
    }

    public struct SRatingClientResponse
    {
        public Envimania.SFilteredRating Rating;
    }

    public struct STitleDto
    {
        public string Id;
        public string DisplayName;
        public string ReleasedAt;
    }

    public struct SCampaignDto
    {
        public string Name;
        public string ReleasedAt;
    }

    public struct SMapInfoResponse
    {
        public string Name;
        public string Uid;
        public string Collection;
        public STitleDto TitlePack;
        public SCampaignDto Campaign;
        public ImmutableArray<Envimania.SFilteredRating> Ratings;
        public IList<Envimania.SFilteredRating> UserRatings;
        public Dictionary<string, Envimania.SEnvimaniaRecord> Validations;
        public Dictionary<string, Envimania.SStar> Stars;
        public Dictionary<string, ImmutableArray<int>> Skillpoints;
    }

    [Setting(As = "Custom countdown")]
    public int CustomCountdown = -1;

    [Setting] public new bool ExploreMode = false;

    public Dictionary<Ident, string> LocalGhostsTaskFiles;
    public IList<CTaskResult_GhostList> LocalGhostsTasks;
    public Dictionary<string, IList<CGhost>> LocalGhosts;

    public Dictionary<Ident, string> OnlineGhostsTaskUrls;
    public Dictionary<string, CTaskResult_Ghost> OnlineGhostsTasks;
    public Dictionary<string, CGhost> OnlineGhosts;

    public Dictionary<CGhost, Ident> SpawnedGhosts;
    public Dictionary<CGhost, Ident> SpawnedPersonalGhosts;
    public Dictionary<CGhost, string> GhostAvatarUrls;
    public Dictionary<string, string> OnlineGhostAvatarUrls;
    public Dictionary<CGhost, string> GhostCars;
    public Dictionary<string, string> OnlineGhostCars;

    [Netwrite] public bool Outro { get; set; }
    public CGhost? OutroGhost;
    public int OutroGhostMaxFinishLength;
    public bool OutroGhostReachedMaxFinishLength;
    public Ident? OutroGhostViewInst;
    public int OutroGhostEndTime;
    public CTaskResult? GhostUploadTask;
    [Netwrite] public bool GhostToUpload { get; set; }
    public string GhostUploadFailedAt;
    public int GhostUploadRetries;
    public string? GhostFinishTimestamp;
    public CTaskResult? NewRecordTask;
    public string MapInfoFailedAt;
    // set once the webapi turns out unreachable in offline mode, so map info is no longer fetched
    public bool OfflineMode;
    public string PersonalRatingUpdatedAt;
    public CTaskResult? SaveReplayTask;
    public CHttpRequest? LeaderboardRequest;
    public CHttpRequest? MapInfoRequest;

    public IList<CTaskResult_Ghost> PersonalGhostTasks;
    public Dictionary<Ident, string> PersonalGhostFilterKeys;
    public Dictionary<string, CGhost> PersonalBestGhosts;
    public bool NewPersonalBest;
    // the PB is the online one: requested once per map for each filter key (car and gravity), its ghost replaces the local PB ghost
    // and no record of the player means no PB, the local PB stays only when the webapi doesn't respond
    public Dictionary<string, CHttpRequest> OnlinePersonalBestRequests;
    public IList<string> OnlinePersonalBestKeys;
    // the online PB time of each filter key once the webapi responded (-1 without a record of the player), the points are computed from it
    public Dictionary<string, int> OnlinePersonalBestTimes;

    [Netwrite] public IList<SGhostMetadata> LocalGhostMetadata { get; set; }
    [Netwrite] public int LocalGhostMetadataUpdatedAt { get; set; }
    // selected ghosts for the Targets manialink, the client cannot access race ghosts directly
    [Netwrite] public IList<STargetGhost> TargetGhosts { get; set; }
    [Netwrite] public bool CanListenToUIEvents { get; set; }
    [Local(LocalFor.Users0)] public string EnvimixTurboUserToken { get; set; } = "";
    [Local(LocalFor.Users0)] public string EnvimixTurboUserBanReason { get; set; } = "";
    [Local(LocalFor.Users0)] public string TitleKey { get; set; } = "";
    // filled by the solo menu with world maps the player hasn't unlocked yet (map uid -> reason)
    [Local(LocalFor.Users0)] public Dictionary<string, string> LockedWorldMaps { get; set; }

    [Netwrite] public bool RatingOpen { get; set; }
    [Netwrite] public bool ReplaySaved { get; set; }

    [Netwrite] public Envimania.SEnvimaniaRecordsResponse EndscreenRecordsResponse { get; set; }
    [Netwrite] public int EndscreenRecordsResponseErrorCode { get; set; }
    [Netwrite] public int EndscreenRecordsResponseReceivedAt { get; set; }
    [Netwrite] public bool ForceQuit { get; set; }

    public const string ScoreContextPrefix = "";
    public const string ScoreContextSuffix = "";
    public const string DisabledCarMessage = "Default car is disabled until completing a different car.";
    
    // Keep a local alias so the generator emits the ManiaScript constant name.
    private const string NonUnlockableCarMessage = DefaultDisabledCarMessage;

    public bool EnqueuedRespawn;
    public string EnqueuedRespawnCar = "";

    public override void OnServerInit()
    {
        ClientManiaAppUrl = "file://Media/ManiaApps/EnvimixSingleplayerClient.Script.txt";

        UIManager.UIAll.ScoreTableVisibility = CUIConfig.EVisibility.ForcedHidden;
        UIManager.UIAll.ScoreTableOnlyManialink = true;
        UIManager.UIAll.OverlayHideSpectatorControllers = true;

        Outro = false;
        OutroGhostMaxFinishLength = 1500;
        RatingOpen = false;
        ReplaySaved = false;
        EndscreenRecordsResponseErrorCode = 0;
    }

    // Distribution branches return true here for the campaigns that don't let players drive the default car, matching DefaultCarEnabled of the campaigns in the webapi
    // Maps outside of these campaigns can always be driven with it
    private bool IsDefaultCarDisabledInCampaign(int campaignIndex)
    {
        // campaigns come in sets of 12, one campaign per score context, and Stadium is the third set like in GetCampaignName of MainMenu
        return campaignIndex == 2 * 12;
    }

    private bool IsDefaultCarDisabledOnMap()
    {
        for (var i = 0; i < DataFileMgr.Campaigns.Count; i++)
        {
            if (!IsDefaultCarDisabledInCampaign(i))
            {
                continue;
            }

            foreach (var mapGroup in DataFileMgr.Campaigns[i].MapGroups)
            {
                foreach (var mapInfo in mapGroup.MapInfos)
                {
                    if (mapInfo.MapUid == Map.MapInfo.MapUid)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public override void OnMapLoad()
    {
        Wait(() => Players.Count > 0); // Sync the player, as it's not available right after map load

        RaceGhost_RemoveAll();

        // the netwrite list outlives a script restart, so ghosts from the previous run must not stay in it
        UpdateTargetGhosts();

        // the map decides here instead of the setting, so it doesn't matter if it was opened from a campaign, local play or a link
        // explore runs on a copy of the map with a different uid, so it always has the default car
        DisableDefaultCarOnMap = IsDefaultCarDisabledOnMap();
        OverrideEnableDefaultCar = !DisableDefaultCarOnMap;

        PrespawnEnvimixPlayers();

        RequestPersonalGhosts();
        ResetOnlinePersonalBests();
        RequestOnlinePersonalBest(GetPlayer());
    }

    public override void OnGameStart()
    {
        CanListenToUIEvents = true;
    }

    public override void OnMapStart()
    {
        // local progression check, the webapi enforces the same on map visit but that can't happen offline
        // explore runs on a copy of the map, so EnvimixExplore checks the original map uid instead
        if (!ExploreMode && LockedWorldMaps.ContainsKey(Map.MapInfo.MapUid))
        {
            Log(nameof(EnvimixSolo), $"Forcing quit as the map is locked: {LockedWorldMaps[Map.MapInfo.MapUid]}.");
            // no early return, this body is inlined into a label in the generated script
            ForceQuit = true;
        }
        else if (!ExploreMode)
        {
            RequestMapVisit();
        }
    }

    public override void OnUIEvent(CUIConfigEvent e)
    {
        switch (e.Type)
        {
            case CUIConfigEvent.EType.OnLayerCustomEvent:
                ProcessGeneralEnvimixEvents(e);
                ProcessUpdateSkinEvent(e);
                ProcessUpdateCarEvent(e);
                ProcessReplayEvent(e);
                ProcessEndscreenEvent(e);
                ProcessStarEvent(e);
                // ProcessUpdateGravityEvent(e); unexpected behavior due to GravityCoef being applied once after spawning
                break;
        }
    }

    public override void OnPlayerAdded(CTmModeEvent e)
    {
        PrespawnPlayer(e.Player);
    }

    public override void OnPlayerGiveUp(CTmModeEvent e)
    {
        if (FinishedAt != -1)
        {
            Discard(e);
        }
    }

    public override void OnPlayerFinish(CTmModeEvent e)
    {
        FinishedAt = Now;
        UIManager.GetUI(e.Player).UISequence = CUIConfig.EUISequence.Outro;
        OutroGhost = ScoreMgr.Playground_GetPlayerGhost(e.Player);
        GhostFinishTimestamp = TimeLib.GetCurrent();
    }

    public override void OnPlayerFirstFinishOrImprovement(CTmModeEvent e)
    {
        NewPersonalBest = true;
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

    // The game can drop the finished run shortly after the finish (seen on very short maps), the ghost is then null or without a time,
    // so the ghost from the finish is replaced only by a longer ghost of the same run
    private void ExtendOutroGhost(CTmPlayer player)
    {
        var extendedGhost = ScoreMgr.Playground_GetPlayerGhost(player);

        if (extendedGhost is null)
        {
            Log(nameof(EnvimixSolo), "Outro ghost cannot be extended, using the ghost from the finish.");
        }
        else if (OutroGhost is not null && extendedGhost.Result.Time != OutroGhost.Result.Time)
        {
            Log(nameof(EnvimixSolo), $"Outro ghost cannot be extended (time {extendedGhost.Result.Time} instead of {OutroGhost.Result.Time}), using the ghost from the finish.");
        }
        else
        {
            OutroGhost = extendedGhost;
        }
    }

    public override void OnGameLoop()
    {
        if (Outro)
        {
            if (Now > OutroGhostEndTime)
            {
                var ui = UIManager.GetUI(GetPlayer());
                ui.UISequence = CUIConfig.EUISequence.PlayersPresentation; // quick reset to ghost-less black bars
                Sleep(100); // yield is not enough, must be enough sleep time, 100 seems stable
                ui.UISequence = CUIConfig.EUISequence.EndRound;
                OutroGhostEndTime = Now + 3500 + OutroGhost!.Result.Time;
            }
        }
        else
        {
            foreach (var player in PlayersWaiting)
            {
                if (IsWaitingDueToDisabledDefaultCar(player))
                {
                    continue;
                }

                TrySpawnEnvimixSoloPlayer(player, frozen: false);
            }
        }

        // Extends outro ghost until maximum safe
        if (FinishedAt != -1 && Now > FinishedAt + OutroGhostMaxFinishLength && !OutroGhostReachedMaxFinishLength)
        {
            Log(nameof(EnvimixSolo), "Extending outro ghost to maximum length.");
            ExtendOutroGhost(GetPlayer());
            if (NewPersonalBest)
            {
                AcknowledgePersonalBest(GetPlayer(), OutroGhost);
            }
            else
            {
                // just update the leaderboard on endscreen
                RequestLeaderboard();
            }
            OutroGhostReachedMaxFinishLength = true;
        }

        if (GhostUploadTask is not null && !GhostUploadTask.IsProcessing)
        {
            if (GhostUploadTask.HasSucceeded)
            {
                Log(nameof(EnvimixSolo), "Ghost upload succeeded.");
                DataFileMgr.TaskResult_Release(GhostUploadTask.Id);
                GhostUploadTask = null;
                GhostToUpload = false;
                GhostUploadFailedAt = "";
                GhostUploadRetries = 0;
                RequestLeaderboard();
                RequestMapInfo();
            }
            else
            {
                Log(nameof(EnvimixSolo), $"Ghost upload failed - {GhostUploadTask.ErrorType} {GhostUploadTask.ErrorCode} {GhostUploadTask.ErrorDescription}.");

                // unsure yet
                var isOfflineMode = GhostUploadTask.ErrorCode == "0x00002716";

                DataFileMgr.TaskResult_Release(GhostUploadTask.Id);
                GhostUploadTask = null;

                if (isOfflineMode)
                {
                    OfflineMode = true;
                    // meant to fail but reaches the needed code path
                    RequestLeaderboard();
                    GhostToUpload = false;
                }
                else if (GhostUploadRetries < 3)
                {
                    // GhostToUpload stays set until the retry, so the outro keeps map changes blocked
                    GhostUploadFailedAt = TimeLib.GetCurrent();
                }
                else
                {
                    GhostUploadRetries = 0;
                    GhostToUpload = false;
                }
            }
        }

        if (GhostUploadRetries < 3 && GhostUploadFailedAt != "" && TimeLib.GetDelta(TimeLib.GetCurrent(), GhostUploadFailedAt) > 1)
        {
            GhostUploadRetries += 1;
            GhostUploadFailedAt = "";
            Log(nameof(EnvimixSolo), $"Retrying ghost upload... {GhostUploadRetries}/3");
            UploadGhost(OutroGhost!);
        }

        if (LeaderboardRequest is not null && LeaderboardRequest.IsCompleted)
        {
            if (LeaderboardRequest.StatusCode == 200)
            {
                Log(nameof(EnvimixSolo), "Leaderboard data received from webapi.");

                Envimania.SEnvimaniaRecordsResponse response = new();

                if (!response.FromJson(LeaderboardRequest.Result))
                {
                    Log(nameof(EnvimixSolo), "Leaderboard has a JSON issue.");
                    Log(nameof(EnvimixSolo), LeaderboardRequest.Result);
                }

                // admins also receive removed records, the endscreen shows the same leaderboard as to everyone else
                EndscreenRecordsResponse = WithoutRemovedRecords(response);
                EndscreenRecordsResponseErrorCode = 0;
            }
            else
            {
                if (LeaderboardRequest.StatusCode == 10006)
                {
                    OfflineMode = true;
                    Log(nameof(EnvimixSolo), $"Failed to get leaderboard data from webapi (offline mode)");
                }
                else
                {
                    Log(nameof(EnvimixSolo), $"Failed to get leaderboard data from webapi (status code: {LeaderboardRequest.StatusCode})");
                }
                EndscreenRecordsResponseErrorCode = LeaderboardRequest.StatusCode;
            }
            EndscreenRecordsResponseReceivedAt = Now;
            Http.Destroy(LeaderboardRequest);
            LeaderboardRequest = null;
        }

        if (NewRecordTask is not null && !NewRecordTask.IsProcessing)
        {
            if (NewRecordTask.HasSucceeded)
            {
                Log(nameof(EnvimixSolo), "New record registered successfully.");
            }
            else
            {
                Log(nameof(EnvimixSolo), $"New record registration failed - {NewRecordTask.ErrorType} {NewRecordTask.ErrorCode} {NewRecordTask.ErrorDescription}.");
            }
            DataFileMgr.TaskResult_Release(NewRecordTask.Id);
            NewRecordTask = null;
        }

        if (MapInfoRequest is not null && MapInfoRequest.IsCompleted)
        {
            var forceQuit = false;

            if (MapInfoRequest.StatusCode == 200)
            {
                SMapInfoResponse mapInfoResponse = new();

                if (!mapInfoResponse.FromJson(MapInfoRequest.Result))
                {
                    // map info can have json issue when title pack is null
                }

                var validations = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecord>>.For(Teams[0]);

                foreach (var (key, validationRec) in mapInfoResponse.Validations!)
                {
                    validations.Get()[key] = validationRec;
                }

                Dictionary<string, Envimania.SRating> ratings = new();

                foreach (var filteredRating in mapInfoResponse.Ratings)
                {
                    ratings[ConstructRatingFilterKey(filteredRating.Filter)] = filteredRating.Rating;
                }

                Ratings = ratings;
                Stars = mapInfoResponse.Stars!;

                var skillpoints = Netwrite<Dictionary<string, int>>.For(Teams[0]);
                var activityPoints = Netwrite<Dictionary<string, int>>.For(Teams[0]);

                foreach (var car in DisplayedCars)
                {
                    var scoreContext = GetScoreContext(car);
                    var isDefaultCar = MapPlayerModelName == car;

                    // currently validation key, should be something else, but it is needed to retrieve the validation for extra activity points anyway
                    // so wtf if this mess either way
                    var key = $"{car}_0_{GetLaps()}";
                    var pbTime = ScoreMgr.Map_GetRecord(null, Map.MapInfo.MapUid, scoreContext);

                    if (!IsDefaultCarEnabled() && IsDefaultCarUnlockable() && pbTime != -1 && MapPlayerModelName != car)
                    {
                        OverrideEnableDefaultCar = true;
                    }

                    // the points are of the online PB once the webapi responded, unlocking the default car above stays on the local record
                    if (OnlinePersonalBestTimes.ContainsKey(ConstructFilterKey(car)))
                    {
                        pbTime = OnlinePersonalBestTimes[ConstructFilterKey(car)];
                    }

                    if (pbTime != -1 && mapInfoResponse.Skillpoints!.ContainsKey(key))
                    {
                        var times = mapInfoResponse.Skillpoints[key];

                        var pbCounting = true;
                        var pbRankCounter = 0;
                        var pbSkillpointRankCounter = 0;
                        var totalRecCount = 0;

                        for (var i = 0; i < times.Length / 2; i++)
                        {
                            var time = times[i * 2];
                            var count = times[i * 2 + 1];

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
                        Log(nameof(EnvimixSolo), $"Skillpoints calculation: ({totalRecCount} - {pbSkillpointRankCounter}) * 100 / {pbSkillpointRankCounter} = {skillpointsReal} (ceiling: {ceilingSkillpoints})");

                        skillpoints.Get()[key] = ceilingSkillpoints;

                        var wr = pbTime;
                        if (times.Length > 0)
                        {
                            wr = times[0];
                        }
                        var wrPb = wr * 1f / pbTime;
                        var activityPointsReal = 1000 * MathLib.Exp(totalRecCount * (wrPb - 1));
                        var activityPointsInt = MathLib.NearestInteger(activityPointsReal);

                        Log(nameof(EnvimixSolo), $"Activity points calculation for {car}: 1000 * exp({totalRecCount} * ({wr} / {pbTime} - 1)) = {activityPointsReal} (nearest: {activityPointsInt})");

                        if (!isDefaultCar && mapInfoResponse.Validations.ContainsKey(key))
                        {
                            var validation = mapInfoResponse.Validations[key];
                            var releasedAt = mapInfoResponse.Campaign.ReleasedAt;
                            if (releasedAt == "")
                            {
                                releasedAt = mapInfoResponse.TitlePack.ReleasedAt;
                            }
                            releasedAt = GetActivityPointsReleasedAt(car, releasedAt);

                            if (validation.User.Login == GetPlayer().User.Login && validation.DrivenAt != "" && releasedAt != "")
                            {
                                var validationTimestampInSeconds = validation.DrivenAt;
                                var campaignReleaseTimestampInSeconds = releasedAt;
                                var validationAge = TimeLib.GetDelta(validationTimestampInSeconds, campaignReleaseTimestampInSeconds);
                                var extraActivityPointsReal = 100 + validationAge / 86400f * 10;
                                var extraActivityPointsInt = MathLib.NearestInteger(extraActivityPointsReal);
                                Log(nameof(EnvimixSolo), $"Extra activity points calculation for {car}: 100 + ({validationTimestampInSeconds} - {campaignReleaseTimestampInSeconds}) / 86400 * 10 = {extraActivityPointsReal} (nearest: {extraActivityPointsInt})");
                                activityPointsInt += extraActivityPointsInt;
                            }
                        }
                        activityPoints.Get()[key] = activityPointsInt;
                    }
                    else
                    {
                        skillpoints.Get().Remove(key);
                        activityPoints.Get().Remove(key);
                    }
                }

                var myRatings = Netwrite<IList<Envimania.SFilteredRating>>.For(UIManager.GetUI(GetPlayer()));
                myRatings.Set(mapInfoResponse.UserRatings!);

                RatingEnabled = true;

                // this is overflow simulator but the game is paused during ratings often so Now doesnt update to this properly so this just works okay?? be cool with it
                RatingsUpdatedAt = TextLib.ToInteger(TimeLib.GetCurrent());

                ValidationsUpdatedAt = Now;

                Log(nameof(EnvimixSolo), $"Map info for '{mapInfoResponse.Name}' ({mapInfoResponse.Uid}) received from webapi.");
            }
            else
            {
                if (MapInfoRequest.StatusCode == 10006)
                {
                    OfflineMode = true;
                    Log(nameof(EnvimixSolo), $"Failed to get map info from webapi (offline mode)");
                }
                else
                {
                    Log(nameof(EnvimixSolo), $"Failed to get map info from webapi (status code: {MapInfoRequest.StatusCode})");
                }

                RatingEnabled = false;

                // avoid force quit in endscreen (FinishedAt == -1) so the user can save a replay
                if (FinishedAt == -1 && MapInfoRequest.StatusCode is 401 or 403)
                {
                    forceQuit = true;
                }

                // no retries in offline mode
                if (MapInfoRequest.StatusCode != 10006)
                {
                    MapInfoFailedAt = TimeLib.GetCurrent();
                }
            }
            Http.Destroy(MapInfoRequest);
            MapInfoRequest = null;

            // quit like this so that the http request is destroyed and wont cause an overflow
            if (forceQuit)
            {
                Log(nameof(EnvimixSolo), "Forcing quit due to authorization failure to ensure safe runs.");
                ForceQuit = true;
            }
        }

        if (MapInfoFailedAt != "" && TimeLib.GetDelta(TimeLib.GetCurrent(), MapInfoFailedAt) > 5)
        {
            Log(nameof(EnvimixSolo), "Retrying map info request...");
            RequestMapVisit(); // may count visit for record submittion but its miniature issue
            MapInfoFailedAt = "";
        }

        if (SaveReplayTask is not null && !SaveReplayTask.IsProcessing)
        {
            if (SaveReplayTask.HasSucceeded)
            {
                ReplaySaved = true;
                Log(nameof(EnvimixSolo), "Outro replay saved successfully.");
            }
            else
            {
                Log(nameof(EnvimixSolo), $"Failed to save outro replay - {SaveReplayTask.ErrorType} {SaveReplayTask.ErrorCode} {SaveReplayTask.ErrorDescription}.");
            }
            
            DataFileMgr.TaskResult_Release(SaveReplayTask.Id);
            SaveReplayTask = null;
        }

        if (EnvimixTurboUserBanReason != "")
        {
            Log(nameof(EnvimixSolo), "Forcing quit due to a ban.");
            ForceQuit = true;
        }

        if (EnqueuedRespawn && OnlineGhostsTasks.Count == 0)
        {
            EnqueuedRespawn = false;
            var player = GetPlayer();
            // Net_Car must only change together with the respawn, otherwise it would desync from the actual car model
            SetValidClientCar(player, EnqueuedRespawnCar);
            var car = Netwrite<string>.For(player);
            var frozen = false;
            var spawned = SpawnEnvimixSoloPlayer(player, car.Get(), frozen);
        }

        CheckForOnlinePersonalBests();
        CheckForPersonalGhosts();
        CheckForLocalGhosts();
        CheckForOnlineGhosts();
        CheckPersonalRatings();
    }

    private CTmPlayer GetPlayer()
    {
        return Players[0];
    }

    // Distribution branches return here the score context the records of the car on this map are stored in
    private string GetScoreContext(string car)
    {
        if (MapPlayerModelName == car)
        {
            return $"{ScoreContextPrefix}{ScoreContextSuffix}";
        }
        return $"{ScoreContextPrefix}{car}{ScoreContextSuffix}";
    }

    private void RequestPersonalGhosts()
    {
        foreach (var car in DisplayedCars)
        {
            // alternatively, fetch personal best from envimix webapi

            var scoreContext = GetScoreContext(car);

            var key = ConstructFilterKey(car);
            var task = ScoreMgr.Map_GetRecordGhost(null, Map.MapInfo.MapUid, scoreContext);

            if (task is null)
            {
                continue;
            }

            PersonalGhostFilterKeys[task.Id] = key;
            PersonalGhostTasks.Add(task);
        }
    }

    // The filter keys don't hold the map, so the online PBs are requested again on each map
    private void ResetOnlinePersonalBests()
    {
        foreach (var (key, request) in OnlinePersonalBestRequests)
        {
            Http.Destroy(request);
        }

        OnlinePersonalBestRequests.Clear();
        OnlinePersonalBestKeys.Clear();
        OnlinePersonalBestTimes.Clear();
    }

    private void RequestOnlinePersonalBest(CTmPlayer player)
    {
        var key = ConstructFilterKey(player);

        if (OfflineMode || ExploreMode || OnlinePersonalBestKeys.Contains(key))
        {
            return;
        }

        OnlinePersonalBestKeys.Add(key);

        var car = Netwrite<string>.For(player);
        var gravity = Netwrite<int>.For(player);
        var envimixTurboUserToken = Local<string>.For(player.User);
        OnlinePersonalBestRequests[key] = Http.CreateGet($"{EnvimixWebAPI}/envimania/records/{Map.MapInfo.MapUid}/{car.Get()}?gravity={gravity.Get()}&laps={GetLaps()}", false, $"Authorization: Bearer {envimixTurboUserToken.Get()}");
    }

    private void SpawnPersonalGhost(CTmPlayer player)
    {
        // every spawn passes here, so this also covers car and gravity changes
        RequestOnlinePersonalBest(player);

        foreach (var (ghost, spawnIdent) in SpawnedPersonalGhosts)
        {
            RaceGhost_Remove(spawnIdent);
        }
        SpawnedPersonalGhosts.Clear();

        var key = ConstructFilterKey(player);
        if (PersonalBestGhosts.ContainsKey(key))
        {
            var pbGhost = PersonalBestGhosts[key];
            SpawnedPersonalGhosts[pbGhost] = RaceGhost_Add(pbGhost, DisplayAsPlayerBest: true);
        }
    }

    private void RequestMapInfo()
    {
        if (OfflineMode)
        {
            return;
        }

        var envimixTurboUserToken = Local<string>.For(GetPlayer().User);
        MapInfoRequest = Http.CreateGet($"{EnvimixWebAPI}/maps/{Map.MapInfo.MapUid}", false, $"Authorization: Bearer {envimixTurboUserToken.Get()}");
    }

    private void RequestMapVisit()
    {
        var envimixTurboUserToken = Local<string>.For(GetPlayer().User);
        MapInfoRequest = Http.CreatePost($"{EnvimixWebAPI}/maps/{Map.MapInfo.MapUid}", CreateMapInfo().ToJson(), $"Authorization: Bearer {envimixTurboUserToken.Get()}\nContent-Type: application/json");
    }

    private void RequestLeaderboard()
    {
        var car = Netwrite<string>.For(GetPlayer());
        var gravity = Netwrite<int>.For(GetPlayer());

        Log(nameof(EnvimixSolo), $"Requesting endscreen leaderboard for car '{car.Get()}'...");

        var envimixTurboUserToken = Local<string>.For(GetPlayer().User);
        LeaderboardRequest = Http.CreateGet($"{EnvimixWebAPI}/envimania/records/{Map.MapInfo.MapUid}/{car.Get()}?gravity={gravity.Get()}&laps={GetLaps()}", false, $"Authorization: Bearer {envimixTurboUserToken.Get()}");
    }

    // Distribution branches return false here when completing a different car must not unlock a disabled default car
    private bool IsDefaultCarUnlockable()
    {
        return false;
    }

    private string GetDisabledCarMessage()
    {
        if (IsDefaultCarUnlockable())
        {
            return DisabledCarMessage;
        }
        return NonUnlockableCarMessage;
    }

    private bool TrySpawnEnvimixSoloPlayer(CTmPlayer player, bool frozen)
    {
        bool spawned;

        if (frozen)
        {
            spawned = TrySpawnEnvimixPlayer(player, frozen, GetDisabledCarMessage());
        }
        else if (CustomCountdown < 0)
        {
            spawned = TrySpawnEnvimixPlayer(player, -1, GetDisabledCarMessage());
        }
        else
        {
            spawned = TrySpawnEnvimixPlayer(player, Now + CustomCountdown, GetDisabledCarMessage());
        }

        SpawnPersonalGhost(player);

        return spawned;
    }

    public bool SpawnEnvimixSoloPlayer(CTmPlayer player, string car, bool frozen)
    {
        bool spawned;

        if (frozen)
        {
            spawned = SpawnEnvimixPlayer(player, car, frozen);
        }
        else if (CustomCountdown < 0)
        {
            spawned = SpawnEnvimixPlayer(player, car, -1);
        }
        else
        {
            spawned = SpawnEnvimixPlayer(player, car, Now + CustomCountdown);
        }

        UpdateDisabledCarNotice(player, GetDisabledCarMessage());

        SpawnPersonalGhost(player);

        return spawned;
    }

    private void ProcessUpdateCarEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "Car":
                if (e.CustomEventData.Count > 0)
                {
                    var carName = e.CustomEventData[0];
                    var player = GetPlayer(e.UI);

                    if (e.CustomEventData.Count > 1)
                    {
                        var respawn = true; // always respawn on Car event

                        if (OnlineGhostsTasks.Count > 0)
                        {
                            // Defer Net_Car together with the respawn, otherwise the player would keep
                            // driving the old model while Net_Car already reports the newly picked car
                            EnqueuedRespawnCar = carName;
                            EnqueuedRespawn = true;
                        }
                        else if (respawn)
                        {
                            SetValidClientCar(player, carName);

                            var car = Netwrite<string>.For(player);
                            var frozen = e.CustomEventData.Count > 2 && e.CustomEventData[2] == "True";
                            var spawned = SpawnEnvimixSoloPlayer(player, car.Get(), frozen);
                        }
                    }
                }
                break;
        }
    }

    private void UpdateTargetGhosts()
    {
        TargetGhosts.Clear();

        foreach (var (ghost, spawnIdent) in SpawnedGhosts)
        {
            var avatarUrl = "";

            if (GhostAvatarUrls.ContainsKey(ghost))
            {
                avatarUrl = GhostAvatarUrls[ghost];
            }
            else if (ghost.Nickname == GetPlayer().User.Name)
            {
                // local ghosts carry no login, so only own ghosts can be matched to an avatar
                avatarUrl = GetPlayer().User.AvatarUrl;
            }

            var car = "";

            if (GhostCars.ContainsKey(ghost))
            {
                car = GhostCars[ghost];
            }

            STargetGhost targetGhost = new()
            {
                Nickname = ghost.Nickname,
                AvatarUrl = avatarUrl,
                Car = car,
                Time = ghost.Result.Time
            };

            // the engine array cannot be assigned to a struct member directly, so it is copied
            foreach (var checkpoint in ghost.Result.Checkpoints)
            {
                targetGhost.Checkpoints.Add(checkpoint);
            }

            TargetGhosts.Add(targetGhost);
        }
    }

    // strips formatting and replaces characters that can't be in a file name, so a slash in a map or player name doesn't create a folder
    private static string GetFileNameSafeText(string text)
    {
        var safeText = TextLib.StripFormatting(text);
        foreach (var invalidChar in new[] { "/", "\\", ":", "*", "?", "\"", "<", ">", "|" })
        {
            safeText = TextLib.Replace(safeText, invalidChar, "-");
        }
        return safeText;
    }

    private void ProcessReplayEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "ResetReplays":
                LocalGhostMetadata.Clear();
                break;
            case "Replay":
                var fileName = e.CustomEventData[0];
                var task = DataFileMgr.Replay_Load(fileName);
                LocalGhostsTaskFiles[task.Id] = fileName;
                LocalGhostsTasks.Add(task);
                break;
            case "AddGhost":
                var replayFileNameAdd = e.CustomEventData[0];
                var ghostIndexAdd = e.CustomEventData[1];
                var ghostToAdd = LocalGhosts[replayFileNameAdd][TextLib.ToInteger(ghostIndexAdd)];
                SpawnedGhosts[ghostToAdd] = RaceGhost_Add(ghostToAdd, DisplayAsPlayerBest: false);

                if (e.CustomEventData.Count > 2)
                {
                    GhostCars[ghostToAdd] = e.CustomEventData[2];
                }

                UpdateTargetGhosts();

                Log(nameof(EnvimixSolo), $"Ghost '{replayFileNameAdd}' (#{ghostIndexAdd}) added.");

                break;
            case "RemoveGhost":
                var replayFileNameRemove = e.CustomEventData[0];
                var ghostIndexRemove = e.CustomEventData[1];
                var ghostToRemove = LocalGhosts[replayFileNameRemove][TextLib.ToInteger(ghostIndexRemove)];

                if (SpawnedGhosts.ContainsKey(ghostToRemove))
                {
                    RaceGhost_Remove(SpawnedGhosts[ghostToRemove]);
                    SpawnedGhosts.Remove(ghostToRemove);
                    UpdateTargetGhosts();

                    Log(nameof(EnvimixSolo), $"Ghost '{replayFileNameRemove}' (#{ghostIndexRemove}) removed.");
                }
                else
                {
                    Log(nameof(EnvimixSolo), $"Ghost '{replayFileNameRemove}' (#{ghostIndexRemove}) is missing but shouldn't be.");
                }

                break;
            case "AddOnlineGhost":
                var replayUrlAdd = e.CustomEventData[0];

                if (e.CustomEventData.Count > 1)
                {
                    OnlineGhostAvatarUrls[replayUrlAdd] = e.CustomEventData[1];
                }

                if (e.CustomEventData.Count > 2)
                {
                    OnlineGhostCars[replayUrlAdd] = e.CustomEventData[2];
                }

                if (OnlineGhosts.ContainsKey(replayUrlAdd))
                {
                    var ghost = OnlineGhosts[replayUrlAdd];
                    SpawnedGhosts[ghost] = RaceGhost_Add(ghost, DisplayAsPlayerBest: false);
                    UpdateTargetGhosts();
                    Log(nameof(EnvimixSolo), $"Online ghost from '{ghost.Nickname}' is already downloaded.");
                }
                else
                {
                    Log(nameof(EnvimixSolo), "Downloading online ghost...");
                    var onlineGhostTask = DataFileMgr.Ghost_Download(replayUrlAdd, replayUrlAdd);
                    OnlineGhostsTasks[replayUrlAdd] = onlineGhostTask;
                    OnlineGhostsTaskUrls[onlineGhostTask.Id] = replayUrlAdd;
                }
                break;
            case "RemoveOnlineGhost":
                var replayUrlRemove = e.CustomEventData[0];
                if (OnlineGhosts.ContainsKey(replayUrlRemove))
                {
                    var onlineGhostToRemove = OnlineGhosts[replayUrlRemove];

                    if (SpawnedGhosts.ContainsKey(onlineGhostToRemove))
                    {
                        RaceGhost_Remove(SpawnedGhosts[onlineGhostToRemove]);
                        SpawnedGhosts.Remove(onlineGhostToRemove);
                        UpdateTargetGhosts();
                        Log(nameof(EnvimixSolo), $"Online ghost from '{onlineGhostToRemove.Nickname}' removed.");
                    }
                    else
                    {
                        Log(nameof(EnvimixSolo), $"Online ghost from '{onlineGhostToRemove.Nickname}' is missing but shouldn't be.");
                    }
                }
                else
                {
                    // cancel download if in progress
                    if (OnlineGhostsTasks.ContainsKey(replayUrlRemove))
                    {
                        var onlineGhostTaskToCancel = OnlineGhostsTasks[replayUrlRemove];
                        OnlineGhostsTaskUrls.Remove(onlineGhostTaskToCancel.Id);
                        DataFileMgr.TaskResult_Release(onlineGhostTaskToCancel.Id);
                        OnlineGhostsTasks.Remove(replayUrlRemove);
                        Log(nameof(EnvimixSolo), $"Online ghost download has been cancelled.");
                    }
                    else
                    {
                        Log(nameof(EnvimixSolo), $"Online ghost from '{replayUrlRemove}' is missing but shouldn't be.");
                    }
                }

                break;
            case "OpenRating":
                RatingOpen = true;
                break;
            case "CloseRating":
                RatingOpen = false;
                break;
            case "SaveOutroReplay":
                if (OutroGhost is null)
                {
                    Log(nameof(EnvimixSolo), "Cannot save outro replay - no outro ghost.");
                }
                else
                {
                    var car = Netwrite<string>.For(GetPlayer());
                    var fileNameSupportedTime = TextLib.Replace(TextLib.Replace(TimeToTextWithMilli(OutroGhost.Result.Time), ":", "'"), ".", "''");
                    var replayPath = $"{GetFileNameSafeText(Map.MapInfo.Name)}_{car.Get()}_{GetFileNameSafeText(GetPlayer().User.Name)}_({fileNameSupportedTime})";
                    var fullReplayPath = $"Replays/{replayPath}.Replay.Gbx";
                    SaveReplayTask = DataFileMgr.Replay_Save(fullReplayPath, Map, OutroGhost);
                    var replaySavedAs = Netwrite<string>.For(e.UI);
                    replaySavedAs.Set(fullReplayPath);
                }
                break;
        }
    }

    private void UploadGhost(CGhost ghost)
    {
        GhostToUpload = true;

        var envimixTurboUserToken = Local<string>.For(GetPlayer().User);
        GhostUploadTask = DataFileMgr.Ghost_Upload($"{EnvimixWebAPI}/envimania/record", ghost, $"Authorization: Bearer {envimixTurboUserToken.Get()}\nX-Envimix-Timestamp: {GhostFinishTimestamp}");
    }

    public void AcknowledgePersonalBest(CPlayer player, CGhost ghost)
    {
        PersonalBestGhosts[ConstructFilterKey(player)] = ghost;
        // the uploaded ghost becomes the online PB, the map info requested after the upload computes the points from it
        OnlinePersonalBestTimes[ConstructFilterKey(player)] = ghost.Result.Time;

        UploadGhost(ghost);

        var car = Netwrite<string>.For(player);

        var scoreContext = GetScoreContext(car.Get());

        // the PB is the online one, which can be worse than the local record, so only a better time replaces the local record
        var localTime = ScoreMgr.Map_GetRecord(null, Map.MapInfo.MapUid, scoreContext);
        if (localTime == -1 || ghost.Result.Time < localTime)
        {
            NewRecordTask = ScoreMgr.Map_SetNewRecord(null, Map.MapInfo.MapUid, scoreContext, ghost);
        }

        NewPersonalBest = false;
    }

    private void SwitchToOutro(CUIConfig ui)
    {
        if (FinishedAt == -1)
        {
            return;
        }

        FinishedAt = -1;

        if (!OutroGhostReachedMaxFinishLength)
        {
            Log(nameof(EnvimixSolo), "Extending outro ghost for outro switch...");
            ExtendOutroGhost(GetPlayer());

            if (NewPersonalBest)
            {
                AcknowledgePersonalBest(GetPlayer(), OutroGhost);
            }
            else
            {
                // just update the leaderboard on endscreen
                RequestLeaderboard();
            }
        }

        OutroGhostReachedMaxFinishLength = false; // hack?

        // possibly best option for outro sequence
        ui.UISequence = CUIConfig.EUISequence.EndRound;

        UnspawnAllPlayers();

        SpawnedPersonalGhosts.Clear();
        RaceGhost_RemoveAll();

        OutroGhostViewInst = RaceGhost_Add(OutroGhost, false);
        OutroGhostEndTime = Now + 3500 + OutroGhost!.Result.Time;

        Outro = true;

        ui.SpectatorForcedTarget = OutroGhostViewInst;
        ui.SpectatorForceCameraType = 1;
    }

    private void SwitchFromOutro(CUIConfig ui)
    {
        if (!Outro)
        {
            return;
        }

        Outro = false;
        ReplaySaved = false;
        RaceGhost_RemoveAll();

        // spawn all online and local ghosts again
        foreach (var (ghost, spawnIdent) in SpawnedGhosts)
        {
            SpawnedGhosts[ghost] = RaceGhost_Add(ghost, DisplayAsPlayerBest: false);
        }

        ui.UISequence = CUIConfig.EUISequence.Playing;
    }

    private void ProcessEndscreenEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "EndscreenContinue":
                SwitchToOutro(e.UI);
                break;
            case "OutroContinue":
                SwitchFromOutro(e.UI);
                break;
        }
    }

    private void ProcessStarEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "Star":
                RequestMapInfo();
                break;
        }
    }

    private void CheckForLocalGhosts()
    {
        ImmutableArray<CTaskResult_GhostList> completedGhostTasks = new();

        foreach (var ghostTask in LocalGhostsTasks)
        {
            if (ghostTask.IsProcessing)
            {
                continue;
            }

            if (ghostTask.HasSucceeded && ghostTask.Ghosts.Count > 0)
            {
                ImmutableArray<CGhost> ghosts = new();

                for (int i = 0; i < ghostTask.Ghosts.Count; i++)
                {
                    var ghost = ghostTask.Ghosts[i];

                    ghosts.Add(ghost);

                    SGhostMetadata metadata = new()
                    {
                        FileName = LocalGhostsTaskFiles[ghostTask.Id],
                        Index = i,
                        Nickname = ghost.Nickname,
                        Time = ghost.Result.Time
                    };

                    LocalGhostMetadata.Add(metadata);
                }

                LocalGhosts[LocalGhostsTaskFiles[ghostTask.Id]] = ghosts;
            }

            completedGhostTasks.Add(ghostTask);

            LocalGhostsTaskFiles.Remove(ghostTask.Id);

            LocalGhostMetadataUpdatedAt = Now;
        }

        foreach (var ghostTask in completedGhostTasks)
        {
            LocalGhostsTasks.Remove(ghostTask);
        }

        if (completedGhostTasks.Length > 0)
        {
            completedGhostTasks.Clear();
        }
    }

    private void CheckForOnlineGhosts()
    {
        ImmutableArray<string> completedGhostUrls = new();

        foreach (var (url, ghostTask) in OnlineGhostsTasks)
        {
            if (ghostTask.IsProcessing)
            {
                continue;
            }

            if (ghostTask.HasSucceeded && ghostTask.Ghost is not null)
            {
                var ghost = ghostTask.Ghost;
                var ghostUrl = OnlineGhostsTaskUrls[ghostTask.Id];
                SpawnedGhosts[ghost] = RaceGhost_Add(ghost, DisplayAsPlayerBest: false);
                OnlineGhosts[ghostUrl] = ghost;

                if (OnlineGhostAvatarUrls.ContainsKey(ghostUrl))
                {
                    GhostAvatarUrls[ghost] = OnlineGhostAvatarUrls[ghostUrl];
                }

                if (OnlineGhostCars.ContainsKey(ghostUrl))
                {
                    GhostCars[ghost] = OnlineGhostCars[ghostUrl];
                }

                UpdateTargetGhosts();

                Log(nameof(EnvimixSolo), $"Online ghost from '{ghost.Nickname}' downloaded and spawned.");
            }

            completedGhostUrls.Add(url);
            OnlineGhostsTaskUrls.Remove(ghostTask.Id);
        }

        foreach (var ghostUrl in completedGhostUrls)
        {
            OnlineGhostsTasks.Remove(ghostUrl);
        }
    }

    private void CheckForPersonalGhosts()
    {
        ImmutableArray<CTaskResult_Ghost> completedGhostTasks = new();

        foreach (var ghostTask in PersonalGhostTasks)
        {
            if (ghostTask.IsProcessing)
            {
                continue;
            }

            var key = PersonalGhostFilterKeys[ghostTask.Id];

            if (ghostTask.HasSucceeded)
            {
                if (ghostTask.Ghost is null)
                {
                    continue;
                }

                var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(GetPlayer().Score);
                envimixBestRace.Get()[key] = Record.ToRecord(ghostTask.Ghost.Result, -1, GetPlayer());
                PersonalBestGhosts[key] = ghostTask.Ghost;

                if (key == ConstructFilterKey(GetPlayer()))
                {
                    GetPlayer().Score.BestRace = ghostTask.Ghost.Result;
                }
            }
            else
            {
                Log(nameof(EnvimixSolo), $"Failed to get best ghost for {key}: {ghostTask.ErrorType} {ghostTask.ErrorCode} {ghostTask.ErrorDescription}");
            }

            completedGhostTasks.Add(ghostTask);
            PersonalGhostFilterKeys.Remove(ghostTask.Id);
        }

        foreach (var ghostTask in completedGhostTasks)
        {
            PersonalGhostTasks.Remove(ghostTask);
        }
    }

    private static Envimania.SEnvimaniaRecordsResponse WithoutRemovedRecords(Envimania.SEnvimaniaRecordsResponse response)
    {
        ImmutableArray<Envimania.SEnvimaniaRecord> records = new();
        // not named record, that is the Record library in the generated script
        foreach (var leaderboardRecord in response.Records)
        {
            if (!leaderboardRecord.Removed)
            {
                records.Add(leaderboardRecord);
            }
        }

        var filteredResponse = response;
        filteredResponse.Records = records;
        return filteredResponse;
    }

    // Once the webapi responds the online PB replaces the local one: its ghost goes through CheckForPersonalGhosts like the local PB ghost,
    // without a record of the player there is no PB
    private void CheckForOnlinePersonalBests()
    {
        ImmutableArray<string> completedKeys = new();

        foreach (var (key, request) in OnlinePersonalBestRequests)
        {
            if (!request.IsCompleted)
            {
                continue;
            }

            completedKeys.Add(key);

            Envimania.SEnvimaniaRecordsResponse response = new();

            if (request.StatusCode != 200 || !response.FromJson(request.Result))
            {
                if (request.StatusCode == 10006)
                {
                    OfflineMode = true;
                }

                Log(nameof(EnvimixSolo), $"Failed to get the online PB of {key} (status code: {request.StatusCode}), the local PB is used.");
                continue;
            }

            // the local PB ghost still loading must not replace the online PB
            ImmutableArray<CTaskResult_Ghost> localGhostTasks = new();
            foreach (var ghostTask in PersonalGhostTasks)
            {
                if (PersonalGhostFilterKeys[ghostTask.Id] == key)
                {
                    localGhostTasks.Add(ghostTask);
                }
            }
            foreach (var ghostTask in localGhostTasks)
            {
                PersonalGhostTasks.Remove(ghostTask);
                PersonalGhostFilterKeys.Remove(ghostTask.Id);
            }

            var ghostUrl = "";
            OnlinePersonalBestTimes[key] = -1;
            foreach (var leaderboardRecord in response.Records)
            {
                if (leaderboardRecord.User.Login == GetPlayer().User.Login && leaderboardRecord.Time > 0 && !leaderboardRecord.Removed)
                {
                    ghostUrl = leaderboardRecord.GhostUrl;
                    OnlinePersonalBestTimes[key] = leaderboardRecord.Time;
                    break;
                }
            }

            // the points computed from the map info must follow the online PB, a map info still on its way uses it already
            if (MapInfoRequest is null)
            {
                RequestMapInfo();
            }

            if (ghostUrl == "")
            {
                Log(nameof(EnvimixSolo), $"No online PB of {key}.");

                var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(GetPlayer().Score);
                envimixBestRace.Get().Remove(key);
                PersonalBestGhosts.Remove(key);

                if (key == ConstructFilterKey(GetPlayer()))
                {
                    GetPlayer().Score.BestRace = null;
                }

                continue;
            }

            var task = DataFileMgr.Ghost_Download(ghostUrl, ghostUrl);

            if (task is not null)
            {
                PersonalGhostFilterKeys[task.Id] = key;
                PersonalGhostTasks.Add(task);
            }
        }

        foreach (var key in completedKeys)
        {
            Http.Destroy(OnlinePersonalBestRequests[key]);
            OnlinePersonalBestRequests.Remove(key);
        }
    }

    public void CheckPersonalRatings()
    {
        if (UserRatingRequest is null && UserRatingsToRequest.Count > 0 && (PersonalRatingUpdatedAt == "" || TimeLib.GetDelta(TimeLib.GetCurrent(), PersonalRatingUpdatedAt) > 0))
        {
            SRatingClientRequest ratingReq = new();
            var mapInfo = CreateMapInfo();

            // transform server request to client request because I cant be bothered with this shit xdd

            foreach (var (key, req) in UserRatingsToRequest)
            {
                ratingReq.Map = mapInfo;
                ratingReq.Rating = req.Rating;
                ratingReq.Car = req.Car;
                ratingReq.Gravity = req.Gravity;

                var difficulty = req.Rating.Difficulty;
                var quality = req.Rating.Quality;

                var isDifficultyDifferent = true;
                var isQualityDifferent = true;

                if (UserRatings.ContainsKey(key))
                {
                    isDifficultyDifferent = UserRatings[key].Difficulty != difficulty;
                    isQualityDifferent = UserRatings[key].Quality != quality;
                }

                UserRatings[key] = req.Rating;
            }

            Log(nameof(EnvimixSolo), "Submitting rating...");

            UserRatingRequest = Http.CreatePost($"{EnvimixWebAPI}/rate", ratingReq.ToJson(), $"Authorization: Bearer {EnvimixTurboUserToken}\nContent-Type: application/json");

            UserRatingsToRequest.Clear();

            PersonalRatingUpdatedAt = TimeLib.GetCurrent();
        }

        if (UserRatingRequest is not null && UserRatingRequest.IsCompleted)
        {
            if (UserRatingRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), "Rating submitted (200).");

                SRatingClientResponse response = new();

                response.FromJson(UserRatingRequest.Result);
                
                var ratings = Ratings;
                ratings[ConstructRatingFilterKey(response.Rating.Filter)] = response.Rating.Rating;

                Ratings = ratings;

                // this is overflow simulator but the game is paused during ratings often so Now doesnt update to this properly so this just works okay?? be cool with it
                RatingsUpdatedAt = TextLib.ToInteger(TimeLib.GetCurrent());
            }
            else
            {
                Log(nameof(Envimix), $"Rating submission failed ({UserRatingRequest.StatusCode}).");
            }

            Http.Destroy(UserRatingRequest);
            UserRatingRequest = null;
        }
    }
}
