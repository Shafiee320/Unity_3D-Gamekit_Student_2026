using System;
using UnityEngine;
using System.Collections;
using FMOD.Studio;
using FMODUnity;

public enum MusicTypes
{
    Zone1,
    Zone2,
    Zone3,
}

public enum StartStopSetParam
{
    Start,
    Stop,
    SetParameter,
}

[System.Serializable]
public struct AudioTriggerSettingsStruct
{
    public MusicTypes musicType;
    public StartStopSetParam startStopSetParam;
    public string paramName;
    public float paramValue;
}

public class AudioTrigger : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] AudioTriggerSettingsStruct[] audioTriggerSettings;
    
    void Awake()
    {
            
      audioManager=GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();

    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        { 
            foreach (AudioTriggerSettingsStruct audioTriggerSettingsStruct in audioTriggerSettings)
            {
                switch (audioTriggerSettingsStruct.startStopSetParam)
                {
                    case StartStopSetParam.Start:
                    if(StartStopSetParam.Start == audioTriggerSettingsStruct.startStopSetParam)
                        audioManager.MusicChoicing(audioTriggerSettingsStruct.musicType, audioTriggerSettingsStruct.startStopSetParam); 
                    break;
                    
                    case StartStopSetParam.Stop:
                        if (StartStopSetParam.Stop == audioTriggerSettingsStruct.startStopSetParam)
                            audioManager.StopMusic(audioTriggerSettingsStruct.musicType, audioTriggerSettingsStruct.startStopSetParam); 
                        break;
                    case StartStopSetParam.SetParameter:
                        audioManager.SetParam(audioTriggerSettingsStruct);
                        break;
                }
                
            }
        }
    }
    }   

