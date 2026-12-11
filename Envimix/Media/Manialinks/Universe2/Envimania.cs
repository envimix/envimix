using System.Collections.Immutable;

namespace Envimix.Media.Manialinks.Universe2;

public class Envimania : CTmMlScriptIngame, IContext
{
    public struct SCheckpoint
    {
        public int Time;
        public int Score;
        public int NbRespawns;
        public float Distance;
        public float Speed;
    }

    public struct SRecord
    {
        public int Time;
        public int Score;
        public int NbRespawns;
        public float Distance;
        public float Speed;
        public ImmutableArray<SCheckpoint> Checkpoints;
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

    [ManialinkControl] public required CMlFrame FrameEnvimania;
    [ManialinkControl] public required CMlFrame FrameEnvimaniaTitleBg;
    [ManialinkControl] public required CMlFrame FrameLabelCar;
    [ManialinkControl] public required CMlFrame FrameEnvimaniaRecordsBg;
    [ManialinkControl] public required CMlFrame FrameRecords;
    [ManialinkControl] public required CMlFrame FrameEnvimaniaYourRecordBg;
    [ManialinkControl] public required CMlFrame FrameYourRecord;
    [ManialinkControl] public required CMlFrame FrameEnvimaniaStatus;
    [ManialinkControl] public required CMlLabel LabelEnvimaniaStatus;
    [ManialinkControl] public required CMlFrame FrameTooltip;

    [Netread] public required Dictionary<string, SEnvimaniaRecordsResponse> EnvimaniaRecords { get; init; }
    [Netread] public int EnvimaniaRecordsUpdatedAt { get; init; }
    [Netread] public required string EnvimaniaStatusMessage { get; init; }

    public bool PreviousVisible;
    public int VisibleTime = -1;

    public int PreviousEnvimaniaRecordsUpdatedAt;
    public string PreviousCar = "";
    public string PreviousEnvimaniaStatusMessage = "";

    public required CMlLabel LabelYourRecordRank;
    public required CMlLabel LabelYourRecordNickname;
    public required CMlLabel LabelYourRecordTime;

    CTmMlPlayer GetPlayer()
    {
        if (GUIPlayer is not null)
        {
            return GUIPlayer;
        }

        return InputPlayer;
    }

    static string TimeToTextWithMilli(int time)
    {
        var formatted = $"{TextLib.TimeToText(time, true)}{MathLib.Abs(time % 10)}";
        if (TextLib.Length(TextLib.Split(".", formatted)[1]) > 3)
            return TextLib.SubString(formatted, 0, TextLib.Length(formatted) - 1);
        return formatted;
    }

    bool IsVisible()
    {
        return !IsInGameMenuDisplayed && GUIPlayer is not null;
    }

    string GetCar()
    {
        var car = Netread<string>.For(GetPlayer());
        return car.Get();
    }

    static string ConstructFilterKey(SEnvimaniaRecordsFilter filter)
    {
        return $"{filter.Car}_{filter.Gravity}_{filter.Laps}_{filter.Type}";
    }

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

    public Envimania()
    {
        // the login of the player is shown when hovering their name
        MouseOver += (control, id) =>
        {
            if (id == "LabelNickname")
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
            if (id == "LabelNickname")
            {
                FrameTooltip.Hide();
            }
        };
    }

    public void Main()
    {
        FrameEnvimania.Visible = IsVisible();
        PreviousVisible = FrameEnvimania.Visible;

        Wait(() => GetPlayer() is not null);

        PreviousEnvimaniaRecordsUpdatedAt = EnvimaniaRecordsUpdatedAt;
        PreviousCar = GetCar();
        PreviousEnvimaniaStatusMessage = EnvimaniaStatusMessage;

        LabelYourRecordRank = (FrameYourRecord.GetFirstChild("LabelRank") as CMlLabel)!;
        LabelYourRecordNickname = (FrameYourRecord.GetFirstChild("LabelNickname") as CMlLabel)!;
        LabelYourRecordTime = (FrameYourRecord.GetFirstChild("LabelTime") as CMlLabel)!;

        LabelEnvimaniaStatus.SetText(EnvimaniaStatusMessage);
        UpdateRecords();
    }

