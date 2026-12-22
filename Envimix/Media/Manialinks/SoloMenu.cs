using System.Collections.Immutable;

namespace Envimix.Media.Manialinks;

public class SoloMenu : CManiaAppTitleLayer, IContext
{
    // Every campaign comes with one score context per car, plus the empty one of the default car
    private const int CampaignSetSize = 12;
    // Every campaign counts towards the completion
    private const int CompletionCampaignCount = 7;
    private const int Columns = 5;
    private const int ViewportHeight = 115;
    private const int GroupBarHeight = 11;
    private const int MapRowHeight = 46;
    private const float CampaignListHeight = 70f;
    private const float CampaignEntryHeight = 10f;
    private const string ScoreContextSuffix = "";
    // One in this many campaign switches shows the TM2020 thumbnails
    private const int TM2020ThumbnailOdds = 50;

    public struct STitleUserInfo
    {
        public string N;
        public string Z;
    }

    public struct SCombinationStat
    {
        public string VL;
        public string VD;
        public float D;
        public float Q;
        public IList<int> S;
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

    public struct SGridRow
    {
        public int GroupIndex;
        public int FirstMapIndex;
        public float Top;
        public int Height;
    }

    [ManialinkControl] public required CMlFrame FrameCampaignOverview;
    [ManialinkControl] public required CMlFrame FrameCampaignListViewport;
    [ManialinkControl] public required CMlFrame FrameCampaignList;
    [ManialinkControl] public required CMlQuad QuadCampaignListScrollArea;
    [ManialinkControl] public required CMlQuad QuadCampaignScrollbarTrack;
    [ManialinkControl] public required CMlQuad QuadCampaignScrollbar;
    [ManialinkControl] public required CMlFrame FrameCampaignViewport;
    [ManialinkControl] public required CMlFrame FrameCampaignSelectors;
    [ManialinkControl] public required CMlFrame FrameCampaignGrid;
    [ManialinkControl] public required CMlQuad QuadGridScrollArea;
    [ManialinkControl] public required CMlQuad QuadScrollbarTrack;
    [ManialinkControl] public required CMlQuad QuadScrollbar;
    [ManialinkControl] public required CMlLabel LabelEmptyCampaign;
    [ManialinkControl] public required CMlLabel LabelSkillpoints;
    [ManialinkControl] public required CMlLabel LabelActivityPoints;
    [ManialinkControl] public required CMlLabel LabelCompletionPercentage;
    [ManialinkControl] public required CMlQuad QuadQuickplay;

    [ManialinkControl] public required CMlFrame FrameMapOverview;
    [ManialinkControl] public required CMlLabel LabelSelectedMapName;
    [ManialinkControl] public required CMlQuad QuadPlay;
    [ManialinkControl] public required CMlQuad QuadExplore;
    [ManialinkControl] public required CMlFrame FrameCars;
    [ManialinkControl] public required CMlFrame FrameRanks;
    [ManialinkControl] public required CMlFrame FrameValidations;
    [ManialinkControl] public required CMlFrame FrameLeaderboards;
    [ManialinkControl] public required CMlFrame FrameRatingsCars;
    [ManialinkControl] public required CMlFrame FrameDifficultyRatings;
    [ManialinkControl] public required CMlFrame FrameQualityRatings;
    [ManialinkControl] public required CMlFrame FrameStars;
    [ManialinkControl] public required CMlQuad QuadTM2Cars;
    [ManialinkControl] public required CMlQuad QuadTMUFCars;
    [ManialinkControl] public required CMlQuad QuadLeaderboardZone;
    [ManialinkControl] public required CMlLabel LabelLeaderboardZone;
    [ManialinkControl] public required CMlQuad QuadBack;
    [ManialinkControl] public required CMlFrame FrameTooltip;

    public ImmutableArray<string> Cars;
    public ImmutableArray<string> FunnyCars;
    public string FunnyCar = "";
    // CampaignKeys name the campaigns in the stats and their Media/{key}Button.jpg artwork, CampaignNames are shown in the list
    public ImmutableArray<string> CampaignKeys;
    public ImmutableArray<string> CampaignNames;
    public ImmutableArray<string> GroupNames;
    public ImmutableArray<Vec3> GroupColors;
    // maps of the campaigns with TM2020 thumbnails that don't have one themselves
    public ImmutableArray<string> MapUidsWithoutTM2020Thumbnail;
    public bool ShowTM2020Thumbnails;
    public IList<SGridRow> Rows;
    public CCampaign? Campaign;
    public CMapInfo? SelectedMap;
    public CMlControl? GhostSelection;
    public int CampaignIndex;
    public int CampaignCount;
    public int SelectedRow = -1;
    public int SelectedColumn;
    public int FirstRenderedRow = -1;
    public int SidebarFocus = -1;
    public int MapConfirmedAt = -1;
    public bool MapPreviewByKeyboard;
    public int StatsRequestedAt = -1;
    public bool DraggingScrollbar;
    public bool ScrollbarMouseOut;
    public float ScrollbarGrabOffset;
    public bool DraggingCampaignScrollbar;
    public bool CampaignScrollbarMouseOut;
    public float CampaignScrollbarGrabOffset;
    public bool IsTMUF;
    public bool ReceivedSkillpoints;
    public bool ReceivedActivityPoints;
    public int SkillpointsReceivedAt = -1;
    public int ActivityPointsReceivedAt = -1;
    public int CompletionUpdatedAt = -1;
    public int CurrentSkillpoints;
    public int CurrentActivityPoints;
    public float CurrentCompletionPercentage;
    public int ExpectedSkillpoints;
    public int ExpectedActivityPoints;
    public float ExpectedCompletionPercentage;
    // completion from the records on this computer, and from the player's online records once the stats are received
    public float LocalCompletionPercentage;
    public float OnlineCompletionPercentage;
    public int LeaderboardZoneIndex;
    public string LeaderboardZone = "World";
    public CAudioSource AudioClick;
    public Dictionary<CMlControl, CMlFrame> MapTileArtwork;
    public Dictionary<string, int> FinishedCars;
    public Dictionary<string, Dictionary<string, string>> TitleStars;
    public Dictionary<string, Dictionary<string, SCombinationStat>> TitleCombinations;
    public Dictionary<string, STitleUserInfo> SoloUserInfos;
    // the local player's points in each campaign and map, keyed by campaign name and map UID
    public Dictionary<string, int> CampaignSkillpoints;
    public Dictionary<string, int> CampaignActivityPoints;
    public Dictionary<string, int> MapSkillpoints;
    public Dictionary<string, int> MapActivityPoints;
    public bool ReceivedSkillpointBreakdown;
    public bool ReceivedActivityPointBreakdown;
    public Dictionary<string, SEnvimaniaRecordsResponse> Leaderboards;
    public Dictionary<string, int> LeaderboardErrors;
    public Dictionary<string, int> LeaderboardRequestedAt;
    public Dictionary<CMlFrame, float> LeaderboardScrollOffsets;
    // the player's online PB times by map uid and car, taken from the received leaderboards
    public Dictionary<string, Dictionary<string, int>> OnlinePersonalBests;
    public Dictionary<string, Dictionary<string, string>> OnlinePersonalBestGhostUrls;

    private string GetDefaultCar(CMapInfo map)
    {
        var mapDefaultCars = Local<Dictionary<string, string>>.For(LocalUser);
        if (mapDefaultCars.Get().ContainsKey(map.MapUid))
        {
            return mapDefaultCars.Get()[map.MapUid];
        }

        // Maps without explicit metadata retain the legacy collection default.
        return $"{map.CollectionName}Car";
    }

    private bool IsDefaultCar(CMapInfo map, string car)
    {
        return car == GetDefaultCar(map);
    }

    // The default car keeps its records in the empty score context
    private string ScoreContext(CMapInfo map, string car)
    {
        if (IsDefaultCar(map, car))
        {
            return ScoreContextSuffix;
        }
        return $"{car}{ScoreContextSuffix}";
    }

    private string CarAtColumn(int column)
    {
        if (IsTMUF)
        {
            return Cars[column + 5];
        }
        return Cars[column];
    }

    // Like Envimix Turbo, the empty sixth TM2 column asks for a car that doesn't exist, picked again on every switch to TM2 cars
    private void PickFunnyCar()
    {
        FunnyCar = FunnyCars[MathLib.Rand(0, FunnyCars.Length - 1)] + "?";
    }

    private int VisibleCarColumns()
    {
        if (IsTMUF)
        {
            return 6;
        }
        return 5;
    }

    private int GetLaps(CMapInfo map)
    {
        if (map.TMObjective_IsLapRace)
        {
            return MathLib.Max(1, map.TMObjective_NbLaps);
        }
        return 1;
    }

    private string FormatTime(int time)
    {
        var formatted = TextLib.TimeToText(time, true);
        IList<string> parts = TextLib.Split(".", formatted);
        if (parts.Count > 1 && TextLib.Length(parts[1]) == 2)
        {
            return $"{formatted}{MathLib.Abs(time % 10)}";
        }
        return formatted;
    }

    private string CampaignName(int index)
    {
        if (index < CampaignNames.Length)
        {
            return CampaignNames[index];
        }

        return $"Campaign {index + 1}";
    }

