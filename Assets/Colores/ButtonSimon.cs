using System.Collections;
using UnityEngine;

public class ButtonSimon : MonoBehaviour
{
    public GameObject prefab;
    public Transform point;
    public Transform plato;
    private Camera cam;
    private SimonSays simonSays;
    public GameObject lightOjb;
    public GameObject explosion;
    public Animator correct;
    public bool creciendo;
    public float velocidadCrecer;
    private void Start()
    {
        simonSays = SimonSays.instance;
        cam = Camera.main;
    }
    public void CreateObject()
    {
        var newobj = Instantiate(prefab);
        newobj.transform.position = point.position;
        newobj.transform.parent = plato;
    }
    private void Update()
    {
        if (simonSays.sequenceEnded)
        {
            correct.SetBool("Turn", true);
            if (Input.GetMouseButtonDown(0) && !lightOjb.activeSelf)
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    if (hit.transform == lightOjb.transform.parent)
                    {
                        Click();
                    }
                }
            }
        }
        else
        {
            correct.SetBool("Turn", false);
        }
        
        if (creciendo)
        {
            if(transform.localScale.x < 1.09f) 
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * 1.1f, velocidadCrecer * Time.deltaTime);
            else
            {
                creciendo =false;
            }
        }
        else
        {
            if (transform.localScale.x > 1.01f)
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, velocidadCrecer * Time.deltaTime);
        }
    }
    void Click()
    {
        CreateObject();
        GetComponent<Animator>().SetTrigger("Apretar");
        creciendo = true;
        lightOjb.SetActive(true);
        StartCoroutine(Deactivate());

        var intTouch = simonSays.sequence[simonSays.lastPlayed];
        var shouldTouch = simonSays.lights[intTouch];

        if (shouldTouch == lightOjb)
        {
            simonSays.lastPlayed++;
            if (simonSays.sequence.Count <= simonSays.lastPlayed)
            {
                simonSays.sequenceEnded = false;
                simonSays.lastPlayed = 0;     
                simonSays.Invoke(nameof(simonSays.Next), 1);
                simonSays.waitTime -= .05f;
                if (simonSays.waitTime <= .1f) simonSays.waitTime = .1f;
  
                correct.SetTrigger("Yes");
                Invoke(nameof(PlatoLeave), 1.5f);
            }
        }
        else
        {
            explosion.SetActive(true);
            StartCoroutine(Quit());
        }
    }
    public void PlatoLeave()
    {
        plato.GetComponent<Animator>().SetTrigger("Leave");
    }
    public IEnumerator Deactivate()
    {
        yield return new WaitForSecondsRealtime(simonSays.waitTime / 2);
        lightOjb.SetActive(false);
    }
    public IEnumerator Quit()
    {
        yield return new WaitForSecondsRealtime(2);
       Application.Quit();
    }
}
