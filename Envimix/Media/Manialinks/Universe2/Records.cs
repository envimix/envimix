using System.Collections.Immutable;

namespace Envimix.Media.Manialinks.Universe2;

public class Records : CTmMlScriptIngame, IContext
{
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

    [ManialinkControl] public required CMlFrame FrameRecordsPanel;
    [ManialinkControl] public required CMlQuad QuadToggleRecords;
    [ManialinkControl] public required CMlQuad QuadToggleRecordsBackground;
    [ManialinkControl] public required CMlQuad QuadPreviousZone;
    [ManialinkControl] public required CMlQuad QuadNextZone;
    [ManialinkControl] public required CMlLabel LabelRecordsZone;
    [ManialinkControl] public required CMlFrame FrameTopRecords;
    [ManialinkControl] public required CMlQuad QuadTopRecordsScrollTrack;
    [ManialinkControl] public required CMlFrame FrameRecordsViewport;
    [ManialinkControl] public required CMlFrame FrameRecordsContent;
    [ManialinkControl] public required CMlFrame FrameNearbyRecords;
    [ManialinkControl] public required CMlQuad QuadRecordsScrollTrack;
    [ManialinkControl] public required CMlQuad QuadRecordsScrollbar;
    [ManialinkControl] public required CMlQuad QuadRecordsLoading;
    [ManialinkControl] public required CMlLabel LabelRecordsStatus;

    [Netread] public string EnvimixWebAPI { get; set; } = "";
    [Netread] public int FinishedAt { get; set; }
    [Netread] public bool Outro { get; set; }
    [Netread] public bool GhostToUpload { get; set; }
    [Local(LocalFor.LocalUser)] public string EnvimixTurboUserToken { get; set; } = "";

    public const float RowHeight = 4.25f;
    public const int FinishSlideDuration = 250;
    public required IList<string> Zones;
    public required IList<int> Ranks;
    public int ZoneIndex;
    public bool MenuOpen;
    public bool PanelClosed;
    public bool PreviousRecordsVisible;
    public int FinishSlideStartedAt = -1;
    public bool PreviousGhostToUpload;
    public bool RefreshRequested;
    public int PreviousBestTime = -1;
    public int PlayerRecordIndex = -1;
    public int NearbyStartIndex;
    public float PendingScrollOffset;
    public int ScrollRequestedAt;
    public bool HoldingScrollbar;
    public bool ScrollbarHovered;
    public float ScrollbarHoldOffset;
    public int VisibleOffset = -1;
    public string RequestedUrl = "";
    public CHttpRequest? RecordsRequest;
    public SEnvimaniaRecordsResponse Response;

    public Records()
    {
        QuadToggleRecords.MouseClick += TogglePanel;
        QuadPreviousZone.MouseClick += () =>
        {
            ChangeZone(-1);
        };
        QuadNextZone.MouseClick += () =>
        {
            ChangeZone(1);
        };
        QuadRecordsScrollbar.MouseClick += () =>
        {
            HoldingScrollbar = true;
            // the mouse moves in screen units, the scrollbar in units of the scaled panel
            ScrollbarHoldOffset = MouseY - (float)(QuadRecordsScrollbar.RelativePosition_V3.Y * FrameRecordsPanel.RelativeScale);
        };
        QuadRecordsScrollbar.MouseOver += () =>
        {
            ScrollbarHovered = true;
            AnimateScrollbarHover(true);
        };
        QuadRecordsScrollbar.MouseOut += () =>
        {
            ScrollbarHovered = false;
            if (!HoldingScrollbar)
            {
                AnimateScrollbarHover(false);
            }
        };
        PluginCustomEvent += (eventName, eventParams) =>
        {
            if (eventName == "MenuOpen" && eventParams.Length == 1)
            {
                MenuOpen = eventParams[0] == "True";
            }
        };
    }

    private bool IsVisible()
    {
        return CurrentServerModeName != "" && !IsInGameMenuDisplayed && !MenuOpen
            && FinishedAt == -1 && !Outro && GUIPlayer is not null;
    }

