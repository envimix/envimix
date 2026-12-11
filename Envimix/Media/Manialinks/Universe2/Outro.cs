using System.Collections.Immutable;

namespace Envimix.Media.Manialinks.Universe2;

public class Outro : CTmMlScriptIngame, IContext
{
    [ManialinkControl] public required CMlQuad QuadSaveReplayBg;
    [ManialinkControl] public required CMlQuad QuadSaveReplay;
    [ManialinkControl] public required CMlQuad QuadPrevMap;
    [ManialinkControl] public required CMlQuad QuadPrevCar;
    [ManialinkControl] public required CMlQuad QuadContinue;
    [ManialinkControl] public required CMlQuad QuadNextCar;
    [ManialinkControl] public required CMlQuad QuadNextMap;
    [ManialinkControl] public required CMlQuad QuadExit;
    [ManialinkControl] public required CMlQuad QuadPrevMapBg;
    [ManialinkControl] public required CMlQuad QuadNextMapBg;
    [ManialinkControl] public required CMlQuad QuadExitBg;

    [ManialinkControl] public required CMlLabel LabelMapName;
    [ManialinkControl] public required CMlLabel LabelMapAuthor;

    [ManialinkControl] public required CMlLabel LabelReplaySavedAs;

    [Netread] public ImmutableArray<string> DisplayedCars { get; set; }
    [Netwrite(NetFor.UI)] public string ClientCar { get; set; }

    [Local(LocalFor.LocalUser)] public string EnvimixOpenMapUid { get; set; } = "";
    // filled by the solo menu with world maps the player hasn't unlocked yet (map uid -> reason)
    [Local(LocalFor.LocalUser)] public Dictionary<string, string> LockedWorldMaps { get; set; }

    [Netread] public bool ReplaySaved { get; set; }
    // leaving the map while the record ghost is still uploading would cancel the upload
    [Netread] public bool GhostToUpload { get; set; }

    public CMlQuad? SelectedButton;

    public CAudioSource AudioClick;

