
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        Vector3 movement = new Vector3(move, 0f, 0f);

        transform.position += movement * speed * Time.deltaTime;

        float xPosition = Mathf.Clamp(transform.position.x, -8f, 8f);

        transform.position = new Vector3(
            xPosition,
            transform.position.y,
            transform.position.z
        );
    }
}
