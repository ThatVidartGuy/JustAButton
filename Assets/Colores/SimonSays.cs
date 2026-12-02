using System.Collections.Generic;
using UnityEngine;

public class SimonSays : MonoBehaviour
{
    public static SimonSays instance;
    public int lastPlayed;
    public List<int> sequence = new List<int>();
    public float waitTime;
    public GameObject[] lights;
    public bool sequenceEnded;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
       Invoke(nameof(Next),1.5f);
    }
    public void Next()
    {
        int selected = Random.Range(0, 4);
        sequence.Add(selected);
        DoSequence();
    }
    public void DoSequence()
    {
        if (sequence.Count > lastPlayed)
            Invoke(nameof(LightOn), waitTime);
        else
           { 
            lastPlayed = 0;
            sequenceEnded = true;
        }
    }
    public void LightOn()
    {
        var button = lights[sequence[lastPlayed]];
        ButtonSimon simon = button.transform.parent.parent.GetComponent<ButtonSimon>();
        button.SetActive(true);
        simon.StartCoroutine(simon.Deactivate());
        simon.creciendo = true;
        simon.GetComponent<Animator>().SetTrigger("Apretar");
        lastPlayed++;
        DoSequence();
    }
}