    public Outro()
    {
        QuadSaveReplay.MouseClick += () =>
        {
            SaveReplay();
        };

        QuadSaveReplay.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadPrevMap.MouseClick += () =>
        {
            PreviousMap();
        };

        QuadPrevMap.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadPrevCar.MouseClick += () =>
        {
            PreviousCar();
        };

        QuadPrevCar.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadContinue.MouseClick += () =>
        {
            Continue();
        };

        QuadContinue.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadNextCar.MouseClick += () =>
        {
            NextCar();
        };

        QuadNextCar.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadNextMap.MouseClick += () =>
        {
            NextMap();
        };

        QuadNextMap.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        QuadExit.MouseClick += () =>
        {
            Exit();
        };

        QuadExit.MouseOver += () =>
        {
            Audio.PlaySoundEvent(CAudioManager.ELibSound.Focus, 1, 1);
        };

        PluginCustomEvent += (type, data) =>
        {
            switch (type)
            {
                case "OutroVisible":
                    if (data[0] == "True")
                    {
                        SelectedButton = QuadContinue;
                        SelectedButton.StyleSelected = true;
                    }
                    break;
            }
        };

        MenuNavigation += (action) =>
        {
            switch (action)
            {
                case CMlScriptEvent.EMenuNavAction.Select:
                    SelectedButton.StyleSelected = false;
                    if (SelectedButton == QuadSaveReplay)
                    {
                        if (!ReplaySaved)
                        {
                            SaveReplay();
                        }
                    }
                    else if (SelectedButton == QuadPrevMap)
                    {
                        PreviousMap();
                    }
                    else if (SelectedButton == QuadPrevCar)
                    {
                        PreviousCar();
                    }
                    else if (SelectedButton == QuadContinue)
                    {
                        Continue();
                    }
                    else if (SelectedButton == QuadNextCar)
                    {
                        NextCar();
                    }
                    else if (SelectedButton == QuadNextMap)
                    {
                        NextMap();
                    }
                    else if (SelectedButton == QuadExit)
                    {
                        Exit();
                    }
                    break;
                case CMlScriptEvent.EMenuNavAction.Left:
                    if (SelectedButton is null)
                    {
                        SelectedButton = QuadContinue;
                        SelectedButton.StyleSelected = true;
                        break;
                    }

                    SelectedButton.StyleSelected = false;

                    if (SelectedButton == QuadContinue)
                    {
                        SelectedButton = QuadPrevCar;
                    }
                    else if (SelectedButton == QuadPrevCar)
                    {
                        SelectedButton = QuadPrevMap;
                    }
                    else if (SelectedButton == QuadPrevMap)
                    {
                        if (ReplaySaved)
                        {
                            SelectedButton = QuadExit;
                        }
                        else
                        {
                            SelectedButton = QuadSaveReplay;
                        }
                    }
                    else if (SelectedButton == QuadSaveReplay)
                    {
                        SelectedButton = QuadExit;
                    }
                    else if (SelectedButton == QuadExit)
                    {
                        SelectedButton = QuadNextMap;
                    }
                    else if (SelectedButton == QuadNextMap)
                    {
                        SelectedButton = QuadNextCar;
                    }
                    else if (SelectedButton == QuadNextCar)
                    {
                        SelectedButton = QuadContinue;
                    }

                    SelectedButton.StyleSelected = true;
                    break;
                case CMlScriptEvent.EMenuNavAction.Right:
                    if (SelectedButton is null)
                    {
                        SelectedButton = QuadContinue;
                        SelectedButton.StyleSelected = true;
                        break;
                    }

                    SelectedButton.StyleSelected = false;

                    if (SelectedButton == QuadContinue)
                    {
                        SelectedButton = QuadNextCar;
                    }
                    else if (SelectedButton == QuadNextCar)
                    {
                        SelectedButton = QuadNextMap;
                    }
                    else if (SelectedButton == QuadNextMap)
                    {
                        SelectedButton = QuadExit;
                    }
                    else if (SelectedButton == QuadExit)
                    {
                        if (ReplaySaved)
                        {
                            SelectedButton = QuadPrevMap;
                        }
                        else
                        {
                            SelectedButton = QuadSaveReplay;
                        }
                    }
                    else if (SelectedButton == QuadSaveReplay)
                    {
                        SelectedButton = QuadPrevMap;
                    }
                    else if (SelectedButton == QuadPrevMap)
                    {
                        SelectedButton = QuadPrevCar;
                    }
                    else if (SelectedButton == QuadPrevCar)
                    {
                        SelectedButton = QuadContinue;
                    }

                    SelectedButton.StyleSelected = true;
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

    public void Main()
    {
        EnableMenuNavigationInputs = true;

        SelectedButton = QuadContinue;

        LabelReplaySavedAs.Opacity = 0;

        AudioClick = Audio.CreateSound("file://Media/Sounds/Click.wav");
    }

    public bool SavingReplay;
    public string PrevReplaySavedAs = "";

    public void Loop()
    {
        LabelMapName.Value = Map.MapInfo.Name;
        LabelMapAuthor.Value = Map.MapInfo.AuthorNickName;

        if (ReplaySaved)
        {
            QuadSaveReplayBg.ModulateColor = new Vec3(0.125f, 0.125f, 0.125f);
            QuadSaveReplay.Visible = false;
        }
        else
        {
            QuadSaveReplayBg.ModulateColor = new Vec3(0, 0.1875f, 0.375f);
            QuadSaveReplay.Visible = true;
        }

        if (GhostToUpload)
        {
            QuadPrevMapBg.ModulateColor = new Vec3(0.125f, 0.125f, 0.125f);
            QuadNextMapBg.ModulateColor = new Vec3(0.125f, 0.125f, 0.125f);
            QuadExitBg.ModulateColor = new Vec3(0.125f, 0.125f, 0.125f);
        }
        else
        {
            QuadPrevMapBg.ModulateColor = new Vec3(0, 0.1875f, 0.375f);
            QuadNextMapBg.ModulateColor = new Vec3(0, 0.1875f, 0.375f);
            QuadExitBg.ModulateColor = new Vec3(0.625f, 0, 0);
        }

        if (SavingReplay)
        {
            var replaySavedAs = Netread<string>.For(UI);
            if (replaySavedAs.Get() != PrevReplaySavedAs)
            {
                PrevReplaySavedAs = replaySavedAs.Get();
                if (replaySavedAs.Get() != "")
                {
                    LabelReplaySavedAs.RelativePosition_V3.Y = 9;
                    LabelReplaySavedAs.Opacity = 0;
                    LabelReplaySavedAs.Value = replaySavedAs.Get();
                    AnimMgr.Add(LabelReplaySavedAs, "<label pos=\"0 15\" opacity=\"1\"/>", 500, CAnimManager.EAnimManagerEasing.QuadOut);
                    AnimMgr.AddChain(LabelReplaySavedAs, "<label opacity=\"0\"/>", 750, CAnimManager.EAnimManagerEasing.QuadOut);
                    SavingReplay = false;
                }
            }
        }
    }

    private void SaveReplay()
    {
        SavingReplay = true;
        SendCustomEvent("SaveOutroReplay", new[] { "" });
        AudioClick.Play();
    }

    private ImmutableArray<string> GetAllMaps()
    {
        ImmutableArray<string> allMaps = new();
        var lockedWorldMaps = LockedWorldMaps;
        foreach (var campaign in DataFileMgr.Campaigns)
        {
            foreach (var mapGroup in campaign.MapGroups)
            {
                for (var i = 0; i < mapGroup.MapInfos.Count; i++)
                {
                    var mapInfo = mapGroup.MapInfos[i];

                    // skip world maps that aren't unlocked yet, EnvimixSolo would kick out of them anyway
                    // the current map is always kept so the prev/next index stays anchored
                    if (mapInfo.MapUid != Map.MapInfo.MapUid && lockedWorldMaps.ContainsKey(mapInfo.MapUid))
                    {
                        continue;
                    }

                    allMaps.Add(mapInfo.MapUid);
                }
            }
        }
        return allMaps;
    }

    private bool IsLeavingBlocked()
    {
        if (!GhostToUpload)
        {
            return false;
        }

        // menu navigation unselects the button before pressing it, keep it selected as nothing happens
        if (SelectedButton is not null)
        {
            SelectedButton.StyleSelected = true;
        }

        return true;
    }

    private void Exit()
    {
        if (IsLeavingBlocked())
        {
            return;
        }

        AudioClick.Play();
        Playground.QuitServer(true);
    }

    private void PreviousMap()
    {
        if (IsLeavingBlocked())
        {
            return;
        }

        var allMaps = GetAllMaps();
        var currentIndex = allMaps.IndexOf(Map.MapInfo.MapUid);
        if (currentIndex > 0)
        {
            EnvimixOpenMapUid = allMaps[currentIndex - 1];
        }
        else
        {
            EnvimixOpenMapUid = allMaps[allMaps.Length - 1];
        }
        Exit();
    }

    private void Continue()
    {
        SendCustomEvent("OutroContinue", new[] { "" });
        AudioClick.Play();

        // reset button to Continue state
        SelectedButton = QuadContinue;
        SelectedButton.StyleSelected = true;
    }

    private void PreviousCar()
    {
        var car = Netread<string>.For(GetPlayer());
        var currentIndex = DisplayedCars.IndexOf(car.Get());

        if (currentIndex > 0)
        {
            ClientCar = DisplayedCars[currentIndex - 1];
        }
        else
        {
            ClientCar = DisplayedCars[DisplayedCars.Length - 1];
        }

        Continue();
    }

    private void NextCar()
    {
        var car = Netread<string>.For(GetPlayer());
        var currentIndex = DisplayedCars.IndexOf(car.Get());

        if (currentIndex < DisplayedCars.Length - 1)
        {
            ClientCar = DisplayedCars[currentIndex + 1];
        }
        else
        {
            ClientCar = DisplayedCars[0];
        }

        Continue();
    }

    private void NextMap()
    {
        if (IsLeavingBlocked())
        {
            return;
        }

        var allMaps = GetAllMaps();
        var currentIndex = allMaps.IndexOf(Map.MapInfo.MapUid);
        if (currentIndex < allMaps.Length - 1)
        {
            EnvimixOpenMapUid = allMaps[currentIndex + 1];
        }
        else
        {
            EnvimixOpenMapUid = allMaps[0];
        }
        Exit();
    }
}
