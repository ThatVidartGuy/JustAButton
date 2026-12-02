using UnityEngine;

public class PlatoScript : MonoBehaviour
{
    void DeleteChilds()
    {
        foreach (Transform t in transform)
        {
            Destroy(t.gameObject);
        }
    }
}
