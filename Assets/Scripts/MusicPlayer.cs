using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Music
{
    // PEACEFUL is unused (old track) but kept to preserve the serialized numeric values used in scenes/prefabs.
    NONE, MAINTITLES, MAINMENU, PEACEFUL, LEVEL1, ELECTRICBOSS, ICEBOSS, LEVEL2, LEVEL3, LEVEL4
}

public enum MusicState
{
    MAINLOOP, BOSSDIALOGUE, BOSSMUSIC, BOSSVICTORY, DEATH, OPT_BOSS, OUTRO, MAINMENU
}

public enum OptBossState
{
    DIALOGUE, COMBAT, VICTORY, DEATH
}

public class MusicPlayer : MonoBehaviour
{
    public Music currentTrack = Music.NONE;
    public MusicState state = MusicState.MAINLOOP;
    [SerializeField] EventReference[] fmodEvents;
    [SerializeField] SettingsData settingsData;
    Dictionary<Music, EventReference> playlistDict;
    Dictionary<MusicState, string> stateLabelDict;
    Dictionary<OptBossState, string> optBossStateDict;
    Dictionary<Music, string> parameterNameDict;
    EventInstance musicInstance;
    bool combat;

    private void Awake()
    {
        playlistDict = new Dictionary<Music, EventReference>()
        {
            {Music.MAINTITLES, fmodEvents[0]},
            {Music.LEVEL1, fmodEvents[2]},
            {Music.ELECTRICBOSS, fmodEvents[3]},
            {Music.ICEBOSS, fmodEvents[4]},
            {Music.LEVEL2, fmodEvents[5]},
            {Music.LEVEL3, fmodEvents[6] },
            {Music.MAINMENU, fmodEvents[7] },
            {Music.LEVEL4, fmodEvents[8] }
        };

        parameterNameDict = new Dictionary<Music, string>()
        {
            { Music.LEVEL1, "LEVEL 1 MUSICSTATE" },
            {Music.LEVEL2, "LEVEL 2 MUSICSTATE" },
            {Music.LEVEL3, "LEVEL 3 MUSICSTATE" },
            {Music.LEVEL4, "LEVEL 4 MUSICSTATE" },
            { Music.MAINTITLES, "MAIN TITLES MUSICSTATE" },
            {Music.MAINMENU, "MAIN MENU MUSICSTATE" }
        };

        stateLabelDict = new Dictionary<MusicState, string>()
        {
            {MusicState.MAINLOOP, "MAIN LOOP" },
            {MusicState.BOSSDIALOGUE, "BOSS DIALOGUE" },
            {MusicState.BOSSMUSIC, "BOSS MUSIC" },
            {MusicState.BOSSVICTORY, "BOSS VICTORY" },
            {MusicState.DEATH, "DEATH" },
            {MusicState.OPT_BOSS, "OPT BOSS" },
            {MusicState.OUTRO, "OUTRO" },
            {MusicState.MAINMENU, "MAIN MENU" }
        };

        optBossStateDict = new Dictionary<OptBossState, string>()
        {
            { OptBossState.DIALOGUE, "DIALOGUE" },
            { OptBossState.COMBAT, "COMBAT" },
            { OptBossState.DEATH, "DEATH" },
            { OptBossState.VICTORY, "VICTORY" },
        };

        DontDestroyOnLoad(gameObject);
    }

    public void ChangeState(MusicState newState)
    {
        musicInstance.setParameterByNameWithLabel(parameterNameDict[currentTrack], stateLabelDict[newState]);
    }

    public void ChangeOptBossState(OptBossState state)
    {
        musicInstance.setParameterByNameWithLabel("OB MUSICSTATE", optBossStateDict[state]);
    }

    public void SetCombat(bool inCombat)
    {
        RuntimeManager.StudioSystem.setParameterByName("COMBAT STATE", inCombat ? 1f : 0f);
    }

    public void PlayMusic(Music musicOption)
    {
        musicInstance.release();
        musicInstance = RuntimeManager.CreateInstance(playlistDict[musicOption]);
        musicInstance.start();
        currentTrack = musicOption;

        settingsData.SetVolume(VolumeChannel.MASTER, settingsData.masterVol);
        settingsData.SetVolume(VolumeChannel.MUSIC, settingsData.musicVol);
    }

    public void StopFadeOut()
    {
        currentTrack = Music.NONE;
        musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        musicInstance.release();
    }

    public void StopImmediate()
    {
        currentTrack = Music.NONE;
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();
    }

    public void UpdateBossHealth(float healthPercent)
    {
        musicInstance.setParameterByName("BOSS HEALTH", healthPercent);
    }
}
