namespace Envimix.Media.Manialinks.Universe2;

public class Targets : CTmMlScriptIngame, IContext
{
    public struct STargetGhost
    {
        public string Nickname;
        public string AvatarUrl;
        public string Car;
        public int Time;
        public IList<int> Checkpoints;
    }

    public struct SSuperMedals
    {
        public int Duck;
        public int STM;
        // checkpoint times (finish included) per medal name, e.g. "Gold", "SuperBronze", "STM", "Duck"; any medal can be missing
        public Dictionary<string, IList<int>> Checkpoints;
    }

    public struct STarget
    {
        public string Name;
        public string ImageUrl;
        public string Style;
        public string Substyle;
        public string Car;
        public int Time;
        public IList<int> Checkpoints;
    }

    [ManialinkControl] public required CMlFrame FrameTargets;

    [Netread] public required IList<STargetGhost> TargetGhosts { get; set; }
    [Netread] public required string MapPlayerModelName { get; set; }
    [Netread] public int FinishedAt { get; set; }
    [Netread] public bool Outro { get; set; }

    // how far each super medal sits from the STM towards the author medal
    public const float SuperGoldRatio = 0.125f;
    public const float SuperSilverRatio = 0.25f;
    public const float SuperBronzeRatio = 0.5f;

    public required Dictionary<string, SSuperMedals> SuperMedals { get; set; }
    public CHttpRequest? SuperMedalsRequest;

    public required IList<STarget> CurrentTargets;
    public required Dictionary<int, int> TargetRanks;
    // per frame instance: index of the bound target (-1 if free) and the rank it is placed at
    public required IList<int> FrameTargetIndices;
    public required IList<int> FrameRanks;

    public bool TargetsDirty = true;
    public bool RankingDirty = true;
    public string PrevTargetGhostsSignature = "";
    public string PrevCar = "";
    public int PrevRaceStartTime = -1;
    public int BestTime = -1;
    public int CheckpointIndex = -1;
    public int CheckpointTime = -1;
    public bool MenuOpen;
    public bool PreviousIsVisible;

