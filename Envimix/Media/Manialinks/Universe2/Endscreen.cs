using System.Collections.Immutable;

namespace Envimix.Media.Manialinks.Universe2;

public class Endscreen : CTmMlScriptIngame, IContext
{
    public struct SGame
    {
        public string name;
    }

    public struct SChannel
    {
        public string Id;
        public string Name;
        public int Position;
    }

    public struct SMember
    {
        //public string id;
        public string Username;
        public string Discriminator;
        public string Avatar;
        public string Status;
        public string AvatarUrl;
        public SGame Game;
    }

    public struct SWidget
    {
        public string Id;
        public string Name;
        public IList<SChannel> Channels;
        public IList<SMember> Members;
        public int PresenceCount;

        public string Message;
        public int Code;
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

    public struct SEnvimaniaRecordsFilter
    {
        public string Car;
        public int Gravity;
        public int Laps;
        public string Type;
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

    public struct SSuperMedals
    {
        public int Duck;
        public int STM;
        // checkpoint times (finish included) per medal name, e.g. "Gold", "SuperBronze", "STM", "Duck"; any medal can be missing
        public Dictionary<string, IList<int>> Checkpoints;
    }

    [ManialinkControl] public required CMlFrame FrameEndscreenInfo;
    [ManialinkControl] public required CMlQuad QuadBlur;
    [ManialinkControl] public required CMlQuad QuadContinue;
    [ManialinkControl] public required CMlFrame FrameTime;
    [ManialinkControl] public required CMlFrame FrameScore;
    [ManialinkControl] public required CMlFrame FrameLeaderboardInfo;
    [ManialinkControl] public required CMlFrame FrameContinue;
    [ManialinkControl] public required CMlFrame FrameLabelMapName;
    [ManialinkControl] public required CMlFrame FrameLabelCar;
    [ManialinkControl] public required CMlLabel LabelAuthor;
    [ManialinkControl] public required CMlLabel LabelEnvironment;
    [ManialinkControl] public required CMlQuad QuadEnvironment;
    [ManialinkControl] public required CMlLabel LabelTime;
    [ManialinkControl] public required CMlFrame FrameLeaderboard;
    [ManialinkControl] public required CMlFrame FrameLeaderboardContents;
    [ManialinkControl] public required CMlQuad QuadLoadingLeaderboard;
    [ManialinkControl] public required CMlLabel LabelLeaderboardError;
    [ManialinkControl] public required CMlFrame FramePersonalRecord;
    [ManialinkControl] public required CMlFrame FrameEvent;
    [ManialinkControl] public required CMlLabel LabelEvent;
    [ManialinkControl] public required CMlFrame FrameDelta;
    [ManialinkControl] public required CMlQuad QuadDelta;
    [ManialinkControl] public required CMlLabel LabelDelta;
    [ManialinkControl] public required CMlLabel LabelSkillpoints;
    [ManialinkControl] public required CMlLabel LabelActivityPoints;
    [ManialinkControl] public required CMlLabel LabelSkillpointsDelta;
    [ManialinkControl] public required CMlLabel LabelActivityPointsDelta;

    [ManialinkControl] public required CMlLabel LabelDiscordName;
    [ManialinkControl] public required CMlFrame FrameDiscord;
    [ManialinkControl] public required CMlLabel LabelDiscordMemberCount;
    [ManialinkControl] public required CMlFrame FrameDiscordUser1;
    [ManialinkControl] public required CMlFrame FrameDiscordUser2;
    [ManialinkControl] public required CMlQuad QuadButtonDiscord;

    [ManialinkControl] public required CMlQuad QuadZone;
    [ManialinkControl] public required CMlLabel LabelZone;

    [ManialinkControl] public required CMlFrame FrameMedals;
    [ManialinkControl] public required CMlQuad QuadMedalBronze;
    [ManialinkControl] public required CMlQuad QuadMedalSilver;
    [ManialinkControl] public required CMlQuad QuadMedalGold;
    [ManialinkControl] public required CMlQuad QuadMedalNadeo;
    [ManialinkControl] public required CMlQuad QuadMedalSuperBronze;
    [ManialinkControl] public required CMlQuad QuadMedalSuperSilver;
    [ManialinkControl] public required CMlQuad QuadMedalSuperGold;
    [ManialinkControl] public required CMlQuad QuadMedalSuperNadeo;
    [ManialinkControl] public required CMlQuad QuadMedalDuck;

    public bool ReceiveBronze;
    public bool ReceiveSilver;
    public bool ReceiveGold;
    public bool ReceiveNadeo;
    public bool ReceiveSuperBronze;
    public bool ReceiveSuperSilver;
    public bool ReceiveSuperGold;
    public bool ReceiveSuperNadeo;
    public bool ReceiveDuck;

    public bool ReceivedBronze;
    public bool ReceivedSilver;
    public bool ReceivedGold;
    public bool ReceivedNadeo;
    public bool ReceivedSuperBronze;
    public bool ReceivedSuperSilver;
    public bool ReceivedSuperGold;
    public bool ReceivedSuperNadeo;
    public bool ReceivedDuck;

    public int FinishedAt;
    public string PreviousCar = "";
    public CHttpRequest? WidgetRequest;
    public SWidget Widget;
    public int WidgetAt = -1;
    public bool WidgetHover;
    public int WidgetCurrentMember;
    public IList<CMlFrame> FrameDiscordUsers;

    public int ZoneIndex;

    [Netread] public bool GhostToUpload { get; set; }

    [Netread] public SEnvimaniaRecordsResponse EndscreenRecordsResponse { get; set; }
    [Netread] public int EndscreenRecordsResponseErrorCode { get; set; }
    [Netread] public int EndscreenRecordsResponseReceivedAt { get; set; }
    public int PreviousEndscreenRecordsResponseReceivedAt;
    public string EventText = "";
    public bool IsPb;
    public int ExpectedSkillpoints;
    public int ExpectedActivityPoints;
    public int CurrentSkillpoints;
    public int CurrentActivityPoints;
    // last values read from the mode, to detect when it updates them
    public int NetSkillpoints;
    public int NetActivityPoints;
    public int StartPointChangeAt = -1;
    public int BestTime = -1;
    public CHttpRequest? SuperMedalsRequest;

