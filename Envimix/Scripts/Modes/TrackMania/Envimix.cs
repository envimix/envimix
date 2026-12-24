using Envimix.Scripts.Libs.BigBang1112;
using Envimix.Scripts.Libs.Envimix;
using System.Collections.Immutable;

namespace Envimix.Scripts.Modes.TrackMania;

[Include(typeof(Record))]
[Include(typeof(Envimania))]
[SettingsChangeDetectors]
public class Envimix : UniverseModeBase
{
    public struct SSkin
    {
        public string Model;
        public string File;
        public string Icon;
    }

    public struct SRatingServerResponse
    {
        public ImmutableArray<Envimania.SFilteredRating> Ratings;
    }

    public struct SEnvimaniaSessionRequest
    {
        public string ServerLogin;
        public string ServerName;
        public string ServerModeName;
        public string TitleId;
        public string ServerToken;
        public Envimania.SMapInfo Map;
        public ImmutableArray<Envimania.SUserInfo> Players;
        public IList<string> Cars;
    }

    public struct SEnvimaniaSessionResponse
    {
        public string ServerLogin;
        public string SessionId;
        public string SessionToken;
        public ImmutableArray<Envimania.SFilteredRating> Ratings;
        public Dictionary<string, IList<Envimania.SFilteredRating>> UserRatings;
        public Dictionary<string, Envimania.SEnvimaniaRecord> Validations;
    }

    public struct SEnvimaniaSessionTokenResponse
    {
        public string SessionToken;
        public int ExpiresAt;
    }

    public struct SEnvimaniaSessionRecordRequest
    {
        public Envimania.SUserInfo User;
        public string Car;
        public int Gravity;
        public int Laps;
        public Record.SRecord Record;
        public int PreferenceNumber;
    }

    public struct SEnvimaniaSessionRecordBulkRequest
    {
        public ImmutableArray<SEnvimaniaSessionRecordRequest> Requests;
    }

    public struct SEnvimaniaSessionUser
    {
        public string Login;
        public IList<Envimania.SFilteredRating> Ratings;
    }

    public struct SEnvimaniaSessionRecordResponse
    {
        public ImmutableArray<Envimania.SEnvimaniaRecordsResponse> UpdatedRecords;
    }

    public struct SMapInfoBriefResponse
    {
        public string Name;
        public string Uid;
        public string Collection;
        public ImmutableArray<Envimania.SFilteredRating> Ratings;
        public IList<Envimania.SFilteredRating> UserRatings;
        public Dictionary<string, Envimania.SEnvimaniaRecord> Validations;
        public Dictionary<string, Envimania.SStar> Stars;
    }

    public struct SChatMessage
    {
        public string Login;
        public string Nickname;
        public string Content;
        public int Timestamp;
    }

    [Setting(As = "Enable TM2 cars", ReloadOnChange = true)]
    public bool EnableTM2Cars = true;

    [Setting(As = "Enable TrafficCar", ReloadOnChange = true)]
    public bool EnableTrafficCar = true;

    [Setting(As = "Enable United cars", ReloadOnChange = true)]
    public bool EnableUnitedCars = true;

    [Setting(As = "Enable custom cars", ReloadOnChange = true)]
    public bool EnableCustomCars = false;

    [Setting(As = "Enable default car", CallOnChange = nameof(UpdateDefaultCarAvailability))]
    public bool EnableDefaultCar = false;

    [Setting(As = "* Enable Stadium envimix")]
    public bool EnableStadiumEnvimix = true; // Wrong usage can crash scripts

    [Setting(As = "* Enable TrafficCar in Stadium", ReloadOnChange = true)]
    public bool EnableTrafficCarInStadium = true; // Wrong usage can crash scripts

    [Setting(As = "* Use United models", ReloadOnChange = true)]
    public bool UseUnitedModels = true; // Wrong usage can crash scripts

    [Setting(As = "* Always use vehicle items", ReloadOnChange = true)]
    public bool AlwaysUseVehicleItems = false; // Wrong usage can crash scripts

    [Setting(As = "* Vehicle folder", ReloadOnChange = true)]
    public string VehicleFolder = "CommonVehicles\\"; // Wrong usage can crash scripts

    [Setting(As = "* Vehicle file format", ReloadOnChange = true)]
    public string VehicleFileFormat = "%1.Item.Gbx"; // Wrong usage can crash scripts

    [Setting(As = "* Cars.json file", ReloadOnChange = true, Hidden = true)]
    public string CarsFile = "Cars.json";

    [Setting(As = "* Skins.json file", ReloadOnChange = true)]
    public string SkinsFile = "Skins_NadeoEnvimix.json";

    [Setting(As = "Envimix Web API", Hidden = true)]
    public string EnvimixWebAPI = "https://api.envimix.gbx.tools";

    [Setting(As = "Envimix XML-RPC", Hidden = true)]
    public bool EnvimixXmlRpc = false;

    [Setting(As = "Enable Envimania sessions", CallOnChange = nameof(UpdateEnvimaniaSessionAvailability))]
    public bool EnableEnvimaniaSessions = false;

    [Setting(As = "Use skillpoints", Hidden = true)]
    public bool UseSkillpoints = false;

    [Setting(As = "Use ladder")]
    public bool UseLadder = true;

    [Setting(As = "Allow respawn", Hidden = true)]
    public bool AllowRespawn = true;

    [Setting(As = "* Menu as normal layer", ReloadOnChange = true, Hidden = true)]
    public bool MenuAsNormalLayer = false;

    public required Dictionary<string, Dictionary<string, Ident>> Cars;
    public required Dictionary<string, Dictionary<string, Ident>> SpecialCars;
    public required Dictionary<string, Dictionary<string, Ident>> UnitedCars;
    public required Dictionary<string, Dictionary<string, Ident>> CustomCars;

    [Netwrite] public required IList<string> DisplayedCars { get; set; }
    [Netwrite] public required Dictionary<string, string> ItemCars { get; set; }
    [Netwrite] public bool CarSelectionMode { get; set; }
    [Netwrite] public bool TeamSelectionMode { get; set; }
    [Netwrite] public bool CanExtend { get; set; }
    [Netwrite] public int EnvimaniaRecordsUpdatedAt { get; set; }
    [Netwrite] public required string EnvimaniaStatusMessage { get; set; }
    [Netwrite] public string EnvimaniaSessionId { get; set; } = "";
    [Netwrite] public bool RatingEnabled { get; set; }
    [Netwrite] public required Dictionary<string, Envimania.SRating> Ratings { get; set; }
    [Netwrite] public required int RatingsUpdatedAt { get; set; }
    [Netwrite] public required Dictionary<string, Envimania.SEnvimaniaRecord> Validations { get; set; }
    [Netwrite] public required int ValidationsUpdatedAt { get; set; }
    [Netwrite] public required bool OverrideEnableDefaultCar { get; set; }
    // Set by modes that disable the default car on certain maps regardless of the setting, OverrideEnableDefaultCar still enables it
    [Netwrite] public required bool DisableDefaultCarOnMap { get; set; }

    [Netwrite] public int FinishedAt { get; set; }

    [Netwrite] public required Dictionary<string, Envimania.SStar> Stars { get; set; }

    public required Dictionary<string, Envimania.SRating> UserRatings;
    public required Dictionary<string, Envimania.SRatingServerRequest> UserRatingsToRequest;
    public required Dictionary<string, Envimania.SRatingServerRequest> UserRatingsInFlight;
    public CHttpRequest? UserRatingRequest;
    public required int UserRatingsUpdatedAt;
    public required Dictionary<string, int> RatingChatLastSentAt;

    public required Dictionary<string, Envimania.SUserInfo> UserJoinAdditionalInfosToRequest;
    public CHttpRequest? UserJoinAdditionalInfoRequest;
    public required int UserJoinAdditionalInfosUpdatedAt;

    public required Dictionary<string, int> PokeCooldowns;

    // Distribution branches register their own vehicle items here
    private void AddBackwardsCompatibleItems()
    {
        // Default United car models, which ghosts of the united vehicle items can refer to
        ItemList_Add("DesertCar");
        ItemList_Add("SnowCar");
        ItemList_Add("RallyCar");
        ItemList_Add("BayCar");
        ItemList_Add("IslandCar");
        ItemList_Add("CoastCar");

        // Previous vehicle items, kept for backwards compatibility
        ItemList_Add("CanyonVehicle.Item.Gbx");
        ItemList_Add("StadiumVehicle.Item.Gbx");
        ItemList_Add("ValleyVehicle.Item.Gbx");
        ItemList_Add("LagoonVehicle.Item.Gbx");

        ItemList_Add("DesertCarNew.Item.Gbx");
        ItemList_Add("SnowCarNew.Item.Gbx");
        ItemList_Add("RallyCarNew.Item.Gbx");
        ItemList_Add("BayCarNew.Item.Gbx");
        ItemList_Add("IslandCarNew.Item.Gbx");
        ItemList_Add("CoastCarNew.Item.Gbx");

        ItemList_Add("DesertCarOnStadium.Item.Gbx");
        ItemList_Add("SnowCarOnStadium.Item.Gbx");
        ItemList_Add("RallyCarOnStadium.Item.Gbx");
        ItemList_Add("BayCarOnStadium.Item.Gbx");
        ItemList_Add("IslandCarOnStadium.Item.Gbx");
        ItemList_Add("CoastCarOnStadium.Item.Gbx");
    }

    // Vehicle items used before CommonVehicles, kept for backwards compatibility
    private void AddPreviousVehicleItems()
    {
        // Title packs that use a different folder do not have to provide the previous items
        if (VehicleFolder == "CommonVehicles\\")
        {
            ItemList_Add("Vehicles/BayCar.Item.Gbx");
            ItemList_Add("Vehicles/CanyonCar.Item.Gbx");
            ItemList_Add("Vehicles/CoastCar.Item.Gbx");
            ItemList_Add("Vehicles/DesertCar.Item.Gbx");
            ItemList_Add("Vehicles/IslandCar.Item.Gbx");
            ItemList_Add("Vehicles/LagoonCar.Item.Gbx");
            ItemList_Add("Vehicles/RallyCar.Item.Gbx");
            ItemList_Add("Vehicles/SnowCar.Item.Gbx");
            ItemList_Add("Vehicles/StadiumCar.Item.Gbx");
            ItemList_Add("Vehicles/TrafficCar.Item.Gbx");
            ItemList_Add("Vehicles/ValleyCar.Item.Gbx");
        }
    }

    public bool IsDefaultCarEnabled()
    {
        return OverrideEnableDefaultCar || (EnableDefaultCar && !DisableDefaultCarOnMap);
    }

