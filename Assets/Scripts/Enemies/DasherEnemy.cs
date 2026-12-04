using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Small state machine: approach, then stop and telegraph (wind up), then lunge in a locked
    /// direction, then recover. The telegraph is what makes it fair: players learn to sidestep.
    /// </summary>
    public class DasherEnemy : Enemy
    {
        enum State
        {
            Approach,
            WindUp,
            Dash,
            Recover
        }

        const float TriggerRange = 6f;
        const float WindUpTime = 0.6f;
        const float DashTime = 0.35f;
        const float DashSpeed = 15f;
        const float RecoverTime = 0.6f;

        State state;
        float stateEndsAt;
        Vector2 lockedDirection;

        protected override float MoveSpeed => 2.6f;

        protected override void OnSetup()
        {
            ScoreValue = 150;
            state = State.Approach;
        }

        protected override void Think(Vector2 playerPosition, float dt)
        {
            Vector2 toPlayer = playerPosition - body.position;

            switch (state)
            {
                case State.Approach:
                    Step(toPlayer.normalized, MoveSpeed, dt);
                    sprite.transform.rotation = Facing(toPlayer);
                    if (toPlayer.sqrMagnitude < TriggerRange * TriggerRange)
                        Enter(State.WindUp, WindUpTime);
                    break;

                case State.WindUp:
                    // Track the player while charging, then commit.
                    sprite.transform.rotation = Facing(toPlayer);
                    lockedDirection = toPlayer.normalized;
                    float shiver = Mathf.Sin(Time.time * 60f) * 0.05f;
                    sprite.transform.localPosition = new Vector3(shiver, 0f, 0f);
                    if (Time.time >= stateEndsAt)
                    {
                        sprite.transform.localPosition = Vector3.zero;
                        Enter(State.Dash, DashTime);
                    }
                    break;

                case State.Dash:
                    body.MovePosition(Arena.Clamp(body.position + lockedDirection * DashSpeed * dt, Radius));
                    if (Time.time >= stateEndsAt) Enter(State.Recover, RecoverTime);
                    break;

                case State.Recover:
                    if (Time.time >= stateEndsAt) Enter(State.Approach, 0f);
                    break;
            }
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }

        static Quaternion Facing(Vector2 dir) => Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }
}
