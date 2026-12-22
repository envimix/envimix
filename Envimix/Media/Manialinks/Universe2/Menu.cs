using System.Collections.Immutable;

namespace Envimix.Media.Manialinks.Universe2;

/// <summary>
/// This code went through 5 stages of development from 2019-2025, the code is quite confusing, sorry.
/// </summary>
public class Menu : CTmMlScriptIngame, IContext
{
    public struct SSkin
    {
        public string Model;
        public string File;
		public string Icon;
	}

    public struct SEnvimaniaRecordsFilter
    {
        public string Car;
        public int Gravity;
        public int Laps;
        public string Type;
    }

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

    public struct SEnvimaniaRecord
    {
        public SUserInfo User;
        public int Time;
        public int Score;
        public int NbRespawns;
        public float Distance;
        public float Speed;
        public bool Verified;
        public bool Projected;
        public string GhostUrl;
        public string DrivenAt;
        public bool Removed;
    }

    public struct SEnvimaniaRecordsResponse
    {
        public SEnvimaniaRecordsFilter Filter;
        public string Zone;
        public ImmutableArray<SEnvimaniaRecord> Records;
        public ImmutableArray<SEnvimaniaRecord> Validation;
        public ImmutableArray<int> Skillpoints;
        public string TitlePackReleaseTimestamp;
    }

    public struct SGhostMetadata
    {
        public string FileName;
        public int Index;
        public string Nickname;
        public int Time;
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

    public struct SEnvimaniaRemoveRecordRequest
    {
        public string MapUid;
        public string Login;
        public string CarId;
        public int Gravity;
        public int Laps;
        public int Time;
    }

    public struct SSuperMedals
    {
        public int Duck;
        public int STM;
        // checkpoint times (finish included) per medal name, e.g. "Gold", "SuperBronze", "STM", "Duck"; any medal can be missing
        public Dictionary<string, IList<int>> Checkpoints;
    }

    [ManialinkControl] public required CMlFrame FrameInnerVehicles;
    [ManialinkControl] public required CMlFrame FrameOuterSkinList;
    [ManialinkControl] public required CMlFrame FrameSkinList;
    [ManialinkControl] public required CMlQuad QuadButtonSpectator;
    [ManialinkControl] public required CMlFrame FrameMenu;
    [ManialinkControl] public required CMlFrame FrameAdvancedSettings;
    [ManialinkControl] public required CMlFrame FrameSkins;
	[ManialinkControl] public required CMlFrame FrameButtonSpectator;
	[ManialinkControl] public required CMlQuad QuadButtonContinue;
	[ManialinkControl(IgnoreValidation = true)] public required CMlFrame FrameVehicles;
	[ManialinkControl] public required CMlFrame FrameVehicleList;
    //[ManialinkControl] public required CMlFrame FrameTimeLimit;
    [ManialinkControl] public required CMlFrame FrameTeamMessage;
    [ManialinkControl] public required CMlFrame FrameRedPlayerCount;
    [ManialinkControl] public required CMlFrame FrameBluePlayerCount;
    [ManialinkControl] public required CMlFrame FrameJoinTeam;
    [ManialinkControl] public required CMlFrame FrameJoinRed;
    [ManialinkControl] public required CMlFrame FrameJoinBlue;
    [ManialinkControl] public required CMlLabel LabelArrow;
    [ManialinkControl] public required CMlFrame FrameLabelMapName;
    [ManialinkControl] public required CMlFrame FrameLabelMapType;
    [ManialinkControl] public required CMlFrame FrameLabelCar;
    [ManialinkControl] public required CMlLabel LabelSkinCar;
    [ManialinkControl] public required CMlLabel LabelPbNickname;
    [ManialinkControl] public required CMlLabel LabelPbTime;
    [ManialinkControl] public required CMlLabel LabelServerName;
    [ManialinkControl] public required CMlLabel LabelMode;
    [ManialinkControl] public required CMlLabel LabelPlayerCount;
    [ManialinkControl] public required CMlLabel LabelSpectatorCount;
    //[ManialinkControl] public required CMlLabel LabelTimeLimit;
    [ManialinkControl] public required CMlFrame FramePlayers;
    [ManialinkControl] public required CMlQuad QuadSkinScrollbar;
    [ManialinkControl] public required CMlQuad QuadSkinScrollable;
    [ManialinkControl] public required CMlQuad QuadBackground;
    [ManialinkControl] public required CMlLabel LabelLock;
    [ManialinkControl] public required CMlFrame FrameArrow;
    [ManialinkControl] public required CMlFrame FrameGhostArrow;
    //[ManialinkControl] public required CMlQuad QuadEnvimix;
    //[ManialinkControl] public required CMlQuad QuadEnvimixLoading;
    [ManialinkControl] public required CMlLabel LabelRedPlayerCount;
    [ManialinkControl] public required CMlLabel LabelBluePlayerCount;
    [ManialinkControl] public required CMlFrame FrameTeamInfo;
    [ManialinkControl] public required CMlQuad QuadJoinBlueLock;
    [ManialinkControl] public required CMlQuad QuadJoinBlue;
    [ManialinkControl] public required CMlQuad QuadJoinRedLock;
    [ManialinkControl] public required CMlQuad QuadJoinRed;
    //[ManialinkControl] public required CMlFrame FrameLabelTeamMessage;
    //[ManialinkControl] public required CMlFrame FrameLabelTimeLimit;
    [ManialinkControl] public required CMlQuad QuadButtonSkin;
    [ManialinkControl] public required CMlQuad QuadButtonAdvanced;
    [ManialinkControl] public required CMlQuad QuadButtonModeHelp;
    [ManialinkControl] public required CMlQuad QuadButtonServerSettings;
    [ManialinkControl] public required CMlQuad QuadButtonManageServer;
    [ManialinkControl] public required CMlQuad QuadButtonExit;
    [ManialinkControl] public required CMlQuad QuadButtonExitBg;
    [ManialinkControl] public required CMlQuad QuadButtonAdvancedSettings;
    [ManialinkControl] public required CMlQuad QuadButtonSkinPlay;
    [ManialinkControl] public required CMlQuad QuadButtonSkinBack;
    [ManialinkControl] public required CMlQuad QuadButtonSettingsBack;
    [ManialinkControl] public required CMlFrame FrameQuicktip;
    [ManialinkControl] public required CMlLabel LabelMapAuthor;
    [ManialinkControl] public required CMlFrame FrameMultiplayer;
    [ManialinkControl] public required CMlFrame FrameSingleplayer;
    [ManialinkControl] public required CMlFrame FrameLeaderboard;
    [ManialinkControl] public required CMlLabel LabelLeaderboardUnavailable;
    [ManialinkControl] public required CMlFrame FrameButtonManageServer;
    [ManialinkControl] public required CMlFrame FrameButtonChooseSkin;
    [ManialinkControl] public required CMlFrame FrameButtonAdvancedOptions;
    [ManialinkControl] public required CMlFrame FrameGravity;
    [ManialinkControl] public required CMlQuad QuadGravityButton;
    [ManialinkControl] public required CMlQuad QuadGravityValue;
    [ManialinkControl] public required CMlLabel LabelGravityValue;
    [ManialinkControl] public required CMlFrame FrameGravitySlider;
    [ManialinkControl] public required CMlFrame FrameGravityForcedValue;
    [ManialinkControl] public required CMlFrame FrameOuterGhosts;
    [ManialinkControl] public required CMlFrame FrameGhosts;
    [ManialinkControl] public required CMlQuad QuadGhostSelectionPrev;
    [ManialinkControl] public required CMlQuad QuadGhostSelectionNext;
    [ManialinkControl] public required CMlLabel LabelGhostSelection;
    [ManialinkControl] public required CMlFrame FrameTooltip;
    [ManialinkControl] public required CMlQuad QuadLoading;
    [ManialinkControl] public required CMlLabel LabelLoadingResult;
    [ManialinkControl] public required CMlQuad QuadGhostRefresh;
    [ManialinkControl] public required CMlFrame FrameModeHelp;
    [ManialinkControl] public required CMlLabel LabelModeHelpName;
    [ManialinkControl] public required CMlLabel LabelModeHelpDescription;
    [ManialinkControl] public required CMlQuad QuadButtonModeHelpClose;
    [ManialinkControl] public required CMlLabel LabelValidator;
    [ManialinkControl] public required CMlQuad QuadStarButton;
    [ManialinkControl] public required CMlFrame FrameButtonScriptParameters;
    [ManialinkControl] public required CMlQuad QuadButtonEnableVoiceOnImpact;
    [ManialinkControl] public required CMlQuad QuadButtonEnableVoiceOnWaypoint;
    [ManialinkControl] public required CMlQuad QuadRecordsScrollbar;
    [ManialinkControl] public required CMlQuad QuadMedal;
    [ManialinkControl] public required CMlFrame FrameMedals;
    [ManialinkControl] public required CMlQuad QuadMedalList;
    [ManialinkControl] public required CMlFrame FrameOuterMedals;
    [ManialinkControl] public required CMlFrame FrameTheoreticalMedal;

    public int VehicleIndex;
    public int PreviousVehicleIndex;
    public string MenuKind;
    public string PreviousMenuKind;
    public string PreviousMapUid = " ";
    public string PreviousCar;
    public string PreviousMapAuthor;
    public bool IsMenuOpen;
    public int ShowMenuLittleLater = -1;
    public bool NavOnVehicle;
    public CMlQuad NavFirstControl;
    public CMlQuad NavFocusedControl;
    public bool PreviousEnableDefaultCar;
	public int UserShift;
    public float PreviousScrollOffset;
    public Vec2 PreviousSkinScrollOffset;
	public CUIConfig.EUISequence PreviousUISequence;
	public int MenuOpenTime = -1;
	public bool PrevUseForcedClans;
    public bool GravityOpen;
    public int PrevGravityValue = 1;
    public IList<CReplayInfo> LocalReplays;
    public CTaskResult_ReplayList? LocalReplaysTask;
    public IList<string> Zones;
    public int CurrentZoneIndex = 0;
    public int PrevLocalGhostMetadataUpdatedAt = -1;
    public required Dictionary<string, bool> SelectedGhosts;
    public IList<string> SelectedGhostsKeysBackup;
    public int PrevRatingsUpdatedAt;
    public bool PrevRatingEnabled;
    public int PrevValidationsUpdatedAt;
    public string MapNameInExplore = "";
    public bool PrevGhostToUpload;
    public string PrevClientCar;
    public Dictionary<CTaskResult_Ghost, string> DownloadGhostTasks;
    public Dictionary<CTaskResult, string> SaveReplayTasks;
    public IList<string> DownloadedReplayFiles;
    public float PrevGhostsScrollY;
    public bool HoldRecordsScrollbar;
    public float HoldRecordsScrollbarPos;
    public bool ScrollbarRecordsMouseOut;
    public bool HoldSkinsScrollbar;
    public float HoldSkinsScrollbarPos;
    public bool ScrollbarSkinsMouseOut;
    public CHttpRequest? RemoveRecordRequest;
    public int PrevGameTime;

    [Netwrite(NetFor.UI)] public string ClientCar { get; set; }
    [Netwrite(NetFor.UI)] public Dictionary<string, string> UserSkins { get; set; }
    [Netwrite(NetFor.UI)] public int ClientGravity { get; set; }
    [Netwrite(NetFor.UI)] public IList<string> LocalReplayFiles { get; set; }
    [Netread] public bool EnableDefaultCar { get; set; }
    [Netread] public bool OverrideEnableDefaultCar { get; set; }
    [Netread] public bool DisableDefaultCarOnMap { get; set; }
    [Netread] public string MapPlayerModelName { get; set; }
    [Netread] public int CutOffTimeLimit { get; set; }
    [Netread] public ImmutableArray<string> DisplayedCars { get; set; }
    [Netread] public Dictionary<string, string> ItemCars { get; set; }
    [Netread] public Dictionary<string, Dictionary<string, SSkin>> Skins { get; set; }
    [Netread] public string EnvimixWebAPI { get; set; }
    [Netread] public IList<SGhostMetadata> LocalGhostMetadata { get; }
    [Netread] public int LocalGhostMetadataUpdatedAt { get; }

    [Netread] public bool RatingEnabled { get; }
    //[Netread] public required Dictionary<string, SRating> Ratings { get; set; }
    //[Netread] public required int RatingsUpdatedAt { get; set; }
    [Netread] public string ModeHelp { get; set; }
    //[Netread] public required Dictionary<string, SEnvimaniaRecord> Validations { get; set; }
    //[Netread] public int ValidationsUpdatedAt { get; set; }

    [Netread] public bool GhostToUpload { get; set; }

    [Netread] public required Dictionary<string, SStar> Stars { get; set; }

    [Netread] public required Dictionary<string, int> Skillpoints { get; set; }
    [Netread] public required Dictionary<string, int> ActivityPoints { get; set; }

    [Local(LocalFor.LocalUser)] public string EnvimixTurboUserToken { get; set; } = "";

    public CHttpRequest? SuperMedalsRequest;
    public SSuperMedals SuperMedals;

    public bool MedalHovered;