    public CAudioSource AudioClick;
    public CAudioSource AudioBronze;
    public CAudioSource AudioSilver;
    public CAudioSource AudioGold;
    public CAudioSource AudioNadeo;
    public CAudioSource AudioDuck;
    // Distribution branches pick here the environment icons, loaded from Media/Images/Environments/{Environment}{EnvironmentImageVariant}.png
    public string EnvironmentImageVariant = "";

    [Netread] public required Dictionary<string, int> Skillpoints { get; set; }
    [Netread] public required Dictionary<string, int> ActivityPoints { get; set; }

    [Netread] public string MapPlayerModelName { get; set; }

    public required Dictionary<string, SSuperMedals> SuperMedals { get; set; }

    public Endscreen()
    {
        RaceEvent += (e) =>
        {
            switch (e.Type)
            {
                case CTmRaceClientEvent.EType.WayPoint:
                    if (e.IsEndRace && !IsExplore())
                    {
                        FinishedAt = Now;
                        LabelTime.SetText(TimeToTextWithMilli(e.RaceTime));

                        if (BestTime < 0)
                        {
                            IsPb = true;
                            EventText = "Your first finish!";
                            FrameDelta.Hide();
                        }
                        else
                        {
                            var diff = e.RaceTime - BestTime;
                            var formattedDiff = TextLib.FormatReal(diff / 1000f, 3, false, false);

                            if (diff > 0)
                            {
                                IsPb = false;
                                EventText = "";
                                LabelDelta.SetText($"+{formattedDiff}");
                                QuadDelta.Colorize = new Vec3(1, 0.1, 0);
                            }
                            else if (diff < 0)
                            {
                                IsPb = true;
                                EventText = "New personal best!";
                                LabelDelta.SetText(formattedDiff);
                                QuadDelta.Colorize = new Vec3(0, 0.1, 1);
                            }
                            else
                            {
                                IsPb = false;
                                EventText = "Perfect tie!";
                                LabelDelta.SetText(formattedDiff);
                                QuadDelta.Colorize = new Vec3(1, 0, 1);
                            }

                            FrameDelta.Show();
                        }

                        LabelSkillpointsDelta.Hide();
                        LabelActivityPointsDelta.Hide();

                        SetupMedals(e.RaceTime);

                        ShowEndscreen();
                    }
                    break;
                case CTmRaceClientEvent.EType.Respawn:
                    if (e.Player.Score is not null && e.Player.Score.BestRace is not null && e.Player.Score.BestRace.Checkpoints.Count > 0)
                    {
                        BestTime = e.Player.Score.BestRace.Checkpoints[e.Player.Score.BestRace.Checkpoints.Count - 1];
                    }
                    else
                    {
                        BestTime = -1;
                    }
                    break;
            }
        };

        MenuNavigation += (action) =>
        {
            switch (action)
            {
                case CMlScriptEvent.EMenuNavAction.Select:
                    Continue();
                    break;
            }
        };

        QuadContinue.MouseClick += () =>
        {
            Continue();
        };

        QuadButtonDiscord.MouseOver += () =>
        {
            WidgetHover = true;
        };

        QuadButtonDiscord.MouseOut += () =>
        {
            WidgetHover = false;
        };

        QuadButtonDiscord.MouseClick += () =>
        {
            OpenLink("https://discord.gg/Rh23k9jcch", CMlScript.LinkType.ExternalBrowser);
        };

        Input.PadButtonPress += (pad, button, isAutoRepeat, keyCode, keyName) =>
        {
            if (button == CInputManager.EButton.A)
            {
                Continue();
            }
        };

        QuadZone.MouseClick += () =>
        {
            IList<string> zones = TextLib.Split("|", LocalUser.ZonePath);
            if (zones.Count == 0)
            {
                ZoneIndex = 0;
            }
            else
            {
                ZoneIndex = (ZoneIndex + 1) % zones.Count;
            }

            var zone = "World";
            if (zones.Count > 0)
            {
                zone = zones[ZoneIndex];
            }

            LabelZone.SetText("|Zone|" + zone);

            Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 1, 1);

            UpdateLeaderboards(false);
        };

        QuadZone.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };
    }

    CTmMlPlayer GetPlayer()
    {
        if (GUIPlayer is not null)
        {
            return GUIPlayer;
        }

        return InputPlayer;
    }

    bool IsVisible()
    {
        return true;
    }

    bool IsExplore()
    {
        return CurrentServerModeName is "";
    }

    static string TimeToTextWithMilli(int time)
    {
        var formatted = $"{TextLib.TimeToText(time, true)}{MathLib.Abs(time % 10)}";
        if (TextLib.Length(TextLib.Split(".", formatted)[1]) > 3)
            return TextLib.SubString(formatted, 0, TextLib.Length(formatted) - 1);
        return formatted;
    }