    public Targets()
    {
        RaceEvent += (e) =>
        {
            switch (e.Type)
            {
                case CTmRaceClientEvent.EType.WayPoint:
                    Waypoint(e);
                    break;
            }
        };

        PluginCustomEvent += (eventName, eventParams) =>
        {
            switch (eventName)
            {
                case "MenuOpen":
                    MenuOpen = eventParams.Length > 0 && eventParams[0] == "True";
                    if (MenuOpen)
                    {
                        PreviousIsVisible = false;
                    }
                    break;
            }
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

    bool IsExplore()
    {
        return CurrentServerModeName is "";
    }

    bool IsVisible()
    {
        if (IsExplore())
        {
            return false;
        }

        return !IsInGameMenuDisplayed && !MenuOpen && FinishedAt == -1 && !Outro && GUIPlayer is not null && CurrentTargets.Count > 0;
    }

    static string TimeToTextWithMilli(int time)
    {
        var formatted = $"{TextLib.TimeToText(time, true)}{MathLib.Abs(time % 10)}";
        if (TextLib.Length(TextLib.Split(".", formatted)[1]) > 3)
            return TextLib.SubString(formatted, 0, TextLib.Length(formatted) - 1);
        return formatted;
    }

    void Waypoint(CTmRaceClientEvent e)
    {
        if (e.Player != GetPlayer())
        {
            return;
        }

        CheckpointIndex = e.CheckpointInRace;
        CheckpointTime = e.RaceTime;
        RankingDirty = true;
    }

    int GetBestTime()
    {
        if (GetPlayer().Score is null || GetPlayer().Score.BestRace is null || GetPlayer().Score.BestRace.Checkpoints.Count == 0)
        {
            return -1;
        }

        return GetPlayer().Score.BestRace.Checkpoints[GetPlayer().Score.BestRace.Checkpoints.Count - 1];
    }

    STarget CreateMedalTarget(string name, int time, string imageUrl, string style, string substyle)
    {
        STarget target = new()
        {
            Name = name,
            ImageUrl = imageUrl,
            Style = style,
            Substyle = substyle,
            Time = time
        };

        return target;
    }

    // with known checkpoint times a medal is ranked and diffed like a ghost, otherwise it stays at the top
    void AddMedalTarget(string medal, string name, int time, string imageUrl, string style, string substyle)
    {
        var target = CreateMedalTarget(name, time, imageUrl, style, substyle);

        if (SuperMedals.ContainsKey(Map.MapInfo.MapUid) && SuperMedals[Map.MapInfo.MapUid].Checkpoints.ContainsKey(medal))
        {
            target.Checkpoints = SuperMedals[Map.MapInfo.MapUid].Checkpoints[medal];
        }

        CurrentTargets.Add(target);
    }

    static int GetSuperMedalTime(int stmTime, int authorTime, float ratio)
    {
        return stmTime - MathLib.FloorInteger((stmTime - authorTime) * ratio);
    }

    // super medals aren't stored, their checkpoints are derived from the STM and author checkpoints with the same ratio as their time
    void AddSuperMedalTarget(string name, float ratio, string imageUrl)
    {
        var superMedals = SuperMedals[Map.MapInfo.MapUid];
        var time = GetSuperMedalTime(superMedals.STM, Map.MapInfo.TMObjective_AuthorTime, ratio);
        var target = CreateMedalTarget(name, time, imageUrl, "", "");

        if (superMedals.Checkpoints.ContainsKey("STM")
            && superMedals.Checkpoints.ContainsKey("Author")
            && superMedals.Checkpoints["STM"].Count == superMedals.Checkpoints["Author"].Count)
        {
            for (var i = 0; i < superMedals.Checkpoints["STM"].Count; i++)
            {
                target.Checkpoints.Add(GetSuperMedalTime(superMedals.Checkpoints["STM"][i], superMedals.Checkpoints["Author"][i], ratio));
            }
        }

        CurrentTargets.Add(target);
    }

    void AddNextMedalTarget()
    {
        var car = Netread<string>.For(GetPlayer());

        if (car.Get() != MapPlayerModelName)
        {
            return;
        }

        if (BestTime == -1 || BestTime > Map.MapInfo.TMObjective_GoldTime)
        {
            AddMedalTarget("Gold", "Gold Medal", Map.MapInfo.TMObjective_GoldTime, "", "MedalsBig", "MedalGold");
            return;
        }

        if (BestTime > Map.MapInfo.TMObjective_AuthorTime)
        {
            AddMedalTarget("Author", "Author Medal", Map.MapInfo.TMObjective_AuthorTime, "", "MedalsBig", "MedalNadeo");
            return;
        }

        if (!SuperMedals.ContainsKey(Map.MapInfo.MapUid) || SuperMedals[Map.MapInfo.MapUid].STM <= 0)
        {
            return;
        }

        var superMedals = SuperMedals[Map.MapInfo.MapUid];

        var duck = superMedals.Duck;
        var superNadeo = superMedals.STM;
        var superGold = GetSuperMedalTime(superNadeo, Map.MapInfo.TMObjective_AuthorTime, SuperGoldRatio);
        var superSilver = GetSuperMedalTime(superNadeo, Map.MapInfo.TMObjective_AuthorTime, SuperSilverRatio);
        var superBronze = GetSuperMedalTime(superNadeo, Map.MapInfo.TMObjective_AuthorTime, SuperBronzeRatio);

        if (BestTime > superBronze)
        {
            AddSuperMedalTarget("Super Bronze", SuperBronzeRatio, "file://Media/Images/Medals/superbronze.png");
        }
        else if (BestTime > superSilver)
        {
            AddSuperMedalTarget("Super Silver", SuperSilverRatio, "file://Media/Images/Medals/supersilver.png");
        }
        else if (BestTime > superGold)
        {
            AddSuperMedalTarget("Super Gold", SuperGoldRatio, "file://Media/Images/Medals/supergold.png");
        }
        else if (BestTime > superNadeo)
        {
            AddMedalTarget("STM", "STM", superNadeo, "file://Media/Images/Medals/stm.png", "", "");
        }
        else if (duck > 0 && BestTime > duck)
        {
            AddMedalTarget("Duck", "Duck Medal", duck, "file://Media/Images/Medals/duck.png", "", "");
        }
    }

    // the contents are compared rather than relying on a change counter, so nothing is missed after a script restart or a netwrite arriving late
    string GetTargetGhostsSignature()
    {
        var signature = "";

        foreach (var ghost in TargetGhosts)
        {
            signature = $"{signature}{ghost.Nickname}|{ghost.AvatarUrl}|{ghost.Car}|{ghost.Time}|{ghost.Checkpoints.Count};";
        }

        return signature;
    }

    void UpdateTargets()
    {
        CurrentTargets.Clear();

        AddNextMedalTarget();

        foreach (var ghost in TargetGhosts)
        {
            var style = "";
            var substyle = "";

            // local ghosts of other players have no known avatar
            if (ghost.AvatarUrl == "")
            {
                style = "Icons128x128_1";
                substyle = "Solo";
            }

            STarget target = new()
            {
                Name = ghost.Nickname,
                ImageUrl = ghost.AvatarUrl,
                Style = style,
                Substyle = substyle,
                Car = ghost.Car,
                Time = ghost.Time,
                Checkpoints = ghost.Checkpoints
            };

            CurrentTargets.Add(target);
        }

        // target indexes have changed, so the frames are bound again from scratch
        for (var i = 0; i < FrameTargets.Controls.Count; i++)
        {
            FrameTargetIndices[i] = -1;
            FrameRanks[i] = -1;
            FrameTargets.Controls[i].Hide();
        }
    }

    // targets without a time at the player's last checkpoint (medals) always stay at the top
    bool HasRankTime(STarget target)
    {
        return target.Checkpoints.Count > 0 && CheckpointIndex < target.Checkpoints.Count;
    }

    int GetRankTime(STarget target)
    {
        // before the first checkpoint, ghosts are ordered by their finish time
        if (CheckpointIndex == -1)
        {
            return target.Time;
        }

        return target.Checkpoints[CheckpointIndex];
    }

    // the order only changes when the player passes a checkpoint, as that's the only point the ghosts are compared at
    bool IsRankedAbove(int targetIndex, int otherIndex)
    {
        var target = CurrentTargets[targetIndex];
        var other = CurrentTargets[otherIndex];

        var hasTime = HasRankTime(target);
        var otherHasTime = HasRankTime(other);

        if (hasTime != otherHasTime)
        {
            return !hasTime;
        }

        if (hasTime)
        {
            var time = GetRankTime(target);
            var otherTime = GetRankTime(other);

            if (time != otherTime)
            {
                return time < otherTime;
            }
        }

        // ties keep the original order, so the medal stays first
        return targetIndex < otherIndex;
    }

    void UpdateRanks()
    {
        TargetRanks.Clear();

        for (var i = 0; i < CurrentTargets.Count; i++)
        {
            var rank = 0;

            for (var j = 0; j < CurrentTargets.Count; j++)
            {
                if (j != i && IsRankedAbove(j, i))
                {
                    rank += 1;
                }
            }

            TargetRanks[i] = rank;
        }
    }

    int GetBoundFrameIndex(int targetIndex)
    {
        for (var i = 0; i < FrameTargetIndices.Count; i++)
        {
            if (FrameTargetIndices[i] == targetIndex)
            {
                return i;
            }
        }

        return -1;
    }

    void UpdateFrameInfo(CMlFrame frame, STarget target)
    {
        var quadIcon = (frame.GetFirstChild("QuadIcon") as CMlQuad)!;
        var labelName = (frame.GetFirstChild("LabelName") as CMlLabel)!;

        labelName.SetText(target.Name);

        quadIcon.Style = target.Style;
        quadIcon.Substyle = target.Substyle;
        quadIcon.ChangeImageUrl(target.ImageUrl);

        var quadCar = (frame.GetFirstChild("QuadCar") as CMlQuad)!;
        var car = Netread<string>.For(GetPlayer());

        if (target.Car == "" || target.Car == car.Get())
        {
            quadCar.Hide();
        }
        else
        {
            quadCar.ChangeImageUrl($"file://Media/Images/Cars/{target.Car}.png");
            quadCar.Show();
        }
    }

    // the diff is only known exactly at the player's last passed checkpoint, so it changes only when the player passes one
    void UpdateFrameTime(CMlFrame frame, STarget target)
    {
        var labelTime = (frame.GetFirstChild("LabelTime") as CMlLabel)!;
        var quadColor = (frame.GetFirstChild("QuadColor") as CMlQuad)!;

        if (CheckpointIndex == -1 || CheckpointIndex >= target.Checkpoints.Count)
        {
            if (target.Time == -1)
            {
                labelTime.SetText("-:--.---");
            }
            else
            {
                labelTime.SetText(TimeToTextWithMilli(target.Time));
            }

            quadColor.Hide();
            return;
        }

        quadColor.Show();

        var difference = CheckpointTime - target.Checkpoints[CheckpointIndex];

        if (difference > 0)
        {
            labelTime.SetText("+" + TimeToTextWithMilli(difference));
            quadColor.ModulateColor = new Vec3(1, 0.1f, 0);
        }
        else if (difference == 0)
        {
            labelTime.SetText(TimeToTextWithMilli(difference));
            quadColor.ModulateColor = new Vec3(1, 0, 1);
        }
        else
        {
            labelTime.SetText(TimeToTextWithMilli(difference));
            quadColor.ModulateColor = new Vec3(0, 0.1f, 1);
        }
    }

    // backgrounds grow from zero width, then the contents fade in, like the other HUD elements
    void AnimateRow(CMlFrame frame, int delay)
    {
        var quadBackground = (frame.GetFirstChild("QuadBackground") as CMlQuad)!;
        AnimMgr.Flush(quadBackground);
        quadBackground.Size.X = 0;
        AnimMgr.Add(quadBackground, "<quad size=\"30 5\"/>", Now + delay, 300, CAnimManager.EAnimManagerEasing.QuadOut);

        foreach (var id in new[] { "QuadTimeBackground", "QuadColor" })
        {
            var timeQuad = frame.GetFirstChild(id);
            AnimMgr.Flush(timeQuad);
            timeQuad.Size.X = 0;
            AnimMgr.Add(timeQuad, "<quad size=\"20 5\"/>", Now + delay + 100, 300, CAnimManager.EAnimManagerEasing.QuadOut);
        }

        foreach (var id in new[] { "QuadIcon", "QuadCar" })
        {
            var imageQuad = (frame.GetFirstChild(id) as CMlQuad)!;
            AnimMgr.Flush(imageQuad);
            imageQuad.Opacity = 0;
            AnimMgr.Add(imageQuad, "<quad opacity=\"1\"/>", Now + delay + 200, 200, CAnimManager.EAnimManagerEasing.QuadOut);
        }

        foreach (var id in new[] { "LabelName", "LabelTime" })
        {
            var label = (frame.GetFirstChild(id) as CMlLabel)!;
            AnimMgr.Flush(label);
            label.Opacity = 0;
            AnimMgr.Add(label, "<label opacity=\"1\"/>", Now + delay + 200, 200, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    void AnimateRows()
    {
        for (var i = 0; i < FrameTargetIndices.Count; i++)
        {
            if (FrameTargetIndices[i] != -1)
            {
                var frame = (FrameTargets.Controls[i] as CMlFrame)!;
                AnimMgr.Flush(frame);
                frame.RelativePosition_V3.Y = FrameRanks[i] * -5f;
                AnimateRow(frame, FrameRanks[i] * 75);
            }
        }
    }

    void UpdateFrames()
    {
        UpdateRanks();

        var frameCount = FrameTargets.Controls.Count;

        // release frames of targets that dropped out of the displayed ranks
        for (var i = 0; i < frameCount; i++)
        {
            var targetIndex = FrameTargetIndices[i];

            if (targetIndex != -1 && TargetRanks[targetIndex] >= frameCount)
            {
                FrameTargetIndices[i] = -1;
                FrameRanks[i] = -1;
                FrameTargets.Controls[i].Hide();
            }
        }

        for (var i = 0; i < CurrentTargets.Count; i++)
        {
            var rank = TargetRanks[i];

            if (rank >= frameCount)
            {
                continue;
            }

            var target = CurrentTargets[i];
            var frameIndex = GetBoundFrameIndex(i);

            if (frameIndex == -1)
            {
                frameIndex = GetBoundFrameIndex(-1);
                FrameTargetIndices[frameIndex] = i;

                var newFrame = (FrameTargets.Controls[frameIndex] as CMlFrame)!;
                AnimMgr.Flush(newFrame);
                newFrame.RelativePosition_V3.Y = rank * -5f;
                newFrame.Show();

                UpdateFrameInfo(newFrame, target);

                // rows appearing while the list is already shown animate in on their own
                if (FrameTargets.Visible)
                {
                    AnimateRow(newFrame, 0);
                }
            }
            else if (FrameRanks[frameIndex] != rank)
            {
                var movedFrame = FrameTargets.Controls[frameIndex];
                var posY = rank * -5;
                AnimMgr.Flush(movedFrame);
                AnimMgr.Add(movedFrame, $"<frame pos=\"0 {posY}\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
            }

            FrameRanks[frameIndex] = rank;

            UpdateFrameTime((FrameTargets.Controls[frameIndex] as CMlFrame)!, target);
        }
    }

    public void Main()
    {
        SuperMedalsRequest = Http.CreateGet("file://Media/Medals.json");

        foreach (var control in FrameTargets.Controls)
        {
            control.Hide();
            FrameTargetIndices.Add(-1);
            FrameRanks.Add(-1);
        }

        FrameTargets.Hide();

        Wait(() => GetPlayer() is not null);
    }

    public void Loop()
    {
        if (SuperMedalsRequest is not null && SuperMedalsRequest.IsCompleted)
        {
            if (SuperMedalsRequest.StatusCode == 200)
            {
                SuperMedals.FromJson(SuperMedalsRequest.Result);
                TargetsDirty = true;
            }
            Http.Destroy(SuperMedalsRequest);
            SuperMedalsRequest = null;
        }

        if (GetPlayer().RaceStartTime != PrevRaceStartTime)
        {
            PrevRaceStartTime = GetPlayer().RaceStartTime;
            CheckpointIndex = -1;
            CheckpointTime = -1;
            RankingDirty = true;
        }

        var car = Netread<string>.For(GetPlayer());

        if (car.Get() != PrevCar)
        {
            PrevCar = car.Get();
            TargetsDirty = true;
        }

        // the medal target only changes between runs, so it doesn't swap right when the player finishes
        if (CheckpointIndex == -1 && GetBestTime() != BestTime)
        {
            BestTime = GetBestTime();
            TargetsDirty = true;
        }

        var targetGhostsSignature = GetTargetGhostsSignature();

        if (targetGhostsSignature != PrevTargetGhostsSignature)
        {
            PrevTargetGhostsSignature = targetGhostsSignature;
            TargetsDirty = true;
        }

        if (TargetsDirty)
        {
            UpdateTargets();
            TargetsDirty = false;
            RankingDirty = true;
        }

        if (RankingDirty)
        {
            UpdateFrames();
            RankingDirty = false;
        }

        FrameTargets.Visible = IsVisible();

        if (FrameTargets.Visible != PreviousIsVisible)
        {
            if (FrameTargets.Visible)
            {
                AnimateRows();
            }

            PreviousIsVisible = FrameTargets.Visible;
        }
    }
}