    public override void OnServerInit()
    {
        Log(nameof(Envimix), "Initializing server...");

        EnvimaniaSessionRequestTimeout = -1;
        EnvimaniaSessionFirstRequestTimeout = -1;
        EnvimaniaSessionExtendRequestedAt = -1;

        //UIManager.UIAll.OverlayHide321Go = true;
        UIManager.UIAll.OverlayHideChrono = true;
        UIManager.UIAll.OverlayHideBackground = true;
        UIManager.UIAll.OverlayHideCheckPointTime = true;
        UIManager.UIAll.OverlayHideChat = false;
        UIManager.UIAll.OverlayChatOffset = new Vec2(0, 0.15);
        UIManager.UIAll.OverlayChatLineCount = 8;
        UIManager.UIAll.OverlayChatHideAvatar = true;
        UIManager.UIAll.OverlayHideCountdown = true;
        UIManager.UIAll.OverlayHideSpeedAndDist = true;
        UIManager.UIAll.OverlayHidePosition = true;
        UIManager.UIAll.OverlayHideMapInfo = true;
        UIManager.UIAll.OverlayHideRoundScores = true;
        UIManager.UIAll.OverlayHidePersonnalBestAndRank = true;
        UIManager.UIAll.OverlayHideCheckPointList = true;
        UIManager.UIAll.OverlayHideEndMapLadderRecap = true;
        UIManager.UIAll.OverlayHideSpectatorInfos = true;
        UIManager.UIAll.OverlayHideGauges = true;
        UIManager.UIAll.ScoreTableOnlyManialink = true;
        UIManager.UIAll.SmallScoreTableVisibility = CUIConfig.EVisibility.ForcedHidden;
        //ClientManiaAppUrl = "file://Media/ManiaApps/EnvimixMultiplayerClient.Script.txt";

        ImmutableArray<string> tm2CarNames = new() { "CanyonCar", "StadiumCar", "ValleyCar", "LagoonCar" };

        if (EnableTrafficCar)
        {
            tm2CarNames.Add("TrafficCar");
        }

        ImmutableArray<string> unitedCarNames = new() { "DesertCar", "SnowCar", "RallyCar", "IslandCar", "BayCar", "CoastCar" };

        Cars.Clear();
        SpecialCars.Clear();
        UnitedCars.Clear();
        CustomCars.Clear();
        DisplayedCars.Clear();
        ItemCars.Clear();

        var skins = Netwrite<Dictionary<string, Dictionary<string, SSkin>>>.For(Teams[0]);

        if (SkinsFile != "")
        {
            Log(nameof(Envimix), $"Reading {SkinsFile}...");

            var skinContent = ReadFile(SkinsFile);

            if (skinContent == "")
            {
                Log(nameof(Envimix), $"NOTE: {SkinsFile} is empty or nonexisting. Skin system is going to be disabled.");
            }
            else
            {
                skins.Get().FromJson(skinContent);
            }
        }

        ItemList_Begin();

        var itemCars = new Dictionary<string, string>();

        if (EnableTM2Cars)
        {
            foreach (var car in tm2CarNames)
            {
                var itemName = car;
                Log(nameof(Envimix), $"Adding {itemName}...");

                Cars[car] = new()
                {
                    [""] = ItemList_Add(itemName)
                };

                if (skins.Get().ContainsKey(car))
                {
                    foreach (var (name, skin) in skins.Get()[car])
                    {
                        var itemNameForSkin = itemName;
                        if (skin.Model != "")
                            itemNameForSkin = skin.Model;
                        Log(nameof(Envimix), $"Adding {itemNameForSkin} with skin {skin.File}...");
                        Cars[car][name] = ItemList_AddWithSkin(itemNameForSkin, $"Skins/Models/{skin.File}");
                    }
                }

                itemCars[car] = itemName;

                if (AlwaysUseVehicleItems || (EnableStadiumEnvimix && car != "StadiumCar" && car != "TrafficCar") || (EnableTrafficCarInStadium && car == "TrafficCar"))
                {
                    itemName = $"{VehicleFolder}{TextLib.Replace(VehicleFileFormat, "%1", car)}";
                    SpecialCars[car] = new();

                    if (car == "CanyonCar" || car == "ValleyCar" || car == "LagoonCar")
                    {
                        // Use the skin the player has picked in their profile
                        SpecialCars[car][""] = ItemList_AddWithSkin(itemName, "Profile");
                    }
                    else
                    {
                        SpecialCars[car][""] = ItemList_Add(itemName);
                    }

                    if (skins.Get().ContainsKey(car))
                    {
                        foreach (var (name, skin) in skins.Get()[car])
                        {
                            var itemNameForSkin = itemName;
                            if (skin.Model != "")
                                itemNameForSkin = skin.Model;
                            Log(nameof(Envimix), $"Adding {itemNameForSkin} with skin {skin.File}...");
                            SpecialCars[car][name] = ItemList_AddWithSkin(itemNameForSkin, $"Skins/Models/{skin.File}");
                        }
                    }
                }
            }
        }

        // Minor copypaste behaviour, worth refactoring
        if (EnableUnitedCars)
        {
            foreach (var car in unitedCarNames)
            {
                var itemName = car;

                if (UseUnitedModels)
                {
                    itemName = $"{VehicleFolder}{TextLib.Replace(VehicleFileFormat, "%1", car)}";
                }

                Log(nameof(Envimix), $"Adding {itemName}...");
                UnitedCars[car] = new()
                {
                    [""] = ItemList_Add(itemName)
                };

                if (skins.Get().ContainsKey(car))
                {
                    foreach (var (name, skin) in skins.Get()[car])
                    {
                        Log(nameof(Envimix), $"Adding {itemName} with skin {skin.File}...");
                        UnitedCars[car][name] = ItemList_AddWithSkin(itemName, $"Skins/Models/{skin.File}");
                    }
                }

                itemCars[car] = itemName;
            }
        }

        ItemCars = itemCars;

        AddPreviousVehicleItems();
        AddBackwardsCompatibleItems();

        ItemList_End();

        Log(nameof(Envimix), "All items successfully added!");

        foreach (var (name, car) in Cars) DisplayedCars.Add(name);
        foreach (var (name, car) in UnitedCars) DisplayedCars.Add(name);
        foreach (var (name, car) in CustomCars) DisplayedCars.Add(name);

        EnvimaniaStatusMessage = "Envimania not connected";

        FinishedAt = -1;
    }

    public override void BeforeServerStart()
    {
        foreach (var player in AllPlayers)
        {
            var prepareLoading = Netwrite<int>.For(UIManager.GetUI(player));
            prepareLoading.Set(-1);
        }
    }

    public void CreateLayer(string layerName, CUILayer.EUILayerType layerType)
    {
        Log(nameof(Envimix), "Creating layer " + layerName + "...");
        CreateLayer(layerName, layerType, ReadFile($"Manialinks/Universe2/{layerName}.xml"));
    }

    public void CreateLayer(string layerName, CUILayer.EUILayerType layerType, string toReplace, string replaceWith)
    {
        Log(nameof(Envimix), "Creating layer " + layerName + "...");
        CreateLayer(layerName, layerType, ReadFile($"Manialinks/Universe2/{layerName}.xml"), toReplace, replaceWith);
    }

    public void CreateServersideLayers()
    {
        UIManager.UIAll.OverlayHide321Go = true;

        Log(nameof(Envimix), "Creating manialinks...");

        CreateLayer("321Go", CUILayer.EUILayerType.Normal);
        CreateLayer("Dashboard2", CUILayer.EUILayerType.Normal);
        CreateLayer("PrePostLoading", CUILayer.EUILayerType.Normal);
        CreateLayer("TimeLimit", CUILayer.EUILayerType.Normal);
        CreateLayer("LiveRankingsCar2", CUILayer.EUILayerType.Normal);
        CreateLayer("RankingsCar", CUILayer.EUILayerType.Normal);
        CreateLayer("Score", CUILayer.EUILayerType.Normal);
        CreateLayer("Rating", CUILayer.EUILayerType.Normal);
        CreateLayer("Status2", CUILayer.EUILayerType.Normal);
        CreateLayer("Envimania", CUILayer.EUILayerType.Normal);
        CreateLayer("Map", CUILayer.EUILayerType.Normal);
        CreateLayer("Checkpoint3", CUILayer.EUILayerType.Normal);
        CreateLayer("Notice", CUILayer.EUILayerType.Normal);
        CreateLayer("Stunt", CUILayer.EUILayerType.Normal);
        CreateLayer("SpectatorCount", CUILayer.EUILayerType.Normal);
        CreateLayer("SpectatorInfo", CUILayer.EUILayerType.Normal);
        CreateLayer("SpectatorEffect", CUILayer.EUILayerType.Normal);
        CreateLayer("MusicPlayer", CUILayer.EUILayerType.Normal);
        CreateLayer("Multilap", CUILayer.EUILayerType.Normal);

        var vehicleManialink = $"<quad z-index=\"-1\" pos=\"0 {-DisplayedCars.Count * 20 / 2}\" size=\"320 {DisplayedCars.Count * 20 + 160}\" halign=\"center\" valign=\"center\" style=\"Bgs1InRace\" substyle=\"BgEmpty\" scriptevents=\"1\"/>";
        vehicleManialink = $"{vehicleManialink}<frame id=\"FrameInnerVehicles\">";

        for (var i = 0; i < DisplayedCars.Count; i++)
        {
            var vehicle = DisplayedCars[i];
            vehicleManialink = $"{vehicleManialink}    <frame pos=\"0 {-i * 20}\" data-id=\"{i}\" data-car=\"{vehicle}\">";
            vehicleManialink = $"{vehicleManialink}        <frame z-index=\"0\" id=\"FrameBackground\">";
            vehicleManialink = $"{vehicleManialink}            <quad z-index=\"0\" size=\"80 19\" valign=\"center\" halign=\"center\" style=\"Bgs1\" substyle=\"BgCardList\" opacity=\"1\"/>";
            vehicleManialink = $"{vehicleManialink}        </frame>";
            vehicleManialink = $"{vehicleManialink}        <quad z-index=\"1\" size=\"80 19\" id=\"QuadVehicle\" valign=\"center\" halign=\"center\" style=\"Bgs1\" substyle=\"BgCardInventoryItem\" scriptevents=\"1\" modulatecolor=\"258\" opacity=\".5\"/>";
            vehicleManialink = $"{vehicleManialink}        <quad id=\"QuadVehicleIcon\" pos=\"-34.5 5\" z-index=\"2\" size=\"7.5 7.5\" halign=\"center\" valign=\"center\" image=\"file://Media/Images/Cars/{vehicle}.png\"/>";
            vehicleManialink = $"{vehicleManialink}        <label pos=\"0 -0.5\" z-index=\"3\" size=\"70 10\" text=\"{vehicle}\" halign=\"center\" valign=\"center2\" textsize=\"6\" textfont=\"RajdhaniMono\" id=\"LabelVehicle\"/>";
            vehicleManialink = $"{vehicleManialink}        <label pos=\"37.5 -8\" z-index=\"2\" size=\"75 5\" text=\"Default\" textprefix=\"$t\" halign=\"right\" valign=\"bottom\" textfont=\"Oswald\" textsize=\"2\" textcolor=\"FF0\" id=\"LabelDefault\" hidden=\"1\"/>";
            vehicleManialink = $"{vehicleManialink}        <quad pos=\"35 5\" z-index=\"3\" size=\"7.5 7.5\" halign=\"center\" valign=\"center\" style=\"BgRaceScore2\" substyle=\"Fame\" id=\"QuadStar\" hidden=\"1\"/>";
            vehicleManialink = $"{vehicleManialink}        <gauge id=\"GaugeDifficulty\" pos=\"-40 -5\" z-index=\"3\" size=\"11 6.5\" drawbg=\"0\" valign=\"center\" ratio=\"0\"/>";
            vehicleManialink = $"{vehicleManialink}        <gauge id=\"GaugeQuality\" pos=\"-40 -7\" z-index=\"3\" size=\"11 6.5\" drawbg=\"0\" valign=\"center\" ratio=\"0\"/>";
            vehicleManialink = $"{vehicleManialink}        <quad id=\"QuadFlash\" z-index=\"4\" size=\"80 19\" valign=\"center\" halign=\"center\" style=\"Bgs1\" substyle=\"BgWindow4\" opacity=\"0\"/>";
            vehicleManialink = $"{vehicleManialink}        <label id=\"LabelTotalTime\" size=\"32 5\" text=\"0s\" valign=\"center2\" z-index=\"3\" textfont=\"RajdhaniMono\" pos=\"-29 -7\" textsize=\"0.6\" textcolor=\"AAAA\" hidden=\"1\"/>";
            vehicleManialink = $"{vehicleManialink}     </frame>";
        }

        vehicleManialink = $"{vehicleManialink}</frame>";

        CreateLayer("MultiplayerMenu", CUILayer.EUILayerType.InGameMenu, "<frame id=\"FrameInnerVehicles\" />", vehicleManialink);

        var loadingManialink = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>";
        loadingManialink = $"{loadingManialink}<manialink version=\"3\" xmlns=\"manialink\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"manialink https://raw.githubusercontent.com/BigBang1112/manialink-xsd/main/manialink_v3_ns.xsd\">";
        loadingManialink = $"{loadingManialink}    <frame z-index=\"1000\">";
        loadingManialink = $"{loadingManialink}        <quad z-index=\"0\" size=\"320 180\" bgcolor=\"000\" halign=\"center\" valign=\"center\" image=\"file://Media/Images/EnvimixTurbo.jpg\" />";
        loadingManialink = $"{loadingManialink}        <quad z-index=\"1\" size=\"320 180\" bgcolor=\"000C\" halign=\"center\" valign=\"center\"/>";
        loadingManialink = $"{loadingManialink}        <quad pos=\"0 -0.5\" size=\"180 26\" halign=\"center\" valign=\"center\" image=\"file://Media/Images/Envimix.png\" z-index=\"2\"/>";
        loadingManialink = $"{loadingManialink}        <label z-index=\"2\" size=\"160 8\" text=\"CRAFTED BY $o$i$nBIGBANG1112\" halign=\"center\" pos=\"0 -74\" valign=\"center2\" textfont=\"RajdhaniMono\" textsize=\"4\" />";
        loadingManialink = $"{loadingManialink}        <label z-index=\"2\" size=\"160 8\" text=\"inspired by Poutrel's and MrLag's Nadeo Envimix challenge\" textprefix=\"$t\" halign=\"center\" pos=\"0 -80\" valign=\"center2\" textfont=\"RajdhaniMono\" textsize=\"1.5\" />";
        loadingManialink = $"{loadingManialink}    </frame>";
        loadingManialink = $"{loadingManialink}</manialink>";

        CreateLayer("Loading", CUILayer.EUILayerType.LoadingScreen, loadingManialink);

        Log(nameof(Envimix), "All manialinks successfully created!");
    }