    private string CampaignKey(int index)
    {
        if (index < CampaignKeys.Length)
        {
            return CampaignKeys[index];
        }

        return $"Campaign{index + 1}";
    }

    // The Stadium campaign can't be driven with the default car, same as in EnvimixSolo. Every shown map belongs to the selected campaign
    private bool IsCarAvailable(CMapInfo map, string car)
    {
        return CampaignKey(CampaignIndex) != "Stadium" || !IsDefaultCar(map, car);
    }

    private void PlayClickSound()
    {
        AudioClick.Stop();
        AudioClick.Play();
    }

    private void FitLabelText(CMlLabel label, string value, float size)
    {
        label.SetText(value);
        label.TextSizeReal = size;
        while (label.TextSizeReal > 1.5f && label.ComputeWidth(value) > label.Size.X - 1)
        {
            label.TextSizeReal -= .25f;
        }
    }

    // Same fitting as Envimix Turbo's map name: shrinks the label's current text size until the text fits its width.
    // Glyph widths don't scale exactly linearly with the text size and a single line label clips text as wide as itself,
    // so shrink with a margin and measure again until the text fits.
    // prefix must match the label's textprefix (e.g. "$o" or "$t"), ComputeWidth doesn't apply it.
    // fitWidth can be narrower than the label, so a text a bit wider than estimated overhangs instead of wrapping its last word away
    private void ShrinkLabelText(CMlLabel label, string text, string prefix, float fitWidth)
    {
        // Mono fonts (OswaldMono, RajdhaniMono) draw every glyph (spaces and narrow letters too) as wide as a digit,
        // measuring only the text underestimates texts with many spaces or narrow letters.
        var visibleLength = TextLib.Length(TextLib.StripFormatting(text));
        var monoProbe = "";
        var probeLength = 0;
        while (probeLength < visibleLength)
        {
            monoProbe = $"{monoProbe}0";
            probeLength += 1;
        }

        var maxWidth = fitWidth * 0.92f;
        var textWidth = MathLib.Max(label.ComputeWidth($"{prefix}{text}"), label.ComputeWidth($"{prefix}{monoProbe}"));
        var attempts = 0;

        while (textWidth > maxWidth && attempts < 4)
        {
            label.TextSizeReal *= maxWidth / textWidth;
            var newWidth = MathLib.Max(label.ComputeWidth($"{prefix}{text}"), label.ComputeWidth($"{prefix}{monoProbe}"));

            // Stop if the measured width doesn't follow the text size, so the text isn't shrunk again for nothing.
            if (newWidth >= textWidth)
            {
                break;
            }

            textWidth = newWidth;
            attempts += 1;
        }
    }

    // Follows the mouse, but keeps the whole tooltip on the screen
    private void PlaceTooltip()
    {
        var quadTooltip = (FrameTooltip.GetFirstChild("QuadTooltip") as CMlQuad)!;
        FrameTooltip.RelativePosition_V3 = new Vec2(MathLib.Min(MouseX, 160f - (float)quadTooltip.Size.X), MathLib.Max(MouseY, (float)quadTooltip.Size.Y - 90f));
    }

    private void ShowTooltip(string text)
    {
        var label = (FrameTooltip.GetFirstChild("LabelText") as CMlLabel)!;
        var background = (FrameTooltip.GetFirstChild("QuadTooltip") as CMlQuad)!;
        label.Size.X = label.ComputeWidth(text) + 1;
        background.Size.X = label.Size.X + 4;
        label.SetText(text);
        FrameTooltip.Show();
        PlaceTooltip();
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

    private void PlayPointsIncreaseSound()
    {
        for (var i = 0; i < 10; i++)
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.ScoreIncrease, SoundVariant: 0, VolumedB: 0.8f, Delay: i * 100);
        }
    }

    private void SetSkillpoints(int skillpoints)
    {
        ExpectedSkillpoints = skillpoints;
        SkillpointsReceivedAt = Now;
        if (EnableMenuNavigationInputs && ExpectedSkillpoints > CurrentSkillpoints)
        {
            PlayPointsIncreaseSound();
        }
    }

    private void SetActivityPoints(int activityPoints)
    {
        ExpectedActivityPoints = activityPoints;
        ActivityPointsReceivedAt = Now;
        if (EnableMenuNavigationInputs && ExpectedActivityPoints > CurrentActivityPoints)
        {
            PlayPointsIncreaseSound();
        }
    }

    // Counts the points and the completion up to their new values like Envimix Turbo does
    private void AnimateStats()
    {
        var duration = 1000;

        if (CompletionUpdatedAt != -1)
        {
            var time = Now - CompletionUpdatedAt;
            var percentageDiff = ExpectedCompletionPercentage - CurrentCompletionPercentage;
            var percentage = AnimLib.EaseOutQuad(time, CurrentCompletionPercentage, percentageDiff, duration);
            LabelCompletionPercentage.SetText($"Envimix $0a0Nations$g completion: $o{TextLib.FormatReal(percentage, 2, false, true)}%");

            if (time >= duration)
            {
                CompletionUpdatedAt = -1;
                CurrentCompletionPercentage = ExpectedCompletionPercentage;
            }
        }

        if (SkillpointsReceivedAt != -1)
        {
            var time = Now - SkillpointsReceivedAt;
            var skillpointsDiff = ExpectedSkillpoints - CurrentSkillpoints;
            var skillpoints = MathLib.FloorInteger(AnimLib.EaseOutQuad(time, MathLib.ToReal(CurrentSkillpoints), MathLib.ToReal(skillpointsDiff), duration));
            LabelSkillpoints.SetText(FormatNumberSpace(skillpoints));

            if (time >= duration || skillpointsDiff == 0)
            {
                SkillpointsReceivedAt = -1;
                CurrentSkillpoints = ExpectedSkillpoints;
            }
        }

        if (ActivityPointsReceivedAt != -1)
        {
            var time = Now - ActivityPointsReceivedAt;
            var activityPointsDiff = ExpectedActivityPoints - CurrentActivityPoints;
            var activityPoints = MathLib.FloorInteger(AnimLib.EaseOutQuad(time, MathLib.ToReal(CurrentActivityPoints), MathLib.ToReal(activityPointsDiff), duration));
            LabelActivityPoints.SetText(FormatNumberSpace(activityPoints));

            if (time >= duration || activityPointsDiff == 0)
            {
                ActivityPointsReceivedAt = -1;
                CurrentActivityPoints = ExpectedActivityPoints;
            }
        }
    }

    // The local records can be missing those driven on other computers, and the online ones those driven offline, so the higher completion counts
    private void RefreshCompletion()
    {
        ExpectedCompletionPercentage = MathLib.Max(LocalCompletionPercentage, OnlineCompletionPercentage);
        CompletionUpdatedAt = Now;
    }

    private void UpdateCompletion()
    {
        if (CampaignCount == 0)
        {
            return;
        }

        FinishedCars.Clear();
        var finished = 0;
        var total = 0;
        var countedCampaigns = MathLib.Min(CampaignCount, CompletionCampaignCount);
        for (var set = 0; set < countedCampaigns; set++)
        {
            foreach (var group in DataFileMgr.Campaigns[set * CampaignSetSize].MapGroups)
            {
                foreach (var map in group.MapInfos)
                {
                    if (FinishedCars.ContainsKey(map.MapUid))
                    {
                        continue;
                    }

                    var mapFinished = 0;
                    foreach (var car in Cars)
                    {
                        // Only envimix counts towards the completion, the default car is left out
                        if (IsDefaultCar(map, car))
                        {
                            continue;
                        }

                        total += 1;
                        if (ScoreMgr.Map_GetRecord(null, map.MapUid, ScoreContext(map, car)) > 0)
                        {
                            finished += 1;
                            mapFinished += 1;
                        }
                    }
                    FinishedCars[map.MapUid] = mapFinished;
                }
            }
        }

        LocalCompletionPercentage = 0;
        if (total > 0)
        {
            LocalCompletionPercentage = 100f * finished / total;
        }
        RefreshCompletion();
    }

    // a map is completed once every validated car apart from the default car has a record,
    // cars nobody validated yet don't count, and nothing is completed while the validations are missing
    private bool IsMapCompleted(CMapInfo map)
    {
        if (!TitleCombinations.ContainsKey(map.MapUid))
        {
            return false;
        }

        var combinations = TitleCombinations[map.MapUid];
        var completed = true;
        var anyValidated = false;
        foreach (var car in Cars)
        {
            if (IsDefaultCar(map, car) || !combinations.ContainsKey($"{car}_0"))
            {
                continue;
            }

            anyValidated = true;

            if (ScoreMgr.Map_GetRecord(null, map.MapUid, ScoreContext(map, car)) <= 0)
            {
                completed = false;
                break;
            }
        }

        return completed && anyValidated;
    }

    // The TM2020 thumbnails come from the campaigns of the Nations Converter club, https://trackmania.io/#/clubs/21571
    // They are named after the UID of the map in this title pack, not of its TM2020 version
    private bool HasTM2020Thumbnail(CMapInfo map)
    {
        var campaignKey = CampaignKey(CampaignIndex);
        if (campaignKey != "TMNF" && campaignKey != "Stadium" && campaignKey != "TMUF" && campaignKey != "StarTrack")
        {
            return false;
        }

        return !MapUidsWithoutTM2020Thumbnail.Contains(map.MapUid);
    }

