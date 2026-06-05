using System.Collections.Generic;
using UnityEditor.Sprites;
using UnityEngine;

namespace UnityEditor.U2D
{
    internal static class EditorSpriteGUIUtility
    {
        public enum FitMode
        {
            BestFit,
            FitHorizontal,
            FitVertical,
            Fill,
            Tiled
        }

        private static Material s_SpriteMaterial;

        public static Material spriteMaterial
        {
            get
            {
                if (s_SpriteMaterial == null)
                {
                    s_SpriteMaterial = new Material(Shader.Find("Hidden/InternalSpritesInspector"));
                    s_SpriteMaterial.hideFlags = HideFlags.DontSave;
                }

                s_SpriteMaterial.SetFloat("_AdjustLinearForGamma",
                    PlayerSettings.colorSpace == ColorSpace.Linear ? 1.0f : 0.0f);
                return s_SpriteMaterial;
            }
        }

        public static Texture GetOriginalSpriteTexture(Sprite sprite)
        {
            return SpriteUtility.GetSpriteTexture(sprite, false);
        }

        public static Vector2[] GetOriginalSpriteUvs(Sprite sprite)
        {
            return SpriteUtility.GetSpriteUVs(sprite, false);
        }

        public static void DrawSpriteInRectPrepare(Rect rect, Sprite sprite, FitMode fitMode, bool excludeBorders,
            bool forceQuad, Mesh mesh)
        {
            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();
            mesh.Clear();

            if (!sprite)
            {
                mesh.UploadMeshData(false);
                return;
            }

            var scale = Vector2.one;
            var spriteRect = sprite.textureRect;
            var bottomLeftBorderOffset = sprite.rect.position + new Vector2(sprite.border.x, sprite.border.y) -
                                         spriteRect.position;
            var topRightBorderOffset = new Vector2(sprite.border.z, sprite.border.w) +
                (spriteRect.position + spriteRect.size) - (sprite.rect.position + sprite.rect.size);

            if (excludeBorders)
            {
                forceQuad = true;
                spriteRect.position = spriteRect.position + bottomLeftBorderOffset;
                spriteRect.size = spriteRect.size - bottomLeftBorderOffset - topRightBorderOffset;
            }

            var tiled = false;

            if (fitMode == FitMode.Tiled)
            {
                tiled = true;
                forceQuad = true;
                fitMode = FitMode.BestFit;
            }

            if (fitMode == FitMode.BestFit)
            {
                var spriteRatio = spriteRect.width / spriteRect.height;
                var frameRatio = rect.width / rect.height;

                if (spriteRatio < frameRatio)
                    fitMode = FitMode.FitVertical;
                else
                    fitMode = FitMode.FitHorizontal;
            }

            if (fitMode == FitMode.FitHorizontal)
                scale = Vector2.one * (rect.width / spriteRect.width);

            if (fitMode == FitMode.FitVertical)
                scale = Vector2.one * (rect.height / spriteRect.height);

            if (fitMode == FitMode.Fill)
            {
                scale.x = rect.width / spriteRect.width;
                scale.y = rect.height / spriteRect.height;
            }

            var spriteTexture = GetOriginalSpriteTexture(sprite);
            if (spriteTexture == null)
                return;

            if (forceQuad)
            {
                var uvScale = new Vector2(1f / spriteTexture.width, 1f / spriteTexture.height);
                var uvPos = Vector2.Scale(spriteRect.position, uvScale);
                var uvSize = Vector2.Scale(spriteRect.size, uvScale);
                var uv0 = uvPos;
                var uv1 = uvPos + Vector2.up * uvSize.y;
                var uv2 = uvPos + Vector2.right * uvSize.x;
                var uv3 = uvPos + uvSize;
                var v0 = new Vector3(uv0.x * spriteTexture.width - spriteRect.position.x - spriteRect.width * 0.5f,
                    uv0.y * spriteTexture.height - spriteRect.position.y - spriteRect.height * 0.5f, 0f);
                var v1 = new Vector3(uv1.x * spriteTexture.width - spriteRect.position.x - spriteRect.width * 0.5f,
                    uv1.y * spriteTexture.height - spriteRect.position.y - spriteRect.height * 0.5f, 0f);
                var v2 = new Vector3(uv2.x * spriteTexture.width - spriteRect.position.x - spriteRect.width * 0.5f,
                    uv2.y * spriteTexture.height - spriteRect.position.y - spriteRect.height * 0.5f, 0f);
                var v3 = new Vector3(uv3.x * spriteTexture.width - spriteRect.position.x - spriteRect.width * 0.5f,
                    uv3.y * spriteTexture.height - spriteRect.position.y - spriteRect.height * 0.5f, 0f);
                v0 = Vector3.Scale(v0, scale);
                v1 = Vector3.Scale(v1, scale);
                v2 = Vector3.Scale(v2, scale);
                v3 = Vector3.Scale(v3, scale);

                //TODO: Support vertical tiling when horizontal fitted
                if (tiled && fitMode == FitMode.FitVertical)
                {
                    var scaledRectSize = Vector2.Scale(rect.size, new Vector2(1f / scale.x, 1f / scale.y));
                    var halfDistanceToFill = (scaledRectSize.x - spriteRect.width) * 0.5f;
                    var halfFillSegmentCount = (int)Mathf.Ceil(halfDistanceToFill / spriteRect.width);
                    var segmentCount = halfFillSegmentCount * 2 + 1;
                    var vertexCount = segmentCount * 4;

                    vertices.Capacity = vertexCount;
                    uvs.Capacity = vertexCount;
                    indices.Capacity = vertexCount;

                    var offset = Vector3.zero;
                    var offsetStep = Vector3.Scale(Vector3.right * spriteRect.width, scale);

                    var distanceStep = spriteRect.width;
                    var distanceToFill = halfDistanceToFill + distanceStep;

                    var vertexIndex = 0;

                    for (var i = 0; i <= halfFillSegmentCount; ++i)
                    {
                        var t = Mathf.Clamp01(distanceToFill / spriteRect.width);

                        uvs.Add(uv0);
                        uvs.Add(uv1);
                        uvs.Add(Vector3.Lerp(uv0, uv2, t));
                        uvs.Add(Vector3.Lerp(uv1, uv3, t));

                        vertices.Add(v0 + offset);
                        vertices.Add(v1 + offset);
                        vertices.Add(Vector3.Lerp(v0, v2, t) + offset);
                        vertices.Add(Vector3.Lerp(v1, v3, t) + offset);

                        indices.Add(vertexIndex);
                        indices.Add(vertexIndex + 2);
                        indices.Add(vertexIndex + 1);
                        indices.Add(vertexIndex + 2);
                        indices.Add(vertexIndex + 3);
                        indices.Add(vertexIndex + 1);

                        vertexIndex += 4;

                        if (i > 0)
                        {
                            uvs.Add(Vector2.Lerp(uv0, uv2, 1f - t));
                            uvs.Add(Vector2.Lerp(uv1, uv3, 1f - t));
                            uvs.Add(uv2);
                            uvs.Add(uv3);

                            vertices.Add(Vector3.Lerp(v0, v2, 1f - t) - offset);
                            vertices.Add(Vector3.Lerp(v1, v3, 1f - t) - offset);
                            vertices.Add(v2 - offset);
                            vertices.Add(v3 - offset);

                            indices.Add(vertexIndex);
                            indices.Add(vertexIndex + 2);
                            indices.Add(vertexIndex + 1);
                            indices.Add(vertexIndex + 2);
                            indices.Add(vertexIndex + 3);
                            indices.Add(vertexIndex + 1);

                            vertexIndex += 4;
                        }

                        offset += offsetStep;
                        distanceToFill -= distanceStep;
                    }
                }
                else
                {
                    vertices.AddRange(new[] { v0, v1, v2, v3 });
                    uvs.AddRange(new[] { uv0, uv1, uv2, uv3 });
                    indices.AddRange(new[] { 0, 2, 1, 2, 3, 1 });
                }
            }
            else
            {
                var triangles = sprite.triangles;
                indices.Capacity = triangles.Length;

                for (var i = 0; i < triangles.Length; ++i)
                    indices.Add(triangles[i]);

                uvs.AddRange(GetOriginalSpriteUvs(sprite));
                vertices.Capacity = uvs.Count;

                for (var i = 0; i < uvs.Count; ++i)
                {
                    var v = new Vector3(
                        uvs[i].x * spriteTexture.width - spriteRect.position.x - spriteRect.width * 0.5f,
                        uvs[i].y * spriteTexture.height - spriteRect.position.y - spriteRect.height * 0.5f, 0f);
                    vertices.Add(Vector3.Scale(v, scale));
                }
            }

            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.UploadMeshData(false);
        }

        public static void DrawMesh(Mesh mesh, Material material, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            var matrix = new Matrix4x4();
            matrix.SetTRS(position, rotation, scale);
            material.SetPass(0);
            Graphics.DrawMeshNow(mesh, matrix);
        }
    }
}