    public override void OnServerStart()
    {
        CutOffTimeLimit = -1;

        UiRounds = true;
        Scores_Sort(CTmMode.ETmScoreSortOrder.TotalPoints);

        if (!EnableStadiumEnvimix)
        {
            var amountOfStadiumMaps = GetMapCountByEnvironment("Stadium");

            if (amountOfStadiumMaps == MapList.Count)
            {
                Log(nameof(Envimix), "PROBLEM: Current map list contains only Stadium maps. Make sure you have enabled S_EnableStadiumEnvimix or choose a different map list. Terminating the server...");
                Sleep(5000);
                Terminate = true;
            }
            else if (amountOfStadiumMaps > 0)
            {
                Log(nameof(Envimix), $"NOTE: Current map list contains one or more Stadium maps. They are going to be skipped. To allow Stadium envimix, enable setting S_EnableStadiumEnvimix and make sure you provide the cars in the Items/{VehicleFolder} folder.");
            }
        }
    }

    public override void OnMapInit()
    {
        UIManager.HoldLoadingScreen = true;
    }

    public override void OnMapLoad()
    {
        UIManager.HoldLoadingScreen = false;

        if (!EnableStadiumEnvimix && Map.MapInfo.CollectionName == "Stadium")
        {
            Log(nameof(Envimix), $"PROBLEM: Stadium environment is not currently supported. You can enable Stadium envimix by setting S_EnableStadiumEnvimix to True. Make sure you provide the cars in the Items/{VehicleFolder} folder.");
            MatchEndRequested = true;
        }

        Log(nameof(Envimix), $"Default car: {MapPlayerModelName}");

        foreach (var player in AllPlayers)
        {
            var prepareLoading = Netwrite<int>.For(UIManager.GetUI(player));
            prepareLoading.Set(-1);

            var myRatings = Netwrite<ImmutableArray<Envimania.SFilteredRating>>.For(UIManager.GetUI(player));
            myRatings.Set(new());
        }
    }

    public override void OnMapStart()
    {
        Log(nameof(Envimix), $"Starting map {TextLib.StripFormatting(Map.MapInfo.Name)}...");

        // Reset Envimania records
        var envimaniaRecords = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecordsResponse>>.For(Teams[0]);
        envimaniaRecords.Get().Clear();
        EnvimaniaFinishedRecordsRequests.Clear();
        Ratings.Clear();
        Stars.Clear();
        RatingEnabled = false;
        RatingsUpdatedAt = Now;
        Validations.Clear();
        ValidationsUpdatedAt = 0;

        var requested = RequestEnvimaniaSession(false);

        if (requested)
        {
            EnvimaniaStatusMessage = "Please wait...";
        }
        else
        {
            EnvimaniaStatusMessage = "Envimania not connected";
        }

        EnvimaniaRecordsUpdatedAt = Now;
    }

    public override void OnMapEnd()
    {
        Log(nameof(Envimix), $"Ending map {TextLib.StripFormatting(Map.MapInfo.Name)}...");

        foreach (var player in Players)
        {
            UnspawnPlayer(player);
        }

        QueueMapIndex();

        CheckEnvimaniaSession();
        CheckMapInfoUnauthorized();
        CheckRatings();
        CheckUserInfoRequests();
    }

    public override void WhileMapIntro()
    {
        CheckEnvimaniaSession();
        CheckMapInfoUnauthorized();
        CheckRatings();
        CheckUserInfoRequests();
    }

    public override void WhileSynchro()
    {
        CheckEnvimaniaSession();
        CheckMapInfoUnauthorized();
        CheckRatings();
        CheckUserInfoRequests();
    }

    public override void OnLoop()
    {
        CheckEnvimaniaSession();
        CheckMapInfoUnauthorized();
        CheckRatings();
        CheckUserInfoRequests();
    }