    private string GetThumbnailUrl(CMapInfo map)
    {
        if (ShowTM2020Thumbnails && HasTM2020Thumbnail(map))
        {
            return $"file://Media/Images/Thumbnails/TM2020/{map.MapUid}.jpg";
        }

        return $"file://Thumbnails/MapUid/{map.MapUid}";
    }

    private void DrawMapTile(CMlFrame tile, CMlFrame selector, CMapInfo map, int row, int column)
    {
        var button = (selector.GetFirstChild("QuadMapButton") as CMlQuad)!;
        var thumbnail = (tile.GetFirstChild("QuadMapThumbnail") as CMlQuad)!;
        var name = (tile.GetFirstChild("LabelMapName") as CMlLabel)!;
        var laps = (tile.GetFirstChild("LabelMapLaps") as CMlLabel)!;
        var complete = tile.GetFirstChild("LabelCompleted");
        var skillpoints = (tile.GetFirstChild("LabelMapSkillpoints") as CMlLabel)!;
        var activityPoints = (tile.GetFirstChild("LabelMapActivityPoints") as CMlLabel)!;

        selector.RelativePosition_V3.X = tile.RelativePosition_V3.X;
        MapTileArtwork[button] = tile;
        var rowText = row.ToString();
        var columnText = column.ToString();
        var thumbnailUrl = GetThumbnailUrl(map);
        if (button.DataAttributeGet("Row") != rowText || button.DataAttributeGet("Column") != columnText || thumbnail.ImageUrl != thumbnailUrl)
        {
            AnimMgr.Flush(tile);
            AnimMgr.Flush(selector);
            tile.RelativeScale = 1;
            selector.RelativeScale = 1;
            button.DataAttributeSet("Row", rowText);
            button.DataAttributeSet("Column", columnText);
        }
        button.StyleSelected = row == SelectedRow && column == SelectedColumn && (MapConfirmedAt != -1 || MapPreviewByKeyboard);
        if (thumbnail.ImageUrl != thumbnailUrl)
        {
            thumbnail.ChangeImageUrl(thumbnailUrl);
        }

        FitLabelText(name, map.Name, 2.6f);
        var lapCount = GetLaps(map);
        laps.SetText($"{lapCount} laps");
        laps.Visible = lapCount > 1;
        complete.Visible = IsMapCompleted(map);

        // maps without any points of the player are left out of the stats, they count as 0
        var mapSkillpoints = 0;
        if (MapSkillpoints.ContainsKey(map.MapUid))
        {
            mapSkillpoints = MapSkillpoints[map.MapUid];
        }
        var mapActivityPoints = 0;
        if (MapActivityPoints.ContainsKey(map.MapUid))
        {
            mapActivityPoints = MapActivityPoints[map.MapUid];
        }

        // both are hidden on maps without any points so the tiles stay clean
        var hasPoints = mapSkillpoints != 0 || mapActivityPoints != 0;
        skillpoints.Visible = ReceivedSkillpointBreakdown && hasPoints;
        skillpoints.SetText(FormatNumberSpace(mapSkillpoints));
        activityPoints.Visible = ReceivedActivityPointBreakdown && hasPoints;
        activityPoints.SetText(FormatNumberSpace(mapActivityPoints));
    }

    private void DrawGrid(bool redraw)
    {
        var offset = (float)FrameCampaignViewport.ScrollOffset.Y;
        var firstRow = 0;
        while (firstRow < Rows.Count && Rows[firstRow].Top + Rows[firstRow].Height <= offset)
        {
            firstRow += 1;
        }
        if (!redraw && firstRow == FirstRenderedRow)
        {
            return;
        }
        FirstRenderedRow = firstRow;

        // A fixed set of frameinstances is recycled as rows enter the clipped viewport.
        for (var slot = 0; slot < FrameCampaignGrid.Controls.Count; slot++)
        {
            var rowIndex = firstRow + slot;
            var rowFrame = (FrameCampaignGrid.Controls[slot] as CMlFrame)!;
            var selectorRow = (FrameCampaignSelectors.Controls[slot] as CMlFrame)!;
            if (Campaign is null || rowIndex >= Rows.Count)
            {
                rowFrame.Hide();
                selectorRow.Hide();
                continue;
            }

            rowFrame.Show();
            var row = Rows[rowIndex];
            var group = Campaign.MapGroups[row.GroupIndex];
            rowFrame.RelativePosition_V3.Y = -row.Top;
            var groupBar = (rowFrame.GetFirstChild("FrameGroupBar") as CMlFrame)!;
            var mapRow = (rowFrame.GetFirstChild("FrameMapRow") as CMlFrame)!;
            groupBar.Visible = row.FirstMapIndex == -1;
            mapRow.Visible = row.FirstMapIndex != -1;
            selectorRow.Visible = row.FirstMapIndex != -1;
            if (groupBar.Visible)
            {
                var accent = (groupBar.GetFirstChild("QuadGroupAccent") as CMlQuad)!;
                var groupName = (groupBar.GetFirstChild("LabelGroupName") as CMlLabel)!;
                var mapCount = (groupBar.GetFirstChild("LabelGroupMapCount") as CMlLabel)!;
                groupName.SetText($"Group {row.GroupIndex + 1}");
                if (row.GroupIndex < GroupNames.Length)
                {
                    groupName.SetText(GroupNames[row.GroupIndex]);
                }
                accent.ModulateColor = new Vec3(.6f, .75f, .9f);
                if (row.GroupIndex < GroupColors.Length)
                {
                    accent.ModulateColor = GroupColors[row.GroupIndex];
                }
                if (group.MapInfos.Count == 1)
                {
                    mapCount.SetText("1 map");
                }
                else
                {
                    mapCount.SetText($"{group.MapInfos.Count} maps");
                }
            }
            else
            {
                selectorRow.RelativePosition_V3.Y = rowFrame.RelativePosition_V3.Y + mapRow.RelativePosition_V3.Y;
                for (var column = 0; column < mapRow.Controls.Count; column++)
                {
                    var tile = (mapRow.Controls[column] as CMlFrame)!;
                    var selector = (selectorRow.Controls[column] as CMlFrame)!;
                    var mapIndex = row.FirstMapIndex + column;
                    var hasMap = mapIndex < group.MapInfos.Count;
                    tile.Visible = hasMap;
                    selector.Visible = hasMap;
                    if (hasMap)
                    {
                        DrawMapTile(tile, selector, group.MapInfos[mapIndex], rowIndex, column);
                    }
                }
            }
        }
    }

