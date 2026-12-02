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

    [SerializeField] private EventReference combatEventRef;
    [SerializeField] float combatGracePeriod;
    EventInstance combatEventInstance;
    Coroutine combatCoroutine;
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    VCA vcaVariable;
    
    [SerializeField] MusicData[] musics;
    List<EventInstancesStruct> eventInstancesList = new List<EventInstancesStruct>();
    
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

    public void MusicChoicing()
    {
        foreach (MusicData musicData in musics )
        {
            switch (musicData.music)
            {
                case MusicTypes.Zone1:
                    Play(StartStopSetParam.Start);
                    Debug.Log("Zone 1");
                    break;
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

    
    
    public void Play(StartStopSetParam startStopSetParam)
    {
      EventInstance eventInstance = RuntimeManager.CreateInstance(musics[(int)musicType].eventRef);
        /*var ei = new EventInstances();
        ei.music = musicType;
        ei.eventInstances = eventInstancesList; 
        eventInstancesList.Add(ei);*/
        eventInstance.start();
        eventInstance.release();
       
       //fixa med enums så att man vet vilket eventref vi syftar på
        //döp om din lista så du inte får huvudvärk
        
        Debug.Log("Play");
    }

    public void Stop()
    {
        Debug.Log("Stop");
    }
}
