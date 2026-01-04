using UnityEngine;
using UnityEngine.InputSystem;

public class mIN : MonoBehaviour
{
    public Vector2 direction; //방향성
    public float speed = 10f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float xOffset = direction.x * speed * Time.deltaTime;
        float yOffset = direction.y * speed * Time.deltaTime;

        transform.position += new Vector3(xOffset, yOffset, 0);
    }


    public void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>();
    }
}