    public void Main()
    {
        HideEndscreen();
        FrameEndscreenInfo.Hide();
        SetLeaderboardLoadingState();
        SetSlidingText(FrameLabelMapName, Map.MapInfo.Name);
        LabelAuthor.Value = Map.MapInfo.AuthorNickName;
        LabelEnvironment.Value = Map.CollectionName;
        QuadEnvironment.ChangeImageUrl($"file://Media/Images/Environments/{Map.CollectionName}{EnvironmentImageVariant}.png");

        FrameDiscordUsers = new[] { FrameDiscordUser1, FrameDiscordUser2 };

        Page.GetClassChildren("LOADING", Page.MainFrame, true);

        AudioClick = Audio.CreateSound("file://Media/Sounds/Click.wav");

        AudioBronze = Audio.CreateSound("file://Media/Sounds/medal-bronze.wav");
        AudioBronze.Volume = 0.5f;
        AudioSilver = Audio.CreateSound("file://Media/Sounds/medal-silver.wav");
        AudioSilver.Volume = 0.5f;
        AudioGold = Audio.CreateSound("file://Media/Sounds/medal-gold.wav");
        AudioGold.Volume = 0.5f;
        AudioNadeo = Audio.CreateSound("file://Media/Sounds/medal-author.wav");
        AudioNadeo.Volume = 0.5f;
        AudioDuck = Audio.CreateSound("file://Media/Sounds/duck.ogg");
        AudioDuck.Volume = 1f;

        SuperMedalsRequest = Http.CreateGet("file://Media/Medals.json");

        Wait(() => GetPlayer() is not null);
    }

    private void SetLeaderboardLoadingState()
    {
        FrameLeaderboard.Hide();
        QuadLoadingLeaderboard.Show();
    }

    public void Loop()
    {
        if (FinishedAt != -1)
        {
            MoveSlidingText(FrameLabelMapName, 10, 0.01f);
            MoveSlidingText(FrameLabelCar, 10, -0.01f);

            if (Input.IsKeyPressed(109) || Input.IsKeyPressed(119))
            {
                Continue();
            }
        }

        var car = Netread<string>.For(GetPlayer());

        if (car.Get() != PreviousCar)
        {
            PreviousCar = car.Get();
            SetSlidingText(FrameLabelCar, car.Get());
            SetLeaderboardLoadingState();
            SetPoints(car.Get());
        }
        else
        {
            SyncPoints(car.Get());
        }

        foreach (var control in Page.GetClassChildren_Result)
        {
            if (control.Visible)
            {
                control.RelativeRotation += Period * 0.2f;
            }
        }

        if (WidgetRequest is not null && WidgetRequest.IsCompleted)
        {
            if (WidgetRequest.StatusCode == 200)
            {
                var cleanerResult = ToCleanerJson(WidgetRequest.Result);
                if (Widget.FromJson(cleanerResult))
                {
                }
                else
                {
                    // it's fairly common for the json to not parse entirely lol
                }
                WidgetAt = Now;
            }
            Http.Destroy(WidgetRequest);
            WidgetRequest = null;
        }

        if (SuperMedalsRequest is not null && SuperMedalsRequest.IsCompleted)
        {
            if (SuperMedalsRequest.StatusCode == 200)
            {
                SuperMedals.FromJson(SuperMedalsRequest.Result);
            }
            Http.Destroy(SuperMedalsRequest);
            SuperMedalsRequest = null;
        }

        if (EndscreenRecordsResponseReceivedAt != PreviousEndscreenRecordsResponseReceivedAt)
        {
            UpdateLeaderboards(true);
            PreviousEndscreenRecordsResponseReceivedAt = EndscreenRecordsResponseReceivedAt;
        }

        AnimateWidget();
        AnimatePoints();
        AnimateMedals();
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

    private int GetNetSkillpoints(string car)
    {
        var validationFilterKey = ConstructValidationFilterKey(car);
        if (Skillpoints.ContainsKey(validationFilterKey))
        {
            return Skillpoints[validationFilterKey];
        }
        return 0;
    }

    private int GetNetActivityPoints(string car)
    {
        var validationFilterKey = ConstructValidationFilterKey(car);
        if (ActivityPoints.ContainsKey(validationFilterKey))
        {
            return ActivityPoints[validationFilterKey];
        }
        return 0;
    }

    private void SetPoints(string car)
    {
        NetSkillpoints = GetNetSkillpoints(car);
        NetActivityPoints = GetNetActivityPoints(car);
        CurrentSkillpoints = NetSkillpoints;
        CurrentActivityPoints = NetActivityPoints;

        ExpectedSkillpoints = CurrentSkillpoints;
        ExpectedActivityPoints = CurrentActivityPoints;
        LabelSkillpoints.SetText(FormatNumberSpace(CurrentSkillpoints));
        LabelActivityPoints.SetText(FormatNumberSpace(CurrentActivityPoints));
    }

    // the mode fills the points only after the map info response arrives, which is usually after the car is set,
    // so keep the baseline in sync outside of the endscreen, otherwise the next finish animates from 0
    private void SyncPoints(string car)
    {
        if (FinishedAt != -1 || StartPointChangeAt != -1)
        {
            return;
        }

        if (GetNetSkillpoints(car) == NetSkillpoints && GetNetActivityPoints(car) == NetActivityPoints)
        {
            return;
        }

        SetPoints(car);
    }

    private void ResetMedal(CMlQuad medal, bool alreadyEarned)
    {
        // Continue can interrupt the animation while the quad is still scaled and rotated.
        medal.RelativeScale = 1;
        medal.RelativeRotation = 0;
        if (alreadyEarned)
        {
            medal.Opacity = 1;
        }
        else
        {
            medal.Opacity = 0;
        }
    }

    private void SetupMedals(int newBestTime)
    {
        var car = Netread<string>.For(GetPlayer());
        var isDefaultCar = MapPlayerModelName == car.Get();

        FrameMedals.Visible = isDefaultCar;

        if (!isDefaultCar)
        {
            return;
        }

        // test
        //ReceiveBronze = true;
        //ReceiveSilver = true;
        //ReceiveGold = true;
        //ReceiveNadeo = true;
        //ReceiveSuperBronze = true;
        //ReceiveSuperSilver = true;
        //ReceiveSuperGold = true;
        //ReceiveSuperNadeo = true;
        //ReceiveDuck = true;
        //QuadMedalBronze.Opacity = 0;
        //QuadMedalSilver.Opacity = 0;
        //QuadMedalGold.Opacity = 0;
        //QuadMedalNadeo.Opacity = 0;
        //QuadMedalSuperBronze.Opacity = 0;
        //QuadMedalSuperSilver.Opacity = 0;
        //QuadMedalSuperGold.Opacity = 0;
        //QuadMedalSuperNadeo.Opacity = 0;
        //QuadMedalDuck.Opacity = 0;
        //return;
        //

        ReceivedBronze = false;
        ReceivedSilver = false;
        ReceivedGold = false;
        ReceivedNadeo = false;
        ReceivedSuperBronze = false;
        ReceivedSuperSilver = false;
        ReceivedSuperGold = false;
        ReceivedSuperNadeo = false;
        ReceivedDuck = false;

        ResetMedal(QuadMedalBronze, BestTime != -1 && BestTime <= Map.MapInfo.TMObjective_BronzeTime);
        ResetMedal(QuadMedalSilver, BestTime != -1 && BestTime <= Map.MapInfo.TMObjective_SilverTime);
        ResetMedal(QuadMedalGold, BestTime != -1 && BestTime <= Map.MapInfo.TMObjective_GoldTime);
        ResetMedal(QuadMedalNadeo, BestTime != -1 && BestTime <= Map.MapInfo.TMObjective_AuthorTime);

        ReceiveBronze = newBestTime <= Map.MapInfo.TMObjective_BronzeTime && (BestTime > Map.MapInfo.TMObjective_BronzeTime || BestTime == -1);
        ReceiveSilver = newBestTime <= Map.MapInfo.TMObjective_SilverTime && (BestTime > Map.MapInfo.TMObjective_SilverTime || BestTime == -1);
        ReceiveGold = newBestTime <= Map.MapInfo.TMObjective_GoldTime && (BestTime > Map.MapInfo.TMObjective_GoldTime || BestTime == -1);
        ReceiveNadeo = newBestTime <= Map.MapInfo.TMObjective_AuthorTime && (BestTime > Map.MapInfo.TMObjective_AuthorTime || BestTime == -1);

        if (!SuperMedals.ContainsKey(Map.MapInfo.MapUid) || SuperMedals[Map.MapInfo.MapUid].STM <= 0)
        {
            ResetMedal(QuadMedalSuperBronze, false);
            ResetMedal(QuadMedalSuperSilver, false);
            ResetMedal(QuadMedalSuperGold, false);
            ResetMedal(QuadMedalSuperNadeo, false);
            ResetMedal(QuadMedalDuck, false);

            ReceiveSuperBronze = false;
            ReceiveSuperSilver = false;
            ReceiveSuperGold = false;
            ReceiveSuperNadeo = false;
            ReceiveDuck = false;

            return;
        }

        var superMedals = SuperMedals[Map.MapInfo.MapUid];

        var duck = superMedals.Duck;
        var superNadeo = superMedals.STM;
        var superGold = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.125f);
        var superSilver = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.25f);
        var superBronze = superNadeo - MathLib.FloorInteger((superNadeo - Map.MapInfo.TMObjective_AuthorTime) * 0.5f);