    private void ReleaseScrollbar()
    {
        if (DraggingScrollbar && ScrollbarMouseOut)
        {
            AnimMgr.Add(QuadScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        DraggingScrollbar = false;
        ScrollbarMouseOut = false;
    }

    private void UpdateGridScroll()
    {
        var max = (float)FrameCampaignViewport.ScrollMax.Y;
        if (DraggingScrollbar && MouseLeftButton && max > 0)
        {
            var trackTop = (float)QuadScrollbarTrack.AbsolutePosition_V3.Y;
            var travel = ViewportHeight - (float)QuadScrollbar.Size.Y;
            var thumbOffset = MathLib.Clamp(trackTop - MouseY - ScrollbarGrabOffset, 0f, travel);
            FrameCampaignViewport.ScrollOffset.Y = max * thumbOffset / travel;
        }
        else if (DraggingScrollbar)
        {
            ReleaseScrollbar();
        }

        var offset = (float)FrameCampaignViewport.ScrollOffset.Y;
        if (max > 0)
        {
            QuadScrollbar.RelativePosition_V3.Y = -offset / max * (ViewportHeight - QuadScrollbar.Size.Y);
        }
        QuadGridScrollArea.RelativePosition_V3.Y = -offset;
        DrawGrid(false);
    }

    private void BuildGrid()
    {
        Rows.Clear();
        var top = 0f;
        if (Campaign is not null && Campaign.MapGroups.Count > 0)
        {
            for (var groupIndex = 0; groupIndex < Campaign.MapGroups.Count; groupIndex++)
            {
                var mapCount = Campaign.MapGroups[groupIndex].MapInfos.Count;
                if (mapCount == 0)
                {
                    continue;
                }

                SGridRow groupRow = new() { GroupIndex = groupIndex, FirstMapIndex = -1, Top = top, Height = GroupBarHeight };
                Rows.Add(groupRow);
                top += GroupBarHeight;
                var mapIndex = 0;
                while (mapIndex < mapCount)
                {
                    SGridRow mapRow = new() { GroupIndex = groupIndex, FirstMapIndex = mapIndex, Top = top, Height = MapRowHeight };
                    Rows.Add(mapRow);
                    top += MapRowHeight;
                    mapIndex += Columns;
                }
            }
        }
        LabelEmptyCampaign.Visible = Rows.Count == 0;
        QuadQuickplay.Parent.Visible = Rows.Count > 0;
        FrameCampaignViewport.ScrollMax.Y = MathLib.Max(0f, top - ViewportHeight);
        FrameCampaignViewport.ScrollOffset.Y = 0;
        ReleaseScrollbar();
        QuadScrollbar.Visible = top > ViewportHeight;
        QuadScrollbarTrack.Visible = QuadScrollbar.Visible;
        if (QuadScrollbar.Visible)
        {
            QuadScrollbar.Size.Y = MathLib.Clamp(ViewportHeight * ViewportHeight / top, 12f, ViewportHeight - 1f);
            QuadScrollbar.RelativePosition_V3.Y = 0;
        }
        DrawGrid(true);
    }

    private void ReleaseCampaignScrollbar()
    {
        if (DraggingCampaignScrollbar && CampaignScrollbarMouseOut)
        {
            AnimMgr.Add(QuadCampaignScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        }
        DraggingCampaignScrollbar = false;
        CampaignScrollbarMouseOut = false;
    }

    // The scrollbar only shows when the campaigns don't fit the list
    private void SetupCampaignListScroll()
    {
        var height = MathLib.ToReal(CampaignCount) * CampaignEntryHeight;
        FrameCampaignListViewport.ScrollMax.Y = MathLib.Max(0f, height - CampaignListHeight);
        FrameCampaignListViewport.ScrollOffset.Y = 0;
        ReleaseCampaignScrollbar();
        QuadCampaignScrollbar.Visible = height > CampaignListHeight;
        QuadCampaignScrollbarTrack.Visible = QuadCampaignScrollbar.Visible;
        if (QuadCampaignScrollbar.Visible)
        {
            QuadCampaignScrollbar.Size.Y = MathLib.Clamp(CampaignListHeight * CampaignListHeight / height, 8f, CampaignListHeight - 1f);
            QuadCampaignScrollbar.RelativePosition_V3.Y = 0;
        }
    }

    private void UpdateCampaignListScroll()
    {
        var max = (float)FrameCampaignListViewport.ScrollMax.Y;
        if (DraggingCampaignScrollbar && MouseLeftButton && max > 0)
        {
            var trackTop = (float)QuadCampaignScrollbarTrack.AbsolutePosition_V3.Y;
            var travel = CampaignListHeight - (float)QuadCampaignScrollbar.Size.Y;
            var thumbOffset = MathLib.Clamp(trackTop - MouseY - CampaignScrollbarGrabOffset, 0f, travel);
            FrameCampaignListViewport.ScrollOffset.Y = max * thumbOffset / travel;
        }
        else if (DraggingCampaignScrollbar)
        {
            ReleaseCampaignScrollbar();
        }

        var offset = (float)FrameCampaignListViewport.ScrollOffset.Y;
        if (max > 0)
        {
            QuadCampaignScrollbar.RelativePosition_V3.Y = -offset / max * (CampaignListHeight - QuadCampaignScrollbar.Size.Y);
        }
        QuadCampaignListScrollArea.RelativePosition_V3.Y = 5 - offset;
    }

    // Scrolls the list just enough to show the campaign entry focused by keyboard or gamepad
    private void ScrollCampaignListTo(int index)
    {
        var top = MathLib.ToReal(index) * CampaignEntryHeight;
        var min = MathLib.Max(0f, top + CampaignEntryHeight - CampaignListHeight);
        var offset = (float)FrameCampaignListViewport.ScrollOffset.Y;
        FrameCampaignListViewport.ScrollOffset.Y = MathLib.Clamp(offset, min, top);
    }

    private void UpdateCampaignList()
    {
        for (var i = 0; i < FrameCampaignList.Controls.Count; i++)
        {
            var entry = (FrameCampaignList.Controls[i] as CMlFrame)!;
            entry.Visible = i < CampaignCount;
            if (!entry.Visible)
            {
                continue;
            }

            var button = (entry.GetFirstChild("QuadCampaignButton") as CMlQuad)!;
            var artFrame = (entry.GetFirstChild("FrameCampaignArt") as CMlFrame)!;
            var art = (artFrame.GetFirstChild("QuadCampaignArt") as CMlQuad)!;
            var label = (entry.GetFirstChild("LabelCampaignEntry") as CMlLabel)!;
            var skillpoints = (entry.GetFirstChild("LabelCampaignSkillpoints") as CMlLabel)!;
            var activityPoints = (entry.GetFirstChild("LabelCampaignActivityPoints") as CMlLabel)!;
            var name = CampaignName(i);
            var key = CampaignKey(i);
            button.DataAttributeSet("Campaign", i.ToString());
            button.StyleSelected = i == CampaignIndex || i == SidebarFocus;
            var hasArt = i < CampaignKeys.Length;
            artFrame.Visible = hasArt;
            if (hasArt && art.ImageUrl == "")
            {
                art.ChangeImageUrl($"file://Media/{key}Button.jpg");
            }
            art.Opacity = .45f;
            if (i == CampaignIndex)
            {
                art.Opacity = .85f;
            }
            label.SetText(name);

            // campaigns without any points of the player are left out of the stats, they show 0
            skillpoints.Visible = ReceivedSkillpointBreakdown;
            skillpoints.SetText("0");
            if (CampaignSkillpoints.ContainsKey(key))
            {
                skillpoints.SetText(FormatNumberSpace(CampaignSkillpoints[key]));
            }

            activityPoints.Visible = ReceivedActivityPointBreakdown;
            activityPoints.SetText("0");
            if (CampaignActivityPoints.ContainsKey(key))
            {
                activityPoints.SetText(FormatNumberSpace(CampaignActivityPoints[key]));
            }
        }
        QuadQuickplay.StyleSelected = SidebarFocus == CampaignCount;
        if (SidebarFocus >= 0 && SidebarFocus < CampaignCount)
        {
            ScrollCampaignListTo(SidebarFocus);
        }
    }

    private string LeaderboardKey(CMapInfo map, string car, string zone)
    {
        return $"{map.MapUid}@{zone}@{car}";
    }

    private void ClearGhostSelection()
    {
        if (GhostSelection is not null)
        {
            if (GhostSelection.ControlId == "LabelPersonalBest")
            {
                var label = (GhostSelection as CMlLabel)!;
                label.TextColor = new Vec3(1, 1, 1);
            }
            else
            {
                GhostSelection.Parent.Controls[1].Hide();
            }
            GhostSelection = null;
        }
    }

    // The validation label shows when the validation was driven and the validator's login in a tooltip when hovered
    private static void SetValidation(CMlLabel validation, string text, string drivenAt, string login)
    {
        validation.SetText(text);
        validation.DataAttributeSet("DrivenAt", drivenAt);
        validation.DataAttributeSet("Login", login);
        // Sizes the label to its text (up to its width in the manialink), so that only the visible text is hoverable
        validation.Size.X = MathLib.Min(validation.ComputeWidth(text), 44f);
    }

    private void DrawCarStats(CMapInfo? map, CMlFrame board, int column)
    {
        var car = CarAtColumn(column);
        var heading = (FrameCars.Controls[column] as CMlLabel)!;
        var validation = (FrameValidations.Controls[column] as CMlLabel)!;
        var rank = (FrameRanks.Controls[column] as CMlLabel)!;
        var pb = (board.GetFirstChild("LabelPersonalBest") as CMlLabel)!;
        var hasMap = map is not null;
        var available = hasMap && IsCarAvailable(map!, car);
        heading.SetText(car);
        heading.TextColor = new Vec3(1, 1, 1);
        validation.Visible = hasMap;
        rank.Visible = !hasMap || available;
        pb.Parent.Visible = !hasMap || available;
        pb.DataAttributeSet("Car", car);
        pb.DataAttributeSet("Time", "-1");
        pb.DataAttributeSet("GhostUrl", "");
        pb.SetText("--:--.---");
        rank.SetText("-/-");

        if (map is null)
        {
            return;
        }

        if (!available)
        {
            heading.TextColor = new Vec3(.65f, .65f, .65f);
            SetValidation(validation, "$888default car disabled", "", "");
            return;
        }

        // the online PB is trusted over the local one once the leaderboard is received, -1 when it has no record of the player
        // clicking the label views the online PB ghost by its url, or the local PB ghost without one
        var time = ScoreMgr.Map_GetRecord(null, map.MapUid, ScoreContext(map, car));
        if (OnlinePersonalBests.ContainsKey(map.MapUid) && OnlinePersonalBests[map.MapUid].ContainsKey(car))
        {
            time = OnlinePersonalBests[map.MapUid][car];
            pb.DataAttributeSet("GhostUrl", OnlinePersonalBestGhostUrls[map.MapUid][car]);
        }

        pb.DataAttributeSet("Time", time.ToString());
        if (time > 0)
        {
            pb.SetText(FormatTime(time));
        }

        // the map author validated the default car, so it has no validation of its own
        var isDefaultCar = IsDefaultCar(map, car);
        if (isDefaultCar)
        {
            SetValidation(validation, $"validated by {map.AuthorNickName}", "", "");
        }

        var combinationKey = $"{car}_0";
        if (!TitleCombinations.ContainsKey(map.MapUid) || !TitleCombinations[map.MapUid].ContainsKey(combinationKey))
        {
            if (!isDefaultCar)
            {
                if (TitleCombinations.Count == 0)
                {
                    SetValidation(validation, "$888unknown validator", "", "");
                }
                else
                {
                    SetValidation(validation, "$888you can validate this!", "", "");
                }
            }
            rank.SetText("-/0");
            return;
        }

        var combination = TitleCombinations[map.MapUid][combinationKey];
        if (!isDefaultCar)
        {
            var validator = combination.VL;
            if (SoloUserInfos.ContainsKey(validator))
            {
                validator = SoloUserInfos[validator].N;
            }
            if (validator == "")
            {
                SetValidation(validation, "$888unknown validator", "", "");
            }
            else
            {
                SetValidation(validation, $"validated by {validator}", combination.VD, combination.VL);
            }
        }

        var playerRank = 1;
        var total = 0;
        var i = 0;
        while (i + 1 < combination.S.Count)
        {
            var count = combination.S[i + 1];
            total += count;
            if (combination.S[i] < time)
            {
                playerRank += count;
            }
            i += 2;
        }
        if (time > 0)
        {
            rank.SetText($"{playerRank}/{total}");
        }
        else
        {
            rank.SetText($"-/{total}");
        }
    }

    private void DrawRatings(CMapInfo? map)
    {
        for (var i = 0; i < Cars.Length; i++)
        {
            var car = Cars[i];
            var difficulty = (FrameDifficultyRatings.Controls[i] as CMlGauge)!;
            var quality = (FrameQualityRatings.Controls[i] as CMlGauge)!;
            var label = (FrameRatingsCars.Controls[i] as CMlLabel)!;
            var star = FrameStars.Controls[i];
            var combinationKey = $"{car}_0";
            var starKey = $"{car}_0_Time";
            var color = new Vec3(1, 1, 1);
            difficulty.Ratio = 0;
            quality.Ratio = 0;
            star.Hide();
            if (map is not null)
            {
                if (!IsCarAvailable(map, car))
                {
                    color = new Vec3(.55f, .55f, .55f);
                }
                else
                {
                    if (TitleCombinations.ContainsKey(map.MapUid) && TitleCombinations[map.MapUid].ContainsKey(combinationKey))
                    {
                        var combination = TitleCombinations[map.MapUid][combinationKey];
                        difficulty.Ratio = MathLib.Max(0f, combination.D);
                        quality.Ratio = MathLib.Max(0f, combination.Q);
                    }
                    // the default car is validated by the map author, so a missing validation is only marked for envimix cars
                    else if (TitleCombinations.Count > 0 && !IsDefaultCar(map, car))
                    {
                        color = new Vec3(1, 0, 0);
                    }
                    if (TitleStars.ContainsKey(map.MapUid) && TitleStars[map.MapUid].ContainsKey(starKey))
                    {
                        star.DataAttributeSet("Login", TitleStars[map.MapUid][starKey]);
                        star.Show();
                    }
                }
            }

            difficulty.Color = color;
            quality.Color = color;
            label.TextColor = color;
        }
    }

    private void DrawLeaderboard(CMlFrame board, string car)
    {
        var viewport = (board.GetFirstChild("FrameScrollRecords") as CMlFrame)!;
        var records = (board.GetFirstChild("FrameRecords") as CMlFrame)!;
        var status = (board.GetFirstChild("LabelStatus") as CMlLabel)!;
        var loader = board.GetFirstChild("QuadLoadingLeaderboard");
        var map = SelectedMap;
        var unavailable = map is not null && !IsCarAvailable(map, car);
        var key = "";
        if (map is not null && !unavailable && MapConfirmedAt != -1)
        {
            key = LeaderboardKey(map, car, LeaderboardZone);
        }

        var hasRecords = key != "" && Leaderboards.ContainsKey(key);
        var hasError = key != "" && LeaderboardErrors.ContainsKey(key);
        var isLoading = key != "" && !hasRecords && !hasError;
        viewport.Visible = hasRecords;
        loader.Visible = isLoading;
        status.Visible = !hasRecords && !isLoading;
        if (!hasRecords)
        {
            viewport.ScrollMax.Y = 0;
            viewport.ScrollOffset.Y = 0;
            if (unavailable)
            {
                status.SetText("");
            }
            else if (map is null || MapConfirmedAt == -1)
            {
                status.SetText("...confirm map to load...");
            }
            else if (hasError)
            {
                var error = LeaderboardErrors[key];
                if (error == 10006)
                {
                    status.SetText("offline mode");
                }
                else
                {
                    status.SetText($"error {error}");
                }
            }
            return;
        }

        var entries = Leaderboards[key].Records;
        viewport.ScrollMax.Y = MathLib.Max(0f, (entries.Length - records.Controls.Count) * 5f);
        var offset = MathLib.Clamp((float)viewport.ScrollOffset.Y, 0f, (float)viewport.ScrollMax.Y);
        LeaderboardScrollOffsets[viewport] = offset;
        records.RelativePosition_V3.Y = -offset;
        viewport.GetFirstChild("QuadRecordsScrollArea").RelativePosition_V3.Y = 2 - offset;

        var index = MathLib.NearestInteger(offset / 5);
        var rank = index + 1;
        var previous = index;
        while (previous > 0 && previous < entries.Length && entries[previous].Time == entries[previous - 1].Time)
        {
            rank -= 1;
            previous -= 1;
        }

        foreach (var control in records.Controls)
        {
            var recordFrame = (control as CMlFrame)!;
            var label = (recordFrame.Controls[0] as CMlLabel)!;
            recordFrame.Controls[1].Hide();
            recordFrame.Visible = index < entries.Length || (entries.Length == 0 && index == 0);
            label.Visible = recordFrame.Visible;
            if (index < entries.Length)
            {
                var entry = entries[index];
                if (index > 0 && entry.Time != entries[index - 1].Time)
                {
                    rank = index + 1;
                }
                label.SetText($"{TextLib.FormatInteger(rank, 2)} {FormatTime(entry.Time)}  {entry.User.Nickname}");
                label.DataAttributeSet("Car", car);
                label.DataAttributeSet("GhostUrl", entry.GhostUrl);
                label.DataAttributeSet("Login", entry.User.Login);
                label.Opacity = 1;
                if (entry.Removed)
                {
                    label.Opacity = .5f;
                }
                recordFrame.Controls[1].Visible = GhostSelection == label;
            }
            else if (recordFrame.Visible)
            {
                label.SetText("01 -:--.---  $i$888you could be here!");
                label.DataAttributeSet("GhostUrl", "");
                label.DataAttributeSet("Login", "");
                label.Opacity = 1;
            }

            index += 1;
        }
    }

    private void UpdateMapOverview(bool resetScroll)
    {
        var map = SelectedMap;
        if (map is null)
        {
            LabelSelectedMapName.SetText("...");
            LabelSelectedMapName.TextSizeReal = 9;
            LabelSelectedMapName.RelativePosition_V3.Y = 0;
        }
        else
        {
            LabelSelectedMapName.SetText(map.Name);
            LabelSelectedMapName.TextSizeReal = 9;
            // Fit the name narrower than the Play button below it, with a margin of 5 on each side
            ShrinkLabelText(LabelSelectedMapName, map.Name, "$o", (float)QuadPlay.Size.X - 10f);
            // The label is top aligned, so move a shrunk name down to keep it centered on the full size text
            // (Envimix Turbo moves its size 3 names down by 3 from the size 9 position).
            LabelSelectedMapName.RelativePosition_V3.Y = -(9f - LabelSelectedMapName.TextSizeReal) / 2f;
        }
        QuadPlay.Visible = map is not null;
        QuadExplore.Visible = map is not null;
        QuadTM2Cars.StyleSelected = !IsTMUF;
        QuadTMUFCars.StyleSelected = IsTMUF;
        DrawRatings(map);

        for (var i = 0; i < FrameLeaderboards.Controls.Count; i++)
        {
            var board = (FrameLeaderboards.Controls[i] as CMlFrame)!;
            var visible = IsTMUF || i < 5;
            var isFunnyCar = !IsTMUF && i == 5;
            board.Visible = visible;
            FrameCars.Controls[i].Visible = visible || isFunnyCar;
            FrameValidations.Controls[i].Visible = visible || isFunnyCar;
            FrameRanks.Controls[i].Visible = visible;
            if (isFunnyCar)
            {
                var heading = (FrameCars.Controls[i] as CMlLabel)!;
                heading.SetText(FunnyCar);
                heading.TextColor = new Vec3(1, 1, 1);
                SetValidation((FrameValidations.Controls[i] as CMlLabel)!, "$888...send us suggestions!", "", "");
            }
            if (!visible)
            {
                continue;
            }

            if (resetScroll)
            {
                var viewport = (board.GetFirstChild("FrameScrollRecords") as CMlFrame)!;
                viewport.ScrollOffset.Y = 0;
            }
            DrawCarStats(map, board, i);
            DrawLeaderboard(board, CarAtColumn(i));
        }
    }

    private void LoadLeaderboards()
    {
        if (SelectedMap is null || MapConfirmedAt == -1)
        {
            return;
        }

        ImmutableArray<string> carsToRequest = new();
        var map = SelectedMap;
        var columnCount = VisibleCarColumns();
        for (var column = 0; column < columnCount; column++)
        {
            var car = CarAtColumn(column);
            if (!IsCarAvailable(map, car))
            {
                continue;
            }

            var key = LeaderboardKey(map, car, LeaderboardZone);
            if (!LeaderboardRequestedAt.ContainsKey(key) || Now - LeaderboardRequestedAt[key] >= 60000)
            {
                LeaderboardRequestedAt[key] = Now;
                LeaderboardErrors.Remove(key);
                carsToRequest.Add(car);
            }
        }

        if (carsToRequest.Length > 0)
        {
            SendCustomEvent("LoadLeaderboards", new[] { map.MapUid, GetLaps(map).ToString(), carsToRequest.ToJson(), LeaderboardZone });
        }
    }

    private void ProcessLeaderboard(string type, IList<string> data)
    {
        if (data.Count < 4)
        {
            return;
        }
        var mapUid = data[0];
        var car = data[1];
        var zone = data[3];
        // The response identifies the map, car and zone. The lap count is fixed by the map.
        var key = $"{mapUid}@{zone}@{car}";
        if (type == "LeaderboardData")
        {
            SEnvimaniaRecordsResponse response = new();
            if (response.FromJson(data[2]))
            {
                Leaderboards[key] = response;
                LeaderboardErrors.Remove(key);

                if (!OnlinePersonalBests.ContainsKey(mapUid))
                {
                    OnlinePersonalBests[mapUid] = new();
                    OnlinePersonalBestGhostUrls[mapUid] = new();
                }

                // the player's record is in every zone of theirs, so any zone's leaderboard has it
                // the leaderboard is trusted over the local record, so no record in it means no PB (-1)
                OnlinePersonalBests[mapUid][car] = -1;
                OnlinePersonalBestGhostUrls[mapUid][car] = "";
                foreach (var leaderboardRecord in response.Records)
                {
                    if (leaderboardRecord.User.Login == LocalUser.Login && leaderboardRecord.Time > 0 && !leaderboardRecord.Removed)
                    {
                        OnlinePersonalBests[mapUid][car] = leaderboardRecord.Time;
                        OnlinePersonalBestGhostUrls[mapUid][car] = leaderboardRecord.GhostUrl;
                        break;
                    }
                }
            }
            else
            {
                LeaderboardErrors[key] = 500;
            }
        }
        else
        {
            LeaderboardErrors[key] = TextLib.ToInteger(data[2]);
        }

        if (SelectedMap is null || SelectedMap.MapUid != mapUid)
        {
            return;
        }
        var columnCount = VisibleCarColumns();
        for (var i = 0; i < columnCount; i++)
        {
            if (CarAtColumn(i) == car)
            {
                var board = (FrameLeaderboards.Controls[i] as CMlFrame)!;
                // the PB comes from any zone's leaderboard
                DrawCarStats(SelectedMap, board, i);
                if (MapConfirmedAt == -1 || LeaderboardZone != zone)
                {
                    break;
                }
                if (GhostSelection is not null && GhostSelection.ControlId != "LabelPersonalBest" && GhostSelection.DataAttributeGet("Car") == car)
                {
                    ClearGhostSelection();
                }
                DrawLeaderboard(board, car);
                break;
            }
        }
    }

    private void SwitchCars(bool isTMUF)
    {
        ClearGhostSelection();
        IsTMUF = isTMUF;
        if (!isTMUF)
        {
            PickFunnyCar();
        }
        LoadLeaderboards();
        UpdateMapOverview(true);
    }

    private string GetZonePath(IList<string> zones)
    {
        var path = zones[0];
        var i = 1;
        while (i <= LeaderboardZoneIndex)
        {
            path = $"{path}|{zones[i]}";
            i += 1;
        }
        return path;
    }

    private void UpdateLeaderboardZone()
    {
        ClearGhostSelection();
        IList<string> zones = TextLib.Split("|", LocalUser.ZonePath);
        LeaderboardZoneIndex += 1;
        if (LeaderboardZoneIndex >= zones.Count)
        {
            LeaderboardZoneIndex = 0;
        }

        LeaderboardZone = "World";
        var zoneName = "World";
        if (zones.Count > 0 && zones[LeaderboardZoneIndex] != "")
        {
            zoneName = zones[LeaderboardZoneIndex];
            LeaderboardZone = GetZonePath(zones);
        }
        FitLabelText(LabelLeaderboardZone, zoneName, 2);
        LoadLeaderboards();
        UpdateMapOverview(true);
    }

    // The map groups of each campaign, in the order of its map folders
    private ImmutableArray<string> GetGroupNames(int campaignIndex)
    {
        var campaignKey = CampaignKey(campaignIndex);
        if (campaignKey == "TMNF" || campaignKey == "Stadium" || campaignKey == "StarTrack")
        {
            return new() { "White", "Green", "Blue", "Red", "Black" };
        }

        if (campaignKey == "TMUF")
        {
            return new() { "White", "Green", "Blue", "Red", "Black", "United" };
        }

        if (campaignKey == "TMN")
        {
            return new() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "Bonus A", "Bonus B", "Pro A" };
        }

        // Campaigns with all of their maps in one folder have a single group named after the campaign
        return new() { CampaignName(campaignIndex) };
    }

    // Groups without a color get the default accent
    private ImmutableArray<Vec3> GetGroupColors(int campaignIndex)
    {
        var campaignKey = CampaignKey(campaignIndex);
        if (campaignKey == "TMNF" || campaignKey == "Stadium" || campaignKey == "StarTrack" || campaignKey == "TMUF")
        {
            return new()
            {
                new Vec3(.88f, .9f, .93f),
                new Vec3(.4f, .78f, .48f),
                new Vec3(.38f, .65f, .95f),
                new Vec3(.88f, .4f, .4f),
                new Vec3(.47f, .45f, .55f),
            };
        }

        return new();
    }

    private void SelectCampaign(int index)
    {
        if (index < 0 || index >= CampaignCount)
        {
            return;
        }

        var soloCampaignIndex = Local<int>.For(Page);
        soloCampaignIndex.Set(index * CampaignSetSize);
        CampaignIndex = index;
        Campaign = DataFileMgr.Campaigns[index * CampaignSetSize];
        GroupNames = GetGroupNames(index);
        GroupColors = GetGroupColors(index);
        SelectedMap = null;
        SelectedRow = -1;
        MapConfirmedAt = -1;
        MapPreviewByKeyboard = false;
        ClearGhostSelection();
        UpdateCampaignList();
        BuildGrid();
        UpdateMapOverview(true);
    }

    // Every switch to another campaign has a small chance to show its maps as they look in TM2020, until the next switch
    // Selecting the current campaign again does nothing, so the chance can't be rolled by clicking it repeatedly
    private void SwitchCampaign(int index)
    {
        if (index == CampaignIndex)
        {
            return;
        }

        ShowTM2020Thumbnails = MathLib.Rand(0, TM2020ThumbnailOdds - 1) == 0;
        SelectCampaign(index);
    }

    // Records driven in a played map make its known online PBs outdated, so they are forgotten and requested again
    private void ForgetOnlinePersonalBests()
    {
        OnlinePersonalBests.Clear();
        OnlinePersonalBestGhostUrls.Clear();
        LeaderboardRequestedAt.Clear();
    }

    private void SendMapAction(string type)
    {
        if (SelectedMap is null)
        {
            return;
        }

        if (type == "PlayMap")
        {
            ForgetOnlinePersonalBests();
        }

        var row = Rows[SelectedRow];
        SendCustomEvent(type, new[] { row.GroupIndex.ToString(), (row.FirstMapIndex + SelectedColumn).ToString() });
    }

    private void SelectMap(int rowIndex, int column, bool confirm, bool keyboard)
    {
        if (Campaign is null || rowIndex < 0 || rowIndex >= Rows.Count)
        {
            return;
        }

        var row = Rows[rowIndex];
        var group = Campaign.MapGroups[row.GroupIndex];
        var mapIndex = row.FirstMapIndex + column;
        if (row.FirstMapIndex < 0 || column < 0 || mapIndex >= group.MapInfos.Count)
        {
            return;
        }

        var redrawGrid = confirm || keyboard || MapConfirmedAt != -1 || MapPreviewByKeyboard;
        MapConfirmedAt = -1;
        if (confirm)
        {
            MapConfirmedAt = Now;
        }
        MapPreviewByKeyboard = keyboard && !confirm;
        SelectedRow = rowIndex;
        SelectedColumn = column;
        SelectedMap = group.MapInfos[mapIndex];
        ClearGhostSelection();
        if (keyboard)
        {
            var offset = (float)FrameCampaignViewport.ScrollOffset.Y;
            var min = MathLib.Max(0f, row.Top + row.Height - ViewportHeight);
            FrameCampaignViewport.ScrollOffset.Y = MathLib.Clamp(offset, min, row.Top);
        }
        if (redrawGrid)
        {
            DrawGrid(true);
        }
        LoadLeaderboards();
        UpdateMapOverview(true);
    }

    private void ClickMap(CMlControl control)
    {
        var row = TextLib.ToInteger(control.DataAttributeGet("Row"));
        var column = TextLib.ToInteger(control.DataAttributeGet("Column"));
        var alreadyConfirmed = MapConfirmedAt != -1 && row == SelectedRow && column == SelectedColumn;
        if (alreadyConfirmed && Now - MapConfirmedAt < 500)
        {
            SendMapAction("PlayMap");
            return;
        }

        Audio.PlaySoundEvent(CAudioManager.ELibSound.Valid, 0, 1);
        SelectMap(row, column, !alreadyConfirmed, false);
    }

    private void Quickplay()
    {
        if (Rows.Count > 0)
        {
            PlayClickSound();
            ForgetOnlinePersonalBests();
            SendCustomEvent("Quickplay", new[] { "[]" });
        }
    }

    private void HandleNavigation(CMlScriptEvent.EMenuNavAction action)
    {
        if (action == CMlScriptEvent.EMenuNavAction.Cancel)
        {
            SendCustomEvent("MainMenu", new[] { "" });
            return;
        }

        if (SidebarFocus != -1)
        {
            switch (action)
            {
                case CMlScriptEvent.EMenuNavAction.Left:
                    SidebarFocus = -1;
                    break;
                case CMlScriptEvent.EMenuNavAction.Up:
                    SidebarFocus = MathLib.Max(0, SidebarFocus - 1);
                    break;
                case CMlScriptEvent.EMenuNavAction.Down:
                    SidebarFocus = MathLib.Min(CampaignCount, SidebarFocus + 1);
                    break;
                case CMlScriptEvent.EMenuNavAction.Select:
                    if (SidebarFocus == CampaignCount)
                    {
                        Quickplay();
                    }
                    else if (SidebarFocus != CampaignIndex)
                    {
                        SwitchCampaign(SidebarFocus);
                    }
                    break;
            }
            UpdateCampaignList();
            return;
        }

        if (Campaign is null || Rows.Count == 0)
        {
            SidebarFocus = CampaignIndex;
            UpdateCampaignList();
            return;
        }
        if (SelectedRow == -1)
        {
            SelectMap(1, 0, action == CMlScriptEvent.EMenuNavAction.Select, true);
            return;
        }

        var rowIndex = SelectedRow;
        var column = SelectedColumn;
        switch (action)
        {
            case CMlScriptEvent.EMenuNavAction.Select:
                if (MapConfirmedAt == -1)
                {
                    SelectMap(rowIndex, column, true, true);
                }
                else
                {
                    SendMapAction("PlayMap");
                }
                return;
            case CMlScriptEvent.EMenuNavAction.Left:
                column = MathLib.Max(0, column - 1);
                break;
            case CMlScriptEvent.EMenuNavAction.Right:
                var row = Rows[rowIndex];
                var rowEnd = MathLib.Min(Columns, Campaign.MapGroups[row.GroupIndex].MapInfos.Count - row.FirstMapIndex);
                if (column + 1 == rowEnd)
                {
                    SidebarFocus = CampaignIndex;
                    UpdateCampaignList();
                    return;
                }
                column += 1;
                break;
            case CMlScriptEvent.EMenuNavAction.Up:
                rowIndex -= 1;
                if (rowIndex >= 0 && Rows[rowIndex].FirstMapIndex == -1)
                {
                    rowIndex -= 1;
                }
                break;
            case CMlScriptEvent.EMenuNavAction.Down:
                rowIndex += 1;
                if (rowIndex < Rows.Count && Rows[rowIndex].FirstMapIndex == -1)
                {
                    rowIndex += 1;
                }
                break;
        }

        if (rowIndex >= 0 && rowIndex < Rows.Count && (rowIndex != SelectedRow || column != SelectedColumn))
        {
            var row = Rows[rowIndex];
            column = MathLib.Min(column, Campaign.MapGroups[row.GroupIndex].MapInfos.Count - row.FirstMapIndex - 1);
            SelectMap(rowIndex, column, false, true);
        }
    }

    private void HandleGhostClick(CMlControl control)
    {
        if (SelectedMap is null)
        {
            return;
        }

        var car = control.DataAttributeGet("Car");
        var ghostUrl = control.DataAttributeGet("GhostUrl");
        var personalBest = control.ControlId == "LabelPersonalBest";
        if (car == "" || !IsCarAvailable(SelectedMap, car)
            || (personalBest && control.DataAttributeGet("Time") == "-1")
            || (!personalBest && ghostUrl == ""))
        {
            return;
        }

        if (GhostSelection == control)
        {
            ClearGhostSelection();
            var row = Rows[SelectedRow];
            SendCustomEvent("ViewGhost", new[] { row.GroupIndex.ToString(), (row.FirstMapIndex + SelectedColumn).ToString(), car, ghostUrl });
            return;
        }

        ClearGhostSelection();
        GhostSelection = control;
        if (personalBest)
        {
            var label = (control as CMlLabel)!;
            label.TextColor = new Vec3(.5f, .8f, 1);
        }
        else
        {
            control.Parent.Controls[1].Show();
        }
    }

    private void AnimateMapHover(CMlControl button, string scale)
    {
        var animation = $"<frame scale=\"{scale}\"/>";
        AnimMgr.Add(button.Parent, animation, 120, CAnimManager.EAnimManagerEasing.QuadOut);
        if (MapTileArtwork.ContainsKey(button))
        {
            AnimMgr.Add(MapTileArtwork[button], animation, 120, CAnimManager.EAnimManagerEasing.QuadOut);
        }
    }

    private void ShowCampaignOverviewFrame()
    {
        FrameCampaignOverview.RelativePosition_V3.Y = -50;
        AnimMgr.Add(FrameCampaignOverview, "<frame pos=\"0 80\"/>", 600, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    private void HideCampaignOverviewFrame()
    {
        AnimMgr.Add(FrameCampaignOverview, "<frame pos=\"0 -50\"/>", 400, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    private void ShowMapOverviewFrame()
    {
        FrameMapOverview.RelativePosition_V3.Y = 10;
        AnimMgr.Add(FrameMapOverview, "<frame pos=\"-155 -41\"/>", 400, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    private void HideMapOverviewFrame()
    {
        AnimMgr.Add(FrameMapOverview, "<frame pos=\"-155 10\"/>", 600, CAnimManager.EAnimManagerEasing.QuadOut);
    }

    public SoloMenu()
    {
        QuadBack.MouseClick += () =>
        {
            PlayClickSound();
            SendCustomEvent("MainMenu", new[] { "" });
        };
        QuadPlay.MouseClick += () =>
        {
            PlayClickSound();
            SendMapAction("PlayMap");
        };
        QuadExplore.MouseClick += () =>
        {
            PlayClickSound();
            SendMapAction("ExploreMap");
        };
        QuadQuickplay.MouseClick += () => { Quickplay(); };
        QuadTM2Cars.MouseClick += () => { SwitchCars(false); };
        QuadTMUFCars.MouseClick += () => { SwitchCars(true); };
        QuadLeaderboardZone.MouseClick += () => { UpdateLeaderboardZone(); };
        QuadScrollbar.MouseClick += () =>
        {
            DraggingScrollbar = true;
            ScrollbarGrabOffset = (float)QuadScrollbar.AbsolutePosition_V3.Y - MouseY;
        };
        QuadScrollbar.MouseOver += () =>
        {
            AnimMgr.Add(QuadScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        };
        QuadScrollbar.MouseOut += () =>
        {
            if (DraggingScrollbar)
            {
                ScrollbarMouseOut = true;
            }
            else
            {
                AnimMgr.Add(QuadScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };
        QuadCampaignScrollbar.MouseClick += () =>
        {
            DraggingCampaignScrollbar = true;
            CampaignScrollbarGrabOffset = (float)QuadCampaignScrollbar.AbsolutePosition_V3.Y - MouseY;
        };
        QuadCampaignScrollbar.MouseOver += () =>
        {
            AnimMgr.Add(QuadCampaignScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
        };
        QuadCampaignScrollbar.MouseOut += () =>
        {
            if (DraggingCampaignScrollbar)
            {
                CampaignScrollbarMouseOut = true;
            }
            else
            {
                AnimMgr.Add(QuadCampaignScrollbar, "<quad opacity=\"0.8\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            }
        };
        QuadCampaignScrollbarTrack.MouseClick += () =>
        {
            // The thumb jumps under the cursor, so it stays lit until the drag ends like a grabbed thumb.
            AnimMgr.Add(QuadCampaignScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            CampaignScrollbarMouseOut = true;
            DraggingCampaignScrollbar = true;
            CampaignScrollbarGrabOffset = (float)QuadCampaignScrollbar.Size.Y / 2;
            UpdateCampaignListScroll();
        };
        QuadScrollbarTrack.MouseClick += () =>
        {
            // The thumb jumps under the cursor, so it stays lit until the drag ends like a grabbed thumb.
            AnimMgr.Add(QuadScrollbar, "<quad opacity=\"1\"/>", 100, CAnimManager.EAnimManagerEasing.QuadOut);
            ScrollbarMouseOut = true;
            DraggingScrollbar = true;
            ScrollbarGrabOffset = (float)QuadScrollbar.Size.Y / 2;
            UpdateGridScroll();
        };

        MouseClick += (control, id) =>
        {
            if (id == "QuadCampaignButton")
            {
                SidebarFocus = -1;
                var index = TextLib.ToInteger(control.DataAttributeGet("Campaign"));
                if (index != CampaignIndex)
                {
                    PlayClickSound();
                    SwitchCampaign(index);
                }
                UpdateCampaignList();
            }
            else if (id == "QuadMapButton")
            {
                SidebarFocus = -1;
                UpdateCampaignList();
                ClickMap(control);
            }
            else if (control == LabelSelectedMapName && SelectedMap is not null)
            {
                OpenLink($"https://envimix.gbx.tools/maps/{SelectedMap.MapUid}", CMlScript.LinkType.ExternalBrowser);
            }
            else if (id == "LabelPersonalBest" || id == "LabelGhostRecord")
            {
                HandleGhostClick(control);
            }
        };

        MouseOver += (control, id) =>
        {
            if (id == "QuadMapButton")
            {
                if (MapConfirmedAt == -1)
                {
                    var row = TextLib.ToInteger(control.DataAttributeGet("Row"));
                    var column = TextLib.ToInteger(control.DataAttributeGet("Column"));
                    if (row != SelectedRow || column != SelectedColumn || MapPreviewByKeyboard)
                    {
                        SelectMap(row, column, false, false);
                    }
                }
                AnimateMapHover(control, "1.04");
                Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
            }
            else if (control.Parent == FrameStars)
            {
                AnimMgr.Add(control, "<quad scale=\"1.2\"/>", 150, CAnimManager.EAnimManagerEasing.QuadOut);
                var login = control.DataAttributeGet("Login");
                var name = login;
                if (SoloUserInfos.ContainsKey(login))
                {
                    name = SoloUserInfos[login].N;
                }
                ShowTooltip(name);
            }
            else if (control.Parent == FrameValidations)
            {
                var drivenAt = control.DataAttributeGet("DrivenAt");
                if (drivenAt != "")
                {
                    ShowTooltip($"Validated on {TimeLib.FormatDate(drivenAt, TimeLib.EDateFormats.Full)} (login: {control.DataAttributeGet("Login")})");
                }
            }
            else if (id == "LabelGhostRecord")
            {
                var login = control.DataAttributeGet("Login");
                if (login != "")
                {
                    ShowTooltip(login);
                }
            }
        };

        MouseOut += (control, id) =>
        {
            if (id == "QuadMapButton")
            {
                AnimateMapHover(control, "1");
            }
            else if (control.Parent == FrameStars)
            {
                AnimMgr.Add(control, "<quad scale=\"1\"/>", 150, CAnimManager.EAnimManagerEasing.QuadOut);
                FrameTooltip.Hide();
            }
            else if (control.Parent == FrameValidations || id == "LabelGhostRecord")
            {
                FrameTooltip.Hide();
            }
        };

        MenuNavigation += (action) => { HandleNavigation(action); };

        PluginCustomEvent += (type, data) =>
        {
            switch (type)
            {
                case "AnimateOpen":
                    EnableMenuNavigationInputs = true;
                    UpdateCompletion();
                    DrawGrid(true);
                    LoadLeaderboards();
                    UpdateMapOverview(false);
                    ShowCampaignOverviewFrame();
                    ShowMapOverviewFrame();
                    break;
                case "AnimateClose":
                    EnableMenuNavigationInputs = false;
                    ReleaseScrollbar();
                    ReleaseCampaignScrollbar();
                    FrameTooltip.Hide();
                    HideCampaignOverviewFrame();
                    HideMapOverviewFrame();
                    break;
                case "GeneralStats":
                    var titleStars = Local<Dictionary<string, Dictionary<string, string>>>.For(Page);
                    var titleCombinations = Local<Dictionary<string, Dictionary<string, SCombinationStat>>>.For(Page);
                    var soloUserInfos = Local<Dictionary<string, STitleUserInfo>>.For(Page);
                    TitleStars = titleStars.Get();
                    TitleCombinations = titleCombinations.Get();
                    SoloUserInfos = soloUserInfos.Get();
                    // the completion checkmarks depend on the validations
                    DrawGrid(true);
                    UpdateMapOverview(false);
                    break;
                case "Completion":
                    OnlineCompletionPercentage = TextLib.ToReal(data[0]);
                    RefreshCompletion();
                    break;
                case "Skillpoints":
                    ReceivedSkillpoints = true;
                    SetSkillpoints(TextLib.ToInteger(data[0]));
                    break;
                case "ActivityPoints":
                    ReceivedActivityPoints = true;
                    SetActivityPoints(TextLib.ToInteger(data[0]));
                    break;
                case "SetPoints":
                    if (!ReceivedSkillpoints)
                    {
                        SetSkillpoints(TextLib.ToInteger(data[0]));
                    }
                    if (!ReceivedActivityPoints)
                    {
                        SetActivityPoints(TextLib.ToInteger(data[1]));
                    }
                    break;
                case "SkillpointBreakdown":
                    var campaignSkillpoints = Local<Dictionary<string, int>>.For(Page);
                    var mapSkillpoints = Local<Dictionary<string, int>>.For(Page);
                    CampaignSkillpoints = campaignSkillpoints.Get();
                    MapSkillpoints = mapSkillpoints.Get();
                    ReceivedSkillpointBreakdown = true;
                    UpdateCampaignList();
                    DrawGrid(true);
                    break;
                case "ActivityPointBreakdown":
                    var campaignActivityPoints = Local<Dictionary<string, int>>.For(Page);
                    var mapActivityPoints = Local<Dictionary<string, int>>.For(Page);
                    CampaignActivityPoints = campaignActivityPoints.Get();
                    MapActivityPoints = mapActivityPoints.Get();
                    ReceivedActivityPointBreakdown = true;
                    UpdateCampaignList();
                    DrawGrid(true);
                    break;
                case "LeaderboardData":
                    ProcessLeaderboard(type, data);
                    break;
                case "LeaderboardError":
                    ProcessLeaderboard(type, data);
                    break;
            }
        };
    }

    public void Main()
    {
        Cars = new() { "CanyonCar", "StadiumCar", "ValleyCar", "LagoonCar", "TrafficCar", "DesertCar", "SnowCar", "RallyCar", "IslandCar", "BayCar", "CoastCar" };
        FunnyCars = new() { "HighlandCar", "DumpsterCar", "ToasterCar", "FunnyCar" };
        PickFunnyCar();
        // In the order of the campaign sets of the title pack
        CampaignKeys = new() { "TMNF", "TMN", "Stadium", "TMUF", "StarTrack", "ChaseAttack", "Chase" };
        CampaignNames = new() { "Nations Forever", "Nations ESWC", "Stadium", "United Forever", "Star Track", "Chase Attack", "Chase" };
        MapUidsWithoutTM2020Thumbnail = new()
        {
            // Stadium D04, its TM2020 thumbnail is black
            "xLYDVI_FrllO8kdYmUNNWNvFDr0",
            // the United group of United Forever, its maps only share their names with the TM2020 ones
            "lJ2JoZIDgByhcYENcmQBL0WWHb2", "vhnTq3xdPV0KeW4sl9bczrOLPx8", "ZKiqKZrmVgvp0WeLe5Rc31cw7Df",
            "oz7SH9qNSHerF8FFlurFw0QDxqf", "VcIHbyJ5nQRuFDhXOp7hrXtJyF8"
        };

        FrameCampaignOverview.RelativePosition_V3.Y = -50;
        FrameMapOverview.RelativePosition_V3.Y = 10;
        AudioClick = Audio.CreateSound("file://Media/Sounds/Click.wav");
        Page.GetClassChildren("LOADING", Page.MainFrame, true);
        CampaignCount = MathLib.Min(FrameCampaignList.Controls.Count, (DataFileMgr.Campaigns.Count + CampaignSetSize - 1) / CampaignSetSize);
        SetupCampaignListScroll();
        if (CampaignCount > 0)
        {
            SelectCampaign(0);
        }
        else
        {
            UpdateCampaignList();
            BuildGrid();
            UpdateMapOverview(true);
        }
    }

    public void Loop()
    {
        AnimateStats();

        // Update stats once while the main menu is shown, then every minute while the solo menu is open
        if (StatsRequestedAt == -1 || (EnableMenuNavigationInputs && Now - StatsRequestedAt >= 60000))
        {
            Log("Updating stats...");
            StatsRequestedAt = Now;
            UpdateCompletion();
            LoadLeaderboards();
            SendCustomEvent("Stats", new[] { "" });
        }

        if (!EnableMenuNavigationInputs)
        {
            return;
        }

        UpdateGridScroll();
        UpdateCampaignListScroll();
        foreach (var control in Page.GetClassChildren_Result)
        {
            if (control.Visible)
            {
                control.RelativeRotation += Period * .2f;
            }
        }
        if (FrameTooltip.Visible)
        {
            PlaceTooltip();
        }

        var columnCount = VisibleCarColumns();
        for (var i = 0; i < columnCount; i++)
        {
            var board = (FrameLeaderboards.Controls[i] as CMlFrame)!;
            var viewport = (board.GetFirstChild("FrameScrollRecords") as CMlFrame)!;
            if (viewport.Visible && LeaderboardScrollOffsets.ContainsKey(viewport) && viewport.ScrollOffset.Y != LeaderboardScrollOffsets[viewport])
            {
                if (GhostSelection is not null && GhostSelection.ControlId != "LabelPersonalBest" && GhostSelection.DataAttributeGet("Car") == CarAtColumn(i))
                {
                    ClearGhostSelection();
                }
                DrawLeaderboard(board, CarAtColumn(i));
            }
        }
    }
}
