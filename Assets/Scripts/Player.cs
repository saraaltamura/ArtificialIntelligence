using UnityEngine;

namespace LanternHollow
{
    // Pure game logic: no MonoBehaviour, no Unity calls except Vector2.
    // Position is the feet; the box centre is 0.24 units above it.
    public class Player
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool OnGround { get; private set; }

        public Player(Vector2 startPosition)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            OnGround = startPosition.y <= 0f;
        }

        public void Update(float dt, float horizontalInput, bool jumpPressed)
        {
            // Vector2 is a struct: copy, mutate, write back.
            var velocity = Velocity;
            velocity.x = horizontalInput * Tuning.MoveSpeed;
            velocity.y += -Tuning.Gravity * dt;

            if (OnGround && jumpPressed)
            {
                velocity.y = Tuning.JumpSpeed;
                OnGround = false;
            }

            var position = Position;
            position += velocity * dt;

            if (position.y <= 0f)
            {
                position.y = 0f;
                velocity.y = 0f;
                OnGround = true;
            }

            Velocity = velocity;
            Position = position;
        }
    }
}