        ResetMedal(QuadMedalSuperBronze, BestTime != -1 && BestTime <= superBronze);
        ResetMedal(QuadMedalSuperSilver, BestTime != -1 && BestTime <= superSilver);
        ResetMedal(QuadMedalSuperGold, BestTime != -1 && BestTime <= superGold);
        ResetMedal(QuadMedalSuperNadeo, BestTime != -1 && BestTime <= superNadeo);
        ResetMedal(QuadMedalDuck, BestTime != -1 && BestTime <= duck);

        ReceiveSuperBronze = newBestTime <= superBronze && (BestTime > superBronze || BestTime == -1);
        ReceiveSuperSilver = newBestTime <= superSilver && (BestTime > superSilver || BestTime == -1);
        ReceiveSuperGold = newBestTime <= superGold && (BestTime > superGold || BestTime == -1);
        ReceiveSuperNadeo = newBestTime <= superNadeo && (BestTime > superNadeo || BestTime == -1);
        ReceiveDuck = newBestTime <= duck && (BestTime > duck || BestTime == -1);
    }

    void ShowEndscreen()
    {
        FrameEndscreenInfo.RelativePosition_V3.X = -40;
        FrameEndscreenInfo.RelativeScale = 1;
        AnimMgr.Add(FrameEndscreenInfo, "<frame pos=\"0 0\" hidden=\"0\" />", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(QuadBlur, "<quad scale=\"1\" hidden=\"0\" />", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameTime, "<frame pos=\"0 0\" />", Now + 200, 600, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameScore, "<frame pos=\"0 0\" />", Now + 200, 500, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(FrameLeaderboardInfo, "<frame pos=\"0 0\" />", Now + 200, 400, CAnimManager.EAnimManagerEasing.QuadOut);
        FrameContinue.RelativeScale = 1;
        AnimMgr.Add(FrameContinue, "<frame pos=\"0 0\" />", Now + 600, 500, CAnimManager.EAnimManagerEasing.QuadOut);

        //WidgetRequest = Http.CreateGet($"https://discord.com/api/guilds/1324043936204980234/widget.json");
    }

    void HideEndscreen()
    {
        FinishedAt = -1;
        AnimMgr.Add(QuadBlur, "<quad scale=\"0\" hidden=\"1\" />", 500, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameEndscreenInfo, "<frame pos=\"-10 0\" scale=\"0.2\" hidden=\"1\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameTime, "<frame pos=\"140 0\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameScore, "<frame pos=\"140 0\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameLeaderboardInfo, "<frame pos=\"-70 0\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameContinue, "<frame pos=\"0 21\" scale=\"0\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);
        AnimMgr.Add(FrameEvent, "<frame pos=\"0 -8\" />", 250, CAnimManager.EAnimManagerEasing.QuadIn);

        EventText = "";
    }

    private void Continue()
    {
        if (FinishedAt == -1 || Now - FinishedAt < 500)
        {
            return;
        }

        AudioClick.Play();

        FinishedAt = -1;
        SendCustomEvent("EndscreenContinue", new[] { "" });
        HideEndscreen();
    }

    private static string GetFullZone(IList<string> zones, int index)
    {
        var zone = zones[0];

        for (var i = 0; i < zones.Count - 1; i++)
        {
            if (i == index)
            {
                break;
            }

            zone = $"{zone}|{zones[i + 1]}";
        }

        return zone;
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

    private void UpdateLeaderboards(bool updateResults)
    {
        QuadLoadingLeaderboard.Hide();

        if (EndscreenRecordsResponseErrorCode != 0)
        {
            if (EndscreenRecordsResponseErrorCode == 10006)
            {
                LabelLeaderboardError.SetText("offline mode");
            }
            else
            {
                LabelLeaderboardError.SetText($"error {EndscreenRecordsResponseErrorCode}");
            }
            LabelLeaderboardError.Show();
            FrameLeaderboard.Hide();
        }

        FrameLeaderboard.Show();

        IList<string> zones = TextLib.Split("|", LocalUser.ZonePath);
        var zone = "World";
        if (zones.Count > 0)
        {
            zone = GetFullZone(zones, ZoneIndex);
            QuadZone.Show();
        }
        else
        {
            QuadZone.Hide();
        }

        var index = 0;
        var rankIndex = 0;
        var prevTime = -1;
        var rankOffset = 0;

        var pbIsWorldRecord = false;
        var pbRankFromVisibleLb = 0;

        var records = EndscreenRecordsResponse.Records;

        foreach (var control in FrameLeaderboardContents.Controls)
        {
            if (control is not CMlFrame frame)
            {
                continue;
            }

            if (records.Length <= index)
            {
                frame.Hide();
                continue;
            }

            var record = records[index];

            if (zone != "World")
            {
                while (!TextLib.StartsWith(zone, record.User.Zone))
                {
                    index += 1;
                    if (index >= records.Length)
                    {
                        frame.Hide();
                        break;
                    }
                    record = records[index];
                }

                if (index >= records.Length)
                {
                    continue;
                }
            }

            var labelRecord = (frame.GetFirstChild("LabelRecord") as CMlLabel)!;
            var labelNickname = (frame.GetFirstChild("LabelNickname") as CMlLabel)!;
            var quadHighlight = (frame.GetFirstChild("QuadHighlight") as CMlQuad)!;

            if (prevTime == record.Time)
            {
                rankOffset += 1;
            }
            else
            {
                prevTime = record.Time;
                rankOffset = 0;
            }

            labelRecord.SetText($"{TextLib.FormatInteger(rankIndex + 1 - rankOffset, 2)}  {TimeToTextWithMilli(record.Time)}");
            labelNickname.SetText(record.User.Nickname);
            labelNickname.RelativePosition_V3.X = labelRecord.ComputeWidth(labelRecord.Value) - 3f;

            frame.Show();

            if (record.User.Login == GetPlayer().User.Login)
            {
                if (rankIndex == 0)
                {
                    pbIsWorldRecord = true;
                }

                quadHighlight.Show();
                if (IsPb)
                {
                    quadHighlight.Opacity = 0.6f;
                    AnimMgr.Add(quadHighlight, "<quad opacity=\"0.2\" />", 200, CAnimManager.EAnimManagerEasing.QuadInOut);
                }
                pbRankFromVisibleLb = rankIndex + 1 - rankOffset;
            }
            else
            {
                quadHighlight.Hide();
            }

            index += 1;
            rankIndex += 1;
        }

        var pbTime = -1;

        if (GetPlayer().Score is not null && GetPlayer().Score.BestRace is not null)
        {
            pbTime = GetPlayer().Score.BestRace.Time;
        }

        if (pbTime <= 0 && EndscreenRecordsResponseErrorCode == 0)
        {
            foreach (var record in records)
            {
                if (record.Time > 0 && record.User.Login == GetPlayer().User.Login)
                {
                    pbTime = record.Time;
                    break;
                }
            }
        }

        var pbCounting = true;
        var pbRankCounter = 0;
        var pbSkillpointRankCounter = 0;
        var totalRecCount = 0;

        var skillpoints = EndscreenRecordsResponse.Skillpoints;

        for (var i = 0; i < skillpoints.Length / 2; i++)
        {
            var time = skillpoints[i * 2];
            var count = skillpoints[i * 2 + 1];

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

        var labelPbRecord = (FramePersonalRecord.GetFirstChild("LabelRecord") as CMlLabel)!;
        var labelPbNickname = (FramePersonalRecord.GetFirstChild("LabelNickname") as CMlLabel)!;
        var quadPbHighlight = (FramePersonalRecord.GetFirstChild("QuadHighlight") as CMlQuad)!;
        quadPbHighlight.Opacity = 0.2f;

        if (pbTime <= 0)
        {
            labelPbRecord.SetText("??  -:--.---");
        }
        else if (EndscreenRecordsResponseErrorCode != 0)
        {
            labelPbRecord.SetText($"??  {TimeToTextWithMilli(pbTime)}");
        }
        else if (zone == "World")
        {
            labelPbRecord.SetText($"{TextLib.FormatInteger(pbRankCounter + 1, 2)}  {TimeToTextWithMilli(pbTime)}");
        }
        else if (pbRankFromVisibleLb == 0)
        {
            labelPbRecord.SetText($"??  {TimeToTextWithMilli(pbTime)}");
        }
        else
        {
            labelPbRecord.SetText($"{TextLib.FormatInteger(pbRankFromVisibleLb, 2)}  {TimeToTextWithMilli(pbTime)}");
        }
        labelPbNickname.SetText(GetPlayer().User.Name);
        labelPbNickname.RelativePosition_V3.X = labelPbRecord.ComputeWidth(labelPbRecord.Value) - 3f;

        if (!updateResults)
        {
            return;
        }

        var car = Netread<string>.For(GetPlayer());
        var isDefaultCar = MapPlayerModelName == car.Get();

        if (EndscreenRecordsResponseErrorCode == 0 && pbTime > 0)
        {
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
            Log($"Skillpoints calculation: ({totalRecCount} - {pbSkillpointRankCounter}) * 100 / {pbSkillpointRankCounter} = {skillpointsReal} (ceiling: {ceilingSkillpoints})");

            var wr = pbTime;
            if (records.Length > 0 && records[0].Time > 0)
            {
                // A faster local PB is the best known time while the leaderboard catches up.
                wr = MathLib.Min(pbTime, records[0].Time);
            }
            var wrPb = wr * 1f / pbTime;
            var exponent = MathLib.Max(0, totalRecCount) * (wrPb - 1f);
            var activityPointsReal = 0f;
            if (exponent >= -8f)
            {
                // Smaller values round to zero points.
                activityPointsReal = 1000 * MathLib.Exp(exponent);
            }
            var activityPoints = MathLib.NearestInteger(activityPointsReal);

            Log($"Activity points calculation: 1000 * exp({totalRecCount} * ({wr} / {pbTime} - 1)) = {activityPointsReal} (nearest: {activityPoints})");

            if (!isDefaultCar && EndscreenRecordsResponse.Validation.Length > 0)
            {
                var validation = EndscreenRecordsResponse.Validation[0];
                var titlePackReleaseTimestampInSeconds = GetActivityPointsReleasedAt(car.Get(), EndscreenRecordsResponse.TitlePackReleaseTimestamp);
                if (validation.User.Login == GetPlayer().User.Login && validation.DrivenAt != "" && titlePackReleaseTimestampInSeconds != "")
                {
                    var validationTimestampInSeconds = validation.DrivenAt;
                    var validationAge = TimeLib.GetDelta(validationTimestampInSeconds, titlePackReleaseTimestampInSeconds);
                    var extraActivityPointsReal = 100 + validationAge / 86400f * 10;
                    var extraActivityPointsInt = MathLib.NearestInteger(extraActivityPointsReal);
                    Log($"Extra activity points calculation: 100 + truncate(({validationTimestampInSeconds} - {titlePackReleaseTimestampInSeconds}) / 86400) * 10 = {extraActivityPointsReal} (nearest: {extraActivityPointsInt})");
                    activityPoints += extraActivityPointsInt;
                }
            }

            ExpectedSkillpoints = ceilingSkillpoints;
            ExpectedActivityPoints = activityPoints;

            // somehow this function runs while endscreen is not visible
            // if less than 10 points difference, don't play sound, it will be played during loop
            if (FrameEndscreenInfo.Visible && (MathLib.Abs(ExpectedSkillpoints - CurrentSkillpoints) > 10 || MathLib.Abs(ExpectedActivityPoints - CurrentActivityPoints) > 10))
            {
                for (var i = 0; i < 10; i++)
                {
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.ScoreIncrease, SoundVariant: 0, VolumedB: 0.8f, Delay: i * 100);
                }
            }

            StartPointChangeAt = Now;
        }
        else if (EndscreenRecordsResponseErrorCode != 0)
        {
            ExpectedSkillpoints = -1;
            ExpectedActivityPoints = -1;
            LabelSkillpoints.SetText("?");
            LabelActivityPoints.SetText("?");
        }

        if (IsPb && pbIsWorldRecord)
        {
            EventText = "New world record!";

            if (EndscreenRecordsResponse.Validation.Length > 0 && !isDefaultCar)
            {
                var validation = EndscreenRecordsResponse.Validation[0];
                if (validation.User.Login == GetPlayer().User.Login && validation.Time == pbTime)
                {
                    EventText = "New validation!";
                }
            }
        }

        if (EventText != "")
        {
            LabelEvent.SetText(EventText);
            AnimMgr.Add(FrameEvent, "<frame pos=\"0 0\" />", 500, CAnimManager.EAnimManagerEasing.QuadOut);
        }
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

    private void MoveSlidingText(CMlFrame frame, int distance, float speed)
    {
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

    private void AnimateWidget()
    {
        if (Widget.Code == 50004)
        {
            LabelDiscordName.SetText("$f00WIDGET NOT ENABLED");
            return;
        }

        if (Widget.Id == "")
        {
            return;
        }

        LabelDiscordName.SetText(Widget.Name);

        if (WidgetAt == -1)
        {
            return;
        }

        var time = Now - WidgetAt;

        if (WidgetHover && Widget.Members.Count != 0)
        {
            LabelDiscordName.Hide();
            LabelDiscordMemberCount.Hide();

            foreach (var frame in FrameDiscordUsers)
            {
                frame.Show();
            }

            if (Widget.Members.Count > 1)
            {
                var offset = 0;
                if (time > 3000)
                {
                    offset = 1;
                }

                for (var i = 0; i < FrameDiscordUsers.Count; i++)
                {
                    var frame = FrameDiscordUsers[i];

                    var pos = i;
                    if (pos == 0) pos = i + offset * 2;
                    if (WidgetCurrentMember + pos > Widget.Members.Count - 1) pos = -WidgetCurrentMember;

                    var quadAvatar = (frame.GetFirstChild("QUAD_AVATAR") as CMlQuad)!;
                    var labelUsername = (frame.GetFirstChild("LABEL_USERNAME") as CMlLabel)!;

                    var member = Widget.Members[WidgetCurrentMember + pos];

                    //quadAvatar.ChangeImageUrl(member.AvatarUrl);
                    //quadAvatar.RefreshImages();

                    var username = member.Username;
                    if (username == "") username = "$BBB[unknown]";

                    var StatusColor = "$888";
                    if (member.Status == "idle") StatusColor = "$ff0";
                    else if (member.Status == "online") StatusColor = "$0f0";
                    else if (member.Status == "dnd") StatusColor = "$f00";

                    labelUsername.SetText($"{username} {StatusColor}•");
                }

                FrameDiscordUsers[0].RelativePosition_V3.Y = AnimLib.EaseInOutQuad(time - 2000, 0, 10, 1000) + AnimLib.EaseInOutQuad(time - 2000 - 2000 - 1000, 0, 10, 1000) + offset * -20;
                FrameDiscordUsers[1].RelativePosition_V3.Y = AnimLib.EaseInOutQuad(time - 2000, -10, 10, 1000) + AnimLib.EaseInOutQuad(time - 2000 - 2000 - 1000, 0, 10, 1000);

                if (time > 6000)
                {
                    WidgetAt = Now;

                    WidgetCurrentMember += 2;
                    if (WidgetCurrentMember >= Widget.Members.Count) WidgetCurrentMember = 0;
                }
            }
            else
            {
                // only one member online
            }
        }
        else
        {
            foreach (var frame in FrameDiscordUsers) frame.Hide();

            LabelDiscordName.Show();
            LabelDiscordMemberCount.Show();

            LabelDiscordName.Opacity = AnimLib.EaseOutQuad(time, 0, 1, 300) + AnimLib.EaseOutQuad(time - 2000, 0, -1, 300);
            LabelDiscordMemberCount.Opacity = AnimLib.EaseOutQuad(time - 2000 - 300, 0, 1, 300) + AnimLib.EaseOutQuad(time - 2000 - 2000 - 300, 0, -1, 300);

            if (Widget.PresenceCount > 1) LabelDiscordMemberCount.SetText($"$0f0• $fff{Widget.PresenceCount} members online");
            else if (Widget.PresenceCount == 1) LabelDiscordMemberCount.SetText($"$0f0• $fff{Widget.PresenceCount} member online");
            else LabelDiscordMemberCount.SetText("$888• $fff0 members online");

            if (time > 4600) WidgetAt = Now;
        }
    }

    private string RegexReplace(string _Pattern, string _Text, string _Flags, string _Replacement)
    {
        var Final = _Text;

        var MatchFlags = TextLib.Replace(_Flags, "g", "");

        IList<string> Finds = TextLib.RegexFind(_Pattern, _Text, _Flags);
        for (var i = 0; i < Finds.Count; i++)
        {
            IList<string> Matches = TextLib.RegexMatch(_Pattern, Finds[i], MatchFlags);
            var Replacement = _Replacement;
            for (var j = 0; j < Matches.Count; j++)
                Replacement = TextLib.Replace(Replacement, $"\\{j}", Matches[j]);
            Final = TextLib.Replace(Final, Finds[i], Replacement);
        }

        return Final;
    }

    private string ToCleanerJson(string _Json)
    {
        var Final = _Json;
        var AllKeys = TextLib.RegexFind("\"(.*?)\":(.*?)(,|})", _Json, "g");
        foreach (var Key in AllKeys)
        {
            var PatternPrecise = "\"([a-z])(.*?)\":(.*?)(,|})";

            var MatchFirstLetter = TextLib.RegexMatch(PatternPrecise, Key, "");
            var FirstLetter = TextLib.ToUpperCase(MatchFirstLetter[1]);

            var FixedRest = MatchFirstLetter[2];
            var FindInnerFirstLetters = TextLib.RegexFind("_([a-z])(.*?)", FixedRest, "g");
            foreach (var InnerFirstLetter in FindInnerFirstLetters)
            {
                var MatchInnerFirstLetters = TextLib.RegexMatch("_([a-z])(.*?)", InnerFirstLetter, "");
                var FirstInnerLetter = TextLib.ToUpperCase(MatchInnerFirstLetters[1]);
                FixedRest = TextLib.Replace(FixedRest, InnerFirstLetter, RegexReplace("_([a-z])(.*?)", InnerFirstLetter, "g", $"{FirstInnerLetter}\\2"));
            }

            var Fixed = RegexReplace(PatternPrecise, Key, "g", $"\"{FirstLetter}{FixedRest}\":\\3\\4");
            Final = TextLib.Replace(Final, Key, Fixed);
        }

        return Final;
    }

    public int PrevSkillpointsInAnim;
    public int PrevActivityPointsInAnim;

    private void AnimatePoints()
    {
        var duration = 1000;

        if (StartPointChangeAt == -1)
        {
            return;
        }

        var time = Now - StartPointChangeAt;

        var skillpointsDiff = ExpectedSkillpoints - CurrentSkillpoints;
        var activityPointsDiff = ExpectedActivityPoints - CurrentActivityPoints;

        var skillpoints = MathLib.FloorInteger(AnimLib.EaseOutQuad(time, MathLib.ToReal(CurrentSkillpoints), MathLib.ToReal(skillpointsDiff), duration));
        var activityPoints = MathLib.FloorInteger(AnimLib.EaseOutQuad(time, MathLib.ToReal(CurrentActivityPoints), MathLib.ToReal(activityPointsDiff), duration));

        LabelSkillpoints.SetText(FormatNumberSpace(skillpoints));
        LabelActivityPoints.SetText(FormatNumberSpace(activityPoints));

        if (FrameEndscreenInfo.Visible)
        {
            if (MathLib.Abs(ExpectedSkillpoints - CurrentSkillpoints) > 10 || MathLib.Abs(ExpectedActivityPoints - CurrentActivityPoints) > 10)
            {
                var playSound = false;
                if (skillpoints != PrevSkillpointsInAnim)
                {
                    PrevSkillpointsInAnim = skillpoints;
                    playSound = true;
                }
                if (activityPoints != PrevActivityPointsInAnim)
                {
                    PrevActivityPointsInAnim = activityPoints;
                    playSound = true;
                }
                if (playSound)
                {
                    Audio.PlaySoundEvent(CAudioManager.ELibSound.ScoreIncrease, SoundVariant: 0, VolumedB: 0.8f);
                }
            }
        }

        var noPointDiff = skillpointsDiff == 0 && activityPointsDiff == 0;

        if (time < duration && !noPointDiff)
        {
            return;
        }

        StartPointChangeAt = -1;
        skillpoints = ExpectedSkillpoints;
        activityPoints = ExpectedActivityPoints;
        CurrentSkillpoints = skillpoints;
        CurrentActivityPoints = activityPoints;

        if (skillpointsDiff < 0)
        {
            LabelSkillpointsDelta.SetText(FormatNumberSpace(skillpointsDiff));
        }
        else
        {
            LabelSkillpointsDelta.SetText($"+{FormatNumberSpace(skillpointsDiff)}");
        }

        if (activityPointsDiff < 0)
        {
            LabelActivityPointsDelta.SetText(FormatNumberSpace(activityPointsDiff));
        }
        else
        {
            LabelActivityPointsDelta.SetText($"+{FormatNumberSpace(activityPointsDiff)}");
        }

        LabelSkillpointsDelta.RelativePosition_V3.X = -LabelSkillpoints.ComputeWidth(LabelSkillpoints.Value) - 3;
        LabelActivityPointsDelta.RelativePosition_V3.X = -LabelActivityPoints.ComputeWidth(LabelActivityPoints.Value) - 3;

        LabelSkillpointsDelta.RelativeScale = 0.7f;
        LabelActivityPointsDelta.RelativeScale = 0.7f;
        AnimMgr.Add(LabelSkillpointsDelta, "<label hidden=\"0\" scale=\"1\" />", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(LabelActivityPointsDelta, "<label hidden=\"0\" scale=\"1\" />", 100, CAnimManager.EAnimManagerEasing.QuadOut);

        if (FrameEndscreenInfo.Visible && (skillpointsDiff > 0 || activityPointsDiff > 0))
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.ScoreIncrease, 2, 1f);
        }
    }

    private void AnimateMedals()
    {
        if (!FrameMedals.Visible || FinishedAt == -1)
        {
            return;
        }

        var time = Now - FinishedAt - 800;
        if (ReceiveBronze)
        {
            var ease = AnimLib.EaseInOutQuad(time, 0, 1, 200);
            QuadMedalBronze.Opacity = ease;
            QuadMedalBronze.RelativeScale = 2 - ease;
            QuadMedalBronze.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedBronze && ease >= 0.1f)
            {
                AudioBronze.Play();
                ReceivedBronze = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveSilver)
        {
            var ease = AnimLib.EaseInOutQuad(time - 200, 0, 1, 200);
            QuadMedalSilver.Opacity = ease;
            QuadMedalSilver.RelativeScale = 2 - ease;
            QuadMedalSilver.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedSilver && ease >= 0.1f)
            {
                AudioSilver.Play();
                ReceivedSilver = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveGold)
        {
            var ease = AnimLib.EaseInOutQuad(time - 400, 0, 1, 200);
            QuadMedalGold.Opacity = ease;
            QuadMedalGold.RelativeScale = 2 - ease;
            QuadMedalGold.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedGold && ease >= 0.1f)
            {
                AudioGold.Play();
                ReceivedGold = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveNadeo)
        {
            var ease = AnimLib.EaseInOutQuad(time - 600, 0, 1, 200);
            QuadMedalNadeo.Opacity = ease;
            QuadMedalNadeo.RelativeScale = 2 - ease;
            QuadMedalNadeo.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedNadeo && ease >= 0.1f)
            {
                AudioNadeo.Play();
                ReceivedNadeo = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveSuperBronze)
        {
            var ease = AnimLib.EaseInOutQuad(time - 800, 0, 1, 200);
            QuadMedalSuperBronze.Opacity = ease;
            QuadMedalSuperBronze.RelativeScale = 2 - ease;
            QuadMedalSuperBronze.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedSuperBronze && ease >= 0.1f)
            {
                AudioBronze.Stop();
                AudioBronze.Play();
                ReceivedSuperBronze = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveSuperSilver)
        {
            var ease = AnimLib.EaseInOutQuad(time - 1000, 0, 1, 200);
            QuadMedalSuperSilver.Opacity = ease;
            QuadMedalSuperSilver.RelativeScale = 2 - ease;
            QuadMedalSuperSilver.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedSuperSilver && ease >= 0.1f)
            {
                AudioSilver.Stop();
                AudioSilver.Play();
                ReceivedSuperSilver = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveSuperGold)
        {
            var ease = AnimLib.EaseInOutQuad(time - 1200, 0, 1, 200);
            QuadMedalSuperGold.Opacity = ease;
            QuadMedalSuperGold.RelativeScale = 2 - ease;
            QuadMedalSuperGold.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedSuperGold && ease >= 0.1f)
            {
                AudioGold.Stop();
                AudioGold.Play();
                ReceivedSuperGold = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveSuperNadeo)
        {
            var ease = AnimLib.EaseInOutQuad(time - 1400, 0, 1, 200);
            QuadMedalSuperNadeo.Opacity = ease;
            QuadMedalSuperNadeo.RelativeScale = 2 - ease;
            QuadMedalSuperNadeo.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedSuperNadeo && ease >= 0.1f)
            {
                AudioNadeo.Stop();
                AudioNadeo.Play();
                ReceivedSuperNadeo = true;
            }
        }
        else
        {
            time -= 200;
        }
        if (ReceiveDuck)
        {
            var ease = AnimLib.EaseInOutQuad(time - 1600, 0, 1, 200);
            QuadMedalDuck.Opacity = ease;
            QuadMedalDuck.RelativeScale = 2 - ease;
            QuadMedalDuck.RelativeRotation = -10 * (1 - ease);

            if (!ReceivedDuck && ease >= 0.1f)
            {
                AudioDuck.Play();
                ReceivedDuck = true;
            }
        }
    }
}
