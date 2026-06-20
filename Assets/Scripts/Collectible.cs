using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// A glowing orb placed on the band at a fixed (u, v). It bobs and spins,
    /// and reports when the player passes close enough to collect it.
    /// </summary>
    public class Collectible : MonoBehaviour
    {
        public float U;
        public float V;
        public bool Collected { get; private set; }

        private float _radius;
        private float _halfWidth;
        private float _thickness;
        private float _bobPhase;

        public void Place(float u, float v, float radius, float halfWidth, float thickness)
        {
            U = u;
            V = v;
            _radius = radius;
            _halfWidth = halfWidth;
            _thickness = thickness;
            _bobPhase = Random.value * Mathf.PI * 2f;
            UpdateTransform(0f);
        }

        public void Tick(float time)
        {
            if (Collected) return;
            UpdateTransform(time);
            transform.Rotate(Vector3.up, 120f * Time.deltaTime, Space.Self);
        }

        private void UpdateTransform(float time)
        {
            MobiusGeometry.Frame(U, V, _radius, _halfWidth,
                out Vector3 pos, out Vector3 fwd, out Vector3 up, out Vector3 right);
            float bob = Mathf.Sin(time * 2f + _bobPhase) * 0.12f;
            transform.position = pos + up * (_thickness * 0.5f + 0.55f + bob);
        }

        public void Collect()
        {
            Collected = true;
            gameObject.SetActive(false);
        }

        public void Respawn()
        {
            Collected = false;
            gameObject.SetActive(true);
            UpdateTransform(0f);
        }
    }
}