    public static Envimania.SUserInfo CreateUserInfo(CUser user)
    {
        Envimania.SUserInfo userInfo = new()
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

    private static string ConstructUserRatingFilterKey(CPlayer player)
    {
        var car = Netwrite<string>.For(player);
        var gravity = Netwrite<int>.For(player);

        return $"{player.User.Login}_{car.Get()}_{gravity.Get()}";
    }

    public static string ConstructRatingFilterKey(Envimania.SRatingFilter filter)
    {
        return $"{filter.Car}_{filter.Gravity}_{filter.Type}";
    }

    protected static Dictionary<string, Envimania.SRating> BuildRatingsDictionary(ImmutableArray<Envimania.SFilteredRating> filteredRatings)
    {
        Dictionary<string, Envimania.SRating> ratings = new();

        foreach (var filteredRating in filteredRatings)
        {
            ratings[ConstructRatingFilterKey(filteredRating.Filter)] = filteredRating.Rating;
        }

        return ratings;
    }

    public static string ConstructFilterKey(CPlayer player)
    {
        var car = Netwrite<string>.For(player);
        var gravity = Netwrite<int>.For(player);

        return $"{car.Get()}_{gravity.Get()}_Time";
    }

    public static string ConstructFilterKey(string car)
    {
        return $"{car}_0_Time";
    }

    private static string FormatOrdinal(int number)
    {
        if (number % 100 >= 11 && number % 100 <= 13)
        {
            return $"{number}th";
        }

        if (number % 10 == 1)
        {
            return $"{number}st";
        }

        if (number % 10 == 2)
        {
            return $"{number}nd";
        }

        if (number % 10 == 3)
        {
            return $"{number}rd";
        }

        return $"{number}th";
    }

    #region Envimania

    public bool ManiaPlanetAuthenticationRequested;
    public required string ManiaPlanetAuthenticationToken;
    public CHttpRequest? EnvimaniaSessionRequest;
    public int EnvimaniaSessionRequestTimeout;
    public int EnvimaniaSessionFirstRequestTimeout;
    public required string EnvimaniaSessionToken;
    public int EnvimaniaSessionTokenReceived;
    public int EnvimaniaStatusReceived;
    public CHttpRequest? EnvimaniaStatusRequest;
    public CHttpRequest? EnvimaniaCloseRequest;
    public CHttpRequest? EnvimaniaSessionExtendRequest;
    public int EnvimaniaSessionExtendRequestedAt;
    public int EnvimaniaSessionRetryCount;
    public required Dictionary<string, CHttpRequest> EnvimaniaRecordsRequests;
    public required Dictionary<string, Envimania.SEnvimaniaRecordsFilter> EnvimaniaUnfinishedRecordsRequests;
    public required Dictionary<string, Envimania.SEnvimaniaRecordsFilter> EnvimaniaFinishedRecordsRequests;
    public required ImmutableArray<SEnvimaniaSessionRecordRequest> EnvimaniaSessionRecordRequests;
    public int EnvimaniaRecordsRequestsLastCheck;
    public CHttpRequest? EnvimaniaRecordsRequest;
    public int EnvimaniaRecordsRequestCount;
    public CHttpRequest? MapInfoUnauthorizedRequest;

    private bool HasRemoteConnection()
    {
        return (EnvimixXmlRpc && XmlRpc is not null) || (EnvimixWebAPI is not "" && ServerAdmin is not null);
    }

    private string GetDefaultCar()
    {
        if (ItemCars.ContainsValue(MapPlayerModelName))
        {
            return ItemCars.KeyOf(MapPlayerModelName);
        }

        Log(nameof(Envimix), $"PROBLEM: Default car ({MapPlayerModelName}) not found in ItemCars {ItemCars}. This can cause issues.");
        return MapPlayerModelName;
    }

    protected Envimania.SMapInfo CreateMapInfo()
    {
        Envimania.SMapInfo mapInfo = new()
        {
            Name = Map.MapInfo.Name,
            Uid = Map.MapInfo.MapUid,
            Collection = Map.MapInfo.CollectionName,
            DefaultCar = GetDefaultCar(),
            AuthorLogin = Map.MapInfo.AuthorLogin,
            AuthorNickname = Map.MapInfo.AuthorNickName,
            AuthorTime = Map.MapInfo.TMObjective_AuthorTime,
            GoldTime = Map.MapInfo.TMObjective_GoldTime,
            SilverTime = Map.MapInfo.TMObjective_SilverTime,
            BronzeTime = Map.MapInfo.TMObjective_BronzeTime,
            Laps = 1
        };

        if (Map.MapInfo.TMObjective_IsLapRace)
        {
            mapInfo.Laps = Map.MapInfo.TMObjective_NbLaps;
        }

        return mapInfo;
    }

    void DirectlyRequestEnvimaniaSession()
    {
        if (!EnableEnvimaniaSessions)
        {
            return;
        }

        ImmutableArray<Envimania.SUserInfo> userInfos = new();

        foreach (var player in AllPlayers)
        {
            userInfos.Add(CreateUserInfo(player.User));
        }

        SEnvimaniaSessionRequest sessionRequest = new()
        {
            ServerLogin = ServerLogin,
            ServerName = ServerName,
            ServerModeName = ServerModeName,
            TitleId = LoadedTitle.TitleId,
            ServerToken = ServerAdmin.Authentication_Token,
            Map = CreateMapInfo(),
            Players = userInfos,
            Cars = DisplayedCars
        };

        Log(nameof(Envimix), "Requesting Envimania session (Envimania token)...");

        if (EnvimixXmlRpc)
        {
            XmlRpc.SendCallback("Envimix.Envimania.Session.New", sessionRequest.ToJson());
        }
        else
        {
            EnvimaniaSessionRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session", sessionRequest.ToJson(), "Content-Type: application/json");
        }
    }

    protected void RequestUnauthorizedMapInfo()
    {
        MapInfoUnauthorizedRequest = Http.CreateGet($"{EnvimixWebAPI}/maps/{Map.MapInfo.MapUid}", UseCache: false);
    }

    public bool RequestEnvimaniaSession(bool preserveCurrentToken)
    {
        if (!EnableEnvimaniaSessions || !HasRemoteConnection())
        {
            return false;
        }

        EnvimaniaSessionRequestTimeout = -1;
        EnvimaniaSessionFirstRequestTimeout = -1;
        EnvimaniaSessionRetryCount = 1;

        if (!preserveCurrentToken)
        {
            EnvimaniaSessionToken = "";
            EnvimaniaSessionId = "";
            EnvimaniaSessionTokenReceived = -1;
            EnvimaniaStatusReceived = -1;
            EnvimaniaSessionExtendRequestedAt = -1;

            if (EnvimaniaSessionExtendRequest is not null)
            {
                Http.Destroy(EnvimaniaSessionExtendRequest);
                EnvimaniaSessionExtendRequest = null;
            }
        }
        else
        {
            EnvimaniaSessionTokenReceived = Now;
        }

        EnvimaniaRecordsRequestsLastCheck = -1;

        if (EnvimixXmlRpc)
        {
            Log(nameof(Envimix), "Requesting Envimania session (XML-RPC)...");

            DirectlyRequestEnvimaniaSession();
        }
        else
        {
            Log(nameof(Envimix), "Requesting Envimania session (ManiaPlanet token)...");

            ManiaPlanetAuthenticationRequested = true;
            ServerAdmin.Authentication_GetToken(null, "Envimix");
        }

        return true;
    }

    private void UpdateEnvimaniaSessionAvailability()
    {
        if (EnableEnvimaniaSessions)
        {
            RequestEnvimaniaSession(false);
        }
    }

    public static string ConstructRecordsFilterKey(Envimania.SEnvimaniaRecordsFilter filter)
    {
        return $"{filter.Car}_{filter.Gravity}_{filter.Laps}_{filter.Type}";
    }

    public static string ConstructValidationFilterKey(Envimania.SEnvimaniaRecordsFilter filter)
    {
        return $"{filter.Car}_{filter.Gravity}_{filter.Laps}";
    }

    private void InitiateRatingsForAllPlayers(SEnvimaniaSessionResponse sessionResponse)
    {
        Dictionary<string, Envimania.SRating> ratings = new();

        foreach (var filteredRating in sessionResponse.Ratings)
        {
            ratings[ConstructRatingFilterKey(filteredRating.Filter)] = filteredRating.Rating;
        }

        Ratings = ratings;

        foreach (var player in AllPlayers)
        {
            if (!sessionResponse.UserRatings.ContainsKey(player.User.Login) || UIManager.GetUI(player) is null)
            {
                continue;
            }

            var myRatings = Netwrite<IList<Envimania.SFilteredRating>>.For(UIManager.GetUI(player));
            myRatings.Set(sessionResponse.UserRatings[player.User.Login]);

            Log(nameof(Envimix), $"Informed user {player.User.Login} about their ratings.");
        }

        RatingsUpdatedAt = Now;
        RatingEnabled = true;
    }

    /// <summary>
    /// Request leaderboards of certain leaderboard type.
    /// </summary>
    /// <param name="carName">The car name should be validated before passed.</param>
    /// <param name="gravity"></param>
    public bool RequestEnvimaniaRecords(string carName, int gravity, int laps)
    {
        Envimania.SEnvimaniaRecordsFilter filter = new()
        {
            Car = carName,
            Gravity = gravity,
            Laps = laps,
            Type = "Time" // TODO: Add support for other types
        };

        var filterKey = ConstructRecordsFilterKey(filter);

        if (EnvimaniaSessionToken is "")
        {
            EnvimaniaFinishedRecordsRequests[filterKey] = filter;
            return false;
        }

        if (EnvimaniaFinishedRecordsRequests.ContainsKey(filterKey) || EnvimaniaRecordsRequests.ContainsKey(filterKey))
        {
            return false;
        }

        Log(nameof(Envimix), $"Requesting Envimania records... ({carName}, G: {gravity}, Type: Time)");

        EnvimaniaRecordsRequests[filterKey] = Http.CreateGet($"{EnvimixWebAPI}/envimania/session/records/{carName}?gravity={gravity}&laps={GetLaps()}", UseCache: false, $"Authorization: Bearer {EnvimaniaSessionToken}");
        EnvimaniaUnfinishedRecordsRequests[filterKey] = filter;

        if (EnvimaniaFinishedRecordsRequests.Count == 0)
        {
            EnvimaniaStatusMessage = "Loading records...";
        }

        EnvimaniaRecordsUpdatedAt = Now;

        return true;
    }

    private void RequestFinishedEnvimaniaRecordsAgain()
    {
        ImmutableArray<string> recordsToRequestAgain = new();

        foreach (var (filterKey, finished) in EnvimaniaFinishedRecordsRequests)
        {
            if (!EnvimaniaUnfinishedRecordsRequests.ContainsKey(filterKey) && !EnvimaniaRecordsRequests.ContainsKey(filterKey))
            {
                recordsToRequestAgain.Add(filterKey);
            }
        }

        foreach (var filterKey in recordsToRequestAgain)
        {
            var filter = EnvimaniaFinishedRecordsRequests[filterKey];
            EnvimaniaFinishedRecordsRequests.Remove(filterKey);
            RequestEnvimaniaRecords(filter.Car, filter.Gravity, filter.Laps);
        }
    }

    private void RequestEnvimaniaSessionExtension()
    {
        Log(nameof(Envimix), "Extending Envimania session...");
        EnvimaniaSessionExtendRequestedAt = Now;

        if (EnvimixXmlRpc)
        {
            XmlRpc.SendCallback("Envimix.Envimania.Session.Extend", EnvimaniaSessionToken);
        }
        else
        {
            EnvimaniaSessionExtendRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/extend", "", $"Authorization: Bearer {EnvimaniaSessionToken}");
        }
    }

    private void ApplyEnvimaniaSessionExtension(string value, string source)
    {
        SEnvimaniaSessionTokenResponse response = new();

        response.FromJson(value);

        EnvimaniaSessionToken = response.SessionToken!;
        EnvimaniaSessionTokenReceived = Now;
        EnvimaniaSessionExtendRequestedAt = -1;
        Log(nameof(Envimix), $"Envimania session extended ({source}, expires at {response.ExpiresAt}).");
    }

    public void ProcessXmlRpcEvent(string name, string value)
    {
        switch (name)
        {
            case "Envimix.Envimania.Session.New":
                Log(nameof(Envimix), "Received Envimania session (XML-RPC).");

                SEnvimaniaSessionResponse sessionResponse = new();

                sessionResponse.FromJson(value);

                if (sessionResponse.ServerLogin != ServerLogin)
                {
                    Log(nameof(Envimix), "Envimania session creation failed (server login mismatch).");
                }
                else
                {
                    EnvimaniaSessionToken = sessionResponse.SessionToken!;
                    EnvimaniaSessionId = sessionResponse.SessionId!;
                    EnvimaniaSessionRetryCount = 1;

                    InitiateRatingsForAllPlayers(sessionResponse);
                    RequestFinishedEnvimaniaRecordsAgain();
                    EnvimaniaStatusMessage = "";
                }

                break;
            case "Envimix.Envimania.Session.Extend":
                ApplyEnvimaniaSessionExtension(value, "XML-RPC");
                break;
        }
    }

    public bool CloseEnvimaniaSession()
    {
        if (EnvimaniaSessionToken is "")
        {
            Log(nameof(Envimix), "Cannot close Envimania session without a session token.");
            return false;
        }

        Log(nameof(Envimix), "Closing Envimania session...");

        EnvimaniaCloseRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/close", "", $"Authorization: Bearer {EnvimaniaSessionToken}");

        return true;
    }

    public void CheckEnvimaniaSession()
    {
        if (!HasRemoteConnection())
        {
            return;
        }

        // Authentication token retrieval for session request creation
        if (ManiaPlanetAuthenticationRequested && ServerAdmin.Authentication_GetTokenResponseReceived)
        {
            if (ManiaPlanetAuthenticationToken != ServerAdmin.Authentication_Token)
            {
                Log(nameof(Envimix), "ManiaPlanet authentication token received.");

                ManiaPlanetAuthenticationToken = ServerAdmin.Authentication_Token;

                DirectlyRequestEnvimaniaSession();
            }
            else if (ServerAdmin.Authentication_ErrorCode != 0)
            {
                Log(nameof(Envimix), $"ManiaPlanet authentication token not received (error {ServerAdmin.Authentication_ErrorCode}).");
            }

            ManiaPlanetAuthenticationRequested = false;
        }

        // The timeout is armed only after a failed session request.
        if (EnvimaniaSessionRequestTimeout != -1 && Now - EnvimaniaSessionRequestTimeout >= 10000)
        {
            // Pause after 5 retries, then begin a fresh attempt after 30 minutes.
            if (EnvimaniaSessionRetryCount >= 5)
            {
                if (Now - EnvimaniaSessionFirstRequestTimeout >= 1800000)
                {
                    RequestEnvimaniaSession(EnvimaniaSessionToken is not "");
                }

                return;
            }

            EnvimaniaSessionRetryCount += 1;
            DirectlyRequestEnvimaniaSession();
            EnvimaniaSessionRequestTimeout = -1;
        }

        // New session response handle (HTTP)
        if (EnvimaniaSessionRequest is not null && EnvimaniaSessionRequest.IsCompleted)
        {
            if (EnvimaniaSessionRequest.StatusCode != 200)
            {
                Log(nameof(Envimix), $"Envimania session creation failed ({EnvimaniaSessionRequest.StatusCode}). Retry in 10 seconds (attempt {EnvimaniaSessionRetryCount}/5)");
                Http.Destroy(EnvimaniaSessionRequest);
                EnvimaniaSessionRequest = null;
                EnvimaniaSessionRequestTimeout = Now;
                EnvimaniaStatusMessage = "Envimania not connected";

                if (EnvimaniaSessionFirstRequestTimeout == -1)
                {
                    EnvimaniaSessionFirstRequestTimeout = Now;
                }

                if (EnvimaniaSessionRetryCount >= 5)
                {
                    EnvimaniaStatusMessage = "Envimania connection failed";
                    Log(nameof(Envimix), "Envimania session creation failed after 5 retries. Retry in 30 minutes.");
                }

                ManiaPlanetAuthenticationRequested = true; // Smol hack
                return;
            }

            string logMsg;
            if (EnvimaniaSessionToken is "")
            {
                logMsg = "Envimania session created (200).";
            }
            else
            {
                logMsg = "Envimania session refreshed (200).";
            }

            Log(nameof(Envimix), logMsg);

            SEnvimaniaSessionResponse sessionResponse = new();

            sessionResponse.FromJson(EnvimaniaSessionRequest.Result);

            if (sessionResponse.ServerLogin != ServerLogin)
            {
                Log(nameof(Envimix), "Envimania session creation failed (server login mismatch).");
            }
            else
            {
                EnvimaniaSessionToken = sessionResponse.SessionToken!;
                EnvimaniaSessionId = sessionResponse.SessionId!;
                EnvimaniaSessionRetryCount = 1;

                InitiateRatingsForAllPlayers(sessionResponse);
                RequestFinishedEnvimaniaRecordsAgain();
                EnvimaniaStatusMessage = "";

                Validations = sessionResponse.Validations!;
                ValidationsUpdatedAt = Now;
                Log(nameof(Envimix), $"{Validations.Count} validations have been retrieved.");
            }

            Http.Destroy(EnvimaniaSessionRequest);
            EnvimaniaSessionRequest = null;
        }

        // Actions while assumed to be in session
        if (EnvimaniaSessionToken is not "")
        {
            if (EnvimaniaSessionTokenReceived == -1)
            {
                EnvimaniaSessionTokenReceived = Now;
            }

            if (EnvimaniaStatusReceived == -1)
            {
                EnvimaniaStatusReceived = Now;
            }

            // Extend the 20-minute session token with a two-minute safety margin.
            if (Now - EnvimaniaSessionTokenReceived >= 1080000
                && (EnvimixXmlRpc || EnvimaniaSessionExtendRequest is null)
                && (EnvimaniaSessionExtendRequestedAt == -1 || Now - EnvimaniaSessionExtendRequestedAt >= 10000))
            {
                RequestEnvimaniaSessionExtension();
            }
            // otherwise status check every 1 minute
            else if (Now - EnvimaniaStatusReceived >= 60000)
            {
                EnvimaniaStatusReceived = -1;
                EnvimaniaStatusRequest = Http.CreateGet($"{EnvimixWebAPI}/envimania/session/status", UseCache: false, $"Authorization: Bearer {EnvimaniaSessionToken}");
            }

        }


        if (EnvimaniaSessionExtendRequest is not null && EnvimaniaSessionExtendRequest.IsCompleted)
        {
            if (EnvimaniaSessionExtendRequest.StatusCode == 200)
            {
                ApplyEnvimaniaSessionExtension(EnvimaniaSessionExtendRequest.Result, "HTTP");
            }
            else
            {
                Log(nameof(Envimix), $"Envimania session extension failed ({EnvimaniaSessionExtendRequest.StatusCode}). Retry in 10 seconds.");
            }

            Http.Destroy(EnvimaniaSessionExtendRequest);
            EnvimaniaSessionExtendRequest = null;
        }

        // Status checks
        if (EnvimaniaStatusRequest is not null && EnvimaniaStatusRequest.IsCompleted)
        {
            if (EnvimaniaStatusRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), "Envimania is available (200).");
            }
            else
            {
                Log(nameof(Envimix), $"Envimania is not available ({EnvimaniaStatusRequest.StatusCode}).");
            }

            Http.Destroy(EnvimaniaStatusRequest);
            EnvimaniaStatusRequest = null;
        }

        // Handling session close
        // TODO: Retry (just 3 times) on failure
        if (EnvimaniaCloseRequest is not null && EnvimaniaCloseRequest.IsCompleted)
        {
            if (EnvimaniaCloseRequest.StatusCode == 200)
            {
                EnvimaniaSessionToken = "";
                EnvimaniaSessionId = "";
                EnvimaniaSessionTokenReceived = -1;
                EnvimaniaStatusReceived = -1;

                Log(nameof(Envimix), "Envimania session closed (200).");
            }
            else
            {
                Log(nameof(Envimix), $"Envimania session close failed ({EnvimaniaCloseRequest.StatusCode}).");
            }

            Http.Destroy(EnvimaniaCloseRequest);
            EnvimaniaCloseRequest = null;
        }

        // Handle records driven - ongoing check for records submit
        if (EnvimaniaRecordsRequest is not null && EnvimaniaRecordsRequest.IsCompleted)
        {
            if (EnvimaniaRecordsRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), "Envimania session records sent (200).");

                var recordsToRemove = MathLib.Min(EnvimaniaRecordsRequestCount, EnvimaniaSessionRecordRequests.Length);

                for (var i = 0; i < recordsToRemove; i++)
                {
                    EnvimaniaSessionRecordRequests.RemoveAt(0);
                }

                SEnvimaniaSessionRecordResponse response = new();

                response.FromJson(EnvimaniaRecordsRequest.Result);

                foreach (var updatedRecords in response.UpdatedRecords)
                {
                    var filterKey = ConstructRecordsFilterKey(updatedRecords.Filter);
                    var envimaniaRecords = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecordsResponse>>.For(Teams[0]);
                    envimaniaRecords.Get()[filterKey] = updatedRecords;
                    EnvimaniaFinishedRecordsRequests[filterKey] = updatedRecords.Filter;
                    EnvimaniaRecordsUpdatedAt = Now;
                }

