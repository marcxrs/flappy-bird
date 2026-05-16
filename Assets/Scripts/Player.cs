using UnityEngine;

public class Player : MonoBehaviour
{
    public float velocitat = 2.4f;
    private Rigidbody2D rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rigidBody.linearVelocity = Vector2.up * velocitat;
        }
    }
}
