using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Third-person chase camera that respects the player's surface frame, so
    /// "down" is always into the band. This is what sells the Mobius illusion:
    /// the world rolls and flips around you as you travel.
    /// </summary>
    public class MobiusCameraRig : MonoBehaviour
    {
        public Transform Target;
        public float Distance = 5.5f;
        public float Height = 2.8f;
        public float FollowSharpness = 6f;

        private Vector3 _smoothPos;
        private Quaternion _smoothRot;
        private bool _initialised;

        private void LateUpdate()
        {
            if (Target == null) return;

            Vector3 fwd = Target.forward;
            Vector3 up = Target.up;

            Vector3 desiredPos = Target.position - fwd * Distance + up * Height;
            Quaternion desiredRot = Quaternion.LookRotation(
                (Target.position + fwd * 2f + up * 0.5f) - desiredPos, up);

            if (!_initialised)
            {
                _smoothPos = desiredPos;
                _smoothRot = desiredRot;
                _initialised = true;
            }

            float t = 1f - Mathf.Exp(-FollowSharpness * Time.deltaTime);
            _smoothPos = Vector3.Lerp(_smoothPos, desiredPos, t);
            _smoothRot = Quaternion.Slerp(_smoothRot, desiredRot, t);

            transform.SetPositionAndRotation(_smoothPos, _smoothRot);
        }
    }
}