    public Menu()
    {
        MouseOver += Menu_MouseOver;
        MouseOut += Menu_MouseOut;
        MouseClick += Menu_MouseClick;

        QuadButtonContinue.MouseOver += Focus2;
        QuadButtonSpectator.MouseOver += Focus2;
        QuadButtonSkin.MouseOver += Focus2;
        QuadButtonSkinPlay.MouseOver += Focus2;
        QuadButtonSkinBack.MouseOver += Focus2;
        QuadButtonAdvanced.MouseOver += Focus2;
        QuadButtonModeHelp.MouseOver += Focus3;
        QuadButtonServerSettings.MouseOver += Focus3;
        QuadButtonManageServer.MouseOver += Focus2;
        QuadButtonExit.MouseOver += Focus2;
        QuadButtonAdvancedSettings.MouseOver += Focus2;
        QuadButtonSettingsBack.MouseOver += Focus2;

        QuadButtonContinue.MouseClick += QUAD_BUTTON_CONTINUE;
        QuadButtonSpectator.MouseClick += QUAD_BUTTON_SPECTATOR;
        QuadButtonManageServer.MouseClick += QUAD_BUTTON_MANAGESERVER;
        QuadButtonExit.MouseClick += QUAD_BUTTON_EXIT;
        QuadButtonAdvanced.MouseClick += QUAD_BUTTON_ADVANCED;
        QuadButtonAdvancedSettings.MouseClick += QUAD_BUTTON_ADVANCEDSETTINGS;
        QuadButtonSkin.MouseClick += QUAD_BUTTON_SKIN;
        QuadButtonSkinPlay.MouseClick += QUAD_BUTTON_SKIN_PLAY;
        QuadButtonSkinBack.MouseClick += QUAD_BUTTON_SKIN_BACK;
        QuadButtonSettingsBack.MouseClick += QUAD_BUTTON_SETTINGS_BACK;
        QuadButtonModeHelp.MouseClick += ShowCustomModeHelp;

        MenuNavigation += Menu_MenuNavigation;

        QuadGravityButton.MouseClick += QuadGravityButton_MouseClick;
        QuadGravityButton.MouseOver += () =>
        {
            Focus3();
        };
        QuadGravityValue.MouseClick += QuadGravityValue_MouseClick;

        QuadGravityValue.MouseOver += () =>
        {
            AnimMgr.Add(QuadGravityValue, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        };

        QuadGravityValue.MouseOut += () =>
        {
            if (!ChangingGravity)
            {
                AnimMgr.Add(QuadGravityValue, "<quad opacity=\"0.85\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };

        QuadGhostSelectionPrev.MouseClick += () =>
        {
            if (CurrentZoneIndex > -1)
            {
                CurrentZoneIndex -= 1;
            }
            else
            {
                CurrentZoneIndex = Zones.Count - 1;
            }

            RequestAndUpdateRecords();
        };

        QuadGhostSelectionNext.MouseClick += () =>
        {
            if (CurrentZoneIndex < Zones.Count - 1)
            {
                CurrentZoneIndex += 1;
            }
            else
            {
                CurrentZoneIndex = -1;
            }

            RequestAndUpdateRecords();
        };

        LabelGhostSelection.MouseClick += RefreshRecords;
        QuadGhostRefresh.MouseClick += RefreshRecords;

        QuadButtonModeHelpClose.MouseClick += QuadButtonModeHelpClose_MouseClick;

        QuadButtonModeHelpClose.MouseOver += () =>
        {
            Focus2();
        };

        QuadStarButton.MouseOver += () =>
        {
            AnimMgr.Add(QuadStarButton, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            Focus2();
        };

        QuadStarButton.MouseOut += () =>
        {
            AnimMgr.Add(QuadStarButton, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            Focus2();
        };

        QuadButtonEnableVoiceOnImpact.MouseClick += () =>
        {
            var persistent_EnvimixVoiceOnImpact = Persistent<float>.For(LocalUser);
            var parent = QuadButtonEnableVoiceOnImpact.Parent;
            if (persistent_EnvimixVoiceOnImpact.Get() < 0.01f)
            {
                persistent_EnvimixVoiceOnImpact.Set(0.1f);
                (parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on impact";
            }
            else
            {
                persistent_EnvimixVoiceOnImpact.Set(0f);
                (parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on impact";
            }
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
        };

        QuadButtonEnableVoiceOnImpact.MouseOver += () =>
        {
            Focus3();
        };

        QuadButtonEnableVoiceOnWaypoint.MouseClick += () =>
        {
            var persistent_EnvimixVoiceOnWaypoint = Persistent<float>.For(LocalUser);
            var parent = QuadButtonEnableVoiceOnWaypoint.Parent;
            if (persistent_EnvimixVoiceOnWaypoint.Get() < 0.01f)
            {
                persistent_EnvimixVoiceOnWaypoint.Set(0.15f);
                (parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on waypoint";
            }
            else
            {
                persistent_EnvimixVoiceOnWaypoint.Set(0f);
                (parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on waypoint";
            }
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
        };

        QuadButtonEnableVoiceOnWaypoint.MouseOver += () =>
        {
            Focus3();
        };

        QuadRecordsScrollbar.MouseClick += () =>
        {
            HoldRecordsScrollbar = true;
            HoldRecordsScrollbarPos = MouseY - (float)QuadRecordsScrollbar.RelativePosition_V3.Y;
        };

        QuadRecordsScrollbar.MouseOver += () =>
        {
            AnimMgr.Add(QuadRecordsScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        };

        QuadRecordsScrollbar.MouseOut += () =>
        {
            if (HoldRecordsScrollbar)
            {
                ScrollbarRecordsMouseOut = true;
            }
            else
            {
                AnimMgr.Add(QuadRecordsScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };

        QuadSkinScrollbar.MouseClick += () =>
        {
            HoldSkinsScrollbar = true;
            HoldSkinsScrollbarPos = MouseY - (float)QuadSkinScrollbar.RelativePosition_V3.Y;
        };

        QuadSkinScrollbar.MouseOver += () =>
        {
            AnimMgr.Add(QuadSkinScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        };

        QuadSkinScrollbar.MouseOut += () =>
        {
            if (HoldSkinsScrollbar)
            {
                ScrollbarSkinsMouseOut = true;
            }
            else
            {
                AnimMgr.Add(QuadSkinScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };

        LabelPbTime.MouseOver += () =>
        {
            if (Map.MapInfo.TMObjective_BronzeTime > 0 && (GetPlayer().Score is null || GetPlayer().Score.BestRace is null || GetPlayer().Score.BestRace.Time < 0 || GetPlayer().Score.BestRace.Time > Map.MapInfo.TMObjective_BronzeTime))
            {
                AnimMgr.Add(FrameOuterMedals, "<frame pos=\"0 0\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };

        LabelPbTime.MouseOut += () =>
        {
            AnimMgr.Add(FrameOuterMedals, "<frame pos=\"-26.5 0\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
        };

        QuadMedal.MouseOver += () =>
        {
            OpenMedals();
        };

        QuadMedal.MouseOut += () =>
        {
            CloseMedals();
        };
    }

    private void OpenMedals()
    {
        if (Map.MapInfo.TMObjective_BronzeTime > 0)
        {
            AnimMgr.Add(FrameOuterMedals, "<frame pos=\"0 0\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        MedalHovered = true;
    }

    private void CloseMedals()
    {
        AnimMgr.Add(FrameOuterMedals, "<frame pos=\"-26.5 0\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
        MedalHovered = false;
    }

    private void QuadButtonModeHelpClose_MouseClick()
    {
        AnimMgr.Add(FrameModeHelp, "<frame pos=\"0 -130\" hidden=\"1\"/>", 800, CAnimManager.EAnimManagerEasing.QuadOut);
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

    CTmMlPlayer GetPlayer()
    {
        if (GUIPlayer is not null) return GUIPlayer;
        return InputPlayer;
    }

    static string TimeToTextWithMilli(int time)
    {
        var formatted = $"{TextLib.TimeToText(time, true)}{MathLib.Abs(time % 10)}";
        if (TextLib.Length(TextLib.Split(".", formatted)[1]) > 3)
            return TextLib.SubString(formatted, 0, TextLib.Length(formatted) - 1);
        return formatted;
    }

    string GetCar()
    {
        var car = Netread<string>.For(GetPlayer());
        return car.Get();
    }

    bool IsSolo()
    {
        return CurrentServerLogin is "";
    }

    bool IsExplore()
    {
        return CurrentServerModeName is "";
    }

    string ConstructRatingFilterKey(string car)
    {
        var gravity = Netread<int>.For(GetPlayer());

        return $"{car}_{gravity.Get()}_Time";
    }

    private void CloseGravityMenu()
    {
        GravityOpen = false;
        AnimMgr.Add(FrameGravity, "<frame pos=\"5 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    private void QuadGravityButton_MouseClick()
    {
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);

        if (GravityOpen)
        {
            CloseGravityMenu();
        }
        else
        {
            GravityOpen = true;
            AnimMgr.Add(FrameGravity, "<frame pos=\"49.5 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    public bool ChangingGravity = false;
    public float ChangingGravityX;

    private void QuadGravityValue_MouseClick()
    {
        ChangingGravity = true;
        ChangingGravityX = MouseX - (float)FrameGravitySlider.RelativePosition_V3.X;
    }

    private int GetLaps()
    {
        if (!MapIsLapRace)
        {
            return 1;
        }

        if (IndependantLaps)
        {
            return 0;
        }

        if (NbLaps == -1)
        {
            return Map.TMObjective_NbLaps;
        }

        return NbLaps;
    }

    string ConstructValidationFilterKey(string car)
    {
        var gravity = Netread<int>.For(GetPlayer());

        return $"{car}_{gravity.Get()}_{GetLaps()}";
    }

    bool IsDefaultCar(string car)
    {
        if (ItemCars.ContainsKey(car))
        {
            return ItemCars[car] == MapPlayerModelName;
        }

        return car == MapPlayerModelName;
    }

    // Same as in the mode
    private bool IsDefaultCarEnabled()
    {
        return OverrideEnableDefaultCar || (EnableDefaultCar && !DisableDefaultCarOnMap);
    }

    private void UpdateVehicles()
    {
        for (var i = 0; i < FrameInnerVehicles.Controls.Count; i++)
        {
            var frame = (FrameInnerVehicles.Controls[i] as CMlFrame)!;
            var quadVehicle = (frame.GetFirstChild("QuadVehicle") as CMlQuad)!;
            var labelDefault = (frame.GetFirstChild("LabelDefault") as CMlLabel)!;
            var labelVehicle = (frame.GetFirstChild("LabelVehicle") as CMlLabel)!;
            var quadVehicleIcon = (frame.GetFirstChild("QuadVehicleIcon") as CMlQuad)!;

            if ((DisplayedCars.Contains(GetCar()) || GetCar() == "") && i == VehicleIndex)
            {
                quadVehicle.StyleSelected = true;
            }
            else
            {
                quadVehicle.StyleSelected = false;
            }

            if (DisplayedCars.Length <= i)
            {
                continue;
            }

            if (ItemCars[DisplayedCars[i]] != MapPlayerModelName)
            {
                labelVehicle.Opacity = 1;
                quadVehicleIcon.Opacity = 1;
                labelDefault.Hide();
                continue;
            }

            if (IsDefaultCarEnabled())
            {
                labelVehicle.Opacity = 1;
                labelDefault.Opacity = 1;
                quadVehicleIcon.Opacity = 1;
            }
            else
            {
                labelVehicle.Opacity = 0.5f;
                labelDefault.Opacity = 0.5f;
                quadVehicleIcon.Opacity = 0.5f;
            }

            labelDefault.Show();
        }
    }

    private bool IsTM2CarOnStadium(string carName)
    {
        return Map.MapInfo.CollectionName == "Stadium" && (carName == "CanyonCar" || carName == "LagoonCar" || carName == "ValleyCar");
    }

    private bool HasDisplayedCar()
    {
        return VehicleIndex >= 0 && VehicleIndex < DisplayedCars.Length;
    }

    private void UpdateSkins()
    {
        if (!HasDisplayedCar())
        {
            return;
        }

        var carName = DisplayedCars[VehicleIndex];

        LabelSkinCar.Value = carName;

        ImmutableArray<string> sortedNames = new();

        if (Skins.ContainsKey(carName))
        {
            foreach (var (name, skin) in Skins[carName])
            {
                sortedNames.Add(name);
            }

            sortedNames = sortedNames.Sort();
        }

        var offset = MathLib.NearestInteger((float)FrameSkinList.Parent.ScrollOffset.Y / 15f);

        for (var i = 0; i < FrameSkinList.Controls.Count; i++)
        {
            var frame = (FrameSkinList.Controls[i] as CMlFrame)!;
            var quadSkin = (frame.GetFirstChild("QuadSkin") as CMlQuad)!;
            var quadIcon = (frame.GetFirstChild("QuadIcon") as CMlQuad)!;
            var labelName = (frame.GetFirstChild("LabelName") as CMlLabel)!;

            if (i + offset == 0)
            {
                labelName.Value = "Default";
                quadIcon.ChangeImageUrl("");

                if (UserSkins.ContainsKey(carName))
                {
                    if (UserSkins[carName] == "")
                    {
                        quadSkin.StyleSelected = true;
                    }
                    else
                    {
                        quadSkin.StyleSelected = false;
                    }
                }
                else
                {
                    quadSkin.StyleSelected = true;
                }

                frame.Show();

                continue;
            }

            if (!Skins.ContainsKey(carName) || Skins[carName].Count <= i + offset - 1)
            {
                frame.Hide();
                continue;
            }

            var name = sortedNames[i + offset - 1];
            var skin = Skins[carName][name];

            labelName.Value = name;
            quadIcon.ChangeImageUrl("file://Media/" + skin.Icon);

            if (UserSkins.ContainsKey(carName))
            {
                if (UserSkins[carName] == name)
                {
                    quadSkin.StyleSelected = true;
                }
                else
                {
                    quadSkin.StyleSelected = false;
                }
            }
            else
            {
                quadSkin.StyleSelected = true;
            }

            frame.Show();
        }
    }

    private void ResumeMenu()
    {
        if (IsExplore())
        {
            SendCustomEvent("MenuOpen", new[] { "False" });
        }
        else
        {
            CloseInGameMenu(CMlScriptIngame.EInGameMenuResult.Resume);
        }
    }

    private void QUAD_BUTTON_SKIN_PLAY()
    {
        if (!HasDisplayedCar())
        {
            return;
        }

        AnimMgr.Add(FrameMenu, "<frame pos=\"-110 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameSkins, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        MenuKind = "";

        SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "True" });
        ResumeMenu();
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

    private void Menu_MouseClick(CMlControl control, string controlId)
    {
        switch (controlId)
        {
            case "QuadVehicle":
                PreviousVehicleIndex = VehicleIndex;
                var index = TextLib.ToInteger(control.Parent.DataAttributeGet("id"));
                FrameVehicles.Scroll(new Vec2(0f, (index - PreviousVehicleIndex) * 1f));

                Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);

                if (PreviousVehicleIndex - index == 0)
                {
                    if (index < DisplayedCars.Length)
                    {
                        if (IsSpectator)
                        {
                            // suggest the player to play that car or something lol
                        }
                        else
                        {
                            if (InputPlayer.RaceStartTime - GameTime < 0)
                            {
                                SendCustomEvent("Car", new[] { DisplayedCars[index], "True" });
                            }
                            else
                            {
                                SendCustomEvent("Car", new[] { DisplayedCars[index], "False" });
                                SendCustomEvent("MusicSwitch", new[] { "" });
                            }
                        }

                        if (MenuKind == "Skin")
                        {
                            AnimMgr.Flush(FrameMenu);
                            AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            AnimMgr.Add(FrameSkins, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            MenuKind = "";
                        }
                        else if (MenuKind == "Settings")
                        {
                            AnimMgr.Flush(FrameMenu);
                            AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            MenuKind = "";
                        }
                        ResumeMenu();
                    }
                }
                else
                {
                    if (!FrameQuicktip.Visible)
                    {
                        foreach (var quicktipControl in FrameQuicktip.Controls)
                        {
                            if (quicktipControl is CMlQuad quad)
                            {
                                quad.Opacity = 0;
                            }

                            if (quicktipControl is CMlLabel label)
                            {
                                label.Opacity = 0;
                            }
                            AnimMgr.Flush(quicktipControl);
                            AnimMgr.Add(quicktipControl, "<control opacity=\"1\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
                        }
                    }

                    AnimMgr.Flush(FrameQuicktip);
                    FrameQuicktip.Show();
                    AnimMgr.Add(FrameQuicktip, "<frame hidden=\"1\"/>", Now + 2000, 300, CAnimManager.EAnimManagerEasing.QuadOut);
                }

                UpdateVehicles();
                UpdateSkins();
                break;
            case "QuadSkin":
                var SOffset = MathLib.NearestInteger((float)FrameSkinList.Parent.ScrollOffset.Y / 15f);
                var Index = control.Parent.Parent.Controls.IndexOf(control.Parent) + SOffset - 1;
                var CName = DisplayedCars[VehicleIndex];
                var PreviousSkin = "";
                if (UserSkins.ContainsKey(CName))
                {
                    PreviousSkin = UserSkins[CName];
                }
                var SkinSelectionValid = false;

                Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);

                if (Index == -1)
                {
                    var userSkins = UserSkins;
                    userSkins[CName] = "";
                    UserSkins = userSkins;

                    SkinSelectionValid = true;

                    if (IsTM2CarOnStadium(CName))
                    {
                        var persistent_EnvimixStadiumSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
                        persistent_EnvimixStadiumSkins.Get()[CName] = "";
                    }
                    else
                    {
                        var persistent_EnvimixSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
                        persistent_EnvimixSkins.Get()[CName] = "";
                    }
                }
                else
                {
                    ImmutableArray<string> SNames = new();

                    if (Skins.ContainsKey(CName))
                    {
                        foreach (var (name, skin) in Skins[CName])
                        {
                            SNames.Add(name);
                        }

                        SNames = SNames.Sort();
                    }

                    if (Index < SNames.Length)
                    {
                        var userSkins = UserSkins;
                        userSkins[CName] = SNames[Index];
                        UserSkins = userSkins;

                        SkinSelectionValid = true;

                        if (IsTM2CarOnStadium(CName))
                        {
                            var persistent_EnvimixStadiumSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
                            persistent_EnvimixStadiumSkins.Get()[CName] = SNames[Index];
                        }
                        else
                        {
                            var persistent_EnvimixSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
                            persistent_EnvimixSkins.Get()[CName] = SNames[Index];
                        }
                    }
                }
                UpdateSkins();
                SendCustomEvent("Skin", new[] { CName, UserSkins[CName] });

                // Clicking the already-selected skin again plays with it, like the Play button
                if (SkinSelectionValid && UserSkins[CName] == PreviousSkin)
                {
                    QUAD_BUTTON_SKIN_PLAY();
                }
                break;
            case "QuadGhost":
                var file = control.Parent.DataAttributeGet("file");
                var gindex = control.Parent.DataAttributeGet("gindex");
                var url = control.Parent.DataAttributeGet("url");

                if (file != "" || url != "")
                {
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);

                    (control as CMlQuad)!.StyleSelected = false;

                    if (url is not "")
                    {
                        if (SelectedGhosts.ContainsKey(url))
                        {
                            SelectedGhosts.Remove(url);
                            SendCustomEvent("RemoveOnlineGhost", new[] { url });
                        }
                        else
                        {
                            SelectedGhosts[url] = true;
                            SendCustomEvent("AddOnlineGhost", new[] { url, control.Parent.DataAttributeGet("avatar"), control.Parent.DataAttributeGet("car") });
                        }

                        (control as CMlQuad)!.StyleSelected = SelectedGhosts.ContainsKey(url);
                    }
                    else
                    {
                        if (SelectedGhosts.ContainsKey(file))
                        {
                            SelectedGhosts.Remove(file);
                            SendCustomEvent("RemoveGhost", new[] { file, gindex });
                        }
                        else
                        {
                            SelectedGhosts[file] = true;
                            SendCustomEvent("AddGhost", new[] { file, gindex, control.Parent.DataAttributeGet("car") });
                        }

                        (control as CMlQuad)!.StyleSelected = SelectedGhosts.ContainsKey(file);
                    }
                }
                break;
            case "QuadSaveGhost":
                var ghostUrl = control.Parent.DataAttributeGet("url");
                if (ghostUrl != "")
                {
                    control.Hide();
                    control.Parent.GetFirstChild("QuadSaveGhostOff").Show();
                    var ghostFile = control.Parent.DataAttributeGet("downloadfile");
                    Log($"Saving ghost locally... {ghostFile}");
                    DownloadGhostTasks[DataFileMgr.Ghost_Download(ghostFile, ghostUrl)] = ghostFile;
                }
                break;
            case "QuadRemoveGhost":
                var car = Netread<string>.For(GetPlayer());
                var gravity = Netread<int>.For(GetPlayer());
                var laps = GetLaps();
                var login = control.Parent.DataAttributeGet("login");
                var time = TextLib.ToInteger(control.Parent.DataAttributeGet("time"));
                var removed = control.Parent.DataAttributeGet("removed") == "True";

                SEnvimaniaRemoveRecordRequest removeRequest = new()
                {
                    MapUid = Map.MapInfo.MapUid,
                    Login = login,
                    CarId = car.Get(),
                    Gravity = gravity.Get(),
                    Laps = laps,
                    Time = time
                };

                if (removed)
                {
                    Log($"Reverting record by {login} with time {time} on car {car.Get()}...");
                    RemoveRecordRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/record/revert", removeRequest.ToJson(), $"Authorization: Bearer {EnvimixTurboUserToken}\nContent-Type: application/json");
                }
                else
                {
                    Log($"Removing record by {login} with time {time} on car {car.Get()}...");
                    RemoveRecordRequest = Http.CreatePost($"{EnvimixWebAPI}/envimania/record/remove", removeRequest.ToJson(), $"Authorization: Bearer {EnvimixTurboUserToken}\nContent-Type: application/json");
                }

                break;
        }

        if (control == QuadJoinRed)
        {
            JoinTeam1();
            SendCustomEvent("JoinTeam", new[] { "1" });
            control.Parent.Parent.RelativeScale = 1.05f;
            AnimMgr.Add(control.Parent.Parent, "<frame scale=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        else if (control == QuadJoinBlue)
        {
            JoinTeam2();
            SendCustomEvent("JoinTeam", new[] { "2" });
            control.Parent.Parent.RelativeScale = 1.05f;
            AnimMgr.Add(control.Parent.Parent, "<frame scale=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    // Follows the mouse, but keeps the whole tooltip on the screen
    private void PlaceTooltip()
    {
        var quadTooltip = (FrameTooltip.GetFirstChild("QuadTooltip") as CMlQuad)!;
        FrameTooltip.RelativePosition_V3 = new Vec2(MathLib.Min(MouseX, 160f - (float)quadTooltip.Size.X), MathLib.Max(MouseY, (float)quadTooltip.Size.Y - 90f));
    }

    private void UpdateTooltip(string text)
    {
        var labelText = (FrameTooltip.GetFirstChild("LabelText") as CMlLabel)!;
        var quadTooltip = (FrameTooltip.GetFirstChild("QuadTooltip") as CMlQuad)!;

        labelText.Size.X = labelText.ComputeWidth(text);
        quadTooltip.Size.X = labelText.ComputeWidth(text) + 4;
        labelText.SetText(text);

        FrameTooltip.Show();
        PlaceTooltip();
    }

    private void Focus2()
    {
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 2, 1);
    }

    private void Focus3()
    {
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 3, 1);
    }

    // The validator label shows when the validation was driven and the validator's login in a tooltip when hovered
    private void SetValidator(string nickname, string drivenAt, string login)
    {
        LabelValidator.Value = nickname;
        LabelValidator.DataAttributeSet("DrivenAt", drivenAt);
        LabelValidator.DataAttributeSet("Login", login);
        // Sizes the label to its text (up to its width in the manialink), so that only the visible nickname is hoverable
        LabelValidator.Size.X = MathLib.Min(LabelValidator.ComputeWidth(nickname), 35f);
    }

    private void Menu_MouseOver(CMlControl control, string controlId)
    {
        if (controlId == "QuadSkin")
        {
            Focus3();
            return;
        }

        if (controlId == "LabelValidator")
        {
            var drivenAt = control.DataAttributeGet("DrivenAt");
            if (drivenAt != "")
            {
                UpdateTooltip($"Validated on {TimeLib.FormatDate(drivenAt, TimeLib.EDateFormats.Full)} (login: {control.DataAttributeGet("Login")})");
            }
            return;
        }

        if (controlId == "QuadGhost")
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
            var file = control.Parent.DataAttributeGet("file");

            if (file is "")
            {
                FrameTooltip.Hide();
                return;
            }

            IList<string> folders = TextLib.Split("\\", file);
            var name = folders[folders.Count - 1];

            var car = Netread<string>.For(GetPlayer());
            name = TextLib.Replace(name, car.Get(), $"$ff0{car.Get()}$z");

            UpdateTooltip(name);
            return;
        }

        if (control.DataAttributeGet("nav") != "True")
        {
            return;
        }

        NavFocusedControl.StyleSelected = false;

        if (control is CMlQuad quad)
        {
            NavFocusedControl = quad;
        }
    }

    private void Menu_MouseOut(CMlControl control, string controlId)
    {
        FrameTooltip.Hide();
    }

	private void SetSlidingText(CMlFrame frame, string value)
	{
		var l1 = (frame.Controls[0] as CMlLabel)!;
		l1.Value = value;
		l1.Size.X = l1.ComputeWidth(value);

		var l2 = (frame.Controls[1] as CMlLabel)!;
		l2.Value = value;
		l2.Size.X = l2.ComputeWidth(value);
	}

	private void MoveSlidingText(CMlFrame frame, int distance, float speed) {
		var l1 = (frame.Controls[0] as CMlLabel)!;
		var l2 = (frame.Controls[1] as CMlLabel)!;

        if (frame.ClipWindowSize.X >= l1.Size.X)
        {
            l2.Hide();
            l1.RelativePosition_V3.X = 0;
			return;
        }

        l1.RelativePosition_V3.X -= Period * speed;
        l2.RelativePosition_V3.X -= Period * speed;
        l2.Show();

        if (speed > 0)
        {
			if (l1.RelativePosition_V3.X + l1.Size.X < 0 || l1.RelativePosition_V3.X + l1.Size.X > l2.RelativePosition_V3.X)
			{
				l1.RelativePosition_V3.X = l2.RelativePosition_V3.X + l2.Size.X + distance;
			}
			if (l2.RelativePosition_V3.X + l2.Size.X < 0 || l1.RelativePosition_V3.X + l1.Size.X < l2.RelativePosition_V3.X)
			{
				l2.RelativePosition_V3.X = l1.RelativePosition_V3.X + l1.Size.X + distance;
			}
        }
        else if (speed < 0)
        {
			if (l1.RelativePosition_V3.X - l1.Size.X > 0 || l1.RelativePosition_V3.X - l1.Size.X < l2.RelativePosition_V3.X)
			{
				l1.RelativePosition_V3.X = l2.RelativePosition_V3.X - l2.Size.X - distance;
			}
			if (l2.RelativePosition_V3.X - l2.Size.X > 0 || l1.RelativePosition_V3.X - l1.Size.X > l2.RelativePosition_V3.X)
			{
				l2.RelativePosition_V3.X = l1.RelativePosition_V3.X - l1.Size.X - distance;
			}
        }
    }

	private void QUAD_BUTTON_CONTINUE()
    {
        ResumeMenu();
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private void QUAD_BUTTON_SPECTATOR()
	{
		var parent = QuadButtonSpectator.Parent;

		if (parent.DataAttributeGet("checked") == "True")
		{
			RequestSpectatorClient(false);
			parent.DataAttributeSet("startanimate", "-1");
			(parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tSpectator";
			parent.DataAttributeSet("checked", "False");
		}
		else
		{
			RequestSpectatorClient(true);
			parent.DataAttributeSet("startanimate", Now.ToString());
			(parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tSpectator";
			parent.DataAttributeSet("checked", "True");
		}

		Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
	}

    private void QUAD_BUTTON_MANAGESERVER()
	{
        CloseInGameMenu(CTmMlScriptIngame.EInGameMenuResult.ServerSettings);
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private void QUAD_BUTTON_EXIT()
	{
        if (IsExplore())
        {
            ShowInGameMenu();
        }
        else if (GhostToUpload)
        {
            // leaving the map while the record ghost is still uploading would cancel the upload
            return;
        }
        else
        {
            CloseInGameMenu(CTmMlScriptIngame.EInGameMenuResult.Quit);
        }
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private void QUAD_BUTTON_ADVANCED()
	{
        AnimMgr.Add(FrameMenu, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        MenuKind = "Settings";
        CloseGravityMenu();
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

    private void QUAD_BUTTON_ADVANCEDSETTINGS()
	{
        CloseInGameMenu(CTmMlScriptIngame.EInGameMenuResult.AdvancedMenu);
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private void QUAD_BUTTON_SKIN()
	{
		UpdateSkins();
        AnimMgr.Add(FrameMenu, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameSkins, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        MenuKind = "Skin";
        CloseGravityMenu();
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private void QUAD_BUTTON_SKIN_BACK()
	{
        AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameSkins, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        MenuKind = "";
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

    private void QUAD_BUTTON_SETTINGS_BACK()
	{
        AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        MenuKind = "";
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
    }

	private bool HaveSelectedGhostsChanged()
    {
        var changed = SelectedGhosts.Count != SelectedGhostsKeysBackup.Count;

        if (changed)
        {
            return changed;
        }

        foreach (var key in SelectedGhostsKeysBackup)
        {
            if (!SelectedGhosts.ContainsKey(key))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsCarLocked()
	{
		return (GetPlayer().RaceStartTime > 0 && GameTime - GetPlayer().RaceStartTime >= 0)
			|| UI.UISequence == CUIConfig.EUISequence.Intro || IsSpectator;
		//return (InputPlayer.RaceStartTime > 0 && GameTime - InputPlayer.RaceStartTime >= 0)
		//	|| (Net_CutOffTimeLimit == -1 && InputPlayer.RaceStartTime == 0);  - issues with disabled default car and no time limit
	}

    private void ShowCustomModeHelp()
    {
        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);

        AnimMgr.Add(FrameModeHelp, "<frame pos=\"0 0\" hidden=\"0\"/>", 800, CAnimManager.EAnimManagerEasing.QuadOut);
        NavFocusedControl = QuadButtonModeHelpClose;
    }

    private void Menu_MenuNavigation(CMlScriptEvent.EMenuNavAction action)
    {
        switch (action)
        {
            case CMlScriptEvent.EMenuNavAction.Cancel:
                if (UI.UISequence == CUIConfig.EUISequence.Intro)
                {
                    if (ShowMenuLittleLater == -1)
                        ResumeMenu();
                    ShowMenuLittleLater = Now;
                }
                else if (MenuKind == "Skin")
                {
                    AnimMgr.Flush(FrameMenu);
                    AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    AnimMgr.Add(FrameSkins, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    MenuKind = "";
                }
                else if (MenuKind == "Settings")
                {
                    AnimMgr.Flush(FrameMenu);
                    AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    MenuKind = "";
                }
                else
                    ResumeMenu();
                break;
            case CMlScriptEvent.EMenuNavAction.Select:
                if (NavOnVehicle)
                {
                    if (HasDisplayedCar())
                    {
                        if (IsSpectator)
                        {
                            // suggest the player to play that car or something lol
                        }
                        else
                        {
                            if (InputPlayer.RaceStartTime - GameTime < 0)
                            {
                                SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "True" });
                            }
                            else
                            {
                                SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "False" });
                            }
                        }

                        if (MenuKind == "Skin")
                        {
                            AnimMgr.Flush(FrameMenu);
                            AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            AnimMgr.Add(FrameSkins, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            MenuKind = "";
                        }
                        else if (MenuKind == "Settings")
                        {
                            AnimMgr.Flush(FrameMenu);
                            AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\" hidden=\"0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"-110 0\" hidden=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                            MenuKind = "";
                        }

                        ResumeMenu();
                    }
                }
                else
                {
                    if (NavFocusedControl == QuadButtonContinue)
                    {
                        QUAD_BUTTON_CONTINUE();
                    }
                    else if (NavFocusedControl == QuadButtonExit)
                    {
                        QUAD_BUTTON_EXIT();
                    }
                    else if (NavFocusedControl == QuadButtonManageServer)
                    {
                        QUAD_BUTTON_MANAGESERVER();
                    }
                    else if (NavFocusedControl == QuadButtonModeHelp)
                    {
                        NavFocusedControl.StyleSelected = false;
                        ShowCustomModeHelp();
                        NavFocusedControl.StyleSelected = true;
                    }
                    else if (NavFocusedControl == QuadButtonServerSettings)
                    {

                    }
                    else if (NavFocusedControl == QuadButtonAdvanced)
                    {
                        QUAD_BUTTON_ADVANCED();
                    }
                    else if (NavFocusedControl == QuadButtonSkin)
                    {
                        QUAD_BUTTON_SKIN();
                    }
                    else if (NavFocusedControl == QuadButtonSpectator)
                    {
                        QUAD_BUTTON_SPECTATOR();
                    }
                    else if (NavFocusedControl == QuadButtonModeHelpClose)
                    {
                        QuadButtonModeHelpClose_MouseClick();
                    }
                }
                break;
            case CMlScriptEvent.EMenuNavAction.Up:
                if (NavOnVehicle)
                {
                    FrameVehicles.Scroll(new Vec2(0, -1f));
                }
                else
                {
                    if (NavFocusedControl.StyleSelected)
                    {
                        NavFocusedControl.StyleSelected = false;

                        if (NavFocusedControl == QuadButtonContinue)
                        {
                            OpenMedals();
                            NavFocusedControl = QuadMedal;
                        }
                        else if (NavFocusedControl == QuadButtonExit)
                        {
                            if (IsSolo())
                            {
                                NavFocusedControl = QuadButtonAdvanced;
                            }
                            else
                            {
                                NavFocusedControl = QuadButtonServerSettings;
                            }
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonManageServer)
                        {
                            NavFocusedControl = QuadButtonAdvanced;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonModeHelp)
                        {
                            NavFocusedControl = QuadButtonManageServer;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonServerSettings)
                        {
                            NavFocusedControl = QuadButtonModeHelp;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonAdvanced)
                        {
                            NavFocusedControl = QuadButtonSkin;
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonSkin)
                        {
                            if (IsSolo())
                            {
                                NavFocusedControl = QuadButtonContinue;
                            }
                            else
                            {
                                NavFocusedControl = QuadButtonSpectator;
                            }

                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonSpectator)
                        {
                            NavFocusedControl = QuadButtonContinue;
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadMedal)
                        {
                            CloseMedals();
                            NavFocusedControl = QuadButtonExit;
                            Focus2();
                        }
                    }

                    NavFocusedControl.StyleSelected = true;
                }
                break;
            case CMlScriptEvent.EMenuNavAction.Down:
                if (NavOnVehicle)
                {
                    FrameVehicles.Scroll(new Vec2(0, 1));
                }
                else
                {
                    if (NavFocusedControl.StyleSelected)
                    {
                        NavFocusedControl.StyleSelected = false;

                        if (NavFocusedControl == QuadButtonContinue)
                        {
                            if (IsSolo())
                            {
                                NavFocusedControl = QuadButtonSkin;
                            }
                            else
                            {
                                NavFocusedControl = QuadButtonSpectator;
                            }
                            
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonExit)
                        {
                            OpenMedals();
                            NavFocusedControl = QuadMedal;
                        }
                        else if (NavFocusedControl == QuadButtonManageServer)
                        {
                            NavFocusedControl = QuadButtonModeHelp;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonModeHelp)
                        {
                            NavFocusedControl = QuadButtonServerSettings;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonServerSettings)
                        {
                            NavFocusedControl = QuadButtonExit;
                            Focus3();
                        }
                        else if (NavFocusedControl == QuadButtonAdvanced)
                        {
                            if (IsSolo())
                            {
                                NavFocusedControl = QuadButtonExit;
                            }
                            else
                            {
                                NavFocusedControl = QuadButtonManageServer;
                            }
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonSkin)
                        {
                            NavFocusedControl = QuadButtonAdvanced;
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadButtonSpectator)
                        {
                            NavFocusedControl = QuadButtonSkin;
                            Focus2();
                        }
                        else if (NavFocusedControl == QuadMedal)
                        {
                            NavFocusedControl = QuadButtonContinue;
                            CloseMedals();
                            Focus2();
                        }
                    }

                    NavFocusedControl.StyleSelected = true;
                }
                break;
            case CMlScriptEvent.EMenuNavAction.Left:
                NavFocusedControl.StyleSelected = false;
                NavOnVehicle = !NavOnVehicle;
                if (!NavOnVehicle)
                {
                    NavFirstControl.StyleSelected = true;
                    NavFocusedControl = NavFirstControl;
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 2, 1);
                }
                break;
            case CMlScriptEvent.EMenuNavAction.Right:
                NavFocusedControl.StyleSelected = false;
                NavOnVehicle = !NavOnVehicle;
                if (!NavOnVehicle)
                {
                    NavFirstControl.StyleSelected = true;
                    NavFocusedControl = NavFirstControl;
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 2, 1);
                }
                break;
        }
    }

    private string GetCarFromFileName(string fileName)
    {
        foreach (var displayedCar in DisplayedCars)
        {
            if (TextLib.Find(displayedCar, fileName, false, false))
            {
                return displayedCar;
            }
        }

        return "";
    }

    private void UpdateLocalGhosts()
    {
        QuadLoading.Hide();

        ImmutableArray<SGhostMetadata> filteredLocalGhosts = new();
        var car = Netread<string>.For(GetPlayer());
        foreach (var metadata in LocalGhostMetadata)
        {
            var carNameInFileName = GetCarFromFileName(metadata.FileName);

            if (carNameInFileName == "" || carNameInFileName == car.Get())
            {
                filteredLocalGhosts.Add(metadata);
            }
        }

        if (filteredLocalGhosts.Length == 0)
        {
            LabelLoadingResult.SetText("No ghosts found");
        }
        else
        {
            LabelLoadingResult.SetText("");
        }

        if (filteredLocalGhosts.Length > 10)
        {
            QuadRecordsScrollbar.Show();
            QuadRecordsScrollbar.Size.Y = 10f / filteredLocalGhosts.Length * 55.25f;
        }
        else
        {
            QuadRecordsScrollbar.Hide();
        }

        FrameOuterGhosts.ScrollMax.Y = MathLib.Max(0, filteredLocalGhosts.Length - 10) * 5.5f;
        var scrollOffset = MathLib.NearestInteger((float)FrameOuterGhosts.ScrollOffset.Y / 5.5f);

        if (FrameOuterGhosts.ScrollMax.Y != 0)
        {
            QuadRecordsScrollbar.RelativePosition_V3.Y = -(float)FrameOuterGhosts.ScrollOffset.Y / FrameOuterGhosts.ScrollMax.Y * (55.25f - QuadRecordsScrollbar.Size.Y);
        }

        for (var i = 0; i < FrameGhosts.Controls.Count; i++)
        {
            var frame = (FrameGhosts.Controls[i] as CMlFrame)!;

            if (i + scrollOffset >= filteredLocalGhosts.Length)
            {
                frame.Hide();
                continue;
            }

            var metadata = filteredLocalGhosts[i + scrollOffset];

            frame.DataAttributeSet("file", metadata.FileName);
            frame.DataAttributeSet("url", "");
            frame.DataAttributeSet("gindex", metadata.Index.ToString());
            frame.DataAttributeSet("car", GetCarFromFileName(metadata.FileName));

            var labelRank = (frame.GetFirstChild("LabelRank") as CMlLabel)!;
            var labelNickname = (frame.GetFirstChild("LabelNickname") as CMlLabel)!;
            var labelTime = (frame.GetFirstChild("LabelTime") as CMlLabel)!;
            var labelAutosave = (frame.GetFirstChild("LabelAutosave") as CMlLabel)!;
            var quadGhost = (frame.GetFirstChild("QuadGhost") as CMlQuad)!;
            var quadSaveGhost = (frame.GetFirstChild("QuadSaveGhost") as CMlQuad)!;
            var quadSaveGhostOff = (frame.GetFirstChild("QuadSaveGhostOff") as CMlQuad)!;
            var quadRemoveGhost = (frame.GetFirstChild("QuadRemoveGhost") as CMlQuad)!;
            labelNickname.RelativePosition_V3.X = -31;

            quadRemoveGhost.Hide();
            labelRank.Hide();
            labelNickname.SetText(metadata.Nickname);

            if (metadata.Time == -1)
            {
                labelTime.SetText("-:--:---");
            }
            else
            {
                labelTime.SetText(TimeToTextWithMilli(metadata.Time));
            }

            labelAutosave.Visible = TextLib.StartsWith("autosave", metadata.FileName, false, false);

            quadGhost.StyleSelected = SelectedGhosts.ContainsKey(metadata.FileName);
            quadGhost.Opacity = 0.5f;

            quadSaveGhost.Hide();
            quadSaveGhostOff.Show();

            frame.Show();
        }
    }

    public required Dictionary<string, CHttpRequest> EnvimaniaRecordsRequests;
    public required Dictionary<string, SEnvimaniaRecordsFilter> EnvimaniaUnfinishedRecordsRequests;
    public required Dictionary<string, Dictionary<string, SEnvimaniaRecordsResponse>> EnvimaniaFinishedRecordsRequests;

    private string GetFullZone()
    {
        var zone = Zones[0];

        for (var i = 0; i < Zones.Count - 1; i++)
        {
            if (i == CurrentZoneIndex)
            {
                break;
            }

            zone = $"{zone}|{Zones[i + 1]}";
        }

        return zone;
    }

    private SEnvimaniaRecordsFilter GetFilter()
    {
        var car = Netread<string>.For(GetPlayer());
        var gravity = Netread<int>.For(GetPlayer());

        SEnvimaniaRecordsFilter filter = new()
        {
            Car = car.Get(),
            Gravity = gravity.Get(),
            Laps = GetLaps(),
            Type = "Time" // TODO: Add support for other types
        };

        return filter;
    }

    public static string ConstructFilterKey(SEnvimaniaRecordsFilter filter)
    {
        return $"{filter.Car}_{filter.Gravity}_{filter.Laps}_{filter.Type}";
    }

    private static string GetAvatarUrl(SUserInfo user)
    {
        if (user.AvatarUrl != "" || user.Login == "")
        {
            return user.AvatarUrl;
        }

        return $"file://Avatars/{user.Login}/Default";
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

    private void UpdateRecords()
    {
        if (Zones.Count == 0)
        {
            CurrentZoneIndex = -1;
            QuadGhostSelectionNext.Hide();
            QuadGhostSelectionPrev.Hide();
            LabelGhostSelection.RelativePosition_V3.X = 5;
        }
        else
        {
            QuadGhostSelectionNext.Show();
            QuadGhostSelectionPrev.Show();
            LabelGhostSelection.RelativePosition_V3.X = 0;
        }

        if (CurrentZoneIndex == -1)
        {
            LabelGhostSelection.SetText("Local");
            UpdateLocalGhosts();
            return;
        }

        LabelGhostSelection.SetText("|Zone|" + Zones[CurrentZoneIndex]);

        var filter = GetFilter();
        var filterKey = ConstructFilterKey(filter);
        var zone = GetFullZone();

        LabelLoadingResult.SetText("");

        if (!EnvimaniaFinishedRecordsRequests.ContainsKey(filterKey) || !EnvimaniaFinishedRecordsRequests[filterKey].ContainsKey(zone))
        {
            foreach (var control in FrameGhosts.Controls)
            {
                control.Hide();
            }

            if (EnvimaniaRecordsRequests.ContainsKey(filterKey))
            {
                QuadLoading.Show();
            }
            else
            {
                QuadLoading.Hide();
                LabelLoadingResult.SetText("No records found");
            }

            return;
        }

        QuadLoading.Hide();

        var response = EnvimaniaFinishedRecordsRequests[filterKey][zone];

        if (response.Records.Length == 0)
        {
            LabelLoadingResult.SetText("No records found");
        }
        else
        {
            LabelLoadingResult.SetText("");
        }

        if (response.Records.Length > 10)
        {
            QuadRecordsScrollbar.Show();
            QuadRecordsScrollbar.Size.Y = 10f / response.Records.Length * 55.25f;
        }
        else
        {
            QuadRecordsScrollbar.Hide();
        }

        FrameOuterGhosts.ScrollMax.Y = MathLib.Max(0, response.Records.Length - 10) * 5.5f;
        var scrollOffset = MathLib.NearestInteger((float)FrameOuterGhosts.ScrollOffset.Y / 5.5f);

        if (FrameOuterGhosts.ScrollMax.Y != 0)
        {
            QuadRecordsScrollbar.RelativePosition_V3.Y = -(float)FrameOuterGhosts.ScrollOffset.Y / FrameOuterGhosts.ScrollMax.Y * (55.25f - QuadRecordsScrollbar.Size.Y);
        }

        var prevTime = -1;
        var rankOffset = 0;
        for (var i = 0; i < FrameGhosts.Controls.Count; i++)
        {
            var frame = (FrameGhosts.Controls[i] as CMlFrame)!;

            if (i + scrollOffset >= response.Records.Length)
            {
                frame.Hide();
                continue;
            }

            var record = response.Records[i + scrollOffset];

            var ghostUrl = record.GhostUrl;

            var fileNameSupportedTime = TextLib.Replace(TextLib.Replace(TimeToTextWithMilli(record.Time), ":", "'"), ".", "''");
            var replayPath = $"{GetFileNameSafeText(Map.MapInfo.Name)}_{GetCar()}_{GetFileNameSafeText(record.User.Nickname)}_({fileNameSupportedTime})";
            var fullReplayPath = $"Downloaded/{LoadedTitle.TitleId}/{replayPath}.Replay.Gbx";

            frame.DataAttributeSet("downloadfile", fullReplayPath);
            frame.DataAttributeSet("file", "");
            frame.DataAttributeSet("url", ghostUrl);
            frame.DataAttributeSet("gindex", "0");
            frame.DataAttributeSet("time", record.Time.ToString());
            frame.DataAttributeSet("login", record.User.Login);
            frame.DataAttributeSet("avatar", GetAvatarUrl(record.User));
            frame.DataAttributeSet("car", GetCar());
            frame.DataAttributeSet("removed", record.Removed.ToString());
            frame.Show();

            var labelRank = (frame.GetFirstChild("LabelRank") as CMlLabel)!;
            var labelNickname = (frame.GetFirstChild("LabelNickname") as CMlLabel)!;
            var labelTime = (frame.GetFirstChild("LabelTime") as CMlLabel)!;
            var labelAutosave = (frame.GetFirstChild("LabelAutosave") as CMlLabel)!;
            var quadGhost = (frame.GetFirstChild("QuadGhost") as CMlQuad)!;
            var quadSaveGhost = (frame.GetFirstChild("QuadSaveGhost") as CMlQuad)!;
            var quadSaveGhostOff = (frame.GetFirstChild("QuadSaveGhostOff") as CMlQuad)!;
            var quadRemoveGhost = (frame.GetFirstChild("QuadRemoveGhost") as CMlQuad)!;

            if (record.Removed)
            {
                labelRank.Opacity = 0.5f;
                labelNickname.Opacity = 0.5f;
                labelTime.Opacity = 0.5f;
                quadRemoveGhost.ModulateColor = new Vec3(1, 1, 1);
            }
            else
            {
                labelRank.Opacity = 1;
                labelNickname.Opacity = 1;
                labelTime.Opacity = 1;
                quadRemoveGhost.ModulateColor = new Vec3(1, 0, 0);
            }

            var time = record.Time;
            if (time == prevTime)
            {
                rankOffset += 1;
            }
            else
            {
                prevTime = time;
                rankOffset = 0;
            }

            labelRank.Show();
            labelRank.SetText(TextLib.FormatInteger(i + 1 - rankOffset + scrollOffset, 2));
            labelNickname.RelativePosition_V3.X = labelRank.ComputeWidth(labelRank.Value) - 3.5f - 31;
            labelNickname.SetText(record.User.Nickname);
            labelTime.SetText(TimeToTextWithMilli(time));
            labelAutosave.Hide();

            if (ghostUrl == "")
            {
                quadGhost.Opacity = 0;
            }
            else
            {
                quadGhost.Opacity = 0.5f;
            }
            quadGhost.StyleSelected = ghostUrl != "" && SelectedGhosts.ContainsKey(ghostUrl);

            if (ghostUrl == "")
            {
                quadSaveGhost.Hide();
                quadSaveGhostOff.Hide();
            }
            else if (DownloadedReplayFiles.Contains(fullReplayPath))
            {
                quadSaveGhost.Hide();
                quadSaveGhostOff.Show();
            }
            else
            {
                quadSaveGhost.Show();
                quadSaveGhostOff.Hide();
            }

            var envimixTurboUserIsAdmin = Local<bool>.For(LocalUser);
            quadRemoveGhost.Visible = envimixTurboUserIsAdmin.Get();
        }
    }

    private bool RequestCurrentZoneRecords(bool refresh)
    {
        if (CurrentZoneIndex < 0)
        {
            Log("Zone index is considered local records but online records were requested. Skipped.");
            return false;
        }

        var filter = GetFilter();
        var filterKey = ConstructFilterKey(filter);
        string zone;
        if (Zones.Count == 0)
        {
            zone = "World";
        }
        else
        {
            zone = GetFullZone();
        }

        if ((!refresh && EnvimaniaFinishedRecordsRequests.ContainsKey(filterKey) && EnvimaniaFinishedRecordsRequests[filterKey].ContainsKey(zone)) || EnvimaniaRecordsRequests.ContainsKey(filterKey))
        {
            return false;
        }

        Log($"Requesting Envimania records... ({filter.Car}, G: {filter.Gravity}, Type: Time, Zone: {zone})");

        EnvimaniaRecordsRequests[filterKey] = Http.CreateGet($"{EnvimixWebAPI}/envimania/records/{Map.MapInfo.MapUid}/{filter.Car}?gravity={filter.Gravity}&laps={filter.Laps}&zone={zone}", UseCache: false, $"Authorization: Bearer {EnvimixTurboUserToken}");
        EnvimaniaUnfinishedRecordsRequests[filterKey] = filter;

        QuadLoading.Show();

        UpdateRecords();

        return true;
    }

    public void RefreshRecords()
    {
        if (CurrentZoneIndex == -1)
        {
            if (LocalReplaysTask is not null)
            {
                return;
            }

            Log("Refreshing replays on disk...");
            DataFileMgr.Replay_RefreshFromDisk();
            LocalReplaysTask = DataFileMgr.Replay_GetGameList("", true);
            return;
        }

        if (CurrentZoneIndex < Zones.Count)
        {
            RequestCurrentZoneRecords(refresh: true);
            return;
        }
    }

    private void RequestAndUpdateRecords()
    {
        FrameOuterGhosts.ScrollOffset.Y = 0;

        if (CurrentZoneIndex > -1)
        {
            RequestCurrentZoneRecords(refresh: false);
        }

        UpdateRecords();
    }

    private string FormatNumberSpace(int number)
    {
        var txt = TextLib.ToText(number);
        if (number < 0)
        {
            txt = TextLib.SubText(txt, 1, TextLib.Length(txt) - 1);
        }
        var result = "";
        var len = TextLib.Length(txt);
        var count = 0;

        for (var i = 0; i < len; i++)
        {
            result = $"{TextLib.SubText(txt, len - 1 - i, 1)}{result}";
            count += 1;

            if (count == 3 && i < len - 1)
            {
                result = $" {result}";
                count = 0;
            }
        }

        if (number < 0)
        {
            result = $"-{result}";
        }

        return result;
    }

    private void SetupMedals()
    {
        FrameOuterMedals.RelativePosition_V3.X = -26.5;

        ImmutableArray<string> medalNames = new();
        ImmutableArray<int> medalTimes = new();

        if (SuperMedals.Duck > 0)
        {
            medalNames.Add("Duck");
            medalTimes.Add(SuperMedals.Duck);
        }

        var superGold = 0;
        var superSilver = 0;
        var superBronze = 0;

        if (SuperMedals.STM > 0)
        {
            medalNames.Add("STM");
            medalTimes.Add(SuperMedals.STM);
            superGold = SuperMedals.STM - MathLib.FloorInteger((SuperMedals.STM - Map.MapInfo.TMObjective_AuthorTime) * 0.125f);
            superSilver = SuperMedals.STM - MathLib.FloorInteger((SuperMedals.STM - Map.MapInfo.TMObjective_AuthorTime) * 0.25f);
            superBronze = SuperMedals.STM - MathLib.FloorInteger((SuperMedals.STM - Map.MapInfo.TMObjective_AuthorTime) * 0.5f);
        }

        if (superGold > 0)
        {
            medalNames.Add("SuperGold");
            medalTimes.Add(superGold);
        }

        if (superSilver > 0)
        {
            medalNames.Add("SuperSilver");
            medalTimes.Add(superSilver);
        }

        if (superBronze > 0)
        {
            medalNames.Add("SuperBronze");
            medalTimes.Add(superBronze);
        }

        if (Map.MapInfo.TMObjective_AuthorTime > 0)
        {
            medalNames.Add("Author");
            medalTimes.Add(Map.MapInfo.TMObjective_AuthorTime);
        }

        if (Map.MapInfo.TMObjective_GoldTime > 0)
        {
            medalNames.Add("Gold");
            medalTimes.Add(Map.MapInfo.TMObjective_GoldTime);
        }

        if (Map.MapInfo.TMObjective_SilverTime > 0)
        {
            medalNames.Add("Silver");
            medalTimes.Add(Map.MapInfo.TMObjective_SilverTime);
        }

        if (Map.MapInfo.TMObjective_BronzeTime > 0)
        {
            medalNames.Add("Bronze");
            medalTimes.Add(Map.MapInfo.TMObjective_BronzeTime);
        }

        var medalListWidth = 0f;

        for (var i = 0; i < FrameMedals.Controls.Count; i++)
        {
            var frame = (FrameMedals.Controls[i] as CMlFrame)!;

            if (i > medalNames.Length - 1)
            {
                frame.Hide();
                continue;
            }

            frame.Show();

            var medalName = medalNames[i];
            var medalTime = medalTimes[i];

            frame.DataAttributeSet("medal", medalTime.ToString());

            var labelMedalTime = (frame.GetFirstChild("LabelMedalTime") as CMlLabel)!;
            var quadMedalTime = (frame.GetFirstChild("QuadMedalTime") as CMlQuad)!;

            labelMedalTime.SetText(TimeToTextWithMilli(medalTime));

            medalListWidth = MathLib.Max(medalListWidth, labelMedalTime.ComputeWidth(labelMedalTime.Value));

            switch (medalName)
            {
                case "Duck":
                    quadMedalTime.ImageUrl = "file://Media/Images/Medals/duck.png";
                    quadMedalTime.Substyle = "";
                    break;
                case "STM":
                    quadMedalTime.ImageUrl = "file://Media/Images/Medals/stm.png";
                    quadMedalTime.Substyle = "";
                    break;
                case "SuperGold":
                    quadMedalTime.ImageUrl = "file://Media/Images/Medals/supergold.png";
                    quadMedalTime.Substyle = "";
                    break;
                case "SuperSilver":
                    quadMedalTime.ImageUrl = "file://Media/Images/Medals/supersilver.png";
                    quadMedalTime.Substyle = "";
                    break;
                case "SuperBronze":
                    quadMedalTime.ImageUrl = "file://Media/Images/Medals/superbronze.png";
                    quadMedalTime.Substyle = "";
                    break;
                case "Author":
                    quadMedalTime.ImageUrl = "";
                    quadMedalTime.Substyle = "MedalNadeo";
                    break;
                case "Gold":
                    quadMedalTime.ImageUrl = "";
                    quadMedalTime.Substyle = "MedalGold";
                    break;
                case "Silver":
                    quadMedalTime.ImageUrl = "";
                    quadMedalTime.Substyle = "MedalSilver";
                    break;
                case "Bronze":
                    quadMedalTime.ImageUrl = "";
                    quadMedalTime.Substyle = "MedalBronze";
                    break;
            }
        }

        QuadMedalList.Size.X = medalListWidth + 10;
        // 5 per medal row + 2.5 margin on top and bottom, so the panel shrinks when there are fewer super medals
        QuadMedalList.Size.Y = medalNames.Length * 5f + 5f;

        for (var i = 0; i < FrameMedals.Controls.Count; i++)
        {
            var frame = (FrameMedals.Controls[i] as CMlFrame)!;
            (frame.GetFirstChild("QuadCurrentMedal") as CMlQuad)!.Size.X = QuadMedalList.Size.X;
        }

        FrameTheoreticalMedal.RelativePosition_V3.X = QuadMedalList.Size.X / 2;

        foreach (var control in FrameTheoreticalMedal.Controls)
        {
            if (control is CMlQuad quad)
            {
                quad.Size.X = QuadMedalList.Size.X;
            }
            else if (control is CMlLabel label)
            {
                label.Size.X = QuadMedalList.Size.X - 3.5f;
            }
        }
    }

    public void Main()
    {
        Page.GetClassChildren("LOADING", Page.MainFrame, Recursive: true);

        (FrameButtonSpectator.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tSpectator";

        EnableMenuNavigationInputs = true;

        NavFirstControl = QuadButtonContinue;
        NavFocusedControl = NavFirstControl;

        SuperMedalsRequest = Http.CreateGet("file://Media/Medals.json");
        SetupMedals();

        if (IsExplore())
        {
            var exploreMapName = Metadata<string>.For(Map);
            MapNameInExplore = exploreMapName.Get();
        }
        else
        {
            while (!IsInGameMenuDisplayed)
            {
                Yield();
                ShowInGameMenu();
            }
        }

        FrameMultiplayer.Visible = !IsSolo();
        FrameSingleplayer.Visible = IsSolo();
        FrameButtonSpectator.Visible = !IsSolo();
        FrameButtonManageServer.Visible = !IsSolo();
        FrameButtonScriptParameters.Visible = !IsSolo();

        if (IsSolo())
        {
            FrameButtonChooseSkin.RelativePosition_V3.Y = 20;
            FrameButtonAdvancedOptions.RelativePosition_V3.Y = 10;
        }

        PreviousEnableDefaultCar = IsDefaultCarEnabled();

        FrameButtonSpectator.DataAttributeSet("checked", IsSpectatorClient.ToString());

        if (IsSpectatorClient)
        {
            FrameButtonSpectator.DataAttributeSet("startanimate", Now.ToString());
            (FrameButtonSpectator.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tSpectator";
        }
        else
        {
            FrameButtonSpectator.DataAttributeSet("startanimate", "-1");
            (FrameButtonSpectator.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tSpectator";
        }

        if (LoadedTitle.TitleId != "Envimix_Turbo@bigbang1112")
        {
            QuadButtonEnableVoiceOnImpact.Parent.Hide();
            QuadButtonEnableVoiceOnWaypoint.Parent.Hide();
        }

        var persistent_EnvimixVoiceOnImpact = Persistent<float>.For(LocalUser);
        var persistent_EnvimixVoiceOnWaypoint = Persistent<float>.For(LocalUser);

        var persistent_EnvimixVoiceSettingsIntialized = Persistent<bool>.For(LocalUser);
        if (!persistent_EnvimixVoiceSettingsIntialized.Get())
        {
            persistent_EnvimixVoiceOnImpact.Set(0.1f);
            persistent_EnvimixVoiceOnWaypoint.Set(0.15f);
        }
        persistent_EnvimixVoiceSettingsIntialized.Set(true);

        if (persistent_EnvimixVoiceOnImpact.Get() < 0.01f)
        {
            (QuadButtonEnableVoiceOnImpact.Parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on impact";
        }
        else
        {
            (QuadButtonEnableVoiceOnImpact.Parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on impact";
        }

        if (persistent_EnvimixVoiceOnWaypoint.Get() < 0.01f)
        {
            (QuadButtonEnableVoiceOnWaypoint.Parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on waypoint";
        }
        else
        {
            (QuadButtonEnableVoiceOnWaypoint.Parent.GetFirstChild("LABEL") as CMlLabel)!.Value = "  $tEnable voice on waypoint";
        }

        UserShift = 0;

        Wait(() => GetPlayer() is not null);
        Wait(() => MapPlayerModelName != "");

        var mapVehicleIndex = 0;

        if (DisplayedCars.Length > 0)
        {
            FrameVehicles.ScrollActive = true;
            FrameVehicles.ScrollMax = new Vec2(0, (DisplayedCars.Length - mapVehicleIndex - 1) * 20f);
            FrameVehicles.ScrollMin = new Vec2(0, -mapVehicleIndex * 20f);
            FrameVehicles.ScrollGridSnap = true;
            FrameVehicles.ScrollGrid = new Vec2(0, 20);
        }

        var persistent_EnvimixSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
        var persistent_EnvimixStadiumSkins = Persistent<Dictionary<string, string>>.For(LocalUser);
        foreach (var car in DisplayedCars)
        {
            var userSkins = UserSkins;

            if (IsTM2CarOnStadium(car))
            {
                if (persistent_EnvimixStadiumSkins.Get().ContainsKey(car))
                {
                    userSkins[car] = persistent_EnvimixStadiumSkins.Get()[car];
                }
                else
                {
                    userSkins[car] = "";
                }
            }
            else if (persistent_EnvimixSkins.Get().ContainsKey(car))
            {
                userSkins[car] = persistent_EnvimixSkins.Get()[car];
            }
            else
            {
                userSkins[car] = "";
            }

            UserSkins = userSkins;
        }

        FrameMenu.RelativePosition_V3.X = -110;
        FrameVehicleList.RelativePosition_V3.X = 110;
        FrameTeamInfo.RelativePosition_V3.Y = -135;

        if (ItemCars.ContainsValue(MapPlayerModelName))
        {
            ClientCar = ItemCars.KeyOf(MapPlayerModelName);
        }
        else
        {
            ClientCar = "";
        }

        if (DisplayedCars.Contains(ClientCar))
        {
            VehicleIndex = DisplayedCars.IndexOf(ClientCar);
        }
        else
        {
            VehicleIndex = 0;
        }

        while (VehicleIndex > 0 && FrameVehicles.ScrollOffset.Y != VehicleIndex * 20)
        {
            Yield();
            FrameVehicles.ScrollOffset.Y = VehicleIndex * 20f;
        }

        PreviousScrollOffset = (float)FrameVehicles.ScrollOffset.Y;
        PreviousSkinScrollOffset = FrameSkinList.Parent.ScrollOffset;
        PreviousUISequence = UI.UISequence;
		
	    UpdateVehicles();

        PrevUseForcedClans = UseForcedClans;

        Zones = TextLib.Split("|", LocalUser.ZonePath);

        if (IsSolo())
        {
            var canListenToUIEvents = Netread<bool>.For(Teams[0]);
            Wait(() => canListenToUIEvents.Get());
            LocalReplaysTask = DataFileMgr.Replay_GetGameList("", true);
        }

        for (var i = 0; i < FrameInnerVehicles.Controls.Count; i++)
        {
            var frame = (FrameInnerVehicles.Controls[i] as CMlFrame)!;
            var quad = (frame.GetFirstChild("QuadFlash") as CMlQuad)!;

            AnimMgr.Add(quad, "<quad opacity=\"0.1\"/>", Now + 1000 + 300 * i, 300, CAnimManager.EAnimManagerEasing.QuadOut);
            AnimMgr.AddChain(quad, "<quad opacity=\"0\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    public void Loop()
    {
        if (ShowMenuLittleLater != -1 && Now - ShowMenuLittleLater > 100 && Now - ShowMenuLittleLater < 300)
        {
            ShowInGameMenu();
        }

        var car = Netread<string>.For(GetPlayer());

        // The default car has no leaderboard to show while it can't be driven
        var leaderboardUnavailable = IsDefaultCar(car.Get()) && !IsDefaultCarEnabled();
        FrameLeaderboard.Visible = !leaderboardUnavailable;
        LabelLeaderboardUnavailable.Visible = leaderboardUnavailable;

        if (IsMenuOpen != IsMenuNavigationForeground)
        {
            IsMenuOpen = IsMenuNavigationForeground;

            SendCustomEvent("MenuOpen", new[] { IsMenuOpen.ToString() });

            if (IsMenuOpen)
            {
                if (NavOnVehicle)
                {

                }
                else
                {
                    NavFirstControl.StyleSelected = true;
                    NavFocusedControl = NavFirstControl;
                }

                //ShowMenuLittleLater = -1;

                if (MenuKind == "")
                {
                    FrameMenu.RelativePosition_V3.X = -110;
                    AnimMgr.Add(FrameMenu, "<frame pos=\"0 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    FrameAdvancedSettings.RelativePosition_V3.X = -110;
                }
                else if (MenuKind == "Settings")
                {
                    FrameAdvancedSettings.RelativePosition_V3.X = -110;
                    AnimMgr.Add(FrameAdvancedSettings, "<frame pos=\"0 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    FrameMenu.RelativePosition_V3.X = -110;
                }

                FrameVehicleList.RelativePosition_V3.X = 110;
                AnimMgr.Add(FrameVehicleList, "<frame pos=\"0 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);

                FrameTeamInfo.RelativePosition_V3.Y = -135;
                AnimMgr.Add(FrameTeamInfo, "<frame pos=\"0 -80\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);

                for (var i = 0; i < 2; i++)
                {
                    //FrameTimeLimit.Controls[i].Size.X = 0;
                    //AnimMgr.Add(FrameTimeLimit.Controls[i], "<quad size=\"50 7\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);

                    //FrameTeamMessage.Controls[i].Size.X = 0;
                    //AnimMgr.Add(FrameTeamMessage.Controls[i], "<quad size=\"55 7\"/>", 600, CAnimManager.EAnimManagerEasing.QuadOut);
                }

                /*FrameRedPlayerCount.RelativePosition_V3.X = 12.5;
                FrameRedPlayerCount.Parent.RelativePosition_V3.X = 10;
                AnimMgr.Add(FrameRedPlayerCount.Parent, "<frame pos=\"-21.5 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                AnimMgr.Add(FrameRedPlayerCount, "<frame pos=\"0 0\"/>", 700, CAnimManager.EAnimManagerEasing.QuadOut);
                FrameBluePlayerCount.RelativePosition_V3.X = -12.5;
                FrameBluePlayerCount.Parent.RelativePosition_V3.X = -10;
                AnimMgr.Add(FrameBluePlayerCount.Parent, "<frame pos=\"21.5 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                AnimMgr.Add(FrameBluePlayerCount, "<frame pos=\"0 0\"/>", 700, CAnimManager.EAnimManagerEasing.QuadOut);

                FrameJoinTeam.Controls[0].Size.X = 0;
                FrameJoinTeam.Controls[1].Size.X = 0;
                AnimMgr.Add(FrameJoinTeam.Controls[0], "<quad size=\"60 10\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                AnimMgr.Add(FrameJoinTeam.Controls[1], "<quad size=\"60 10\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);

                FrameJoinRed.RelativePosition_V3.X = 29.5;
                AnimMgr.Add(FrameJoinRed, "<frame pos=\"0 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                FrameJoinBlue.RelativePosition_V3.X = -29.5;
                AnimMgr.Add(FrameJoinBlue, "<frame pos=\"0 0\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);*/

                MenuOpenTime = Now;

                SelectedGhostsKeysBackup.Clear();

                foreach (var (key, value) in SelectedGhosts)
                {
                    SelectedGhostsKeysBackup.Add(key);
                }
            }
            else
            {
                NavFocusedControl.StyleSelected = false;

                // Multiplayer specific spawning
                if (CutOffTimeLimit != -1 && InputPlayer.RaceStartTime > CutOffTimeLimit && !IsSpectator && HasDisplayedCar())
                {
                    SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "True", "False", "True" });
                }

                if (IsSolo())
                {
                    // Solo specific spawning
                    // TODO: 3000 should be compatible with custom countdown
                    if ((InputPlayer.RaceStartTime - 3000 > GameTime || HaveSelectedGhostsChanged()) && HasDisplayedCar())
                    {
                        SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "True" });
                    }
                }

                AnimMgr.Flush(FrameModeHelp);
                FrameModeHelp.Visible = false;
                FrameModeHelp.RelativePosition_V3 = new Vec2(0, -130f);
            }
        }

        if (NavOnVehicle)
        {
            LabelArrow.TextColor = new Vec3(0.0, 0.2, 0.4);
        }
        else
        {
            LabelArrow.TextColor = new Vec3(1, 1, 1);
        }

        if (IsDefaultCarEnabled() != PreviousEnableDefaultCar)
        {
            UpdateVehicles();
            PreviousEnableDefaultCar = IsDefaultCarEnabled();
        }

        /*if(UI.UISequence != PreviousUISequence) {
            if(PreviousUISequence == CUIConfig::EUISequence::Intro
            && UI.UISequence == CUIConfig::EUISequence::Playing) {
                SendCustomEvent("Car", [DisplayedCars[VehicleIndex], "True"]);
            }
            PreviousUISequence = UI.UISequence;
        }*/

        /*if(ShowMenuLittleLater != -1 && Now - ShowMenuLittleLater > 150) {
            ShowInGameMenu();
            ShowMenuLittleLater = -1;
        }*/

        if (Map.MapInfo.MapUid != PreviousMapUid)
        {
            string mapName;
            if (IsExplore())
            {
                mapName = MapNameInExplore;
            }
            else
            {
                mapName = Map.MapInfo.Name;
            }

            SetSlidingText(FrameLabelMapName, mapName);
            if (Map.MapType == "Envimix" || Map.MapType == "TrackMania\\Envimix")
            {
                SetSlidingText(FrameLabelMapType, "$ff0ENVIMIX MAP");
            }
            else if (Map.MapType == "EnvimixExplore" || Map.MapType == "TrackMania\\EnvimixExplore")
            {
                SetSlidingText(FrameLabelMapType, "$4afEXPLORE MODE");
            }
            else
            {
                SetSlidingText(FrameLabelMapType, "$aaaRACE MAP");
            }
            PreviousMapUid = Map.MapInfo.MapUid;
        }

        MoveSlidingText(FrameLabelMapName, 10, 0.01f);

        var authorNickName = Map.MapInfo.AuthorNickName;
        if (authorNickName == "")
        {
            if (IsExplore())
            {
                var originalMapAuthorNickName = Metadata<string>.For(Map);
                if (originalMapAuthorNickName.Get() != "")
                {
                    authorNickName = originalMapAuthorNickName.Get();
                }
                else
                {
                    authorNickName = "$aaa[unknown]";
                }
            }
            else
            {
                authorNickName = "$aaa[unknown]";
            }
        }

        if (authorNickName != PreviousMapAuthor)
        {
            LabelMapAuthor.SetText(authorNickName);
            PreviousMapAuthor = authorNickName;
        }

        if (car.Get() != PreviousCar)
        {
            SetSlidingText(FrameLabelCar, car.Get());
            RequestAndUpdateRecords();


            PreviousCar = car.Get();
        }

        if (FrameButtonSpectator.DataAttributeGet("checked") == "True")
        {
            var startTime = TextLib.ToInteger(FrameButtonSpectator.DataAttributeGet("startanimate"));
            FrameButtonSpectator.GetFirstChild("LABEL").RelativeScale = (MathLib.Sin((Now - startTime) / 1000f * MathLib.PI() * 2 - MathLib.PI() / 2) + 1) / 2 * .1f + 1;
        }
        else
        {
            FrameButtonSpectator.GetFirstChild("LABEL").RelativeScale = 1;
        }

        var bestRaceTime = -1;

        if (GetPlayer().Score is not null && GetPlayer().Score.BestRace is not null)
        {
            bestRaceTime = GetPlayer().Score.BestRace.Time;
        }

        LabelPbNickname.Value = GetPlayer().User.Name;
        if (GetPlayer().Score is null || bestRaceTime < 0)
        {
            LabelPbTime.Value = "-.--.---";
        }
        else
        {
            LabelPbTime.Value = TimeToTextWithMilli(bestRaceTime);
        }

        LabelServerName.Value = Playground.ServerInfo.ServerName;
        LabelMode.Value = Playground.ServerInfo.ModeName;

        if (Playground.ServerInfo.IsPrivate)
        {
            LabelPlayerCount.Value = $"{Playground.ServerInfo.PlayerCount}/{Playground.ServerInfo.MaxPlayerCount}$ff0🔒";
        }
        else
        {
            LabelPlayerCount.Value = $"{Playground.ServerInfo.PlayerCount}/{Playground.ServerInfo.MaxPlayerCount}";
        }

        if (Playground.ServerInfo.IsPrivateForSpectator)
        {
            LabelSpectatorCount.Value = $"{Playground.ServerInfo.SpectatorCount}/{Playground.ServerInfo.MaxSpectatorCount}$ff0🔒";
        }
        else
        {
            LabelSpectatorCount.Value = $"{Playground.ServerInfo.SpectatorCount}/{Playground.ServerInfo.MaxSpectatorCount}";
        }

        /*if (CutOffTimeLimit == -1)
        {
            LabelTimeLimit.Value = "-:--";
        }
        else if (CutOffTimeLimit - GameTime < 0)
        {
            LabelTimeLimit.Value = "0:00";
        }
        else
        {
            LabelTimeLimit.Value = TextLib.TimeToText(CutOffTimeLimit - GameTime);
        }*/

        if (Players.Count > 5)
        {
            FramePlayers.RelativePosition_V3.Y += 0.01f;

            if (FramePlayers.RelativePosition_V3.Y > 3.5)
            {
                FramePlayers.RelativePosition_V3.Y = 0;
                UserShift += 1;
                //UserShift = UserShift % Players.count;
            }
        }
        else
        {
            UserShift = 0;
            FramePlayers.RelativePosition_V3.Y = 0;
        }

        for (var i = 0; i < FramePlayers.Controls.Count; i++)
        {
            var label = (FramePlayers.Controls[i] as CMlLabel)!;

            if (Players.Count > i + UserShift)
            {
                label.Value = Players[i + UserShift].User.Name;
                label.Show();
            }
            else if (Players.Count > 5)
            {
                label.Value = Players[(i + UserShift) % Players.Count].User.Name;
                label.Show();
            }
            else
            {
                label.Hide();
            }
        }

        var vehiclesScrollOffsetY = MathLib.NearestInteger((float)FrameVehicles.ScrollOffset.Y / 20) * 20f;

        if (vehiclesScrollOffsetY != PreviousScrollOffset)
        {
            var difference = (float)(vehiclesScrollOffsetY - PreviousScrollOffset);
            var indexChange = MathLib.NearestInteger((float)difference / 20);
            VehicleIndex += indexChange;
            PreviousScrollOffset = vehiclesScrollOffsetY;
        }

        if (HoldSkinsScrollbar && MouseLeftButton)
        {
            var newY = MathLib.Clamp(MouseY - HoldSkinsScrollbarPos, (float)QuadSkinScrollbar.Size.Y - 105, 0);

            var targetScrollOffset = newY / ((float)QuadSkinScrollbar.Size.Y - 105f) * (float)FrameOuterSkinList.ScrollMax.Y;
            var stepIndex = MathLib.NearestInteger((float)targetScrollOffset / 15);
            var steppedScrollOffset = stepIndex * 15f;

            steppedScrollOffset = MathLib.Clamp(steppedScrollOffset, 0f, (float)FrameOuterSkinList.ScrollMax.Y);

            if (FrameOuterSkinList.ScrollMax.Y > 0)
            {
                QuadSkinScrollbar.RelativePosition_V3.Y = -(steppedScrollOffset / FrameOuterSkinList.ScrollMax.Y) * (105f - QuadSkinScrollbar.Size.Y);
            }

            FrameOuterSkinList.ScrollOffset.Y = steppedScrollOffset;
        }
        else if (HoldSkinsScrollbar)
        {
            if (ScrollbarSkinsMouseOut)
            {
                AnimMgr.Add(QuadSkinScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
                ScrollbarSkinsMouseOut = false;
            }
            HoldSkinsScrollbar = false;
        }

        if (HasDisplayedCar() && Skins.ContainsKey(DisplayedCars[VehicleIndex]))
        {
            var skinsForCar = Skins[DisplayedCars[VehicleIndex]];

            if (skinsForCar.Count > 7)
            {
                FrameSkinList.Parent.ScrollMax.Y = (skinsForCar.Count + 1) * 15f - (7 * 15f);
                QuadSkinScrollbar.Size.Y = 7f / skinsForCar.Count * QuadSkinScrollable.Size.Y;
                QuadSkinScrollbar.RelativePosition_V3.Y = -FrameSkinList.Parent.ScrollOffset.Y / FrameSkinList.Parent.ScrollMax.Y * (QuadSkinScrollable.Size.Y - QuadSkinScrollbar.Size.Y);
                QuadSkinScrollbar.Visible = true;
            }
            else
            {
                FrameSkinList.Parent.ScrollMax.Y = 0;
                QuadSkinScrollbar.Visible = false;
            }
        }
        else
        {
            FrameSkinList.Parent.ScrollMax.Y = 0;
            QuadSkinScrollbar.Visible = false;
        }

        if (FrameSkinList.Parent.ScrollOffset != PreviousSkinScrollOffset)
        {
            UpdateSkins();
            FrameSkinList.RelativePosition_V3.Y = -FrameSkinList.Parent.ScrollOffset.Y;
            PreviousSkinScrollOffset = FrameSkinList.Parent.ScrollOffset;
        }

        if (ClientCar != PrevClientCar)
        {
            if (DisplayedCars.Contains(ClientCar))
            {
                VehicleIndex = DisplayedCars.IndexOf(ClientCar);
                FrameVehicles.ScrollOffset.Y = VehicleIndex * 20f;
                PreviousScrollOffset = (float)FrameVehicles.ScrollOffset.Y;
            }
            PrevClientCar = ClientCar;
        }

        if (VehicleIndex != PreviousVehicleIndex)
        {
            if (HasDisplayedCar())
            {
                ClientCar = DisplayedCars[VehicleIndex];
                Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
                UpdateVehicles();
                UpdateSkins();
            }
            PreviousVehicleIndex = VehicleIndex;
            if ((InputPlayer.RaceStartTime == 0 || GameTime - InputPlayer.RaceStartTime < 0) && HasDisplayedCar() && !IsSpectator)
            {
                SendCustomEvent("Car", new[] { DisplayedCars[VehicleIndex], "True", "True" });
            }
        }

        QuadBackground.Visible = IsCarLocked();
        LabelLock.Visible = IsCarLocked();

        if (IsCarLocked() && DisplayedCars.Contains(car.Get()))
        {
            FrameArrow.RelativePosition_V3.Y = FrameVehicles.ScrollAnimOffset.Y + DisplayedCars.IndexOf(car.Get()) * -20f;
        }
        else
        {
            FrameArrow.RelativePosition_V3.Y = FrameVehicles.ScrollAnimOffset.Y - vehiclesScrollOffsetY;
        }

        FrameGhostArrow.RelativePosition_V3.Y = FrameVehicles.ScrollAnimOffset.Y - vehiclesScrollOffsetY;

        /*if (QuadEnvimix.DownloadInProgress)
        {
            QuadEnvimixLoading.Show();
        }
        else
        {
            QuadEnvimixLoading.Hide();
        }*/

        foreach (var control in Page.GetClassChildren_Result)
        {
            if (control.Visible)
            {
                control.RelativeRotation += Period * 0.2f;
            }
        }

        Dictionary<int, int> playerCounts = new() { { 1, 0 }, { 2, 0 } };

        foreach (var score in Scores)
        {
            if (!playerCounts.ContainsKey(score.TeamNum))
            {
                playerCounts[score.TeamNum] = 0;
            }

            playerCounts[score.TeamNum] += 1;
        }

        if (playerCounts.ContainsKey(1))
        {
            LabelRedPlayerCount.Value = playerCounts[1].ToString();
        }
        else
        {
            LabelRedPlayerCount.Value = "0";
        }

        if (playerCounts.ContainsKey(2))
        {
            LabelBluePlayerCount.Value = playerCounts[2].ToString();
        }
        else
        {
            LabelBluePlayerCount.Value = "0";
        }

        /*if (UseClans)
        {
            FrameTeamInfo.Show();

            if (MenuKind != PreviousMenuKind)
            {
                if (MenuKind == "Skin")
                {
                    AnimMgr.Add(FrameTeamInfo, "<frame pos=\"0 -135\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                }
                else
                {
                    AnimMgr.Add(FrameTeamInfo, "<frame pos=\"0 -80\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                }
            }

            if (UseForcedClans)
            {
                QuadJoinBlueLock.Show();
                QuadJoinRedLock.Show();
                QuadJoinBlue.Hide();
                QuadJoinRed.Hide();
            }
            else if (playerCounts.ContainsKey(1) && playerCounts.ContainsKey(2))
            {
                if (playerCounts[1] > playerCounts[2])
                {
                    QuadJoinBlueLock.Hide();
                    QuadJoinRedLock.Show();
                    QuadJoinBlue.Show();
                    QuadJoinRed.Hide();
                }
                else if (playerCounts[2] > playerCounts[1])
                {
                    QuadJoinBlueLock.Show();
                    QuadJoinRedLock.Hide();
                    QuadJoinBlue.Hide();
                    QuadJoinRed.Show();
                }
                else if (playerCounts[1] == playerCounts[2])
                {
                    QuadJoinBlueLock.Show();
                    QuadJoinRedLock.Show();
                    QuadJoinBlue.Hide();
                    QuadJoinRed.Hide();
                }
                else
                {
                    QuadJoinBlueLock.Hide();
                    QuadJoinRedLock.Hide();
                    QuadJoinBlue.Show();
                    QuadJoinRed.Show();
                }
            }
        }
        else
        {
            FrameTeamInfo.Hide();
        }*/

        /*if (UseForcedClans != PrevUseForcedClans)
        {
            if (UseForcedClans)
            {
                AnimMgr.Add(FrameTeamInfo, "<frame scale=\"0.75\"/>", 600, CAnimManager.EAnimManagerEasing.QuadOut);
            }
            else
            {
                AnimMgr.Add(FrameTeamInfo, "<frame scale=\"1\"/>", 600, CAnimManager.EAnimManagerEasing.QuadOut);
            }

            PrevUseForcedClans = UseForcedClans;
        }*/

        PreviousMenuKind = MenuKind;

        if (ChangingGravity)
        {
            if (MouseLeftButton)
            {
                var visualValue = MathLib.NearestInteger(MathLib.Clamp(MouseX - ChangingGravityX, 0, 30) * (9 / 30f)) * (30f / 9);
                var actualValue = MathLib.NearestInteger(visualValue * (9 / 30f)) - 9;
                var actualFloatValue = (actualValue + 10) / 10f;

                ClientGravity = actualValue;

                if (actualValue != PrevGravityValue)
                {
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
                    SendCustomEvent("Gravity", new[] { actualValue.ToString() });
                    PrevGravityValue = actualValue;
                }

                FrameGravitySlider.RelativePosition_V3.X = visualValue;
                QuadGravityValue.Opacity = 1;
                LabelGravityValue.Value = TextLib.FormatReal(actualFloatValue, 1, _HideZeroes: false, _HideDot: false);
            }
            else
            {
                ChangingGravity = false;
                AnimMgr.Add(QuadGravityValue, "<quad opacity=\"0.85\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        }

        var gravity = Netread<int>.For(GetPlayer());

        FrameGravityForcedValue.RelativePosition_V3.X = (gravity.Get() + 9) * (30f / 9);

        if (LocalReplaysTask is not null && !LocalReplaysTask.IsProcessing)
        {
            LocalReplays.Clear();
            SendCustomEvent("ResetReplays", new[] { "True" });

            if (LocalReplaysTask.HasSucceeded)
            {
                foreach (var replayInfo in LocalReplaysTask.ReplayInfos)
                {
                    if (Map.MapInfo.MapUid == "" || replayInfo.MapUid != Map.MapInfo.MapUid)
                    {
                        continue;
                    }

                    /*declare Continue = False;
                    foreach (Ghost, LoadedGhosts)
                    if (Replay.FileName == Ghost.File) Continue = True;
                    if (Continue) continue;*/

                    LocalReplays.Add(replayInfo);
                    LocalReplayFiles.Add(replayInfo.FileName);
                    SendCustomEvent("Replay", new[] { replayInfo.FileName });
                }
            }

            DataFileMgr.TaskResult_Release(LocalReplaysTask.Id);
            LocalReplaysTask = null;
        }

        if (FrameTooltip.Visible)
        {
            PlaceTooltip();
        }

        QuadLoading.RelativeRotation += Period / 5f;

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
                SEnvimaniaRecordsResponse response = new();

                if (response.FromJson(recsRequest.Result))
                {
                    if (EnvimaniaFinishedRecordsRequests.ContainsKey(filterKey))
                    {
                        EnvimaniaFinishedRecordsRequests[filterKey][response.Zone] = response;
                    }
                    else
                    {
                        EnvimaniaFinishedRecordsRequests[filterKey] = new()
                        {
                            { response.Zone, response }
                        };
                    }

                    Log($"Records received ({recsRequest.StatusCode}, {filter.Car}, G: {filter.Gravity}, L: {filter.Laps}, Type: Time, Zone: {response.Zone}).");
                }
                else
                {
                    Log($"Records retrieval failed (JSON issue, {filter.Car}, G: {filter.Gravity}, L: {filter.Laps}, Type: Time, Zone: [unknown]).");
                    Log(recsRequest.Result);
                }
            }
            else
            {
                Log($"Records retrieval failed ({recsRequest.StatusCode}, {filter.Car}, G: {filter.Gravity}, Type: Time, Zone: [unknown]).");
            }

            recsRequestsToRemove.Add(filterKey);
        }

        foreach (var filterKey in recsRequestsToRemove)
        {
            var request = EnvimaniaRecordsRequests[filterKey];
            EnvimaniaRecordsRequests.Remove(filterKey);
            Http.Destroy(request);

            UpdateRecords();
        }

        if (PrevLocalGhostMetadataUpdatedAt == -1 || LocalGhostMetadataUpdatedAt != PrevLocalGhostMetadataUpdatedAt)
        {
            if (CurrentZoneIndex == -1)
            {
                UpdateLocalGhosts();
            }

            PrevLocalGhostMetadataUpdatedAt = LocalGhostMetadataUpdatedAt;
        }

        if (RatingEnabled != PrevRatingEnabled)
        {
            foreach (var control in FrameInnerVehicles.Controls)
            {
                var frame = (control as CMlFrame)!;
                var gaugeDifficulty = (frame.GetFirstChild("GaugeDifficulty") as CMlGauge)!;
                var gaugeQuality = (frame.GetFirstChild("GaugeQuality") as CMlGauge)!;

                if (RatingEnabled)
                {
                    AnimMgr.Add(gaugeDifficulty, "<gauge size=\"11 6.5\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    AnimMgr.Add(gaugeQuality, "<gauge size=\"11 6.5\"/>", 400, CAnimManager.EAnimManagerEasing.QuadOut);
                }
                else
                {
                    gaugeDifficulty.Size.X = 0;
                    gaugeQuality.Size.X = 0;
                }
            }

            PrevRatingEnabled = RatingEnabled;
        }

        var validations = Netread<Dictionary<string, SEnvimaniaRecord>>.For(Teams[0]);
        var validationsUpdatedAt = Netread<int>.For(Teams[0]);

        var ratingsUpdatedAt = Netread<int>.For(Teams[0]);

        if (ratingsUpdatedAt.Get() != PrevRatingsUpdatedAt)
        {
            var ratings = Netread<Dictionary<string, SRating>>.For(Teams[0]);
            var stars = Netread<Dictionary<string, SStar>>.For(Teams[0]);

            // skillpoints are retrieved from the same request as ratings, so this is just weirdness

            foreach (var control in FrameInnerVehicles.Controls)
            {
                var frame = (control as CMlFrame)!;
                var gaugeDifficulty = (frame.GetFirstChild("GaugeDifficulty") as CMlGauge)!;
                var gaugeQuality = (frame.GetFirstChild("GaugeQuality") as CMlGauge)!;

                var carName = frame.DataAttributeGet("car");

                var validationKey = ConstructValidationFilterKey(carName);

                // if validated or is the default car
                if (validations.Get().ContainsKey(validationKey) || IsDefaultCar(carName))
                {
                    gaugeDifficulty.Color = new Vec3(1, 1, 1);
                    gaugeQuality.Color = new Vec3(1, 1, 1);
                }
                else
                {
                    // otherwise use the impossible red color
                    gaugeDifficulty.Color = new Vec3(1, 0, 0);
                    gaugeQuality.Color = new Vec3(1, 0, 0);
                }

                var filterKey = ConstructRatingFilterKey(carName);

                if (!ratings.Get().ContainsKey(filterKey))
                {
                    gaugeDifficulty.Ratio = 0;
                    gaugeQuality.Ratio = 0;
                }
                else
                {
                    var rating = ratings.Get()[filterKey];

                    if (rating.Difficulty < 0)
                    {
                        AnimMgr.Add(gaugeDifficulty, "<gauge ratio=\"0\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
                    }
                    else
                    {
                        AnimMgr.Add(gaugeDifficulty, $"<gauge ratio=\"{rating.Difficulty * .6f + .4f}\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
                    }

                    if (rating.Quality < 0)
                    {
                        AnimMgr.Add(gaugeQuality, "<gauge ratio=\"0\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
                    }
                    else
                    {
                        AnimMgr.Add(gaugeQuality, $"<gauge ratio=\"{rating.Quality * .6f + .4f}\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
                    }
                }

                var quadStar = (frame.GetFirstChild("QuadStar") as CMlQuad)!;
                quadStar.Visible = stars.Get().ContainsKey(filterKey);

                var labelSkillpoints = (frame.GetFirstChild("LabelSkillpoints") as CMlLabel);
                var labelActivityPoints = (frame.GetFirstChild("LabelActivityPoints") as CMlLabel);

                if (labelSkillpoints is not null)
                {
                    if (Skillpoints.ContainsKey(validationKey))
                    {
                        var skillpoints = Skillpoints[validationKey];
                        labelSkillpoints.SetText(FormatNumberSpace(skillpoints));
                        labelSkillpoints.Show();
                    }
                    else
                    {
                        labelSkillpoints.Hide();
                    }
                }

                if (labelActivityPoints is not null)
                {
                    if (ActivityPoints.ContainsKey(validationKey))
                    {
                        var activityPoints = ActivityPoints[validationKey];
                        labelActivityPoints.SetText(FormatNumberSpace(activityPoints));
                        labelActivityPoints.Show();
                    }
                    else
                    {
                        labelActivityPoints.Hide();
                    }
                }
            }

            PrevRatingsUpdatedAt = ratingsUpdatedAt.Get();
        }

        // every second, update total time from persistent
        if (IsMenuOpen && (GameTime / 100) != (PrevGameTime / 100))
        {
            var persistent_EnvimixTotalTime = Persistent<Dictionary<string, int>>.For(Map);
            if (persistent_EnvimixTotalTime.Get().Count > 0)
            {
                foreach (var control in FrameInnerVehicles.Controls)
                {
                    var frame = (control as CMlFrame)!;

                    var carName = frame.DataAttributeGet("car");

                    var controlTotalTime = frame.GetFirstChild("LabelTotalTime");

                    if (persistent_EnvimixTotalTime.Get().ContainsKey(carName))
                    {
                        (controlTotalTime as CMlLabel)!.Value = TimeLib.FormatDelta("0", persistent_EnvimixTotalTime.Get()[carName].ToString(), TimeLib.EDurationFormats.Abbreviated);
                        controlTotalTime.Show();
                    }
                    else
                    {
                        controlTotalTime.Hide();
                    }
                }
            }

            PrevGameTime = GameTime;
        }

        if (FrameModeHelp.Visible)
        {
            LabelModeHelpName.Value = Playground.ServerInfo.ModeName;
            LabelModeHelpDescription.Value = ModeHelp;
        }

        /*if (validationsUpdatedAt.Get() != PrevValidationsUpdatedAt)
        {
            PrevValidationsUpdatedAt = validationsUpdatedAt.Get();
        }*/

        var currentFilterKey = ConstructValidationFilterKey(car.Get());

        if (IsDefaultCar(car.Get()))
        {
            SetValidator(Map.MapInfo.AuthorNickName, "", "");

            if (Map.MapInfo.AuthorNickName == "")
            {
                if (IsExplore())
                {
                    var originalMapAuthorNickName = Metadata<string>.For(Map);
                    if (originalMapAuthorNickName.Get() != "")
                    {
                        SetValidator(originalMapAuthorNickName.Get(), "", "");
                    }
                    else
                    {
                        SetValidator("$aaa[unknown]", "", "");
                    }
                }
                else
                {
                    SetValidator("$aaa[unknown]", "", "");
                }
            }
        }
        else if (validations.Get().ContainsKey(currentFilterKey))
        {
            var validation = validations.Get()[currentFilterKey];
            SetValidator(validation.User.Nickname, validation.DrivenAt, validation.User.Login);
        }
        else if (validationsUpdatedAt.Get() == 0)
        {
            SetValidator("$aaa[unknown]", "", "");
        }
        else
        {
            SetValidator("$aaanobody", "", "");
        }

        if (HoldRecordsScrollbar && MouseLeftButton)
        {
            var newY = MathLib.Clamp(MouseY - HoldRecordsScrollbarPos, (float)QuadRecordsScrollbar.Size.Y - 55.25f, 0);

            var targetScrollOffset = newY / ((float)QuadRecordsScrollbar.Size.Y - 55.25f) * (float)FrameOuterGhosts.ScrollMax.Y;
            var stepIndex = MathLib.NearestInteger((float)targetScrollOffset / 5.5f);
            var steppedScrollOffset = stepIndex * 5.5f;

            steppedScrollOffset = MathLib.Clamp(steppedScrollOffset, 0f, (float)FrameOuterGhosts.ScrollMax.Y);

            if (FrameOuterGhosts.ScrollMax.Y > 0)
            {
                QuadRecordsScrollbar.RelativePosition_V3.Y = -(steppedScrollOffset / FrameOuterGhosts.ScrollMax.Y) * (55.25f - QuadRecordsScrollbar.Size.Y);
            }

            FrameOuterGhosts.ScrollOffset.Y = steppedScrollOffset;
        }
        else if (HoldRecordsScrollbar)
        {
            if (ScrollbarRecordsMouseOut)
            {
                AnimMgr.Add(QuadRecordsScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
                ScrollbarRecordsMouseOut = false;
            }
            HoldRecordsScrollbar = false;
        }

        if (FrameOuterGhosts.ScrollOffset.Y != PrevGhostsScrollY)
        {
            PrevGhostsScrollY = (float)FrameOuterGhosts.ScrollOffset.Y;
            FrameGhosts.RelativePosition_V3.Y = -PrevGhostsScrollY;

            if (CurrentZoneIndex == -1)
            {
                UpdateLocalGhosts();
            }
            else
            {
                UpdateRecords();
            }
        }

        // to refresh the leaderboard when a new record is driven
        if (GhostToUpload != PrevGhostToUpload)
        {
            if (GhostToUpload)
            {
                // Exit is blocked until the upload finishes
                QuadButtonExitBg.ModulateColor = new Vec3(0.125f, 0.125f, 0.125f);
            }
            else
            {
                QuadButtonExitBg.ModulateColor = new Vec3(1, 0, 0);

                var filter = GetFilter();
                var filterKey = ConstructFilterKey(filter);
                EnvimaniaFinishedRecordsRequests.Remove(filterKey);
                RequestCurrentZoneRecords(true);
            }
            PrevGhostToUpload = GhostToUpload;
        }

        var forceQuit = Netread<bool>.For(Playground.Teams[0]);
        if (forceQuit.Get())
        {
            CloseInGameMenu(CTmMlScriptIngame.EInGameMenuResult.Quit);
        }

        ImmutableArray<CTaskResult_Ghost> downloadTasksToRemove = new();

        foreach (var (ghostTask, replayFile) in DownloadGhostTasks)
        {
            if (ghostTask.IsProcessing)
            {
                continue;
            }

            if (ghostTask.HasSucceeded)
            {
                Log($"Ghost download succeeded: {replayFile}");

                SaveReplayTasks[DataFileMgr.Replay_Save(replayFile, Map, ghostTask.Ghost)] = replayFile;
            }
            else
            {
                Log($"Ghost download failed: {replayFile}");
            }

            downloadTasksToRemove.Add(ghostTask);
        }

        foreach (var ghostTask in downloadTasksToRemove)
        {
            DownloadGhostTasks.Remove(ghostTask);
            DataFileMgr.TaskResult_Release(ghostTask.Id);
        }

        ImmutableArray<CTaskResult> saveReplayTasksToRemove = new();

        foreach (var (saveReplayTask, saveReplayFile) in SaveReplayTasks)
        {
            if (saveReplayTask.IsProcessing)
            {
                continue;
            }

            if (saveReplayTask.HasSucceeded)
            {
                Log($"Replay save succeeded: {saveReplayFile}");
                DownloadedReplayFiles.Add(saveReplayFile);
            }
            else
            {
                Log($"Replay save failed: {saveReplayFile}");
            }

            saveReplayTasksToRemove.Add(saveReplayTask);
        }

        foreach (var saveReplayTask in saveReplayTasksToRemove)
        {
            SaveReplayTasks.Remove(saveReplayTask);
            DataFileMgr.TaskResult_Release(saveReplayTask.Id);
        }

        if (RemoveRecordRequest is not null && RemoveRecordRequest.IsCompleted)
        {
            if (RemoveRecordRequest.StatusCode == 200)
            {
                Log("Record removal/revertion succeeded.");
                RefreshRecords();
            }
            else
            {
                Log($"Record removal/revertion failed (status code: {RemoveRecordRequest.StatusCode})");
            }
            Http.Destroy(RemoveRecordRequest);
            RemoveRecordRequest = null;
        }

        if (SuperMedalsRequest is not null && SuperMedalsRequest.IsCompleted)
        {
            if (SuperMedalsRequest.StatusCode == 200)
            {
                Dictionary<string, SSuperMedals> superMedals = new();
                superMedals.FromJson(SuperMedalsRequest.Result);

                if (superMedals.ContainsKey(Map.MapInfo.MapUid))
                {
                    SuperMedals = superMedals[Map.MapInfo.MapUid];
                }
            }
            Http.Destroy(SuperMedalsRequest);
            SuperMedalsRequest = null;

            SetupMedals();
        }

        FrameTheoreticalMedal.Visible = car.Get() != MapPlayerModelName;

        QuadMedal.Visible = bestRaceTime > 0 && bestRaceTime <= Map.MapInfo.TMObjective_BronzeTime && Map.MapInfo.TMObjective_BronzeTime > 0;
        if (QuadMedal.Visible)
        {
            LabelPbTime.RelativePosition_V3.X = 29;

            if (car.Get() == MapPlayerModelName)
            {
                QuadMedal.Opacity = 1;
            }
            else if (MedalHovered)
            {
                QuadMedal.Opacity = 0.8f;
            }
            else
            {
                QuadMedal.Opacity = 0.4f;
            }

            var duck = SuperMedals.Duck;
            var superNadeo = SuperMedals.STM;
            var superGold = 0;
            var superSilver = 0;
            var superBronze = 0;
            if (superNadeo != 0)
            {
                superGold = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.125f);
                superSilver = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.25f);
                superBronze = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.5f);
            }

            if (duck != 0 && bestRaceTime <= duck)
            {
                QuadMedal.ImageUrl = "file://Media/Images/Medals/duck.png";
                QuadMedal.Substyle = "";
            }
            else if (superNadeo != 0 && bestRaceTime <= superNadeo)
            {
                QuadMedal.ImageUrl = "file://Media/Images/Medals/stm.png";
                QuadMedal.Substyle = "";
            }
            else if (superGold != 0 && bestRaceTime <= superGold)
            {
                QuadMedal.ImageUrl = "file://Media/Images/Medals/supergold.png";
                QuadMedal.Substyle = "";
            }
            else if (superSilver != 0 && bestRaceTime <= superSilver)
            {
                QuadMedal.ImageUrl = "file://Media/Images/Medals/supersilver.png";
                QuadMedal.Substyle = "";
            }
            else if (superBronze != 0 && bestRaceTime <= superBronze)
            {
                QuadMedal.ImageUrl = "file://Media/Images/Medals/superbronze.png";
                QuadMedal.Substyle = "";
            }
            else if (bestRaceTime <= Map.MapInfo.TMObjective_AuthorTime)
            {
                QuadMedal.ImageUrl = "";
                QuadMedal.Substyle = "MedalNadeo";
            }
            else if (bestRaceTime <= Map.MapInfo.TMObjective_GoldTime)
            {
                QuadMedal.ImageUrl = "";
                QuadMedal.Substyle = "MedalGold";
            }
            else if (bestRaceTime <= Map.MapInfo.TMObjective_SilverTime)
            {
                QuadMedal.ImageUrl = "";
                QuadMedal.Substyle = "MedalSilver";
            }
            else if (bestRaceTime <= Map.MapInfo.TMObjective_BronzeTime)
            {
                QuadMedal.ImageUrl = "";
                QuadMedal.Substyle = "MedalBronze";
            }
            else
            {
                QuadMedal.ImageUrl = "";
                QuadMedal.Substyle = "";
            }
        }
        else
        {
            LabelPbTime.RelativePosition_V3.X = 35;
        }

        CMlFrame? highestBeatenMedal = null;

        if (bestRaceTime > 0)
        {
            // Pass 1: Find the highest medal the player has beaten
            for (var i = 0; i < FrameMedals.Controls.Count; i++)
            {
                var medalFrame = (FrameMedals.Controls[i] as CMlFrame)!;
                if (!medalFrame.Visible) continue;

                var medalTime = TextLib.ToInteger(medalFrame.DataAttributeGet("medal"));

                // Because we check from hardest to easiest, the first one we beat
                // is our highest earned medal.
                if (bestRaceTime <= medalTime)
                {
                    highestBeatenMedal = medalFrame;
                    break; // Stop looking once we find the highest earned
                }
            }
        }

        // Pass 2: Apply Visibility
        for (var i = 0; i < FrameMedals.Controls.Count; i++)
        {
            var medalFrame = (FrameMedals.Controls[i] as CMlFrame)!;
            if (!medalFrame.Visible) continue;

            var quad = medalFrame.GetFirstChild("QuadCurrentMedal");

            // This turns the highest beaten medal ON, and turns all others OFF.
            // If the player hasn't beaten ANY medals, highestBeatenMedal is null, 
            // and this safely sets all quads to false.
            quad.Visible = (medalFrame == highestBeatenMedal);
        }
    }
}
