using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Parametric description of a Mobius strip and helpers to build a local
    /// surface frame (position + tangent/normal/binormal) at any (u, v).
    ///
    /// u runs along the length of the strip. The strip is built with a single
    /// half-twist, so u and u + 2*PI map to the SAME ring of the band but with
    /// the surface flipped. Travelling u from 0 -> 4*PI returns to the start
    /// fully (the defining property of a Mobius strip: one side, one edge).
    ///
    /// v runs across the half-width of the band, in [-1, 1].
    /// </summary>
    public static class MobiusGeometry
    {
        /// <summary>Surface point for parameters u (length) and v (-1..1 across width).</summary>
        public static Vector3 Point(float u, float v, float radius, float halfWidth)
        {
            float scaledV = v * halfWidth;
            float half = u * 0.5f;
            float common = radius + scaledV * Mathf.Cos(half);
            float x = common * Mathf.Cos(u);
            float y = common * Mathf.Sin(u);
            float z = scaledV * Mathf.Sin(half);
            return new Vector3(x, y, z);
        }

        /// <summary>
        /// Builds an orthonormal frame on the surface.
        /// forward  -> direction of increasing u (travel direction)
        /// right    -> direction of increasing v (across the band)
        /// up       -> surface normal (where the player "stands")
        /// </summary>
        public static void Frame(
            float u, float v, float radius, float halfWidth,
            out Vector3 position, out Vector3 forward, out Vector3 up, out Vector3 right)
        {
            position = Point(u, v, radius, halfWidth);

            // Numerical tangents are robust and cheap for gameplay purposes.
            const float du = 0.0015f;
            const float dv = 0.01f;

            forward = (Point(u + du, v, radius, halfWidth) - Point(u - du, v, radius, halfWidth)).normalized;
            right = (Point(u, v + dv, radius, halfWidth) - Point(u, v - dv, radius, halfWidth)).normalized;

            up = Vector3.Cross(forward, right).normalized;
            if (up.sqrMagnitude < 1e-6f)
                up = Vector3.up;

            // Re-orthogonalise right so the frame is clean.
            right = Vector3.Cross(up, forward).normalized;
        }

        /// <summary>Convenience rotation that orients an object to the surface.</summary>
        public static Quaternion Orientation(Vector3 forward, Vector3 up)
        {
            if (forward.sqrMagnitude < 1e-6f) forward = Vector3.forward;
            if (up.sqrMagnitude < 1e-6f) up = Vector3.up;
            return Quaternion.LookRotation(forward, up);
        }
    }
}
