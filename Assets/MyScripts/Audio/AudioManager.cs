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
   
    public EventInstance[] eventInstancesArray;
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
    
    [Header("Death")]
    [SerializeField] private EventReference gameOverStingerEventRef;
    
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    VCA vcaVariable;
    
    [SerializeField] MusicData[] musics;
 
    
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

    
    
    // Update is called once per frame
    void Update()
    {
        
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
      EventInstance eventInstance = RuntimeManager.CreateInstance(eventRef);
        
        eventInstance.start();
        eventInstance.release();
        
        Debug.Log("Play");
    }

    public void Stop()
    {
        Debug.Log("Stop");
    }

    public void PlayGameOverStinger()
    {
        RuntimeManager.PlayOneShot(gameOverStingerEventRef);
        Debug.Log("GameOverStinger");
    }
    
 
    
}
