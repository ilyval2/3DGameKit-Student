using Gamekit3D;
using Unity.VisualScripting;
using UnityEngine;

public class tunes : MonoBehaviour
{
    [SerializeField] soundtrack masterTunes;
    [SerializeField] float priority;
    string tunesValue;
    GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        tunesValue = gameObject.name;
    }

    private void Start()
    {
        player = masterTunes.getPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float getPriority()
    {
        return priority;
    }

    public string getTunesValue()
    {
        return tunesValue;
    }

    private void OnTriggerEnter(Collider other)
    {
        //print("enter " + tunesValue);
        masterTunes.checkTunes();
    }

    private void OnTriggerExit(Collider other)
    {
        //print("exit " + tunesValue);
        masterTunes.checkTunes();
    }

    public void setTunesValue(string value)
    {
        tunesValue = value;
    }
}