                EnvimaniaStatusMessage = "";
            }
            else
            {
                // HUGE TODO:
                // 1. Retry on failure
                // 2. If retry fails, save the record to server memory and send it later
                // 3. If the server crashes/closes, the record is lost (server is not allowed to write on persistent disk, maybe)
                Log(nameof(Envimix), $"Envimania session records failed ({EnvimaniaRecordsRequest.StatusCode}).");
            }

            Http.Destroy(EnvimaniaRecordsRequest);
            EnvimaniaRecordsRequest = null;
            EnvimaniaRecordsRequestCount = 0;
        }

        // Handle records driven - HTTP request every second containing 1 or more new records
        if ((EnvimaniaRecordsRequest is null || EnvimaniaRecordsRequest.IsCompleted) && (EnvimaniaSessionRecordRequests.Length > 0 && Now - EnvimaniaRecordsRequestsLastCheck >= 1000))
        {
            EnvimaniaRecordsRequestsLastCheck = Now;

            if (EnvimaniaSessionRecordRequests.Length == 1)
            {
                // on 1 record use /session/record endpoint

                var recRequest = EnvimaniaSessionRecordRequests[0];

                EnvimaniaRecordsRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/record", recRequest.ToJson(), $"Authorization: Bearer {EnvimaniaSessionToken}\nContent-Type: application/json");
                EnvimaniaRecordsRequestCount = 1;
            }
            else if (EnvimaniaSessionRecordRequests.Length > 1)
            {
                // on more records use /session/records endpoint

                SEnvimaniaSessionRecordBulkRequest bulkRequest = new();
                ImmutableArray<SEnvimaniaSessionRecordRequest> partialRequests = new();

                // if more than 20 records, they are separated into multiple partial requests per those 20 records
                if (EnvimaniaSessionRecordRequests.Length > 20)
                {
                    for (var i = 0; i < 20; i++)
                    {
                        partialRequests.Add(EnvimaniaSessionRecordRequests[i]);
                    }

                    bulkRequest.Requests = partialRequests;
                }
                else
                {
                    bulkRequest.Requests = EnvimaniaSessionRecordRequests;
                }

                EnvimaniaRecordsRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/records", bulkRequest.ToJson(), $"Authorization: Bearer {EnvimaniaSessionToken}\nContent-Type: application/json");
                EnvimaniaRecordsRequestCount = bulkRequest.Requests.Length;
            }
        }

        ImmutableArray<string> recsRequestsToRemove = new();

        foreach (var (filterKey, recsRequest) in EnvimaniaRecordsRequests)
        {
            if (recsRequest is null || !recsRequest.IsCompleted)
            {
                continue;
            }

            var filter = EnvimaniaUnfinishedRecordsRequests[filterKey];
            EnvimaniaUnfinishedRecordsRequests.Remove(filterKey);

            if (recsRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), $"Records retrieved (200, {filter.Car}, G: {filter.Gravity}, Type: Time).");

                Envimania.SEnvimaniaRecordsResponse response = new();

                response.FromJson(recsRequest.Result);
                
                var envimaniaRecords = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecordsResponse>>.For(Teams[0]);
                envimaniaRecords.Get()[filterKey] = response;

                EnvimaniaStatusMessage = "";
                EnvimaniaRecordsUpdatedAt = Now;
                EnvimaniaFinishedRecordsRequests[filterKey] = filter;
            }
            else
            {
                Log(nameof(Envimix), $"Records retrieval failed ({recsRequest.StatusCode}, {filter.Car}, G: {filter.Gravity}, Type: Time, Zone: [unknown]).");
                EnvimaniaStatusMessage = $"Records failed to load (HTTP {recsRequest.StatusCode}).";
            }

            recsRequestsToRemove.Add(filterKey);
        }

        foreach (var filterKey in recsRequestsToRemove)
        {
            var request = EnvimaniaRecordsRequests[filterKey];
            EnvimaniaRecordsRequests.Remove(filterKey);
            Http.Destroy(request);
        }
    }

    public void CheckMapInfoUnauthorized()
    {
        if (MapInfoUnauthorizedRequest is null || !MapInfoUnauthorizedRequest.IsCompleted)
        {
            return;
        }

        // Ignored once the Envimania session already provided the authoritative data
        if (MapInfoUnauthorizedRequest.StatusCode == 200 && EnvimaniaSessionToken is "")
        {
            SMapInfoBriefResponse mapInfoResponse = new();

            mapInfoResponse.FromJson(MapInfoUnauthorizedRequest.Result);

            Ratings = BuildRatingsDictionary(mapInfoResponse.Ratings);
            RatingsUpdatedAt = Now;
            Validations = mapInfoResponse.Validations;
            ValidationsUpdatedAt = Now;
            Stars = mapInfoResponse.Stars;

            Log(nameof(Envimix), $"Retrieved preliminary map info from webapi ({Validations.Count} validations).");
        }
        else if (MapInfoUnauthorizedRequest.StatusCode == 404 && EnvimaniaSessionToken is "")
        {
            Validations = new();
            ValidationsUpdatedAt = Now;

            Log(nameof(Envimix), "Preliminary map info was not found - using empty validations.");
        }
        else if (MapInfoUnauthorizedRequest.StatusCode != 200)
        {
            Log(nameof(Envimix), $"Failed to get preliminary map info from webapi (status code: {MapInfoUnauthorizedRequest.StatusCode})");
        }

        Http.Destroy(MapInfoUnauthorizedRequest);
        MapInfoUnauthorizedRequest = null;
    }

    public override void OnXmlRpcEvent(CXmlRpcEvent e)
    {
        if (e.Type == CXmlRpcEvent.EType.Callback)
        {
            ProcessXmlRpcEvent(e.Param1, e.Param2);
        }
    }

    #endregion

    public override void BeforeMapEnd()
    {
        foreach (var player in AllPlayers)
        {
            var prepareLoading = Netwrite<int>.For(UIManager.GetUI(player));
            prepareLoading.Set(Now);
        }

        CloseEnvimaniaSession();

        Sleep(1500);
        UIManager.HoldLoadingScreen = true;
    }

    public override void OnPlayerLap(CTmModeEvent e)
    {
        if (IndependantLaps)
        {
            e.Player.Score.PrevRace = e.Player.Score.TempResult;
        }
    }

    public virtual void OnPlayerFirstFinishOrImprovement(CTmModeEvent e)
    {
    }

    private bool IsSameEnvimaniaRecordFilter(SEnvimaniaSessionRecordRequest first, SEnvimaniaSessionRecordRequest second)
    {
        return first.User.Login == second.User.Login
            && first.Car == second.Car
            && first.Gravity == second.Gravity
            && first.Laps == second.Laps;
    }

    private bool TryQueueEnvimaniaRecord(SEnvimaniaSessionRecordRequest recordRequest)
    {
        var i = EnvimaniaRecordsRequestCount;

        while (i >= 0 && i < EnvimaniaSessionRecordRequests.Length)
        {
            var queuedRequest = EnvimaniaSessionRecordRequests[i];

            if (IsSameEnvimaniaRecordFilter(queuedRequest, recordRequest))
            {
                if (queuedRequest.Record.Time <= recordRequest.Record.Time)
                {
                    return false;
                }
            }

            i += 1;
        }

        i = EnvimaniaSessionRecordRequests.Length - 1;

        while (i >= EnvimaniaRecordsRequestCount
            && i >= 0
            && i < EnvimaniaSessionRecordRequests.Length)
        {
            var queuedRequest = EnvimaniaSessionRecordRequests[i];

            if (IsSameEnvimaniaRecordFilter(queuedRequest, recordRequest))
            {
                EnvimaniaSessionRecordRequests.RemoveAt(i);
            }

            i -= 1;
        }

        EnvimaniaSessionRecordRequests.Add(recordRequest);
        return true;
    }

    public override void OnPlayerFinish(CTmModeEvent e)
    {
        var tempRace = Netwrite<Record.SRecord>.For(e.Player.Score);

        if (!Record.IsValid(tempRace.Get()))
        {
            Record.ResetTempResult(e);
        }
        else
        {
            var car = Netwrite<string>.For(e.Player);
            var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(e.Player.Score);
            var envimixPrevRace = Netwrite<Dictionary<string, Record.SRecord>>.For(e.Player.Score);
            var envimixCarFinishCounts = Netwrite<Dictionary<string, int>>.For(e.Player.Score);

            var key = ConstructFilterKey(e.Player);

            if (envimixCarFinishCounts.Get().ContainsKey(car.Get()))
            {
                envimixCarFinishCounts.Get()[car.Get()] += 1;
            }
            else
            {
                envimixCarFinishCounts.Get()[car.Get()] = 1;
            }

            envimixPrevRace.Get()[key] = tempRace.Get();
            Record.ToResult(e.Player.Score.PrevRace, tempRace.Get());

            var firstFinishOrImprovement = false;

            if (!envimixBestRace.Get().ContainsKey(key) || envimixBestRace.Get()[key].Time == -1)
            {
                envimixBestRace.Get()[key] = tempRace.Get();
                e.Player.Score.BestRace = e.Player.CurRace; // ensures to pass the validation ghost
                if (IsSolo())
                {
                    Record.ToResult(e.Player.Score.BestRace, tempRace.Get());
                }
                //log("first finish");
                firstFinishOrImprovement = true;
            }
            else if (tempRace.Get().Time < envimixBestRace.Get()[key].Time)
            {
                envimixBestRace.Get()[key] = tempRace.Get();
                e.Player.Score.BestRace = e.Player.CurRace; // ensures to pass the validation ghost
                if (IsSolo())
                {
                    Record.ToResult(e.Player.Score.BestRace, tempRace.Get());
                }
                //log("improvement");
                firstFinishOrImprovement = true;
            }
            else if (tempRace.Get().Time == envimixBestRace.Get()[key].Time)
            {
                //log("equal");
            }

            if (firstFinishOrImprovement)
            {
                var envimixRecordUpdated = Netwrite<int>.For(e.Player.Score);
                envimixRecordUpdated.Set(Now);

                OnPlayerFirstFinishOrImprovement(e);
                SendXmlRpcCallbackArray("Envimix.PlayerRecord", new[]
                {
                    e.Player.User.Login,
                    car.Get(),
                    tempRace.Get().Time.ToString(),
                    tempRace.Get().Score.ToString(),
                    tempRace.Get().Distance.ToString(),
                    tempRace.Get().Speed.ToString(),
                    tempRace.Get().NbRespawns.ToString(),
                    GetLaps().ToString()
                });

                // Runs only in multiplayer with Envimania
                if (EnvimaniaSessionToken is not "")
                {
                    // Server does not support gravity yet (0 is equivalent 1.0)
                    var gravity = 0;

                    // "Client-sided" leaderboard before the server responds for smoother experience

                    Envimania.SEnvimaniaRecordsFilter filter = new()
                    {
                        Car = car.Get(),
                        Gravity = gravity,
                        Laps = GetLaps(),
                        Type = "Time" // TODO: Add support for other types
                    };

                    var envimaniaRecords = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecordsResponse>>.For(Teams[0]);

                    // Use struct with no records as "client-side" default
                    Envimania.SEnvimaniaRecordsResponse recResponse = new()
                    {
                        Filter = filter
                    };

                    var filterKey = ConstructRecordsFilterKey(filter);
                    var hasAuthoritativeRecords = EnvimaniaFinishedRecordsRequests.ContainsKey(filterKey)
                        && envimaniaRecords.Get().ContainsKey(filterKey);

                    if (envimaniaRecords.Get().ContainsKey(filterKey))
                    {
                        recResponse = envimaniaRecords.Get()[filterKey];

                        if (recResponse.Records.Length == 0)
                        {
                            Envimania.SEnvimaniaRecord validationRec = new()
                            {
                                User = CreateUserInfo(e.Player.User),
                                Distance = tempRace.Get().Distance,
                                GhostUrl = "",
                                NbRespawns = tempRace.Get().NbRespawns,
                                Score = tempRace.Get().Score,
                                Projected = true,
                                Speed = tempRace.Get().Speed,
                                Time = tempRace.Get().Time,
                                Verified = false
                            };

                            var validations = Netwrite<Dictionary<string, Envimania.SEnvimaniaRecord>>.For(Teams[0]);
                            validations.Get()[ConstructValidationFilterKey(filter)] = validationRec;
                            ValidationsUpdatedAt = Now;
                        }
                    }

                    foreach (var r in recResponse.Records)
                    {
                        if (r.User.Login == e.Player.User.Login)
                        {
                            if (r.Time < tempRace.Get().Time)
                            {
                                firstFinishOrImprovement = false;
                            }

                            break;
                        }
                    }

                    if (firstFinishOrImprovement)
                    {
                        SEnvimaniaSessionRecordRequest recordRequest = new()
                        {
                            User = CreateUserInfo(e.Player.User),
                            Car = car.Get(),
                            Gravity = gravity,
                            Laps = GetLaps(),
                            Record = tempRace.Get(),
                            PreferenceNumber = Now
                        };

                        //var envimaniaRecordRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/record", recordRequest.ToJson(), $"Authorization: Bearer {EnvimaniaSessionToken}\nContent-Type: application/json");

                        if (TryQueueEnvimaniaRecord(recordRequest))
                        {
                            var isFirstEnvimaniaRecord = recResponse.Records.Length == 0;
                            var insertIndex = -1;

                            for (int i = 0; i < recResponse.Records.Length; i++)
                            {
                                var recInResponse = recResponse.Records[i];

                                // TODO: If leaderboard type is Time
                                if (recInResponse.Time <= recordRequest.Record.Time)
                                {
                                    continue;
                                }

                                insertIndex = i;

                                break;
                            }

                            var projectedRank = insertIndex + 1;

                            if (insertIndex == -1)
                            {
                                projectedRank = recResponse.Records.Length + 1;
                            }

                            Envimania.SEnvimaniaRecord rec = new()
                            {
                                User = recordRequest.User,
                                Time = recordRequest.Record.Time,
                                Score = recordRequest.Record.Score,
                                Distance = recordRequest.Record.Distance,
                                Speed = recordRequest.Record.Speed,
                                NbRespawns = recordRequest.Record.NbRespawns
                            };

                            if (insertIndex == -1)
                            {
                                recResponse.Records.Add(rec);
                            }
                            else
                            {
                                ImmutableArray<Envimania.SEnvimaniaRecord> recs = new();

                                for (int i = 0; i < recResponse.Records.Length; i++)
                                {
                                    if (i == insertIndex)
                                    {
                                        recs.Add(rec);
                                    }

                                    var existingRec = recResponse.Records[i];

                                    if (rec.User.Login != existingRec.User.Login)
                                    {
                                        recs.Add(existingRec);
                                    }
                                }

                                recResponse.Records = recs;
                            }

                            envimaniaRecords.Get()[filterKey] = recResponse;
                            EnvimaniaRecordsUpdatedAt = Now;

                            if (hasAuthoritativeRecords && isFirstEnvimaniaRecord && car.Get() != GetDefaultCar())
                            {
                                UIManager.UIAll.SendChat($"$<{e.Player.User.Name}$> has validated the map with $<$ff8{car.Get()}$>!");
                            }
                            else if (hasAuthoritativeRecords && projectedRank <= 20)
                            {
                                UIManager.UIAll.SendChat($"$<{e.Player.User.Name}$> has set the {FormatOrdinal(projectedRank)} Envimania record with $<$ff8{car.Get()}$>: $<{TimeToTextWithMilli(tempRace.Get().Time)}$>!");
                            }
                        }
                    }
                }
            }

            UpdateScores();
        }

        Record.ResetTempResult(e);
    }

    public override void OnPlayerAdded(CTmModeEvent e)
    {
        SChatMessage chatMsg = new()
        {
            Login = e.Player.User.Login,
            Content = $"$<{e.Player.User.Name}$> has joined the server",
            Timestamp = Now
        };

        SendMessage(chatMsg);

        if (EnvimaniaSessionToken is not "")
        {
            var userInfo = CreateUserInfo(e.Player.User);

            UserJoinAdditionalInfosToRequest[userInfo.Login] = userInfo;
        }

        var car = Netwrite<string>.For(e.Player);
        if (car.Get() == "")
        {
            car.Set(ItemCars.KeyOf(MapPlayerModelName));
        }
    }

    public override void OnPlayerRemoved(CTmModeEvent e)
    {
        SChatMessage chatMsg = new()
        {
            Login = e.User.Login,
            Content = $"$<{e.User.Name}$> has left the server",
            Timestamp = Now
        };

        SendMessage(chatMsg);
    }

    public void SendMessage(SChatMessage message)
    {
        /*declare netwrite Integer Net_Chat_NewMessage for Teams[0];
        declare netwrite SChatMessage[] Net_Chat_Messages for Teams[0];

        Net_Chat_NewMessage = Now;
        Net_Chat_Messages.addfirst(_Message);*/

        Log(nameof(Envimix), $"{message.Login}: {message.Content}");
        UIManager.UIAll.SendChat(message.Content);
    }

    private void QueueMapIndex()
    {
        if (Reload)
        {
            return;
        }

        if (MapQueue.Length > 0)
        {
            if (!EnableStadiumEnvimix && MapList[MapQueue[0]].CollectionName == "Stadium")
            {
                Log(nameof(Envimix), $"Skipping {MapList[MapQueue[0]].Name} from manual queue: Stadium environment");
            }
            else
            {
                NextMapIndex = MapQueue[0];
            }

            MapQueue.Remove(0);
        }

        // Minor copypaste behaviour, worth refactoring
        while (!EnableStadiumEnvimix)
        {
            var mapName = MapList[NextMapIndex].Name;

            if (MapList[NextMapIndex].CollectionName == "Stadium")
            {
                NextMapIndex = (NextMapIndex + 1) % MapList.Count; // Wrap around safely
            }
            else
            {
                break;
            }

            Log(nameof(Envimix), $"Skipping {mapName}: Stadium environment");
            Yield();
        }
    }

    public static void NoticeMessage(IList<CUIConfig> uis, string text)
    {
        foreach (var ui in uis)
        {
            var noticeMessage = Netwrite<string>.For(ui);
            noticeMessage.Set(text);
        }
    }

    public static void NoticeMessage(CUIConfig ui, string text)
    {
        var noticeMessage = Netwrite<string>.For(ui);
        noticeMessage.Set(text);
    }

    public Dictionary<string, Dictionary<string, Ident>> GetAllCars()
    {
        var allCars = new Dictionary<string, Dictionary<string, Ident>>();

        if (AlwaysUseVehicleItems)
        {
            foreach (var (car, model) in SpecialCars)
            {
                allCars[car] = model;
            }
        }
        else
        {
            foreach (var (car, model) in Cars)
            {
                allCars[car] = model;
            }

            if (EnableTrafficCarInStadium && SpecialCars.ContainsKey("TrafficCar"))
            {
                allCars["TrafficCar"] = SpecialCars["TrafficCar"];
            }
        }

        if (Map is not null && Map.CollectionName == "Stadium")
        {
            foreach (var (car, model) in SpecialCars)
            {
                allCars[car] = model;
            }
        }

        foreach (var (car, model) in UnitedCars)
        {
            allCars[car] = model;
        }

        foreach (var (car, model) in CustomCars)
        {
            allCars[car] = model;
        }

        return allCars;
    }

    /// <summary>
    /// Spawn an Envimix player without performing any validations on the car name.
    /// </summary>
    /// <param name="player"></param>
    /// <param name="carName"></param>
    /// <param name="raceStartTime"></param>
    /// <returns></returns>
    public bool SpawnEnvimixPlayer(CTmPlayer player, string carName, int raceStartTime)
    {
        var allCars = GetAllCars();

        if (player is null || !allCars.ContainsKey(carName))
        {
            return false;
        }

        var userSkins = Netread<Dictionary<string, string>>.For(UIManager.GetUI(player));
        var skins = userSkins.Get();

        var skin = "";
        if (skins.ContainsKey(carName) && allCars[carName].ContainsKey(skins[carName]))
        {
            skin = skins[carName];
        }

        player.ForceModelId = allCars[carName][skin];

        var car = Netwrite<string>.For(player);
        car.Set(carName);

        // Gravity
        var gravity = Netwrite<int>.For(player);

        if (IsSolo())
        {
            var clientGravity = Netread<int>.For(UIManager.GetUI(player));
            gravity.Set(MathLib.Clamp(clientGravity.Get(), -9, 0));
        }

        player.GravityCoef = (gravity.Get() + 10) / 10f;

        var key = ConstructFilterKey(player);

        var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(player.Score);

        if (envimixBestRace.Get().ContainsKey(key))
        {
            Record.ToResult(player.Score.BestRace, envimixBestRace.Get()[key]);
        }
        else
        {
            player.Score.BestRace = null;
        }

        var envimixPrevRace = Netwrite<Dictionary<string, Record.SRecord>>.For(player.Score);

        if (envimixPrevRace.Get().ContainsKey(key))
        {
            Record.ToResult(player.Score.PrevRace, envimixPrevRace.Get()[key]);
        }
        else
        {
            player.Score.PrevRace = null;
        }

        var spawned = true;

        var rst = raceStartTime;

        if (rst == -2)
        {
            rst = -1;
        }

        SpawnPlayer(player, player.CurrentClan, rst);

        // Disabled default car keeps the same staggered future RaceStartTime as the frozen queue, so the client still treats it as "not started yet" instead of an already-started race
        var isDisabledDefaultCar = !IsDefaultCarEnabled() && ItemCars[carName] == MapPlayerModelName;

        if (raceStartTime == -2 || isDisabledDefaultCar)
        {
            if (CutOffTimeLimit < 0)
            {
                player.RaceStartTime = Now + 9999999 + DisplayedCars.IndexOf(carName) * 3000 + 3000;
            }
            else
            {
                player.RaceStartTime = CutOffTimeLimit + DisplayedCars.IndexOf(carName) * 3000 + 3000;
            }

            spawned = false;
        }

        Ladder_AddPlayer(player.Score);
        return spawned;
    }

    public bool SpawnEnvimixPlayer(CTmPlayer player, string car, bool frozen)
    {
        if (frozen)
        {
            return SpawnEnvimixPlayer(player, car, -2);
        }

        return SpawnEnvimixPlayer(player, car, -1);
    }

    public void SpawnAllEnvimixPlayers(string carName, bool frozen)
    {
        foreach (var player in PlayersWaiting)
        {
            var spawned = SpawnEnvimixPlayer(player, carName, frozen);
        }
    }

    public void SpawnAllEnvimixPlayers(bool frozen)
    {
        foreach (var player in PlayersWaiting)
        {
            var car = Netwrite<string>.For(player);
            var spawned = SpawnEnvimixPlayer(player, car.Get(), frozen);
        }
    }

    public void SpawnAllEnvimixPlayers()
    {
        SpawnAllEnvimixPlayers(false);
    }

    public bool IsValidCar(string carName)
    {
        if (!DisplayedCars.Contains(carName))
        {
            return false;
        }

        if (Map.CollectionName == "Stadium" && !EnableTrafficCarInStadium && carName == "TrafficCar")
        {
            return false;
        }

        return true;
    }

    public void SetValidClientCar(CPlayer player, string clientCar)
    {
        var car = Netwrite<string>.For(player);

        // Validation of available cars, invalid car currently ignores changing anything but passes the spawn attempt
        if (IsValidCar(clientCar))
        {
            car.Set(clientCar);
        }
    }

    public void SetValidClientCar(CPlayer player)
    {
        var clientCar = Netread<string>.For(UIManager.GetUI(player));
        SetValidClientCar(player, clientCar.Get());
    }

    public const string DefaultDisabledCarMessage = "Default car is currently disabled.";

    /// <summary>
    /// Shows/clears the disabled-default-car notice for the player's currently selected car; must be called after every respawn attempt, not just TrySpawnEnvimixPlayer.
    /// </summary>
    public void UpdateDisabledCarNotice(CTmPlayer player, string disabledCarMessage)
    {
        var car = Netwrite<string>.For(player);

        if (!IsDefaultCarEnabled() && ItemCars[car.Get()] == MapPlayerModelName)
        {
            NoticeMessage(UIManager.GetUI(player), $"{disabledCarMessage}\n$ff0Please select another car.");
        }
        else if (CarSelectionMode)
        {
            NoticeMessage(UIManager.GetUI(player), $"You have selected $ff0{car.Get()}$g!\nPlease wait before the game starts.");
        }
        else
        {
            NoticeMessage(UIManager.GetUI(player), "");
        }
    }

    public bool TrySpawnEnvimixPlayer(CTmPlayer player, int raceStartTime, string disabledCarMessage)
    {
        if (player is null)
        {
            return false;
        }

        SetValidClientCar(player);

        var car = Netwrite<string>.For(player);

        var spawned = SpawnEnvimixPlayer(player, car.Get(), raceStartTime);

        /*if (spawned)
        {
            Log(nameof(Envimix), $"{player.User.Name} spawned");
        }*/

        UpdateDisabledCarNotice(player, disabledCarMessage);

        return spawned;
    }

    public bool TrySpawnEnvimixPlayer(CTmPlayer player, int raceStartTime)
    {
        return TrySpawnEnvimixPlayer(player, raceStartTime, DefaultDisabledCarMessage);
    }

    public bool TrySpawnEnvimixPlayer(CTmPlayer player, bool frozen, string disabledCarMessage)
    {
        if (frozen)
        {
            return TrySpawnEnvimixPlayer(player, -2, disabledCarMessage);
        }

        return TrySpawnEnvimixPlayer(player, -1, disabledCarMessage);
    }

    public bool TrySpawnEnvimixPlayer(CTmPlayer player, bool frozen)
    {
        if (frozen)
        {
            return TrySpawnEnvimixPlayer(player, -2);
        }

        return TrySpawnEnvimixPlayer(player, -1);
    }

    public void UpdateSkin(CTmPlayer player, string skin)
    {
        var car = Netwrite<string>.For(player);
        var skins = Netwrite<Dictionary<string, Dictionary<string, SSkin>>>.For(Teams[0]);

        var allCars = GetAllCars();

        ImmutableArray<string> sortedNames = new();
        if (skins.Get().ContainsKey(car.Get()))
        {
            foreach (var (name, carSkin) in skins.Get()[car.Get()])
            {
                sortedNames.Add(name);
            }

            sortedNames = sortedNames.Sort();
        }

        var actualSkin = "";
        if (allCars[car.Get()].ContainsKey(skin))
        {
            actualSkin = skin;
        }

        player.ForceModelId = allCars[car.Get()][actualSkin];

        if (skin == "")
        {
            if (CutOffTimeLimit < 0)
            {
                player.RaceStartTime = Now + 9999999 + DisplayedCars.IndexOf(car.Get()) * 3000 + 3000;
            }
            else
            {
                player.RaceStartTime = CutOffTimeLimit + DisplayedCars.IndexOf(car.Get()) * 3000 + 3000;
            }
        }
        else
        {
            if (CutOffTimeLimit < 0)
            {
                player.RaceStartTime = Now + 9999999 + DisplayedCars.IndexOf(car.Get()) * 3000 + (sortedNames.IndexOf(skin) + 1) * 3000 + 3000;
            }
            else
            {
                player.RaceStartTime = CutOffTimeLimit + DisplayedCars.IndexOf(car.Get()) * 3000 + (sortedNames.IndexOf(skin) + 1) * 3000 + 3000;
            }
        }
    }

    protected void UpdateDisabledDefaultCarRaceStartTimes()
    {
        foreach (var player in Players)
        {
            var car = Netwrite<string>.For(player);

            if (!IsDefaultCarEnabled()
                && ItemCars.ContainsKey(car.Get())
                && ItemCars[car.Get()] == MapPlayerModelName)
            {
                player.RaceStartTime = CutOffTimeLimit + DisplayedCars.IndexOf(car.Get()) * 3000 + 3000;
            }
        }
    }

    public void ProcessExtendCommand(CTmModeEvent e, int maxTimeLimitDuration)
    {
        if (e.Type != CTmModeEvent.EType.OnCommand
            || e.CommandName != "Envimix.Extend"
            || IsWarmUp
            || CarSelectionMode
            || CutOffTimeLimit < 0
            || e.CommandValueInteger <= 0)
        {
            return;
        }

        var extendDuration = e.CommandValueInteger * 60 * 1000;
        if (maxTimeLimitDuration >= 0)
        {
            extendDuration = MathLib.Min(extendDuration, maxTimeLimitDuration - (CutOffTimeLimit - Now));
        }

        if (extendDuration <= 0)
        {
            return;
        }

        CutOffTimeLimit = CutOffTimeLimit + extendDuration;
        UpdateDisabledDefaultCarRaceStartTimes();
        UIManager.UIAll.SendChat($"$<$ff8Map time extended by {TextLib.TimeToText(extendDuration)}.$>");
    }

    public void ProcessExtendCommand(CTmModeEvent e)
    {
        ProcessExtendCommand(e, -1);
    }

    /// <summary>
    /// I never knew why this method exists, but it will continue existing.
    /// </summary>
    /// <param name="referenceCondition"></param>
    /// <param name="similarityCondition"></param>
    /// <returns></returns>
    public static ImmutableArray<CTmResult> GetRecords(bool referenceCondition, bool similarityCondition)
    {
        return new();
    }

    public ImmutableArray<Record.SRecord> GetBestRecords(string car)
    {
        ImmutableArray<Record.SRecord> records = new();

        Record.SRecord record = new()
        {
            Time = -1
        };

        foreach (var score in Scores)
        {
            var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);

            var key = ConstructFilterKey(car);

            if (envimixBestRace.Get().ContainsKey(key) && (record.Time == -1 || envimixBestRace.Get()[key].Time < record.Time))
            {
                record = envimixBestRace.Get()[key];
            }
        }

        if (record.Time != -1)
        {
            foreach (var score in Scores)
            {
                var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);

                var key = ConstructFilterKey(car);

                if (envimixBestRace.Get().ContainsKey(key) && envimixBestRace.Get()[key].Time == record.Time)
                {
                    records.Add(envimixBestRace.Get()[key]);
                }
            }
        }

        return records;
    }

    public int GetBestTime(string car)
    {
        var time = -1;
        var records = GetBestRecords(car);

        if (records.Length > 0)
        {
            time = records[0].Time;
        }

        return time;
    }

    public static ImmutableArray<Record.SRecord> GetWorstRecords(string car)
    {
        return new();
    }

    public static int GetWorstTime(string car)
    {
        var time = -1;
        var records = GetWorstRecords(car);

        if (records.Length > 0)
        {
            time = records[0].Time;
        }

        return time;
    }

    public ImmutableArray<Record.SRecord> GetRecords(string car)
    {
        ImmutableArray<Record.SRecord> records = new();

        foreach (var score in Scores)
        {
            var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);

            var key = ConstructFilterKey(car);

            if (envimixBestRace.Get().ContainsKey(key) && envimixBestRace.Get()[key].Time != -1)
            {
                records.Add(envimixBestRace.Get()[key]);
            }
        }

        return records;
    }

    public Dictionary<string, float> GetPlayerWRPB(CScore score)
    {
        Dictionary<string, float> wrPbs = new();

        foreach (var (car, model) in GetAllCars())
        {
            var bestTime = GetBestTime(car);

            var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);

            var key = ConstructFilterKey(car);

            var wrPb = 0f;

            if (envimixBestRace.Get().ContainsKey(key))
            {
                if (envimixBestRace.Get()[key].Time == 0)
                {
                    wrPb = 1;
                }
                else if (bestTime <= 0) // No previous WRPB exists
                {
                    wrPb = 1;
                }
                else
                {
                    wrPb = bestTime / MathLib.ToReal(envimixBestRace.Get()[key].Time);
                }
            }

            wrPbs[car] = wrPb;
        }

        return wrPbs;
    }

    public Dictionary<string, int> GetPlayerActivityPoints(CScore score)
    {
        Dictionary<string, int> activityPoints = new();

        foreach (var (car, wrPb) in GetPlayerWRPB(score))
        {
            var records = GetRecords(car);

            if (records.Length > 0 && wrPb > 0)
            {
                activityPoints[car] = MathLib.NearestInteger(1000 * MathLib.Exp(GetRecords(car).Length * (wrPb - 1)));
            }
            else
            {
                activityPoints[car] = 0;
            }
        }

        return activityPoints;
    }

    public static Dictionary<string, int> GetPlayerSkillpoints(CScore score)
    {
        return new();
    }

    public float GetPlayerWRPB(CTmScore score, string car)
    {
        return GetPlayerWRPB(score)[car];
    }

    public int GetPlayerActivityPoints(CTmScore score, string car)
    {
        return GetPlayerActivityPoints(score)[car];
    }

    public static int GetPlayerSkillpoints(CTmScore score, string car)
    {
        return -1;
    }

    public void UpdateScores()
    {
        for (var i = 0; i < ClanScores.Count; i++)
        {
            ClanScores[i] = 0;
        }

        foreach (var score in Scores)
        {
            var envimixPoints = Netwrite<Dictionary<string, int>>.For(score);
            envimixPoints.Set(GetPlayerActivityPoints(score));
            score.Points = 0;

            foreach (var (car, points) in envimixPoints.Get())
            {
                score.Points += points;
            }

            ClanScores[score.TeamNum] += score.Points;
        }

        Scores_Sort(CTmMode.ETmScoreSortOrder.TotalPoints);
    }

    public void ClearScores()
    {
        foreach (var score in Scores)
        {
            var envimixPoints = Netwrite<Dictionary<string, int>>.For(score);
            var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);
            var envimixBestLap = Netwrite<Dictionary<string, Record.SRecord>>.For(score);
            var envimixPrevRace = Netwrite<Dictionary<string, Record.SRecord>>.For(score);
            var envimixCarFinishCounts = Netwrite<Dictionary<string, int>>.For(score);
            envimixPoints.Get().Clear();
            envimixBestRace.Get().Clear();
            envimixBestLap.Get().Clear();
            envimixPrevRace.Get().Clear();
            envimixCarFinishCounts.Get().Clear();
        }

        Scores_Clear();
    }

    public void PrespawnPlayer(CTmPlayer player)
    {
        var car = Netwrite<string>.For(player);

        // Only fall back to the default car if none was picked yet, otherwise re-prespawning would wipe the player's selection
        if (car.Get() == "")
        {
            car.Set(ItemCars.KeyOf(MapPlayerModelName));
        }

        SpawnEnvimixPlayer(player, car.Get(), frozen: true);
    }

    private void UpdateDefaultCarAvailability()
    {
        var disabled = !IsDefaultCarEnabled();

        // SpawnPlayer already ran for these players even while parked/frozen, so they live in Players, not PlayersWaiting
        foreach (var player in Players)
        {
            var car = Netwrite<string>.For(player);

            if (ItemCars[car.Get()] != MapPlayerModelName)
            {
                continue;
            }

            if (disabled)
            {
                if (CutOffTimeLimit < 0)
                {
                    player.RaceStartTime = Now + 9999999 + DisplayedCars.IndexOf(car.Get()) * 3000 + 3000;
                }
                else
                {
                    player.RaceStartTime = CutOffTimeLimit + DisplayedCars.IndexOf(car.Get()) * 3000 + 3000;
                }
            }
            else if (player.RaceStartTime > Now)
            {
                // Still parked from being disabled earlier, respawn properly now that the default car is allowed again
                SpawnEnvimixPlayer(player, car.Get(), frozen: CarSelectionMode);
            }

            UpdateDisabledCarNotice(player, DefaultDisabledCarMessage);
        }
    }

    public bool IsWaitingDueToDisabledDefaultCar(CTmPlayer player)
    {
        var car = Netwrite<string>.For(player);

        return player.RaceStartTime > Now
            && !IsDefaultCarEnabled()
            && ItemCars.ContainsKey(car.Get())
            && ItemCars[car.Get()] == MapPlayerModelName;
    }

    public void PrespawnEnvimixPlayers()
    {
        if (!ItemCars.ContainsValue(MapPlayerModelName))
        {
            Log(nameof(EnvimixTeamAttack), "NOTE: No item car was found of the current MapPlayerModelName. Players were not pre-spawned.");
            return;
        }

        // Pre-spawn all non-spec players with default car
        foreach (var player in PlayersWaiting)
        {
            PrespawnPlayer(player);
        }
    }

    public void CheckRatings()
    {
        if (EnvimaniaSessionToken is "")
        {
            return;
        }

        // Minimum time between rating chat messages from the same player, so slider dragging doesn't spam chat
        const int ratingChatCooldown = 15000;

        if (UserRatingRequest is null && UserRatingsToRequest.Count > 0 && UserRatingsUpdatedAt + 1000 <= Now)
        {
            ImmutableArray<Envimania.SRatingServerRequest> ratingReqs = new();
            UserRatingsInFlight.Clear();

            foreach (var (key, req) in UserRatingsToRequest)
            {
                ratingReqs.Add(req);
                UserRatingsInFlight[key] = req;

                var difficulty = req.Rating.Difficulty;
                var quality = req.Rating.Quality;

                var isDifficultyDifferent = true;
                var isQualityDifferent = true;

                if (UserRatings.ContainsKey(key))
                {
                    isDifficultyDifferent = UserRatings[key].Difficulty != difficulty;
                    isQualityDifferent = UserRatings[key].Quality != quality;
                }

                var difficultyChatKey = $"{req.User.Login}_Difficulty";
                var qualityChatKey = $"{req.User.Login}_Quality";

                var canSendDifficultyChat = !RatingChatLastSentAt.ContainsKey(difficultyChatKey) || Now - RatingChatLastSentAt[difficultyChatKey] >= ratingChatCooldown;
                var canSendQualityChat = !RatingChatLastSentAt.ContainsKey(qualityChatKey) || Now - RatingChatLastSentAt[qualityChatKey] >= ratingChatCooldown;

                if (difficulty != -1 && isDifficultyDifferent && canSendDifficultyChat)
                {
                    var word = "";

                    if (difficulty < 0.1)
                    {
                        word = "$0f0very easy";
                    }
                    else if (difficulty < 0.25)
                    {
                        word = "$5f0easy";
                    }
                    else if (difficulty < 0.5)
                    {
                        word = "$ff0medium";
                    }
                    else if (difficulty < 0.75)
                    {
                        word = "$f50hard";
                    }
                    else if (difficulty < 0.98)
                    {
                        word = "$f00very hard";
                    }
                    else
                    {
                        word = "$222near impossible";
                    }

                    UIManager.UIAll.SendChat($"$<{req.User.Nickname}$> thinks this map is $<{word}$> with $<$ff8{req.Car}$> ({TextLib.FormatReal(difficulty * 100, 0, _HideZeroes: true, _HideDot: true)}%).");
                    RatingChatLastSentAt[difficultyChatKey] = Now;
                }

                if (quality != -1 && isQualityDifferent && canSendQualityChat)
                {
                    var word = "";

                    if (quality < 0.1)
                    {
                        word = "$222horrible";
                    }
                    else if (quality < 0.25)
                    {
                        word = "$f00bad";
                    }
                    else if (quality < 0.5)
                    {
                        word = "$fa0average";
                    }
                    else if (quality < 0.75)
                    {
                        word = "$af0good";
                    }
                    else if (quality < 0.98)
                    {
                        word = "$5f0great";
                    }
                    else
                    {
                        word = "$0f0fantastic";
                    }

                    UIManager.UIAll.SendChat($"$<{req.User.Nickname}$> thinks this map is $<{word}$> with $<$ff8{req.Car}$> ({TextLib.FormatReal(quality * 100, 0, _HideZeroes: true, _HideDot: true)}%).");
                    RatingChatLastSentAt[qualityChatKey] = Now;
                }
            }

            UserRatingRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/rate", ratingReqs.ToJson(), $"Authorization: Bearer {EnvimaniaSessionToken}\nContent-Type: application/json");

            UserRatingsUpdatedAt = Now;
        }

        if (UserRatingRequest is not null && UserRatingRequest.IsCompleted)
        {
            if (UserRatingRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), "Rating submitted (200).");

                SRatingServerResponse response = new();

                response.FromJson(UserRatingRequest.Result);
                
                var ratings = Ratings;

                foreach (var (key, req) in UserRatingsInFlight)
                {
                    UserRatings[key] = req.Rating;

                    if (UserRatingsToRequest.ContainsKey(key)
                        && UserRatingsToRequest[key].Rating.Difficulty == req.Rating.Difficulty
                        && UserRatingsToRequest[key].Rating.Quality == req.Rating.Quality)
                    {
                        UserRatingsToRequest.Remove(key);
                    }
                }

                foreach (var filteredRating in response.Ratings)
                {
                    ratings[ConstructRatingFilterKey(filteredRating.Filter)] = filteredRating.Rating;
                }

                Ratings = ratings;
                RatingsUpdatedAt = Now;
            }
            else
            {
                Log(nameof(Envimix), $"Rating submission failed ({UserRatingRequest.StatusCode}).");
            }

            Http.Destroy(UserRatingRequest);
            UserRatingRequest = null;
            UserRatingsInFlight.Clear();
        }
    }

    public void CheckUserInfoRequests()
    {
        if (EnvimaniaSessionToken is "")
        {
            return;
        }

        if (UserJoinAdditionalInfoRequest is null && UserJoinAdditionalInfosToRequest.Count > 0 && UserJoinAdditionalInfosUpdatedAt + 1000 <= Now)
        {
            UserJoinAdditionalInfoRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/session/users", UserJoinAdditionalInfosToRequest.ToJson(), $"Authorization: Bearer {EnvimaniaSessionToken}\nContent-Type: application/json");

            UserJoinAdditionalInfosToRequest.Clear();
            UserJoinAdditionalInfosUpdatedAt = Now;
        }

        if (UserJoinAdditionalInfoRequest is not null && UserJoinAdditionalInfoRequest.IsCompleted)
        {
            if (UserJoinAdditionalInfoRequest.StatusCode == 200)
            {
                Log(nameof(Envimix), "User information submitted (200).");

                ImmutableArray<SEnvimaniaSessionUser> users = new();

                users.FromJson(UserJoinAdditionalInfoRequest.Result);
                
                foreach (var user in users)
                {
                    if (GetPlayer(user.Login) is null)
                    {
                        continue;
                    }

                    var myRatings = Netwrite<IList<Envimania.SFilteredRating>>.For(UIManager.GetUI(GetPlayer(user.Login)));

                    foreach (var filteredRating in user.Ratings)
                    {
                        var hasMyRating = false;

                        for (int i = 0; i < myRatings.Get().Count; i++)
                        {
                            var r = myRatings.Get()[i];

                            if (r.Filter.Car == filteredRating.Filter.Car && r.Filter.Gravity == filteredRating.Filter.Gravity)
                            {
                                r.Rating = filteredRating.Rating;
                                myRatings.Get()[i] = r;
                                hasMyRating = true;
                                break;
                            }
                        }

                        if (!hasMyRating)
                        {
                            myRatings.Get().Add(filteredRating);
                        }
                    }
                }
            }
            else
            {
                Log(nameof(Envimix), $"User information submission failed ({UserJoinAdditionalInfoRequest.StatusCode}).");
            }

            Http.Destroy(UserJoinAdditionalInfoRequest);
            UserJoinAdditionalInfoRequest = null;
        }
    }

    private bool TryRate(CPlayer player, string type, float value)
    {
        var key = ConstructUserRatingFilterKey(player);

        // Validate
        var val = MathLib.Clamp(value, 0, 1);

        Envimania.SRating rating = new();

        if (UserRatingsToRequest.ContainsKey(key))
        {
            rating = UserRatingsToRequest[key].Rating;
        }
        else if (UserRatings.ContainsKey(key))
        {
            rating = UserRatings[key];
        }
        else
        {
            rating.Difficulty = -1;
            rating.Quality = -1;
        }

        if (type == "Difficulty")
        {
            if (val == rating.Difficulty)
            {
                return false;
            }

            rating.Difficulty = val;
        }
        else if (type == "Quality")
        {
            if (val == rating.Quality)
            {
                return false;
            }

            rating.Quality = val;
        }

        var car = Netwrite<string>.For(player);
        var gravity = Netwrite<int>.For(player);

        var myRatings = Netwrite<IList<Envimania.SFilteredRating>>.For(UIManager.GetUI(player));

        var hasMyRating = false;

        for (int i = 0; i < myRatings.Get().Count; i++)
        {
            var r = myRatings.Get()[i];

            if (r.Filter.Car == car.Get() && r.Filter.Gravity == gravity.Get())
            {
                r.Rating = rating;
                myRatings.Get()[i] = r;
                hasMyRating = true;
                break;
            }
        }

        if (!hasMyRating)
        {
            Envimania.SRatingFilter filter = new()
            {
                Car = car.Get(),
                Gravity = gravity.Get(),
                Type = "Time" // TODO: Add support for other types
            };

            Envimania.SFilteredRating filteredRating = new()
            {
                Filter = filter,
                Rating = rating
            };

            myRatings.Get().Add(filteredRating);
        }

        Envimania.SRatingServerRequest ratingReq = new()
        {
            User = CreateUserInfo(player.User),
            Car = car.Get(),
            Gravity = gravity.Get(),
            Rating = rating
        };

        UserRatingsToRequest[key] = ratingReq;

        return true;
    }

    public int GetPokeFinishThreshold()
    {
        if (!MapIsLapRace)
        {
            return 3;
        }

        if (IndependantLaps)
        {
            return 4;
        }

        return 2;
    }

    bool CheckSuggestedCar(CTmPlayer poker, string suggestedCar)
    {
        var car = Netwrite<string>.For(poker);
        if (suggestedCar == "" || suggestedCar != car.Get() || !IsValidCar(suggestedCar))
        {
            Log(nameof(Envimix), $"Invalid poke attempt: suggestedCar is invalid: poker={poker.User.Login} (car={car.Get()}), suggestedCar={suggestedCar}");
            return false;
        }
        return true;
    }

    bool CheckTargetCar(CTmPlayer target, string suggestedCar)
    {
        var car = Netwrite<string>.For(target);
        if (car.Get() == "" || car.Get() == suggestedCar)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: target's current car is invalid or already the suggested car: target={target.User.Login}, suggestedCar={suggestedCar}");
            return false;
        }
        return true;
    }

    private bool TryPoke(CTmPlayer? poker, CTmPlayer? target, string suggestedCar)
    {
        if (poker is null || target is null)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: poker or target are null, suggestedCar={suggestedCar}");
            return false;
        }

        if (target.User.Login == poker.User.Login)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: poker={poker.User.Login}, target={target.User.Login}, suggestedCar={suggestedCar}");
            return false;
        }

        if (poker.Score.TeamNum != target.Score.TeamNum)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: poker and target are not on the same team: poker={poker.User.Login} ({poker.Score.TeamNum}), target={target.User.Login} ({target.Score.TeamNum})");
            return false;
        }

        if (!CheckSuggestedCar(poker, suggestedCar))
        {
            return false;
        }

        if (!CheckTargetCar(target, suggestedCar))
        {
            return false;
        }

        var car = Netwrite<string>.For(target);

        var envimixCarFinishCounts = Netwrite<Dictionary<string, int>>.For(target.Score);

        if (!envimixCarFinishCounts.Get().ContainsKey(car.Get()) || envimixCarFinishCounts.Get()[car.Get()] < GetPokeFinishThreshold())
        {
            Log(nameof(Envimix), $"Invalid poke attempt: target has not finished enough times with their current car: poker={poker.User.Login}, target={target.User.Login}, suggestedCar={suggestedCar}");
            return false;
        }

        var envimixBestRace = Netwrite<Dictionary<string, Record.SRecord>>.For(target.Score);
        var key = ConstructFilterKey(suggestedCar);

        if (envimixBestRace.Get().ContainsKey(key) && envimixBestRace.Get()[key].Time != -1)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: target has already completed the suggested car: poker={poker.User.Login}, target={target.User.Login}, suggestedCar={suggestedCar}");
            return false;
        }

        var cooldownKey = $"{poker.User.Login}_{target.User.Login}";

        if (PokeCooldowns.ContainsKey(cooldownKey) && Now - PokeCooldowns[cooldownKey] < 30000)
        {
            Log(nameof(Envimix), $"Invalid poke attempt: poker is on cooldown for this target: poker={poker.User.Login}, target={target.User.Login}, suggestedCar={suggestedCar}");
            return false;
        }

        PokeCooldowns[cooldownKey] = Now;

        UIManager.GetUI(poker).SendChat($"You have poked $<{target.User.Name}$> to try $ff0{suggestedCar}$fff!");
        UIManager.GetUI(target).SendChat($"$<{poker.User.Name}$> thinks you should try $ff0{suggestedCar}$fff!");

        return true;
    }

    public void ProcessGeneralEnvimixEvents(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "Rate":
                if (e.CustomEventData.Count == 2)
                {
                    var type = e.CustomEventData[0];
                    var value = TextLib.ToReal(e.CustomEventData[1]);
                    var player = GetPlayer(e.UI);
                    TryRate(player, type, value);
                }
                break;
            case "Poke":
                if (e.CustomEventData.Count == 2)
                {
                    var poker = GetPlayer(e.UI);
                    var targetLogin = e.CustomEventData[0];
                    var suggestedCar = e.CustomEventData[1];
                    var target = GetPlayer(targetLogin);

                    TryPoke(poker, target, suggestedCar);
                }
                break;
        }
    }

    public void ProcessUpdateSkinEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "Skin":
                if (e.CustomEventData.Count > 0)
                {
                    var carName = e.CustomEventData[0];
                    var player = GetPlayer(e.UI);
                    var car = Netwrite<string>.For(player);

                    if (DisplayedCars.Contains(carName) && car.Get() == carName)
                    {
                        if (e.CustomEventData.Count > 1)
                        {
                            var skin = e.CustomEventData[1];
                            UpdateSkin(player, skin);
                        }
                    }
                }
                break;
            case "SessionTime":
                if (e.CustomEventData.Count > 0)
                {
                    var player = GetPlayer(e.UI);
                    if (player is not null)
                    {
                        var sessionTime = Netwrite<int>.For(player);
                        sessionTime.Set(TextLib.ToInteger(e.CustomEventData[0]));
                    }
                }
                break;
            case "TotalTime":
                if (e.CustomEventData.Count > 0)
                {
                    var player = GetPlayer(e.UI);
                    if (player is not null)
                    {
                        var totalTime = Netwrite<int>.For(player);
                        totalTime.Set(TextLib.ToInteger(e.CustomEventData[0]));
                    }
                }
                break;
        }
    }

    public void ProcessUpdateGravityEvent(CUIConfigEvent e)
    {
        switch (e.CustomEventType)
        {
            case "Gravity":
                if (e.CustomEventData.Count > 0 && IsSolo())
                {
                    var val = TextLib.ToInteger(e.CustomEventData[0]);
                    var player = GetPlayer(e.UI);

                    var gravity = Netwrite<int>.For(player);

                    if (Now - player.RaceStartTime <= 0 && val >= -9 && val <= 0)
                    {
                        gravity.Set(val);
                    }
                }
                break;
        }
    }
}
