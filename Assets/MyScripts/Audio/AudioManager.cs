using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using Gamekit3D;
using STOP_MODE = FMOD.Studio.STOP_MODE;

[System.Serializable] 
public struct MusicData
{
    public MusicTypes music;
    public EventReference eventRef;
    
}

[System.Serializable]
public struct EventInstancesStruct
{
    
}

public class AudioManager : MonoBehaviour
{
   
    MusicTypes musicType;
    StartStopSetParam startStopSetParameter;
    bool inCombat = false;

    [Header("Combat")]
    [SerializeField] private EventReference combatEventRef;
    [SerializeField] float combatGracePeriod;
    EventInstance combatEventInstance;
    Coroutine combatCoroutine;
    
    [Header("Boss")]
    [SerializeField] private EventReference bossEventRef;
    EventInstance bossEventInstance;
    string bossParamName;

    private int bossStageValue;
    
    [Header("Death")]
    [SerializeField] private EventReference gameOverStingerEventRef;
    
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    VCA vcaVariable;
    
    [SerializeField] MusicData[] musics;

    EventInstance myEventInstance;
    Dictionary<string, EventInstance> activeInstances = new Dictionary<string, EventInstance>();

    private bool ignoreSeekSpeed;
    private float paramValue;
    float paramFinalValue;
    
    public static AudioManager instance;
        
    
    private void Awake()
    {
        if ((instance != null) && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vcaVariable = RuntimeManager.GetVCA("vca:/Music");
        vcaDictionary.Add("Master",  vcaVariable);
    }
    
    public void MusicChoicing(MusicTypes musicTypes, StartStopSetParam startStopSetParam)
    {
        foreach (MusicData musicData in musics )
        {
            switch (musicData.music)
            {
                case MusicTypes.Zone1:
                    if (musicData.music == musicTypes && startStopSetParam == StartStopSetParam.Start)
                    {
                        Play(musicData.eventRef);
                        Debug.Log("Zone 1");
                    }
                    break;
                
                case MusicTypes.Zone2:
                    if (musicData.music == musicTypes && startStopSetParam == StartStopSetParam.Start)
                    {
                        Play(musicData.eventRef);
                        Debug.Log("Zone 2");
                    }   
                    break;
                    
                case MusicTypes.Zone3:
                    if (musicData.music == musicTypes && startStopSetParam == StartStopSetParam.Start)
                    {
                        Play(musicData.eventRef);
                        Debug.Log("Zone 3");
                    }
                    break;
                
                
                //Fungerar som ett dictionary med Enum som nyckel
            }
        }
    }
    

    public void CombatState()
    {
        if (inCombat == false)
        {
            inCombat = true;
            combatEventInstance.start();
            combatCoroutine = StartCoroutine(CombatCoroutine());
            Debug.Log("Combat");
        }
        else
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
    }

    IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(combatGracePeriod);
        combatEventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
    
    public void Play(EventReference eventRef)
    {
        //Checks if the event already exists
      if (activeInstances.ContainsKey(eventRef.ToString()))
      {
          myEventInstance=activeInstances[eventRef.ToString()];
      }
      
      //If it doesn't it creates a new instance and adds it to the dictionary
      else 
      {
          myEventInstance = RuntimeManager.CreateInstance(eventRef);
          activeInstances.Add(eventRef.ToString(), myEventInstance);
          
      }
      //Checks the playback state 
      myEventInstance.getPlaybackState(out PLAYBACK_STATE state);
      
      //if the event is starting or active send a debug
      if (state == PLAYBACK_STATE.PLAYING || state == PLAYBACK_STATE.STARTING)
      {
          Debug.Log("Event is already playing");
          return;
      }
      //if the event isn't playing start the event
      if (state == PLAYBACK_STATE.STOPPED) 
      {
            myEventInstance.start(); 
            myEventInstance.release();
            Debug.Log("Play");
      }
    }

    public void StopMusic(MusicTypes musicTypes, StartStopSetParam startStopSetParam)
    {
        myEventInstance.getPlaybackState(out PLAYBACK_STATE state);
        Debug.Log(state.ToString());
        
      foreach (MusicData musicData in musics)
          switch (musicData.music)
          {
              case MusicTypes.Zone2:
                  if (startStopSetParam == StartStopSetParam.Stop && state == PLAYBACK_STATE.PLAYING && musicData.music == musicTypes)
                  {
                      Stop(musicData.eventRef);
                      Debug.Log("Zone 2 stopped");
                  }
                  break;
          }
        
    }

    public void Stop(EventReference eventRef)
    {
        myEventInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.PLAYING) 
            myEventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        Debug.Log("Stop");
    }
    
    public void SetParam(AudioTriggerSettingsStruct audioTriggerSettings)
    {
        foreach (MusicData musicData in musics)
        {
            if (musicData.music == audioTriggerSettings.musicType)
            {
                string key = musicData.eventRef.ToString();

                if (activeInstances.TryGetValue(key, out myEventInstance))
                {
                    myEventInstance.setParameterByName(audioTriggerSettings.paramName, audioTriggerSettings.paramValue);
                    Debug.Log("Parameter is set: " + audioTriggerSettings.paramName +paramValue);
                }
                
            }   
        }
        
      /* string parameterName=audioTriggerSettings.paramName;
       myEventInstance.setParameterByName(audioTriggerSettings.paramName, audioTriggerSettings.paramValue, ignoreSeekSpeed=false);*/
      
    }
    
    public void PlayGameOverStinger()
    {
        RuntimeManager.PlayOneShot(gameOverStingerEventRef);
       
        Debug.Log("GameOverStinger");
    }

    public void PlayBossMusic()
    {
        RuntimeManager.CreateInstance(bossEventRef);
    }

    public void IncrementBossStages()
    {
        bossStageValue++;
        bossEventInstance.setParameterByName(bossParamName, bossStageValue);
        
    }
 
    
}
