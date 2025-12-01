using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] string actionMapName = "player1";
    [SerializeField] float moveSpeed = 5f;

    PlayerInput input;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input = new PlayerInput(mapName: actionMapName);
    }

    void FixedUpdate()
    {
        var move = input.Move;
        rb.linearVelocity = new Vector2(move.x * moveSpeed, rb.linearVelocity.y);
    }

    void OnDestroy()
    {
        input?.Dispose();
    }
}