    public void Loop()
    {
        FrameEnvimania.Visible = IsVisible();

        if (FrameEnvimania.Visible != PreviousVisible)
        {
            if (FrameEnvimania.Visible)
            {
                foreach (var control in FrameEnvimaniaTitleBg.Controls)
                {
                    control.Size.X = 0;
                    AnimMgr.Add(control, "<quad size=\"42.5 8\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
                }

                foreach (var control in FrameEnvimaniaRecordsBg.Controls)
                {
                    control.Size.X = 0;
                    AnimMgr.Add(control, "<quad size=\"42.5 82.5\"/>", 400, CAnimManager.EAnimManagerEasing.QuadOut);
                }

                foreach (var control in FrameEnvimaniaYourRecordBg.Controls)
                {
                    control.Size.X = 0;
                    AnimMgr.Add(control, "<quad size=\"42.5 6\"/>", 300, CAnimManager.EAnimManagerEasing.QuadOut);
                }

                VisibleTime = Now;
            }

            PreviousVisible = FrameEnvimania.Visible;
        }

        if (VisibleTime == -1)
        {
            FrameLabelCar.ClipWindowSize.X = 45;
            FrameRecords.ClipWindowSize.X = 45;
            FrameYourRecord.ClipWindowSize.X = 45;
            FrameEnvimaniaStatus.ClipWindowSize.X = 45;
        }
        else
        {
            FrameLabelCar.ClipWindowSize.X = AnimLib.EaseOutQuad(Now - VisibleTime, 0, 45, 400);
            FrameRecords.ClipWindowSize.X = AnimLib.EaseOutQuad(Now - VisibleTime, 0, 45, 500);
            FrameYourRecord.ClipWindowSize.X = AnimLib.EaseOutQuad(Now - VisibleTime, 0, 45, 400);
            FrameEnvimaniaStatus.ClipWindowSize.X = AnimLib.EaseOutQuad(Now - VisibleTime, 0, 45, 500);
        }

        if (EnvimaniaRecordsUpdatedAt != PreviousEnvimaniaRecordsUpdatedAt)
        {
            LabelEnvimaniaStatus.SetText(EnvimaniaStatusMessage);
            UpdateRecords();
            PreviousEnvimaniaRecordsUpdatedAt = EnvimaniaRecordsUpdatedAt;
        }

        if (GetCar() != PreviousCar)
        {
            UpdateRecords();
            PreviousCar = GetCar();
        }

        if (EnvimaniaStatusMessage != PreviousEnvimaniaStatusMessage)
        {
            LabelEnvimaniaStatus.SetText(EnvimaniaStatusMessage);
            PreviousEnvimaniaStatusMessage = EnvimaniaStatusMessage;
        }

        LabelYourRecordNickname.SetText(GetPlayer().User.Name);
        LabelYourRecordNickname.DataAttributeSet("Login", GetPlayer().User.Login);

        if (!FrameEnvimania.Visible)
        {
            FrameTooltip.Hide();
        }
        else if (FrameTooltip.Visible)
        {
            PlaceTooltip();
        }
    }

    public int GetLaps()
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

    private SEnvimaniaRecordsFilter GetFilter()
    {
        var gravity = Netread<int>.For(GetPlayer());

        SEnvimaniaRecordsFilter filter = new()
        {
            Car = GetCar(),
            Gravity = gravity.Get(),
            Laps = GetLaps(),
            Type = "Time" // TODO: Get type
        };

        return filter;
    }

    private void SetYouCouldBeHere()
    {
        foreach (var control in FrameRecords.Controls)
        {
            control.Visible = false;
        }

        var firstFrame = (FrameRecords.Controls[0] as CMlFrame)!;
        firstFrame.Visible = true;

        var labelRank = (firstFrame.GetFirstChild("LabelRank") as CMlLabel)!;
        var labelNickname = (firstFrame.GetFirstChild("LabelNickname") as CMlLabel)!;
        var labelTime = (firstFrame.GetFirstChild("LabelTime") as CMlLabel)!;

        AnimMgr.Add(labelRank, "<label opacity=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(labelNickname, "<label opacity=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
        AnimMgr.Add(labelTime, "<label opacity=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);

        labelNickname.SetText("$i$888you could be here!");
        labelNickname.DataAttributeSet("Login", "");
        labelTime.SetText("-:--.---");

    }

    private void ResetYourRecord()
    {
        LabelYourRecordRank.SetText("--");
        LabelYourRecordTime.SetText("-:--.---");
    }

    private void UpdateYourRecord(SEnvimaniaRecordsResponse recResponse)
    {
        ResetYourRecord();

        SEnvimaniaRecord previousRecord = new();
        var rankOffset = 0;

        for (var i = 0; i < recResponse.Records.Length; i++)
        {
            var record = recResponse.Records[i];

            if (i > 0 && record.Time == previousRecord.Time && record.Score == previousRecord.Score && record.NbRespawns == previousRecord.NbRespawns && record.Distance == previousRecord.Distance && record.Speed == previousRecord.Speed)
            {
                rankOffset += 1;
            }

            if (record.User.Login == GetPlayer().User.Login)
            {
                LabelYourRecordRank.SetText(TextLib.FormatInteger(i + 1 - rankOffset, 2));
                LabelYourRecordTime.SetText(TimeToTextWithMilli(record.Time));
                return;
            }

            previousRecord = record;
        }
    }

    private void UpdateRecords()
    {
        if (EnvimaniaStatusMessage is not "")
        {
            foreach (var control in FrameRecords.Controls)
            {
                control.Visible = false;
            }

            ResetYourRecord();
            return;
        }

        var filter = GetFilter();
        var filterKey = ConstructFilterKey(filter);

        if (!EnvimaniaRecords.ContainsKey(filterKey))
        {
            SetYouCouldBeHere();
            ResetYourRecord();
            return;
        }

        var recResponse = EnvimaniaRecords[filterKey];

        UpdateYourRecord(recResponse);

        if (recResponse.Records.Length == 0)
        {
            SetYouCouldBeHere();
            return;
        }

        SEnvimaniaRecord prevRecord = new();
        var rankOffset = 0;

        for (int i = 0; i < FrameRecords.Controls.Count; i++)
        {
            var frame = (FrameRecords.Controls[i] as CMlFrame)!;

            if (i >= recResponse.Records.Length)
            {
                frame.Visible = false;
                continue;
            }

            var record = recResponse.Records[i];

            if (i > 0 && record.Time == prevRecord.Time && record.Score == prevRecord.Score && record.NbRespawns == prevRecord.NbRespawns && record.Distance == prevRecord.Distance && record.Speed == prevRecord.Speed)
            {
                rankOffset += 1;
            }

            var rank = i + 1 - rankOffset;

            var labelRank = (frame.GetFirstChild("LabelRank") as CMlLabel)!;
            var labelNickname = (frame.GetFirstChild("LabelNickname") as CMlLabel)!;
            var labelTime = (frame.GetFirstChild("LabelTime") as CMlLabel)!;

            labelRank.SetText(TextLib.FormatInteger(rank, 2));
            labelNickname.SetText(record.User.Nickname);
            labelNickname.DataAttributeSet("Login", record.User.Login);
            labelTime.SetText(TimeToTextWithMilli(record.Time));

            var opacity = 0.5f;
            var projectedOpacity = 1f;

            if (record.Verified)
            {
                if (record.Projected)
                {
                    projectedOpacity = 0.8f;
                }
                else
                {
                    projectedOpacity = 1;
                }

                opacity = 1;
            }

            if (frame.Visible)
            {
                // TODO: Apply only when different
                //frame.RelativeScale = 1.02f;
                //AnimMgr.Add(frame, "<frame scale=\"1\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
            }
            else
            {
                frame.Visible = true;

                labelRank.Opacity = 0;
                labelNickname.Opacity = 0;
                labelTime.Opacity = 0;
            }

            AnimMgr.Add(labelRank, $"<label opacity=\"{projectedOpacity}\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
            AnimMgr.Add(labelNickname, $"<label opacity=\"{opacity}\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);
            AnimMgr.Add(labelTime, $"<label opacity=\"{projectedOpacity}\"/>", 200, CAnimManager.EAnimManagerEasing.QuadOut);

            prevRecord = record;
        }
    }
}
