using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Drives a marble that is always glued to the surface of the Mobius band.
    /// Movement is parametric: the player auto-advances along u (the length)
    /// and steers across v (the width). Because the band has a half-twist,
    /// looping around naturally carries you onto the "other" side.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public float Radius = 6f;
        public float HalfWidth = 1.6f;
        public float Thickness = 0.25f;

        public float BaseSpeed = 1.0f;       // units of u per second
        public float BoostSpeed = 2.2f;
        public float SteerSpeed = 1.6f;      // units of v per second
        public float SurfaceOffset = 0.35f;  // how far the ball floats above the band

        // Live parametric coordinates.
        public float U { get; private set; }
        public float V { get; private set; }
        public float CurrentSpeed { get; private set; }

        private float _spinAngle;
        private Transform _visual;

        public void Init(Transform visual)
        {
            _visual = visual;
            U = 0f;
            V = 0f;
            SnapToSurface();
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            bool boost = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            bool brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

            float targetSpeed = boost ? BoostSpeed : (brake ? BaseSpeed * 0.35f : BaseSpeed);
            CurrentSpeed = Mathf.Lerp(CurrentSpeed, targetSpeed, dt * 4f);

            // Steering across the band (A/D or arrows).
            float steer = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) steer -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) steer += 1f;

            V = Mathf.Clamp(V + steer * SteerSpeed * dt, -0.92f, 0.92f);
            U += CurrentSpeed * dt;

            // Keep u bounded so floating point stays happy over long sessions.
            const float uPeriod = Mathf.PI * 4f;
            if (U > uPeriod) U -= uPeriod;

            SnapToSurface();

            // Roll the visible marble for a sense of speed.
            if (_visual != null)
            {
                _spinAngle += CurrentSpeed * dt * Mathf.Rad2Deg * 0.4f;
                _visual.localRotation = Quaternion.Euler(_spinAngle, 0f, 0f);
            }
        }

        private void SnapToSurface()
        {
            MobiusGeometry.Frame(U, V, Radius, HalfWidth,
                out Vector3 pos, out Vector3 fwd, out Vector3 up, out Vector3 right);

            transform.position = pos + up * (Thickness * 0.5f + SurfaceOffset);
            transform.rotation = MobiusGeometry.Orientation(fwd, up);
        }
    }
}
