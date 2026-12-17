using Unity.VisualScripting;
using UnityEngine;

public class BallCrusher : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
