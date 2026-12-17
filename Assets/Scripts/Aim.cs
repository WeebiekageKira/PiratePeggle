
using Unity.VisualScripting;
using UnityEngine;
public class Aim : MonoBehaviour
{
    private float moveSpeed = 5.0f;

    private void Start()
    {
       
    }

    private void Update()
    {
        //positie van het gameobject (kanon) op het scherm bepalen
        Vector3 pos = Camera.main.WorldToScreenPoint(transform.position);

        //Richting tussen het gameobject en je muiscursor bepalen
        Vector3 dir = Input.mousePosition - pos; //lijn tussen kanon en muis

        //Bereken de hoek tussen het gameobject en de muiscursor in graden
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        //Roteer het gameobject met deze hoek om de z-as
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * moveSpeed * horizontalInput * Time.deltaTime, Space.World);   
    }
}
