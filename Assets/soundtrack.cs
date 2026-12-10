using FMODUnity;
using Gamekit3D;
using UnityEngine;

[System.Serializable]
public class TuneAreaChange
{
    public tunes area;
    public bool setEnabled;
    public bool enabled;
    public bool setTunesValue;
    public string tunesValue;
}

[System.Serializable]
public class TunesChange
{
    public TuneAreaChange[] changes;
}

public class soundtrack : MonoBehaviour
{
    [SerializeField] FMODUnity.EventReference musicEvent;
    FMOD.Studio.EventInstance musicInstance;

    [SerializeField] GameObject player;
    [SerializeField] TunesChange[] soundtrackChanges;
    int tuneState = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicInstance = RuntimeManager.CreateInstance(musicEvent);
        musicInstance.start();
        checkTunes();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void checkTunes()
    {
        tunes dominantTunes = null;
        Collider[] collidingAreas = Physics.OverlapCapsule(player.transform.position+player.GetComponent<CharacterController>().center+(Vector3.down * player.GetComponent<CharacterController>().height/2), player.transform.position + player.GetComponent<CharacterController>().center + (Vector3.up * player.GetComponent<CharacterController>().height / 2),player.GetComponent<CharacterController>().radius, LayerMask.GetMask("tuneAreas"));
        foreach (Collider area in collidingAreas)
        {
            tunes areaTunes = area.GetComponent<tunes>();
            if (!areaTunes.enabled) continue;
            if (dominantTunes == null || dominantTunes.getPriority() <= areaTunes.getPriority())
            {
                if (dominantTunes != null && dominantTunes.getPriority() == areaTunes.getPriority())
                {
                    Debug.LogWarning("priorities are equal");
                }
                dominantTunes = areaTunes;
            }
        }
        if (dominantTunes == null) print("u dumi");
        //print(dominantTunes.getTunesValue());
        //musicInstance.setParameterByName("music", 2);
        else if (musicInstance.isValid()) musicInstance.setParameterByNameWithLabel("music", dominantTunes.getTunesValue());
        else print("aaaa");
    }

    public void increment()
    {
        //print("stuff happened");
        tuneState++;
        foreach (TuneAreaChange soundtrackChange in soundtrackChanges[tuneState].changes)
        {
            if (soundtrackChange.setEnabled) soundtrackChange.area.enabled = soundtrackChange.enabled;
            if (soundtrackChange.setTunesValue) soundtrackChange.area.setTunesValue(soundtrackChange.tunesValue);
        }
        checkTunes();
    }

    private void OnDestroy()
    {
        musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        musicInstance.release();
    }

    public GameObject getPlayer()
    {
        return player;
    }
}
