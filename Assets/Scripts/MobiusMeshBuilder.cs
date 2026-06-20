using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Builds a solid (thin) Mobius band mesh. Because the band is given a small
    /// thickness it is watertight and renders correctly without worrying about
    /// back-face culling on a one-sided surface.
    /// </summary>
    public static class MobiusMeshBuilder
    {
        public static Mesh Build(int lengthSegments, int widthSegments, float radius, float halfWidth, float thickness)
        {
            lengthSegments = Mathf.Max(8, lengthSegments);
            widthSegments = Mathf.Max(1, widthSegments);

            // Travel u over 4*PI so the half-twisted band closes onto itself
            // seamlessly (two trips around the centre = one full surface).
            const float uMax = Mathf.PI * 4f;

            int uCount = lengthSegments + 1;
            int vCount = widthSegments + 1;

            // Two offset sheets (top/bottom) connected for a solid band.
            int sheetVerts = uCount * vCount;
            var vertices = new Vector3[sheetVerts * 2];
            var normals = new Vector3[sheetVerts * 2];
            var uvs = new Vector2[sheetVerts * 2];

            float halfThick = thickness * 0.5f;

            for (int i = 0; i < uCount; i++)
            {
                float u = (i / (float)lengthSegments) * uMax;
                for (int j = 0; j < vCount; j++)
                {
                    float v = Mathf.Lerp(-1f, 1f, j / (float)widthSegments);

                    MobiusGeometry.Frame(u, v, radius, halfWidth,
                        out Vector3 pos, out Vector3 fwd, out Vector3 up, out Vector3 right);

                    int idx = i * vCount + j;
                    // top sheet
                    vertices[idx] = pos + up * halfThick;
                    normals[idx] = up;
                    uvs[idx] = new Vector2(i / (float)lengthSegments * 12f, (v + 1f) * 0.5f);
                    // bottom sheet
                    int bIdx = sheetVerts + idx;
                    vertices[bIdx] = pos - up * halfThick;
                    normals[bIdx] = -up;
                    uvs[bIdx] = uvs[idx];
                }
            }

            var triangles = new System.Collections.Generic.List<int>(lengthSegments * widthSegments * 12);

            // Top + bottom surfaces.
            for (int i = 0; i < lengthSegments; i++)
            {
                for (int j = 0; j < widthSegments; j++)
                {
                    int a = i * vCount + j;
                    int b = (i + 1) * vCount + j;
                    int c = (i + 1) * vCount + (j + 1);
                    int d = i * vCount + (j + 1);

                    // top (CCW)
                    triangles.Add(a); triangles.Add(b); triangles.Add(c);
                    triangles.Add(a); triangles.Add(c); triangles.Add(d);

                    // bottom (reversed winding)
                    int a2 = sheetVerts + a, b2 = sheetVerts + b, c2 = sheetVerts + c, d2 = sheetVerts + d;
                    triangles.Add(a2); triangles.Add(c2); triangles.Add(b2);
                    triangles.Add(a2); triangles.Add(d2); triangles.Add(c2);
                }
            }

            // Side walls along the two long edges (j = 0 and j = widthSegments).
            for (int i = 0; i < lengthSegments; i++)
            {
                AddEdgeQuad(triangles, sheetVerts, i, 0, vCount, true);
                AddEdgeQuad(triangles, sheetVerts, i, widthSegments, vCount, false);
            }

            var mesh = new Mesh { name = "MobiusBand" };
            mesh.indexFormat = vertices.Length > 65000
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        private static void AddEdgeQuad(
            System.Collections.Generic.List<int> tris, int sheetVerts, int i, int j, int vCount, bool flip)
        {
            int topA = i * vCount + j;
            int topB = (i + 1) * vCount + j;
            int botA = sheetVerts + topA;
            int botB = sheetVerts + topB;

            if (flip)
            {
                tris.Add(topA); tris.Add(botA); tris.Add(botB);
                tris.Add(topA); tris.Add(botB); tris.Add(topB);
            }
            else
            {
                tris.Add(topA); tris.Add(botB); tris.Add(botA);
                tris.Add(topA); tris.Add(topB); tris.Add(botB);
            }
        }
    }
}
