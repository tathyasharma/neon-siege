using UnityEngine;

namespace NeonSiege
{
    /// <summary>Basic swarm enemy. Walks straight at the player with a little wobble.</summary>
    public class ChaserEnemy : Enemy
    {
        float wobbleSeed;

        protected override float MoveSpeed => 3.3f;

        protected override void OnSetup()
        {
            ScoreValue = 100;
            wobbleSeed = Random.value * 10f;
        }

        protected override void Think(Vector2 playerPosition, float dt)
        {
            Vector2 toPlayer = (playerPosition - body.position).normalized;
            Vector2 side = new Vector2(-toPlayer.y, toPlayer.x);
            float wobble = Mathf.Sin(Time.time * 3f + wobbleSeed) * 0.35f;
            Step(toPlayer + side * wobble, MoveSpeed, dt);
        }
    }
}