    private void AnimateScrollbarHover(bool hovered)
    {
        AnimMgr.Flush(QuadRecordsScrollbar);
        if (hovered)
        {
            AnimMgr.Add(QuadRecordsScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        else
        {
            AnimMgr.Add(QuadRecordsScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    private void EndScrollbarDrag()
    {
        if (!HoldingScrollbar)
        {
            return;
        }

        HoldingScrollbar = false;
        if (!ScrollbarHovered)
        {
            AnimateScrollbarHover(false);
        }
    }

    private float GetToggleRotation()
    {
        if (PanelClosed)
        {
            return 180f;
        }
        return 0f;
    }

    private void AnimateToggleRotation()
    {
        // opacity is included so a flushed fade-in doesn't leave the arrow half transparent
        AnimMgr.Flush(QuadToggleRecords);
        AnimMgr.Add(QuadToggleRecords, $"<quad rot=\"{GetToggleRotation()}\" opacity=\"1\"/>", 250, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    private void TogglePanel()
    {
        if (!IsVisible())
        {
            return;
        }

        PanelClosed = !PanelClosed;
        var persistent_RecordsPanelClosed = Persistent<bool>.For(LocalUser);
        persistent_RecordsPanelClosed.Set(PanelClosed);
        AnimateToggleRotation();
        if (PanelClosed)
        {
            EndScrollbarDrag();
            AnimMgr.Flush(FrameRecordsPanel);
            AnimMgr.Add(FrameRecordsPanel, "<frame pos=\"-196.2 -10\"/>", 250, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        else if (RecordsRequest is null && Response.Records.Length == 0)
        {
            RefreshRequested = true;
        }
    }

    private void UpdateZoneLabel()
    {
        var zoneName = TextLib.GetTranslatedText("|Zone|" + Zones[ZoneIndex]);
        LabelRecordsZone.SetText(zoneName);
        LabelRecordsZone.RelativeScale = 1f;
        var width = LabelRecordsZone.ComputeWidth(zoneName);
        var maxWidth = 27f;
        if (width > maxWidth)
        {
            LabelRecordsZone.RelativeScale = maxWidth / width;
        }
    }

    private void ChangeZone(int step)
    {
        if (PanelClosed || !IsVisible())
        {
            return;
        }

        ZoneIndex = (ZoneIndex + step + Zones.Count) % Zones.Count;
        UpdateZoneLabel();
    }

    private string GetFullZone()
    {
        var zone = Zones[0];
        for (var i = 1; i <= ZoneIndex; i++)
        {
            zone = $"{zone}|{Zones[i]}";
        }
        return zone;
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

    private int GetBestTime()
    {
        if (GUIPlayer.Score is null || GUIPlayer.Score.BestRace is null)
        {
            return -1;
        }

        return GUIPlayer.Score.BestRace.Time;
    }

    private static string TimeToTextWithMilli(int time)
    {
        var formatted = $"{TextLib.TimeToText(time, true)}{MathLib.Abs(time % 10)}";
        if (TextLib.Length(TextLib.Split(".", formatted)[1]) > 3)
        {
            return TextLib.SubString(formatted, 0, TextLib.Length(formatted) - 1);
        }
        return formatted;
    }

    // Mono fonts draw narrow glyphs (colons and dots) as wide as a digit, but ComputeWidth measures them narrower,
    // so digits of the same length are measured instead
    private static float GetMonoTextWidth(CMlLabel label, string text)
    {
        var digits = "";
        for (var i = 0; i < TextLib.Length(text); i++)
        {
            digits = $"{digits}0";
        }
        return (float)label.ComputeWidth(digits);
    }

    private void UpdateRows(CMlFrame rows, int first, int minimumIndex)
    {
        for (var i = 0; i < rows.Controls.Count; i++)
        {
            var row = (rows.Controls[i] as CMlFrame)!;
            var recordIndex = first + i;
            if (recordIndex < minimumIndex || recordIndex >= Response.Records.Length)
            {
                row.Hide();
                continue;
            }

            var record = Response.Records[recordIndex];
            row.GetFirstChild("QuadPlayerRecordHighlight").Visible = recordIndex == PlayerRecordIndex;
            var labelRank = (row.GetFirstChild("LabelRank") as CMlLabel)!;
            var labelTime = (row.GetFirstChild("LabelTime") as CMlLabel)!;
            var rankText = TextLib.FormatInteger(Ranks[recordIndex], 2);
            var timeText = TimeToTextWithMilli(record.Time);
            labelRank.SetText(rankText);
            labelTime.SetText(timeText);
            // the label squashes a text wider than itself, the margin keeps a text as wide as the label intact
            var timeWidth = GetMonoTextWidth(labelTime, timeText);
            labelTime.Size.X = timeWidth + 0.5f;

            var nicknameFrame = (row.GetFirstChild("FrameRecordNickname") as CMlFrame)!;
            var nicknameX = (float)labelRank.RelativePosition_V3.X + labelRank.ComputeWidth(rankText) + 0.75f;
            var timeX = (float)labelTime.RelativePosition_V3.X - timeWidth;
            var nicknameWidth = MathLib.Max(0.1f, timeX - nicknameX - 1f);
            nicknameFrame.RelativePosition_V3.X = nicknameX;
            nicknameFrame.ClipWindowSize.X = nicknameWidth;
            nicknameFrame.ClipWindowRelativePosition.X = nicknameWidth / 2f;
            (nicknameFrame.GetFirstChild("LabelNickname") as CMlLabel)!.SetText(record.User.Nickname);
            row.Show();
        }
    }

    private int GetCenteredRow()
    {
        if (!FrameRecordsViewport.ScrollActive || PlayerRecordIndex == -1)
        {
            return 0;
        }

        return MathLib.Max(0, PlayerRecordIndex - NearbyStartIndex - FrameNearbyRecords.Controls.Count / 2);
    }

    private void CenterOnPlayerRecord()
    {
        PendingScrollOffset = GetCenteredRow() * RowHeight;
        ScrollRequestedAt = Now;
        EndScrollbarDrag();
        VisibleOffset = -1;
    }

    private void SetRecords(string status)
    {
        LabelRecordsStatus.SetText(status);
        Ranks.Clear();
        var rank = 0;
        var previousTime = -1;
        PlayerRecordIndex = -1;
        for (var i = 0; i < Response.Records.Length; i++)
        {
            var record = Response.Records[i];
            if (i == 0 || record.Time != previousTime)
            {
                rank = i + 1;
                previousTime = record.Time;
            }
            Ranks.Add(rank);
            if (PlayerRecordIndex == -1 && record.User.Login == GUIPlayer.User.Login)
            {
                PlayerRecordIndex = i;
            }
        }

        var topCount = FrameTopRecords.Controls.Count;
        var visibleCount = FrameNearbyRecords.Controls.Count;
        var scrollable = Response.Records.Length > topCount + visibleCount;
        FrameRecordsViewport.ScrollActive = scrollable;
        // the top records are always shown above the scrollable list, so it starts after them
        NearbyStartIndex = topCount;
        var nearbyCount = MathLib.Max(0, Response.Records.Length - NearbyStartIndex);
        // Allow centering near the bottom without adding blank rows above the first record.
        var maxOffset = MathLib.Max(GetCenteredRow(), nearbyCount - visibleCount);
        FrameRecordsViewport.ScrollMax = new Vec2(0, maxOffset * RowHeight);
        QuadTopRecordsScrollTrack.Visible = Response.Records.Length > 0;
        QuadTopRecordsScrollTrack.Size.Y = MathLib.Min(topCount, Response.Records.Length) * RowHeight;
        QuadRecordsScrollTrack.Visible = scrollable;
        QuadRecordsScrollbar.Visible = scrollable;
        if (scrollable)
        {
            QuadRecordsScrollbar.Size.Y = MathLib.Max(2f, (float)QuadRecordsScrollTrack.Size.Y * visibleCount / (maxOffset + visibleCount));
        }
        CenterOnPlayerRecord();
        UpdateRows(FrameTopRecords, 0, 0);
    }

    private void UpdateScroll()
    {
        // The viewport may apply its new bounds on the next frame.
        if (PendingScrollOffset >= 0)
        {
            var scrollDifference = MathLib.Abs((float)FrameRecordsViewport.ScrollOffset.Y - PendingScrollOffset);
            if (Now - ScrollRequestedAt >= 250 || (Now != ScrollRequestedAt && scrollDifference < 0.1f))
            {
                PendingScrollOffset = -1;
            }
            else
            {
                FrameRecordsViewport.ScrollOffset = new Vec2(0, PendingScrollOffset);
            }
        }

        var maxScroll = 0f;
        if (FrameRecordsViewport.ScrollActive)
        {
            maxScroll = (float)FrameRecordsViewport.ScrollMax.Y;
        }
        var thumbTravel = (float)(QuadRecordsScrollTrack.Size.Y - QuadRecordsScrollbar.Size.Y);
        if (HoldingScrollbar && MouseLeftButton && maxScroll > 0)
        {
            var distance = MathLib.Clamp((ScrollbarHoldOffset - MouseY) / (float)FrameRecordsPanel.RelativeScale, 0f, thumbTravel);
            var step = MathLib.NearestInteger(distance / thumbTravel * maxScroll / RowHeight);
            FrameRecordsViewport.ScrollOffset.Y = step * RowHeight;
        }
        else
        {
            EndScrollbarDrag();
        }

        var scrollOffset = 0f;
        if (maxScroll > 0)
        {
            scrollOffset = (float)FrameRecordsViewport.ScrollOffset.Y;
            QuadRecordsScrollbar.RelativePosition_V3.Y = -scrollOffset / maxScroll * thumbTravel;
        }
        FrameRecordsContent.RelativePosition_V3.Y = -scrollOffset;
        var offset = MathLib.NearestInteger(scrollOffset / RowHeight);
        if (offset != VisibleOffset)
        {
            VisibleOffset = offset;
            UpdateRows(FrameNearbyRecords, NearbyStartIndex + offset, NearbyStartIndex);
        }
    }

    private void FadeInRecordRow(CMlFrame row, int startTime)
    {
        var background = (row.Controls[0] as CMlQuad)!;
        var highlight = (row.GetFirstChild("QuadPlayerRecordHighlight") as CMlQuad)!;
        var nicknameFrame = (row.GetFirstChild("FrameRecordNickname") as CMlFrame)!;
        var labelNickname = (nicknameFrame.GetFirstChild("LabelNickname") as CMlLabel)!;
        var labelRank = (row.GetFirstChild("LabelRank") as CMlLabel)!;
        var labelTime = (row.GetFirstChild("LabelTime") as CMlLabel)!;

        foreach (var quad in new[] { background, highlight })
        {
            AnimMgr.Flush(quad);
            quad.Opacity = 0;
        }
        // target opacities match the record framemodel
        AnimMgr.Add(background, "<quad opacity=\"0.65\"/>", startTime, 250, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(highlight, "<quad opacity=\"0.2\"/>", startTime, 250, CAnimManager.EAnimManagerEasing.QuadOut);

        foreach (var label in new[] { labelRank, labelNickname, labelTime })
        {
            AnimMgr.Flush(label);
            label.Opacity = 0;
            AnimMgr.Add(label, "<label opacity=\"1\"/>", startTime, 250, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    // all rows fade in at once
    private void AnimateRecordsIn()
    {
        AnimMgr.Flush(LabelRecordsStatus);
        LabelRecordsStatus.Opacity = 0;
        AnimMgr.Add(LabelRecordsStatus, "<label opacity=\"1\"/>", 250, CAnimManager.EAnimManagerEasing.QuadOut);

        foreach (var rows in new[] { FrameTopRecords, FrameNearbyRecords })
        {
            foreach (var control in rows.Controls)
            {
                if (control is not CMlFrame row)
                {
                    continue;
                }

                FadeInRecordRow(row, Now);
            }
        }
    }

    // Admins also receive removed records, they are left out so the panel shows the same records to everyone
    private static SEnvimaniaRecordsResponse WithoutRemovedRecords(SEnvimaniaRecordsResponse response)
    {
        ImmutableArray<SEnvimaniaRecord> records = new();
        foreach (var record in response.Records)
        {
            if (!record.Removed)
            {
                records.Add(record);
            }
        }

        var filteredResponse = response;
        filteredResponse.Records = records;
        return filteredResponse;
    }

    private void UpdateRequest()
    {
        var car = Netread<string>.For(GUIPlayer);
        var gravity = Netread<int>.For(GUIPlayer);
        if (car.Get() == "" || EnvimixWebAPI == "")
        {
            return;
        }

        var url = $"{EnvimixWebAPI}/envimania/records/{Map.MapInfo.MapUid}/{car.Get()}?gravity={gravity.Get()}&laps={GetLaps()}&zone={GetFullZone()}";
        var filterChanged = url != RequestedUrl;
        var bestTime = GetBestTime();
        if (!filterChanged && bestTime != PreviousBestTime && bestTime > 0)
        {
            CenterOnPlayerRecord();
            RefreshRequested = true;
        }
        PreviousBestTime = bestTime;

        if (filterChanged)
        {
            if (RecordsRequest is not null)
            {
                Http.Destroy(RecordsRequest);
            }
            RequestedUrl = url;
            Response.Records.Clear();
            SetRecords("");
        }

        if (filterChanged || (RefreshRequested && RecordsRequest is null))
        {
            RefreshRequested = false;
            RecordsRequest = Http.CreateGet(url, UseCache: false, $"Authorization: Bearer {EnvimixTurboUserToken}");
        }

        if (RecordsRequest is not null && RecordsRequest.IsCompleted)
        {
            // only animate when the list was empty, refreshing shown records (e.g. after a new best time) stays in place
            var wasEmpty = Response.Records.Length == 0;
            SEnvimaniaRecordsResponse response = new();
            if (RecordsRequest.StatusCode == 200 && response.FromJson(RecordsRequest.Result))
            {
                Response = WithoutRemovedRecords(response);
                var status = "";
                if (Response.Records.Length == 0)
                {
                    status = "No records found";
                }
                SetRecords(status);
            }
            else if (wasEmpty)
            {
                SetRecords("Could not load records");
            }
            if (wasEmpty)
            {
                AnimateRecordsIn();
            }
            Http.Destroy(RecordsRequest);
            RecordsRequest = null;
        }
    }

    private void FadeInToggle()
    {
        foreach (var quad in new[] { QuadToggleRecordsBackground, QuadToggleRecords })
        {
            AnimMgr.Flush(quad);
            quad.Opacity = 0;
        }

        // the flush may have interrupted a rotation, so snap the arrow to its final direction
        QuadToggleRecords.RelativeRotation = GetToggleRotation();

        foreach (var quad in new[] { QuadToggleRecordsBackground, QuadToggleRecords })
        {
            AnimMgr.Add(quad, "<quad opacity=\"1\"/>", 250, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    private void UpdatePanelVisibility(bool showPanel)
    {
        if (showPanel)
        {
            if (!FrameRecordsPanel.Visible || FinishSlideStartedAt != -1)
            {
                AnimMgr.Flush(FrameRecordsPanel);
                FrameRecordsPanel.RelativePosition_V3.X = -196.2;
                FadeInToggle();
            }
            FinishSlideStartedAt = -1;
            FrameRecordsPanel.Show();
            return;
        }

        if (FinishedAt != -1 && !Outro && FrameRecordsPanel.Visible)
        {
            if (FinishSlideStartedAt == -1)
            {
                FinishSlideStartedAt = Now;
                AnimMgr.Flush(FrameRecordsPanel);
                AnimMgr.Add(FrameRecordsPanel, "<frame pos=\"-210 -10\"/>", FinishSlideDuration, CAnimManager.EAnimManagerEasing.QuadOut);
            }

            if (Now - FinishSlideStartedAt < FinishSlideDuration)
            {
                return;
            }
        }

        FrameRecordsPanel.Hide();
    }

    public void Main()
    {
        PendingScrollOffset = -1f;
        var persistent_RecordsPanelClosed = Persistent<bool>.For(LocalUser);
        PanelClosed = persistent_RecordsPanelClosed.Get();
        if (PanelClosed)
        {
            FrameRecordsPanel.RelativePosition_V3.X = -196.2;
            QuadToggleRecords.RelativeRotation = 180;
        }

        if (LocalUser.ZonePath == "")
        {
            Zones.Add("World");
        }
        else
        {
            Zones = TextLib.Split("|", LocalUser.ZonePath);
        }
        QuadPreviousZone.Visible = Zones.Count > 1;
        QuadNextZone.Visible = Zones.Count > 1;
        UpdateZoneLabel();
    }

    public void Loop()
    {
        if (PreviousGhostToUpload && !GhostToUpload)
        {
            RefreshRequested = true;
        }
        PreviousGhostToUpload = GhostToUpload;

        var showPanel = IsVisible();
        UpdatePanelVisibility(showPanel);
        var recordsVisible = showPanel && !PanelClosed;
        if (recordsVisible)
        {
            UpdateRequest();
            if (!PreviousRecordsVisible)
            {
                CenterOnPlayerRecord();
                AnimMgr.Flush(FrameRecordsPanel);
                AnimMgr.Add(FrameRecordsPanel, "<frame pos=\"-158 -10\"/>", 250, CAnimManager.EAnimManagerEasing.QuadOut);
            }
            UpdateScroll();
        }
        else
        {
            EndScrollbarDrag();
        }
        PreviousRecordsVisible = recordsVisible;

        QuadRecordsLoading.Visible = FrameRecordsPanel.Visible && !PanelClosed && RecordsRequest is not null && Response.Records.Length == 0;
        if (QuadRecordsLoading.Visible)
        {
            QuadRecordsLoading.RelativeRotation += Period / 5f;
        }
    }
}
