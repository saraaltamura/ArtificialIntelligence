using UnityEngine;

namespace LanternHollow
{
    // Reads input, drives Player, moves the transform.
    // All numbers come from Tuning.cs.
    public class PlayerController : MonoBehaviour
    {
        Player player;

        void Awake()
        {
            // Player.Position is the feet; centre is 0.24 above it.
            player = new Player(transform.position - new Vector3(0f, 0.24f, 0f));
        }

        void Update()
        {
            float horizontal = 0f;
            if (Input.GetKey(KeyCode.LeftArrow))
                horizontal = -1f;
            if (Input.GetKey(KeyCode.RightArrow))
                horizontal = 1f;

            bool jumpPressed = Input.GetKeyDown(KeyCode.Space);

            player.Update(Time.deltaTime, horizontal, jumpPressed);

            transform.position = new Vector3(player.Position.x, player.Position.y + 0.24f, transform.position.z);
        }
    }
}