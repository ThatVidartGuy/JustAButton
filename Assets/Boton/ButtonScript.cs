using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
{
    private Camera cam;
    public bool pressed;
    private AudioSource clickSound;
    private Animator anim;
    private void Start()
    {
        cam = Camera.main;
        clickSound = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !pressed)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if(Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                if(hit.collider.gameObject == gameObject)
                {
                    Click();
                }
            }
        }        
    }
    void Click()
    {
        pressed = true;
        anim.SetTrigger("Click");
    }
    void Quit()
    {
        SceneManager.LoadScene("Colores");
    }
}
