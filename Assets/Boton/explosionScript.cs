using UnityEngine;

public class explosionScript : MonoBehaviour
{
    public GameObject explosion;
   void Explode()
    {
        explosion.transform.parent = null;
        DontDestroyOnLoad(explosion);
    }
}
