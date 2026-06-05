// We will enable this once Burst gets a verified final version as this attribute keeps changing.
using System;
using System.Linq;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using Unity.SpriteShape.External.LibTessDotNet;
using UnityEngine.U2D.Common.UTess;
using ModuleHandle = UnityEngine.U2D.Common.UTess.ModuleHandle;
#if ENABLE_SPRITESHAPE_BURST
using Unity.Burst;
#endif

namespace UnityEngine.U2D
{
    internal enum SpriteShapeGeneratorResult
    {
        ErrorDefaultQuadCreated = -5,
        ErrorNativeDataOverflow = -4,
        ErrorSpritesWrongBorder = -3,
        ErrorSpritesTightPacked = -2,
        ErrorVertexLimitReached = -1,
        Success = 0
    }

    // Generator Stats.
    internal struct SpriteShapeGeneratorStats
    {
        public SpriteShapeGeneratorResult status; // Adds any error Status
    }

#if ENABLE_SPRITESHAPE_BURST
    [BurstCompile]
#endif
    internal struct SpriteShapeGenerator : IJob
    {
        public ProfilerMarker generateGeometry;
        public ProfilerMarker generateCollider;

        private struct JobParameters
        {
            public int4
                shapeData; // x : ClosedShape (bool) y : AdaptiveUV (bool) z : SpriteBorders (bool) w : Enable Fill Texture.

            public int4 splineData; // x : StrtechUV. y : splineDetail z : Shadow On/Off w: Collider On/Off
            public float4 curveData; // x : ColliderPivot y : BorderPivot z : AngleThreshold w : ShadowPivot.
            public float4 fillData; // x : fillScale  y : fillScale.x W z : fillScale.y H w: 0.
        }

        private struct JobSpriteInfo
        {
            public float4 texRect; // TextureRect.
            public float4 texData; // x : GPUWidth y : GPUHeight z : TexelWidth w : TexelHeight
            public float4 uvInfo; // x : x, y : y, z : width, w : height
            public float4 metaInfo; // x : PPU, y : Pivot Y z : Original Rect Width w : Original Rect Height.
            public float4 border; // Sprite Border.
        }

        private struct JobAngleRange
        {
            public float4 spriteAngles; // x, y | First Angle & z,w | Second Angle.
            public int4 spriteData; // Additional Data. x : sorting Order. y : variant Count. z : render Order Max.
        }

        private struct JobControlPoint
        {
            public int4 cpData; // x : Sprite Index y : Corner Type z : Mode w : Internal Sprite Index.

            public int4
                exData; // x : Corner Type y: Corner Sprite z : Corner 0(disabled), 1 (stretch), (2, 3)(corner start/end)

            public float2 cpInfo; // x : Height y : Render Order.
            public float2 position;
            public float2 tangentLt;
            public float2 tangentRt;
        }

        private struct JobContourPoint
        {
            public float2 position; // x, y Position.
            public float2 ptData; // x : height. y :source cp.
        }

        private struct JobIntersectPoint
        {
            public float2 top;
            public float2 bottom;
        }

        // Tessellation Structures.
        private struct JobSegmentInfo
        {
            public int4 sgInfo; // x : Begin y : End. z : Sprite w : First Sprite for that Angle Range.
            public float4 spriteInfo; // x : width y : height z : Render Order. w : 0 (no) 1 (left stretchy) 2(right)
        }

        private struct JobCornerInfo
        {
            public float2 bottom;
            public float2 top;
            public float2 left;
            public float2 right;
            public int2 cornerData;
        }

        private struct JobShapeVertex
        {
            public float2 pos;
            public float2 uv;
            public float4 tan;
            public float2 meta; // x : height y : -
            public int4 sprite; // x : sprite y : is main Point z : is edgeCaps.
        }

        /// <summary>
        ///     Native Arrays : Scope : Initialized before and ReadOnly During Job
        /// </summary>
        [ReadOnly] private JobParameters m_ShapeParams;

        [ReadOnly] [DeallocateOnJobCompletion] private NativeArray<JobSpriteInfo> m_SpriteInfos;

        [ReadOnly] [DeallocateOnJobCompletion] private NativeArray<JobSpriteInfo> m_CornerSpriteInfos;

        [ReadOnly] [DeallocateOnJobCompletion] private NativeArray<JobAngleRange> m_AngleRanges;

        /// <summary>
        ///     Native Arrays : Scope : Job
        /// </summary>
        [DeallocateOnJobCompletion] private NativeArray<JobSegmentInfo> m_Segments;

        [DeallocateOnJobCompletion] private NativeArray<JobContourPoint> m_ContourPoints;

        [DeallocateOnJobCompletion] private NativeArray<JobCornerInfo> m_Corners;
        private int m_CornerCount;

        [DeallocateOnJobCompletion] private NativeArray<float2> m_TessPoints;
        private int m_TessPointCount;

        [DeallocateOnJobCompletion] private NativeArray<JobControlPoint> m_ControlPoints;

        [DeallocateOnJobCompletion] private NativeArray<float2> m_CornerCoordinates;

        [DeallocateOnJobCompletion] private NativeArray<JobControlPoint> m_GeneratedControlPoints;

        [DeallocateOnJobCompletion] private NativeArray<int2> m_SpriteIndices;

        [DeallocateOnJobCompletion] private NativeArray<JobIntersectPoint> m_Intersectors;

        /// <summary>
        ///     Output Native Arrays : Scope : SpriteShapeRenderer / SpriteShapeController.
        /// </summary>
        private int m_IndexArrayCount;

        public NativeArray<ushort> m_IndexArray;

        public NativeSlice<Vector3> m_PosArray;
        public NativeSlice<Vector2> m_Uv0Array;
        public NativeSlice<Vector4> m_TanArray;

        private int m_GeomArrayCount;
        public NativeArray<SpriteShapeSegment> m_GeomArray;

        private int m_ColliderPointCount;
        public NativeArray<float2> m_ColliderPoints;
        private int m_ShadowPointCount;
        public NativeArray<float2> m_ShadowPoints;
        public NativeArray<Bounds> m_Bounds;
        public NativeArray<SpriteShapeGeneratorStats> m_Stats;

        private int m_IndexDataCount;
        private int m_VertexDataCount;
        private int m_ColliderDataCount;
        private int m_ShadowDataCount;
        private int m_ActiveIndexCount;
        private int m_ActiveVertexCount;

        private float2 m_FirstLT;
        private float2 m_FirstLB;
        private float4x4 m_Transform;

        private int kModeLinear;
        private int kModeContinous;
        private int kModeBroken;
        private int kModeUTess;

        private int kCornerTypeOuterTopLeft;
        private int kCornerTypeOuterTopRight;
        private int kCornerTypeOuterBottomLeft;
        private int kCornerTypeOuterBottomRight;
        private int kCornerTypeInnerTopLeft;
        private int kCornerTypeInnerTopRight;
        private int kCornerTypeInnerBottomLeft;
        private int kCornerTypeInnerBottomRight;
        private int kControlPointCount;
        private int kMaxArrayCount;

        private float kEpsilon;
        private float kEpsilonOrder;
        private float kEpsilonRelaxed;
        private float kExtendSegment;
        private float kRenderQuality;
        private float kOptimizeRender;
        private float kColliderQuality;
        private float kOptimizeCollider;
        private float kShadowQuality;
        private float kLowestQualityTolerance;
        private float kHighestQualityTolerance;

        #region Getters.

        // Return Vertex Data Count
        private int vertexDataCount => m_VertexDataCount;

        // Return final Vertex Array Count
        private int vertexArrayCount { get; set; }

        // Return Index Data Count
        private int indexDataCount => m_IndexDataCount;

        // Return Sprite Count
        private int spriteCount => m_SpriteInfos.Length;

        private int cornerSpriteCount => m_CornerSpriteInfos.Length;

        // Return Angle Range Count
        private int angleRangeCount => m_AngleRanges.Length;

        // Return the Input Control Point Count.
        private int controlPointCount { get; set; }

        // Return the Contour Point Count.
        private int contourPointCount { get; set; }

        // Return Segment Count
        private int segmentCount { get; set; }

        // Needs Collider Generaie.
        private bool hasCollider => m_ShapeParams.splineData.w == 1;

        // Needs Collider Generaie.
        private bool hasShadow => m_ShapeParams.splineData.z == 1;

        // Collider Pivot
        private float colliderPivot => m_ShapeParams.curveData.x;

        // Shadow Pivot
        private float shadowPivot => m_ShapeParams.curveData.w;

        // Border Pivot
        private float borderPivot => m_ShapeParams.curveData.y;

        // Spline Detail
        private int splineDetail => m_ShapeParams.splineData.y;

        // Is this Closed-Loop.
        private bool isCarpet => m_ShapeParams.shapeData.x == 1;

        // Is Adaptive UV
        private bool isAdaptive => m_ShapeParams.shapeData.y == 1;

        // Has Sprite Border.
        private bool hasSpriteBorder => m_ShapeParams.shapeData.z == 1;

        #endregion

        #region Safe Getters.

        private JobSpriteInfo GetSpriteInfo(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= m_SpriteInfos.Length)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetSpriteInfo accessed with invalid Index {index} / {m_SpriteInfos.Length}");
            }
#endif
            return m_SpriteInfos[index];
        }

        private JobSpriteInfo GetCornerSpriteInfo(int index)
        {
            var ai = index - 1;
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (ai >= m_CornerSpriteInfos.Length || index == 0)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetCornerSpriteInfo accessed with invalid Index {index} / {m_CornerSpriteInfos.Length}");
            }
#endif
            return m_CornerSpriteInfos[ai];
        }

        private JobAngleRange GetAngleRange(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= m_AngleRanges.Length)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetAngleRange accessed with invalid Index {index} / {m_AngleRanges.Length}");
            }
#endif
            return m_AngleRanges[index];
        }

        private JobControlPoint GetControlPoint(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= m_ControlPoints.Length)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetControlPoint accessed with invalid Index {index} / {m_ControlPoints.Length}");
            }
#endif
            return m_ControlPoints[index];
        }

        private JobContourPoint GetContourPoint(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= contourPointCount)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetContourPoint accessed with invalid Index {index} / {contourPointCount}");
            }
#endif
            return m_ContourPoints[index];
        }

        private JobSegmentInfo GetSegmentInfo(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= segmentCount)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException($"GetSegmentInfo accessed with invalid Index {index} / {segmentCount}");
            }
#endif
            return m_Segments[index];
        }

        private int GetContourIndex(int index)
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (index >= m_ControlPoints.Length)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException(
                    $"GetContourIndex accessed with invalid Index {index} / {m_ControlPoints.Length}");
            }
#endif
            return index * m_ShapeParams.splineData.y;
        }

        private int GetEndContourIndexOfSegment(JobSegmentInfo isi)
        {
            var contourIndex = GetContourIndex(isi.sgInfo.y) - 1;
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (isi.sgInfo.y >= m_ControlPoints.Length || isi.sgInfo.y == 0)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorNativeDataOverflow);
                throw new ArgumentException("GetEndContourIndexOfSegment accessed with invalid Index");
            }
#endif
            return contourIndex;
        }

        private void SetResult(SpriteShapeGeneratorResult result)
        {
            if (m_Stats.IsCreated)
            {
                var stats = m_Stats[0];
                stats.status = result;
                m_Stats[0] = stats;
            }
        }

        #endregion

        #region Utility

        private static void CopyToNativeArray<T>(NativeArray<T> from, int length, ref NativeArray<T> to)
            where T : struct
        {
            to = new NativeArray<T>(length, Allocator.TempJob);
            for (var i = 0; i < length; ++i)
                to[i] = from[i];
        }

        private static void SafeDispose<T>(NativeArray<T> na) where T : struct
        {
            if (na.Length > 0)
                na.Dispose();
        }

        private static bool IsPointOnLine(float epsilon, float2 a, float2 b, float2 c)
        {
            var cp = (c.y - a.y) * (b.x - a.x) - (c.x - a.x) * (b.y - a.y);
            if (math.abs(cp) > epsilon)
                return false;

            var dp = (c.x - a.x) * (b.x - a.x) + (c.y - a.y) * (b.y - a.y);
            if (dp < 0)
                return false;

            var ba = (b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y);
            if (dp > ba)
                return false;
            return true;
        }

        private static bool IsPointOnLines(float epsilon, float2 p1, float2 p2, float2 p3, float2 p4, float2 r)
        {
            return IsPointOnLine(epsilon, p1, p2, r) && IsPointOnLine(epsilon, p3, p4, r);
        }

        private static bool Colinear(float2 p, float2 q, float2 r)
        {
            return q.x <= math.max(p.x, r.x) && q.x >= math.min(p.x, r.x) && q.y <= math.max(p.y, r.y) &&
                   q.y >= math.min(p.y, r.y);
        }


        private static int Det(float epsilon, float2 p, float2 q, float2 r)
        {
            var val = (q.y - p.y) * (r.x - q.x) - (q.x - p.x) * (r.y - q.y);
            if (val > -epsilon && val < epsilon) return 0;
            return val > 0 ? 1 : 2;
        }

        private static bool LineIntersectionTest(float epsilon, float2 p1, float2 q1, float2 p2, float2 q2)
        {
            var o1 = Det(epsilon, p1, q1, p2);
            var o2 = Det(epsilon, p1, q1, q2);
            var o3 = Det(epsilon, p2, q2, p1);
            var o4 = Det(epsilon, p2, q2, q1);
            if (o1 != o2 && o3 != o4)
                return true;

            // Special Cases
            if (o1 == 0 && Colinear(p1, p2, q1)) return true;
            if (o2 == 0 && Colinear(p1, q2, q1)) return true;
            if (o3 == 0 && Colinear(p2, p1, q2)) return true;
            if (o4 == 0 && Colinear(p2, q1, q2)) return true;
            return false;
        }


        private static bool LineIntersection(float epsilon, float2 p1, float2 p2, float2 p3, float2 p4,
            ref float2 result)
        {
            if (!LineIntersectionTest(epsilon, p1, p2, p3, p4)) return false;

            var bx = p2.x - p1.x;
            var by = p2.y - p1.y;
            var dx = p4.x - p3.x;
            var dy = p4.y - p3.y;
            var bDotDPerp = bx * dy - by * dx;
            if (math.abs(bDotDPerp) < epsilon) return false;
            var cx = p3.x - p1.x;
            var cy = p3.y - p1.y;
            var t = (cx * dy - cy * dx) / bDotDPerp;
            if (t >= -epsilon && t <= 1.0f + epsilon)
            {
                result.x = p1.x + t * bx;
                result.y = p1.y + t * by;
                return true;
            }

            return false;
        }

        private static float AngleBetweenVector(float2 a, float2 b)
        {
            var dot = math.dot(a, b);
            var det = a.x * b.y - b.x * a.y;
            return math.atan2(det, dot) * Mathf.Rad2Deg;
        }

        private static bool GenerateColumnsBi(float2 a, float2 b, float2 whsize, bool flip, ref float2 rt,
            ref float2 rb, float cph, float pivot)
        {
            var v1 = flip ? a - b : b - a;
            if (math.length(v1) < 1e-30f)
                return false;

            var rvxy = new float2(-1f, 1f);
            var v2 = v1.yx * rvxy;
            var whsizey = new float2(whsize.y * cph);
            v2 = math.normalize(v2);

            var v3 = v2 * whsizey;
            rt = a - v3;
            rb = a + v3;

            var pivotSet = (rb - rt) * pivot;
            rt = rt + pivotSet;
            rb = rb + pivotSet;
            return true;
        }

        private static bool GenerateColumnsTri(float2 a, float2 b, float2 c, float2 whsize, bool flip, ref float2 rt,
            ref float2 rb, float cph, float pivot)
        {
            var rvxy = new float2(-1f, 1f);
            var v0 = b - a;
            var v1 = c - b;
            v0 = v0.yx * rvxy;
            v1 = v1.yx * rvxy;

            var v2 = math.normalize(v0) + math.normalize(v1);
            if (math.length(v2) < 1e-30f)
                return false;
            v2 = math.normalize(v2);
            var whsizey = new float2(whsize.y * cph);
            var v3 = v2 * whsizey;

            rt = b - v3;
            rb = b + v3;

            var pivotSet = (rb - rt) * pivot;
            rt = rt + pivotSet;
            rb = rb + pivotSet;
            return true;
        }

        #endregion

        #region Input Preparation.

        private void AppendCornerCoordinates(ref NativeArray<float2> corners, ref int cornerCount, float2 a, float2 b,
            float2 c, float2 d)
        {
            corners[cornerCount++] = a;
            corners[cornerCount++] = b;
            corners[cornerCount++] = c;
            corners[cornerCount++] = d;
        }

        private void PrepareInput(SpriteShapeParameters shapeParams, int maxArrayCount,
            NativeArray<ShapeControlPoint> shapePoints, bool optimizeGeometry, bool updateCollider,
            bool optimizeCollider, float colliderOffset, float colliderDetail, bool updateShadow, float shadowOffset,
            float shadowDetail)
        {
            kModeLinear = 0;
            kModeContinous = 1;
            kModeBroken = 2;

            kCornerTypeOuterTopLeft = 1;
            kCornerTypeOuterTopRight = 2;
            kCornerTypeOuterBottomLeft = 3;
            kCornerTypeOuterBottomRight = 4;
            kCornerTypeInnerTopLeft = 5;
            kCornerTypeInnerTopRight = 6;
            kCornerTypeInnerBottomLeft = 7;
            kCornerTypeInnerBottomRight = 8;

            kMaxArrayCount = maxArrayCount;
            m_IndexDataCount = 0;
            m_VertexDataCount = 0;
            m_ColliderDataCount = 0;
            m_ShadowPointCount = 0;
            m_ActiveIndexCount = 0;
            m_ActiveVertexCount = 0;
            m_ColliderPointCount = 0;
            m_ShadowPointCount = 0;

            kEpsilon = 0.00001f;
            kEpsilonOrder = -0.0001f;
            kEpsilonRelaxed = 0.001f;
            kExtendSegment = 10000.0f;

            kLowestQualityTolerance = 4.0f;
            kHighestQualityTolerance = 16.0f;

            kColliderQuality = math.clamp(colliderDetail, kLowestQualityTolerance, kHighestQualityTolerance);
            kOptimizeCollider = optimizeCollider ? 1 : 0;
            kColliderQuality = (kHighestQualityTolerance - kColliderQuality + 2.0f) * 0.002f;
            colliderOffset = colliderOffset == 0 ? kEpsilonRelaxed : -colliderOffset;

            kShadowQuality = math.clamp(shadowDetail, kLowestQualityTolerance, kHighestQualityTolerance);
            kShadowQuality = (kHighestQualityTolerance - kShadowQuality + 2.0f) * 0.002f;
            shadowOffset = shadowOffset == 0 ? kEpsilonRelaxed : -shadowOffset;

            kOptimizeRender = optimizeGeometry ? 1 : 0;
            kRenderQuality = math.clamp(shapeParams.splineDetail, kLowestQualityTolerance, kHighestQualityTolerance);
            kRenderQuality = (kHighestQualityTolerance - kRenderQuality + 2.0f) * 0.0002f;

            m_ShapeParams.shapeData = new int4(shapeParams.carpet ? 1 : 0, shapeParams.adaptiveUV ? 1 : 0,
                shapeParams.spriteBorders ? 1 : 0, shapeParams.fillTexture != null ? 1 : 0);
            m_ShapeParams.splineData = new int4(shapeParams.stretchUV ? 1 : 0,
                shapeParams.splineDetail > 4 ? (int)shapeParams.splineDetail : 4, updateShadow ? 1 : 0,
                updateCollider ? 1 : 0);
            m_ShapeParams.curveData = new float4(colliderOffset, shapeParams.borderPivot, shapeParams.angleThreshold,
                shadowOffset);
            float fx = 0, fy = 0;
            if (shapeParams.fillTexture != null)
            {
                fx = shapeParams.fillTexture.width * (1.0f / shapeParams.fillScale);
                fy = shapeParams.fillTexture.height * (1.0f / shapeParams.fillScale);
            }

            m_ShapeParams.fillData = new float4(shapeParams.fillScale, fx, fy, 0);
            unsafe
            {
                UnsafeUtility.MemClear(m_GeomArray.GetUnsafePtr(),
                    m_GeomArray.Length * UnsafeUtility.SizeOf<SpriteShapeSegment>());
            }

            m_Transform = new float4x4(shapeParams.transform.m00, shapeParams.transform.m01, shapeParams.transform.m02,
                shapeParams.transform.m03,
                shapeParams.transform.m10, shapeParams.transform.m11, shapeParams.transform.m12,
                shapeParams.transform.m13,
                shapeParams.transform.m20, shapeParams.transform.m21, shapeParams.transform.m22,
                shapeParams.transform.m23,
                shapeParams.transform.m30, shapeParams.transform.m31, shapeParams.transform.m32,
                shapeParams.transform.m33);

            kControlPointCount = shapePoints.Length * (int)shapeParams.splineDetail * 32;
            m_Segments = new NativeArray<JobSegmentInfo>(shapePoints.Length * 2, Allocator.TempJob,
                NativeArrayOptions.UninitializedMemory);
            m_ContourPoints = new NativeArray<JobContourPoint>(kControlPointCount, Allocator.TempJob,
                NativeArrayOptions.UninitializedMemory);
            m_TessPoints = new NativeArray<float2>(shapePoints.Length * (int)shapeParams.splineDetail * 128,
                Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            m_CornerCoordinates =
                new NativeArray<float2>(32, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            m_Intersectors = new NativeArray<JobIntersectPoint>(kControlPointCount, Allocator.TempJob);
            m_GeneratedControlPoints = new NativeArray<JobControlPoint>(kControlPointCount, Allocator.TempJob,
                NativeArrayOptions.UninitializedMemory);
            m_SpriteIndices = new NativeArray<int2>(kControlPointCount, Allocator.TempJob,
                NativeArrayOptions.UninitializedMemory);

            var cornerCount = 0;
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(1f, 1f), new float2(0, 1f),
                new float2(1f, 0), new float2(0, 0));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(1f, 0), new float2(1f, 1f),
                new float2(0, 0), new float2(0, 1f));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(0, 1f), new float2(0, 0),
                new float2(1f, 1f), new float2(1f, 0));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(0, 0), new float2(1f, 0),
                new float2(0, 1f), new float2(1f, 1f));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(0, 0), new float2(0, 1f),
                new float2(1f, 0), new float2(1f, 1f));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(0, 1f), new float2(1f, 1f),
                new float2(0, 0), new float2(1f, 0));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(1f, 0), new float2(0, 0),
                new float2(1f, 1f), new float2(0, 1f));
            AppendCornerCoordinates(ref m_CornerCoordinates, ref cornerCount, new float2(1f, 1f), new float2(1f, 0),
                new float2(0, 1f), new float2(0, 0));
        }

        private void TransferSprites(ref NativeArray<JobSpriteInfo> spriteInfos, Sprite[] sprites, int maxCount)
        {
            for (var i = 0; i < sprites.Length && i < maxCount; ++i)
            {
                var spriteInfo = spriteInfos[i];
                var spr = sprites[i];
                if (spr != null)
                {
                    var tex = spr.texture;
                    spriteInfo.texRect =
                        new float4(spr.textureRect.x, spr.textureRect.y, spr.textureRect.width,
                            spr.textureRect.height) * spr.spriteAtlasTextureScale;
                    spriteInfo.texData = new float4(tex.width, tex.height, tex.texelSize.x, tex.texelSize.y);
                    spriteInfo.border = new float4(spr.border.x, spr.border.y, spr.border.z, spr.border.w);
                    spriteInfo.uvInfo = new float4(spriteInfo.texRect.x / spriteInfo.texData.x,
                        spriteInfo.texRect.y / spriteInfo.texData.y, spriteInfo.texRect.z / spriteInfo.texData.x,
                        spriteInfo.texRect.w / spriteInfo.texData.y);
                    spriteInfo.metaInfo = new float4(spr.pixelsPerUnit, spr.pivot.y / spr.textureRect.height,
                        spr.rect.width, spr.rect.height);

                    if (!math.any(spriteInfo.texRect)) SetResult(SpriteShapeGeneratorResult.ErrorSpritesTightPacked);
                }

                spriteInfos[i] = spriteInfo;
            }
        }

        private void PrepareSprites(Sprite[] edgeSprites, Sprite[] cornerSprites)
        {
            m_SpriteInfos = new NativeArray<JobSpriteInfo>(edgeSprites.Length, Allocator.TempJob);
            TransferSprites(ref m_SpriteInfos, edgeSprites, edgeSprites.Length);

            m_CornerSpriteInfos = new NativeArray<JobSpriteInfo>(kCornerTypeInnerBottomRight, Allocator.TempJob);
            TransferSprites(ref m_CornerSpriteInfos, cornerSprites, cornerSprites.Length);
        }

        private void PrepareAngleRanges(AngleRangeInfo[] angleRanges)
        {
            m_AngleRanges = new NativeArray<JobAngleRange>(angleRanges.Length, Allocator.TempJob);

            for (var i = 0; i < angleRanges.Length; ++i)
            {
                var angleRange = m_AngleRanges[i];
                var ari = angleRanges[i];
                var spr = ari.sprites;
                if (ari.start > ari.end)
                {
                    var sw = ari.start;
                    ari.start = ari.end;
                    ari.end = sw;
                }

                angleRange.spriteAngles = new float4(ari.start + 90f, ari.end + 90f, 0, 0);
                angleRange.spriteData = new int4((int)ari.order, spr.Length, 32, 0);
                m_AngleRanges[i] = angleRange;
            }
        }

        private void PrepareControlPoints(NativeArray<ShapeControlPoint> shapePoints,
            NativeArray<SplinePointMetaData> metaData)
        {
            var zero = new float2(0, 0);
            m_ControlPoints = new NativeArray<JobControlPoint>(kControlPointCount, Allocator.TempJob);

            for (var i = 0; i < shapePoints.Length; ++i)
            {
                var shapePoint = m_ControlPoints[i];
                var sp = shapePoints[i];
                var md = metaData[i];
                shapePoint.position = new float2(sp.position.x, sp.position.y);
                shapePoint.tangentLt = sp.mode == kModeLinear ? zero : new float2(sp.leftTangent.x, sp.leftTangent.y);
                shapePoint.tangentRt = sp.mode == kModeLinear ? zero : new float2(sp.rightTangent.x, sp.rightTangent.y);
                shapePoint.cpInfo = new float2(md.height, 0);
                shapePoint.cpData = new int4((int)md.spriteIndex, md.cornerMode, sp.mode, 0);
                shapePoint.exData = new int4(-1, 0, 0, sp.mode);
                m_ControlPoints[i] = shapePoint;
            }

            controlPointCount = shapePoints.Length;
            m_Corners = new NativeArray<JobCornerInfo>(shapePoints.Length, Allocator.TempJob);
            GenerateControlPoints();
        }

        #endregion

        #region Resolve Angles for Points.

        private bool WithinRange(JobAngleRange angleRange, float inputAngle)
        {
            var range = angleRange.spriteAngles.y - angleRange.spriteAngles.x;
            var angle = Mathf.Repeat(inputAngle - angleRange.spriteAngles.x, 360f);
            return angle >= 0f && angle <= range;
        }

        private bool AngleWithinRange(float t, float a, float b)
        {
            return a != 0 && b != 0 && t >= a && t <= b;
        }

        private static float2 BezierPoint(float2 st, float2 sp, float2 ep, float2 et, float t)
        {
            var xt = new float2(t);
            var nt = new float2(1.0f - t);
            var x3 = new float2(3.0f);
            return sp * nt * nt * nt + st * nt * nt * xt * x3 + et * nt * xt * xt * x3 + ep * xt * xt * xt;
        }

        private static float SlopeAngle(float2 dirNormalized)
        {
            var dvup = new float2(0, 1f);
            var dvrt = new float2(1f, 0);

            var dr = math.dot(dirNormalized, dvrt);
            var du = math.dot(dirNormalized, dvup);
            var cu = math.acos(du);
            var sn = dr >= 0 ? 1.0f : -1.0f;
            var an = cu * Mathf.Rad2Deg * sn;

            // Adjust angles when direction is parallel to Up Axis.
            an = du != 1f ? an : 0;
            an = du != -1f ? an : -180f;
            return an;
        }

        private static float SlopeAngle(float2 start, float2 end)
        {
            var dir = math.normalize(start - end);
            return SlopeAngle(dir);
        }

        private bool ResolveAngle(float angle, int activeIndex, ref float renderOrder, ref int spriteIndex,
            ref int firstSpriteIndex)
        {
            var localRenderOrder = 0;
            var localSpriteIndex = 0;
            for (var i = 0; i < m_AngleRanges.Length; ++i)
            {
                var withinRange = WithinRange(m_AngleRanges[i], angle);
                if (withinRange)
                {
                    var validIndex = activeIndex < m_AngleRanges[i].spriteData.y ? activeIndex : 0;
                    renderOrder = localRenderOrder + validIndex;
                    spriteIndex = localSpriteIndex + validIndex;
                    firstSpriteIndex = localSpriteIndex;
                    return true;
                }

                localRenderOrder += m_AngleRanges[i].spriteData.z;
                localSpriteIndex += m_AngleRanges[i].spriteData.y;
            }

            return false;
        }

        private int GetSpriteIndex(int index, int previousIndex, ref int resolved)
        {
            int next = (index + 1) % controlPointCount, spriteIndex = -1, firstSpriteIndex = -1;
            float order = 0;
            var cp = GetControlPoint(index);
            var angle = SlopeAngle(GetControlPoint(next).position, cp.position);
            var resolve = ResolveAngle(angle, cp.cpData.x, ref order, ref spriteIndex, ref firstSpriteIndex);
            resolved = resolve ? 1 : 0;
            return resolve ? spriteIndex : previousIndex;
        }

        #endregion

        #region Segments.

        private void GenerateSegments()
        {
            int activeSpriteIndex = 0, activeSegmentIndex = 0, firstSpriteIndex = -1;
            var activeSegment = m_Segments[0];
            activeSegment.sgInfo = int4.zero;
            activeSegment.spriteInfo = int4.zero;
            float angle = 0;

            // Generate Segments.
            for (var i = 0; i < controlPointCount; ++i)
            {
                var next = (i + 1) % controlPointCount;

                // Check for Last Point and see if we need loop-back.
                var skipSegmenting = false;
                if (next == 0)
                {
                    if (!isCarpet)
                        continue;
                    next = 1;
                    skipSegmenting = true;
                }

                var iscp = GetControlPoint(i);
                var iscpNext = GetControlPoint(next);

                // If this segment is corner, continue.
                if (iscp.exData.x > 0 && iscp.exData.x == iscpNext.exData.x && iscp.exData.z == 2)
                    continue;

                // Resolve Angle and Order.
                var pointData = iscp.cpData;
                var pointInfo = iscp.cpInfo;

                // Get Min Max Segment.
                var mn = i < next ? i : next;
                var mx = i > next ? i : next;
                bool continueStrip = iscp.cpData.z == kModeContinous, edgeUpdated = false;

                if (!continueStrip || 0 == activeSegmentIndex)
                    angle = SlopeAngle(iscpNext.position, iscp.position);
                var resolved = ResolveAngle(angle, pointData.x, ref pointInfo.y, ref pointData.w, ref firstSpriteIndex);
                if (!resolved && !skipSegmenting)
                {
                    // If we do not resolve SpriteIndex (AngleRange) just continue existing segment.
                    pointData.w = activeSpriteIndex;
                    iscp.cpData = pointData;
                    m_ControlPoints[i] = iscp;

                    // Insert Dummy Segment.
                    activeSegment = m_Segments[activeSegmentIndex];
                    activeSegment.sgInfo.x = mn;
                    activeSegment.sgInfo.y = mx;
                    activeSegment.sgInfo.z = -1;
                    m_Segments[activeSegmentIndex] = activeSegment;
                    activeSegmentIndex++;
                    continue;
                }

                // Update current Point.
                activeSpriteIndex = pointData.w;
                iscp.cpData = pointData;
                iscp.cpInfo = pointInfo;
                m_ControlPoints[i] = iscp;
                if (skipSegmenting)
                    continue;

                // Check for Segments. Also check if the Segment Start has been resolved. Otherwise simply start with the next one.
                if (activeSegmentIndex != 0)
                    continueStrip = continueStrip && m_SpriteIndices[activeSegment.sgInfo.x].y != 0 &&
                                    activeSpriteIndex == activeSegment.sgInfo.z;

                if (continueStrip && i != controlPointCount - 1)
                    for (var s = 0; s < activeSegmentIndex; ++s)
                    {
                        activeSegment = m_Segments[s];
                        if (activeSegment.sgInfo.x - mn == 1)
                        {
                            edgeUpdated = true;
                            activeSegment.sgInfo.x = mn;
                            m_Segments[s] = activeSegment;
                            break;
                        }

                        if (mx - activeSegment.sgInfo.y == 1)
                        {
                            edgeUpdated = true;
                            activeSegment.sgInfo.y = mx;
                            m_Segments[s] = activeSegment;
                            break;
                        }
                    }

                if (!edgeUpdated)
                {
                    activeSegment = m_Segments[activeSegmentIndex];
                    var sprLt = GetSpriteInfo(iscp.cpData.w);
                    activeSegment.sgInfo.x = mn;
                    activeSegment.sgInfo.y = mx;
                    activeSegment.sgInfo.z = activeSpriteIndex;
                    activeSegment.sgInfo.w = firstSpriteIndex;
                    activeSegment.spriteInfo.x = sprLt.texRect.z;
                    activeSegment.spriteInfo.y = sprLt.texRect.w;
                    activeSegment.spriteInfo.z = pointInfo.y;
                    m_Segments[activeSegmentIndex] = activeSegment;
                    activeSegmentIndex++;
                }
            }

            segmentCount = activeSegmentIndex;
        }

        private void UpdateSegments()
        {
            // Determine Distance of Segment.
            for (var i = 0; i < segmentCount; ++i)
            {
                // Calculate Segment Distances.
                var isi = GetSegmentInfo(i);
                if (isi.spriteInfo.z >= 0)
                {
                    isi.spriteInfo.w = SegmentDistance(isi);
                    m_Segments[i] = isi;
                }
            }
        }

        private bool GetSegmentBoundaryColumn(JobSegmentInfo segment, JobSpriteInfo sprInfo, float2 whsize,
            float2 startPos, float2 endPos, bool end, ref float2 top, ref float2 bottom)
        {
            var res = false;
            var pivot = 0.5f - sprInfo.metaInfo.y;
            if (!end)
            {
                var icp = GetControlPoint(segment.sgInfo.x);
                if (math.any(icp.tangentRt))
                    endPos = icp.tangentRt + startPos;
                res = GenerateColumnsBi(startPos, endPos, whsize, end, ref top, ref bottom, icp.cpInfo.x * 0.5f, pivot);
            }
            else
            {
                var jcp = GetControlPoint(segment.sgInfo.y);
                if (math.any(jcp.tangentLt))
                    endPos = jcp.tangentLt + startPos;
                res = GenerateColumnsBi(startPos, endPos, whsize, end, ref top, ref bottom, jcp.cpInfo.x * 0.5f, pivot);
            }

            return res;
        }

        private void GenerateControlPoints()
        {
            // Globals.
            int activePoint = 0, activeIndex = 0;
            int startPoint = 0, endPoint = controlPointCount, lastPoint = controlPointCount - 1;
            var sprData = new int2(0, 0);

            // Calc and calculate Indices.
            for (var i = 0; i < controlPointCount; ++i)
            {
                var resolved = 0;
                var spriteIndex = GetSpriteIndex(i, activeIndex, ref resolved);
                sprData.x = activeIndex = spriteIndex;
                sprData.y = resolved;
                m_SpriteIndices[i] = sprData;
            }

            // Open-Ended. We simply dont allow Continous mode in End-points.
            if (!isCarpet)
            {
                var cp = GetControlPoint(0);
                cp.cpData.z = cp.cpData.z == kModeContinous ? kModeBroken : cp.cpData.z;
                m_GeneratedControlPoints[activePoint++] = cp;
                // If its not carpet, we already pre-insert start and endpoint.
                startPoint = 1;
                endPoint = controlPointCount - 1;
            }

            // Generate Intermediates.
            for (var i = startPoint; i < endPoint; ++i)
            {
                // Check if the Neighbor Points are all in Linear Mode.
                var cornerCriteriaMet = false;
                var vc = InsertCorner(i, ref m_SpriteIndices, ref m_GeneratedControlPoints, ref activePoint,
                    ref cornerCriteriaMet);
                if (vc)
                    continue;
                // NO Corners.
                var cp = GetControlPoint(i);
                cp.exData.z =
                    cornerCriteriaMet && cp.cpData.y == 2
                        ? 1
                        : 0; // Set this to stretched of Corner criteria met but no corner sprites but stretched corner.
                m_GeneratedControlPoints[activePoint++] = cp;
            }

            // Open-Ended.
            if (!isCarpet)
            {
                // Fixup for End-Points and Point-Mode.
                var sp = m_GeneratedControlPoints[0];
                sp.exData.z = 1;
                m_GeneratedControlPoints[0] = sp;

                var cp = GetControlPoint(endPoint);
                cp.cpData.z = cp.cpData.z == kModeContinous ? kModeBroken : cp.cpData.z;
                cp.exData.z = 1;
                m_GeneratedControlPoints[activePoint++] = cp;
            }
            // If Closed Shape
            else
            {
                var cp = m_GeneratedControlPoints[0];
                m_GeneratedControlPoints[activePoint++] = cp;
            }

            // Copy from these intermediate Points to main Control Points.
            for (var i = 0; i < activePoint; ++i)
                m_ControlPoints[i] = m_GeneratedControlPoints[i];
            controlPointCount = activePoint;

            // Calc and calculate Indices.
            for (var i = 0; i < controlPointCount; ++i)
            {
                var resolved = 0;
                var spriteIndex = GetSpriteIndex(i, activeIndex, ref resolved);
                sprData.x = activeIndex = spriteIndex;
                sprData.y = resolved;
                m_SpriteIndices[i] = sprData;
            }
        }

        private float SegmentDistance(JobSegmentInfo isi)
        {
            float distance = 0;
            var stIx = GetContourIndex(isi.sgInfo.x);
            var enIx = GetEndContourIndexOfSegment(isi);

            for (var i = stIx; i < enIx; ++i)
            {
                var j = i + 1;
                var lt = GetContourPoint(i);
                var rt = GetContourPoint(j);
                distance = distance + math.distance(lt.position, rt.position);
            }

            return distance;
        }

        private void GenerateContour()
        {
            var controlPointContour = controlPointCount - 1;
            // Expand the Bezier.
            var ap = 0;
            var fmax = (float)(splineDetail - 1);
            for (var i = 0; i < controlPointContour; ++i)
            {
                var j = i + 1;
                var cp = GetControlPoint(i);
                var pp = GetControlPoint(j);
                var smoothInterp = cp.exData.w == kModeContinous || pp.exData.w == kModeContinous;

                var p0 = cp.position;
                var p1 = pp.position;
                var sp = p0;
                var rt = p0 + cp.tangentRt;
                var lt = p1 + pp.tangentLt;
                var cap = ap;
                float spd = 0, cpd = 0;

                for (var n = 0; n < splineDetail; ++n)
                {
                    var xp = m_ContourPoints[ap];
                    var t = n / fmax;
                    var bp = BezierPoint(rt, p0, p1, lt, t);
                    xp.position = bp;
                    spd += math.distance(bp, sp);
                    m_ContourPoints[ap++] = xp;
                    sp = bp;
                }

                sp = p0;

                for (var n = 0; n < splineDetail; ++n)
                {
                    var xp = m_ContourPoints[cap];
                    cpd += math.distance(xp.position, sp);
                    xp.ptData.x = smoothInterp
                        ? InterpolateSmooth(cp.cpInfo.x, pp.cpInfo.x, cpd / spd)
                        : InterpolateLinear(cp.cpInfo.x, pp.cpInfo.x, cpd / spd);
                    m_ContourPoints[cap++] = xp;
                    sp = xp.position;
                }
            }

            // End
            contourPointCount = ap;
            var tessPoints = 0;

            // Create Tessallator if required.
            for (var i = 0; i < contourPointCount; ++i)
            {
                if ((i + 1) % splineDetail == 0)
                    continue;
                var h = i == 0 ? contourPointCount - 1 : i - 1;
                var j = (i + 1) % contourPointCount;
                h = i % splineDetail == 0 ? h - 1 : h;

                var pp = GetContourPoint(h);
                var cp = GetContourPoint(i);
                var np = GetContourPoint(j);

                var cpd = cp.position - pp.position;
                var npd = np.position - cp.position;
                if (math.length(cpd) < kEpsilon || math.length(npd) < kEpsilon)
                    continue;

                var vl = math.normalize(cpd);
                var vr = math.normalize(npd);

                vl = new float2(-vl.y, vl.x);
                vr = new float2(-vr.y, vr.x);

                var va = math.normalize(vl) + math.normalize(vr);
                var vn = math.normalize(va);

                if (math.any(va) && math.any(vn))
                    m_TessPoints[tessPoints++] = cp.position + vn * borderPivot;
            }

            m_TessPointCount = tessPoints;
        }

        // Prepare Contour.
        private bool PrepareContour()
        {
            // Generate Contour
            GenerateContour();

            // Fill Geom. Generate in Native code until we have a reasonably fast enough Tessellation in NativeArray based Jobs.
            var geom = m_GeomArray[0];
            geom.vertexCount = 0;
            geom.geomIndex = 0;
            geom.indexCount = 0;
            geom.spriteIndex = -1;
            m_GeomArray[0] = geom;

            // Fill Geometry. Check if Fill Texture and Fill Scale is Valid.
            if (math.all(m_ShapeParams.shapeData.xw) && m_TessPointCount > 0)
            {
                if (kOptimizeRender > 0)
                    OptimizePoints(kRenderQuality, true, ref m_TessPoints, ref m_TessPointCount);
                return true;
            }

            return false;
        }

        [BurstCompile]
        // Tess
        private static unsafe void UTessellator(ref SpriteShapeSegment geom, int maxCount, float2* tessPoints,
            int tessPointCount, ushort* indices, ref int iCount, byte* vertices, int stride, ref int vCount,
            Allocator label)
        {
            var edges = new NativeArray<int2>(tessPointCount - 1, label);
            var points = new NativeArray<float2>(tessPointCount - 1, label);
            var kPrecisionFudge = 1.0f;
            for (var i = 0; i < points.Length; ++i)
                points[i] = tessPoints[i] * kPrecisionFudge;

            for (var i = 0; i < tessPointCount - 2; ++i)
            {
                var te = edges[i];
                te.x = i;
                te.y = i + 1;
                edges[i] = te;
            }

            var tee = edges[tessPointCount - 2];
            tee.x = tessPointCount - 2;
            tee.y = 0;
            edges[tessPointCount - 2] = tee;

            var ov = new NativeArray<float2>(tessPointCount * 4, label);
            var oi = new NativeArray<int>(tessPointCount * 4, label);
            var oe = new NativeArray<int2>(tessPointCount * 4, label);
            ModuleHandle.Tessellate(label, in points, in edges, ref ov, out var ovc, ref oi, out var oic, ref oe,
                out var oec, false);
            ovc = ovc < maxCount ? ovc : maxCount;
            oic = oic < maxCount ? oic : maxCount;

            if (oic > 0)
            {
                for (vCount = 0; vCount < ovc; ++vCount)
                {
                    var pos = (Vector3*)vertices;
                    *pos = new Vector3(ov[vCount].x, ov[vCount].y, 0) / kPrecisionFudge;
                    vertices = vertices + stride;
                }

                for (iCount = 0; iCount < oic; ++iCount)
                    indices[iCount] = (ushort)oi[iCount];
            }

            ov.Dispose();
            oi.Dispose();
            oe.Dispose();
            edges.Dispose();
            points.Dispose();
        }

        // Burstable UTess2D Version.
        private bool TessellateContour(Allocator label)
        {
            // Generate Contour
            var innerShape = PrepareContour();
            var geom = m_GeomArray[0];

            if (innerShape)
            {
                unsafe
                {
                    UTessellator(ref geom, kMaxArrayCount, (float2*)m_TessPoints.GetUnsafePtr(), m_TessPointCount,
                        (ushort*)m_IndexArray.GetUnsafePtr(), ref m_IndexDataCount, (byte*)m_PosArray.GetUnsafePtr(),
                        m_PosArray.Stride, ref m_VertexDataCount, label);
                }

                if (m_IndexDataCount == 0 || m_VertexDataCount == 0)
                {
                    m_IndexDataCount = m_ActiveVertexCount = 0;
                    SetResult(SpriteShapeGeneratorResult.ErrorDefaultQuadCreated);
                }
                else
                {
                    geom.indexCount = m_ActiveIndexCount = m_IndexDataCount;
                    geom.vertexCount = m_ActiveVertexCount = m_VertexDataCount;
                    if (m_TanArray.Length > 1)
                        for (var i = 0; i < m_ActiveVertexCount; ++i)
                            m_TanArray[i] = new Vector4(1.0f, 0, 0, -1.0f);
                }

                m_GeomArray[0] = geom;
            }

            return innerShape;
        }

        private void TessellateContourMainThread()
        {
            // Generate Contour
            var innerShape = PrepareContour();
            var geom = m_GeomArray[0];

            // Fallback only when there is InnerShape and Utess faced knots/overlaps.
            if (innerShape && 0 == m_ActiveVertexCount)
            {
                // UTess failed, trying fallback.
                SetResult(SpriteShapeGeneratorResult.Success);
                var inputs = new ContourVertex[m_TessPointCount];
                for (var i = 0; i < m_TessPointCount; ++i)
                    inputs[i] = new ContourVertex
                        { Position = new Vec3 { X = m_TessPoints[i].x, Y = m_TessPoints[i].y } };

                var tess = new Tess();
                tess.AddContour(inputs, ContourOrientation.Original);
                tess.Tessellate(WindingRule.NonZero, ElementType.Polygons, 3);

                var indices = tess.Elements.Select(i => (ushort)i).ToArray();
                var vertices = tess.Vertices.Select(v => new Vector2(v.Position.X, v.Position.Y)).ToArray();
                m_IndexDataCount = indices.Length;
                m_VertexDataCount = vertices.Length;

                if (vertices.Length > 0)
                {
                    for (m_ActiveIndexCount = 0; m_ActiveIndexCount < m_IndexDataCount; ++m_ActiveIndexCount)
                        m_IndexArray[m_ActiveIndexCount] = indices[m_ActiveIndexCount];
                    for (m_ActiveVertexCount = 0; m_ActiveVertexCount < m_VertexDataCount; ++m_ActiveVertexCount)
                        m_PosArray[m_ActiveVertexCount] = new Vector3(vertices[m_ActiveVertexCount].x,
                            vertices[m_ActiveVertexCount].y, 0);

                    geom.indexCount = m_ActiveIndexCount;
                    geom.vertexCount = m_ActiveVertexCount;
                }

                if (m_TanArray.Length > 1)
                    for (var i = 0; i < m_ActiveVertexCount; ++i)
                        m_TanArray[i] = new Vector4(1.0f, 0, 0, -1.0f);
                m_GeomArray[0] = geom;
            }
        }

        private void CalculateBoundingBox()
        {
            if (vertexArrayCount == 0 && contourPointCount == 0)
                return;

            var bounds = new Bounds();
            var min = vertexArrayCount != 0
                ? new float2(m_PosArray[0].x, m_PosArray[0].y)
                : new float2(m_ContourPoints[0].position.x, m_ContourPoints[0].position.y);
            var max = min;

            {
                for (var i = 0; i < vertexArrayCount; ++i)
                {
                    float3 pos = m_PosArray[i];
                    min = math.min(min, pos.xy);
                    max = math.max(max, pos.xy);
                }
            }
            {
                for (var i = 0; i < contourPointCount; ++i)
                {
                    var pos = new float2(m_ContourPoints[i].position.x, m_ContourPoints[i].position.y);
                    min = math.min(min, pos);
                    max = math.max(max, pos);
                }
            }

            bounds.SetMinMax(new Vector3(min.x, min.y, 0), new Vector3(max.x, max.y, 0));
            m_Bounds[0] = bounds;
        }

        private void CalculateTexCoords()
        {
            var geom = m_GeomArray[0];
            if (m_ShapeParams.splineData.x > 0)
            {
                float3 ext = m_Bounds[0].extents * 2;
                float3 min = m_Bounds[0].center - m_Bounds[0].extents;
                for (var i = 0; i < geom.vertexCount; ++i)
                {
                    var pos = m_PosArray[i];
                    var uv0 = m_Uv0Array[i];
                    var uv = (new float3(pos.x, pos.y, pos.z) - min) / ext * m_ShapeParams.fillData.x;
                    uv0.x = uv.x;
                    uv0.y = uv.y;
                    m_Uv0Array[i] = uv0;
                }
            }
            else
            {
                for (var i = 0; i < geom.vertexCount; ++i)
                {
                    var pos = m_PosArray[i];
                    var uv0 = m_Uv0Array[i];
                    var uv = math.transform(m_Transform, new float3(pos.x, pos.y, pos.z));
                    uv0.x = uv.x / m_ShapeParams.fillData.y;
                    uv0.y = uv.y / m_ShapeParams.fillData.z;
                    m_Uv0Array[i] = uv0;
                }
            }
        }

        private void CopyVertexData(ref NativeSlice<Vector3> outPos, ref NativeSlice<Vector2> outUV0,
            ref NativeSlice<Vector4> outTan, int outIndex, ref Array<JobShapeVertex> inVertices, int inIndex,
            float sOrder)
        {
            var iscp = outPos[outIndex];
            var iscu = outUV0[outIndex];

            var v0 = new float3(inVertices[inIndex].pos.x, inVertices[inIndex].pos.y, sOrder);
            var v1 = new float3(inVertices[inIndex + 1].pos.x, inVertices[inIndex + 1].pos.y, sOrder);
            var v2 = new float3(inVertices[inIndex + 2].pos.x, inVertices[inIndex + 2].pos.y, sOrder);
            var v3 = new float3(inVertices[inIndex + 3].pos.x, inVertices[inIndex + 3].pos.y, sOrder);

            outPos[outIndex] = v0;
            outUV0[outIndex] = inVertices[inIndex].uv;
            outPos[outIndex + 1] = v1;
            outUV0[outIndex + 1] = inVertices[inIndex + 1].uv;
            outPos[outIndex + 2] = v2;
            outUV0[outIndex + 2] = inVertices[inIndex + 2].uv;
            outPos[outIndex + 3] = v3;
            outUV0[outIndex + 3] = inVertices[inIndex + 3].uv;

            if (outTan.Length > 1)
            {
                outTan[outIndex] = inVertices[inIndex].tan;
                outTan[outIndex + 1] = inVertices[inIndex + 1].tan;
                outTan[outIndex + 2] = inVertices[inIndex + 2].tan;
                outTan[outIndex + 3] = inVertices[inIndex + 3].tan;
            }
        }

        private int CopySegmentRenderData(JobSpriteInfo ispr, ref NativeSlice<Vector3> outPos,
            ref NativeSlice<Vector2> outUV0, ref NativeSlice<Vector4> outTan, ref int outCount,
            ref NativeArray<ushort> indexData, ref int indexCount, ref Array<JobShapeVertex> inVertices, int inCount,
            float sOrder)
        {
            if (inCount < 4)
                return -1;

            var localVertex = 0;
            var finalCount = indexCount + inCount + inCount / 2;

            if (finalCount >= indexData.Length)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorVertexLimitReached);
                return -1;
            }

            for (var i = 0; i < inCount; i = i + 4, outCount = outCount + 4, localVertex = localVertex + 4)
            {
                CopyVertexData(ref outPos, ref outUV0, ref outTan, outCount, ref inVertices, i, sOrder);
                indexData[indexCount++] = (ushort)localVertex;
                indexData[indexCount++] = (ushort)(3 + localVertex);
                indexData[indexCount++] = (ushort)(1 + localVertex);
                indexData[indexCount++] = (ushort)localVertex;
                indexData[indexCount++] = (ushort)(2 + localVertex);
                indexData[indexCount++] = (ushort)(3 + localVertex);
            }

            return outCount;
        }

        private void GetLineSegments(JobSpriteInfo sprInfo, JobSegmentInfo segment, float2 whsize, ref float2 vlt,
            ref float2 vlb, ref float2 vrt, ref float2 vrb)
        {
            var scp = GetControlPoint(segment.sgInfo.x);
            var ecp = GetControlPoint(segment.sgInfo.y);

            GetSegmentBoundaryColumn(segment, sprInfo, whsize, scp.position, ecp.position, false, ref vlt, ref vlb);
            GetSegmentBoundaryColumn(segment, sprInfo, whsize, ecp.position, scp.position, true, ref vrt, ref vrb);
        }

        private void TessellateSegment(int segmentIndex, JobSpriteInfo sprInfo, JobSegmentInfo segment, float2 whsize,
            float4 border,
            float pxlWidth, ref Array<JobShapeVertex> vertices, int vertexCount, bool useClosure, bool validHead,
            bool validTail,
            bool firstSegment, bool finalSegment, ref Array<JobShapeVertex> outputVertices, ref int outputCount)
        {
            var outputVertexCount = 0;
            var zero = float2.zero;
            float2 lt = zero, lb = zero, rt = zero, rb = zero;
            var stretcher = new float4(1.0f, 1.0f, 0, 0);
            var column0 = new JobShapeVertex();
            var column1 = new JobShapeVertex();
            var column2 = new JobShapeVertex();
            var column3 = new JobShapeVertex();

            var cms = vertexCount - 1;
            var lcm = cms - 1;
            var expectedCount = outputCount + cms * 4;
            var sprite = vertices[0].sprite;

            if (expectedCount >= outputVertices.MaxSize)
            {
                SetResult(SpriteShapeGeneratorResult.ErrorVertexLimitReached);
                Debug.Log("Mesh data has reached Limits. Please try dividing shape into smaller blocks.");
                return;
            }

            float uvDist = 0;
            var uvStart = border.x;
            var uvEnd = whsize.x - border.z;
            var uvTotal = whsize.x;
            var uvInter = uvEnd - uvStart;
            var uvNow = uvStart / uvTotal;
            var dt = uvInter / pxlWidth;
            var pivot = 0.5f - sprInfo.metaInfo.y;

            //// //// //// //// Stretch
            var stretchCorners = false;
            var stretchSegment = math.abs(segment.sgInfo.x - segment.sgInfo.y) == 1;
            if (stretchSegment && segmentCount > 1)
                stretchCorners = FetchStretcher(segmentIndex, sprInfo, segment, whsize, validHead, validTail,
                    ref stretcher);
            //// //// //// //// Stretch

            // Generate Render Inputs.
            for (var i = 0; i < cms; ++i)
            {
                var lc = cms > 1 && i == lcm;
                var im = i != 0 && !lc;
                var cs = vertices[i];
                var ns = vertices[i + 1];

                var es = lc ? cs.pos : vertices[i + 2].pos;
                lt = column1.pos;
                lb = column3.pos;

                if (im)
                {
                    // Left from Previous.
                    GenerateColumnsTri(cs.pos, ns.pos, es, whsize, lc, ref rt, ref rb, ns.meta.x * 0.5f, pivot);
                }
                else
                {
                    if (!lc) GetSegmentBoundaryColumn(segment, sprInfo, whsize, cs.pos, ns.pos, false, ref lt, ref lb);

                    if (lc && useClosure)
                    {
                        rb = m_FirstLB;
                        rt = m_FirstLT;
                    }
                    else
                    {
                        GetSegmentBoundaryColumn(segment, sprInfo, whsize, ns.pos, es, lc, ref rt, ref rb);
                    }
                }

                if (i == 0 && segment.sgInfo.x == 0)
                {
                    m_FirstLB = lb;
                    m_FirstLT = lt;
                }

                if (!((math.any(lt) || math.any(lb)) && (math.any(rt) || math.any(rb))))
                    continue;

                // default tan (1, 0, 0, -1) which is along uv. same here.
                var nlt = math.normalize(rt - lt);
                var tan = new float4(nlt.x, nlt.y, 0, -1.0f);
                column0.pos = lt;
                column0.meta = cs.meta;
                column0.sprite = sprite;
                column0.tan = tan;
                column1.pos = rt;
                column1.meta = ns.meta;
                column1.sprite = sprite;
                column1.tan = tan;
                column2.pos = lb;
                column2.meta = cs.meta;
                column2.sprite = sprite;
                column2.tan = tan;
                column3.pos = rb;
                column3.meta = ns.meta;
                column3.sprite = sprite;
                column3.tan = tan;

                // Calculate UV.
                if (validHead && i == 0)
                {
                    column0.uv.x = column0.uv.y = column1.uv.y = column2.uv.x = 0;
                    column1.uv.x = column3.uv.x = border.x / whsize.x;
                    column2.uv.y = column3.uv.y = 1.0f;
                    column0.sprite.z = column2.sprite.z = firstSegment ? 0 : 1;
                }
                else if (validTail && i == lcm)
                {
                    column0.uv.y = column1.uv.y = 0;
                    column0.uv.x = column2.uv.x = (whsize.x - border.z) / whsize.x;
                    column1.uv.x = column2.uv.y = column3.uv.x = column3.uv.y = 1.0f;
                    column1.sprite.z = column3.sprite.z = finalSegment ? 0 : 1;
                }
                else
                {
                    if (uvInter - uvDist < kEpsilonRelaxed)
                    {
                        uvNow = uvStart / uvTotal;
                        uvDist = 0;
                    }

                    uvDist = uvDist + math.distance(ns.pos, cs.pos) * dt;
                    var uvNext = (uvDist + uvStart) / uvTotal;

                    if (uvDist - uvInter > kEpsilonRelaxed)
                    {
                        uvNext = uvEnd / uvTotal;
                        uvDist = uvEnd;
                    }

                    column0.uv.y = column1.uv.y = 0;
                    column0.uv.x = column2.uv.x = uvNow;
                    column1.uv.x = column3.uv.x = uvNext;
                    column2.uv.y = column3.uv.y = 1.0f;
                    uvNow = uvNext;
                }

                {
                    // Fix UV and Copy.
                    column0.uv.x = column0.uv.x * sprInfo.uvInfo.z + sprInfo.uvInfo.x;
                    column0.uv.y = column0.uv.y * sprInfo.uvInfo.w + sprInfo.uvInfo.y;
                    outputVertices[outputVertexCount++] = column0;

                    column1.uv.x = column1.uv.x * sprInfo.uvInfo.z + sprInfo.uvInfo.x;
                    column1.uv.y = column1.uv.y * sprInfo.uvInfo.w + sprInfo.uvInfo.y;
                    outputVertices[outputVertexCount++] = column1;

                    column2.uv.x = column2.uv.x * sprInfo.uvInfo.z + sprInfo.uvInfo.x;
                    column2.uv.y = column2.uv.y * sprInfo.uvInfo.w + sprInfo.uvInfo.y;
                    outputVertices[outputVertexCount++] = column2;

                    column3.uv.x = column3.uv.x * sprInfo.uvInfo.z + sprInfo.uvInfo.x;
                    column3.uv.y = column3.uv.y * sprInfo.uvInfo.w + sprInfo.uvInfo.y;
                    outputVertices[outputVertexCount++] = column3;
                }
            }

            //// //// //// //// Stretch
            if (stretchCorners)
                StretchCorners(segment, ref outputVertices, outputVertexCount, validHead, validTail, stretcher);
            //// //// //// //// Stretch

            outputCount = outputVertexCount;
        }

        private bool SkipSegment(JobSegmentInfo isi)
        {
            // Start the Generation.
            var skip = isi.sgInfo.z < 0;
            if (!skip)
            {
                var ispr = GetSpriteInfo(isi.sgInfo.z);
                skip = !math.any(ispr.uvInfo);
            }

            if (skip)
            {
                var cis = GetContourIndex(isi.sgInfo.x);
                var cie = GetEndContourIndexOfSegment(isi);
                while (cis < cie)
                {
                    var icp = GetContourPoint(cis);
                    m_ColliderPoints[m_ColliderDataCount++] = icp.position;
                    m_ShadowPoints[m_ShadowDataCount++] = icp.position;
                    cis++;
                }
            }

            return skip;
        }

        private float InterpolateLinear(float a, float b, float t)
        {
            return math.lerp(a, b, t);
        }

        private float InterpolateSmooth(float a, float b, float t)
        {
            var mu2 = (1.0f - math.cos(t * math.PI)) / 2.0f;
            return a * (1 - mu2) + b * mu2;
        }

        private bool AddVertex(ref Array<JobShapeVertex> array, ref int indexCount, JobShapeVertex vertex)
        {
            if (indexCount + 1 < array.MaxSize)
            {
                array[indexCount] = vertex;
                indexCount++;
                return true;
            }

            return false;
        }

        private void TessellateSegments()
        {
            var iscp = GetControlPoint(0);
            var disableHead = iscp.cpData.z == kModeContinous && isCarpet;
            var zero = new float2(0, 0);
            var ec = zero;

            var minArrayCount = kControlPointCount > kMaxArrayCount ? kMaxArrayCount / 2 : kControlPointCount;
            var segVertexData = new Array<JobShapeVertex>(minArrayCount, kMaxArrayCount, Allocator.Temp,
                NativeArrayOptions.UninitializedMemory);
            var segOutputData = new Array<JobShapeVertex>(minArrayCount, kMaxArrayCount, Allocator.Temp,
                NativeArrayOptions.UninitializedMemory);

            for (var i = 0; i < segmentCount; ++i)
            {
                // Tessellate the Segment.
                var isi = GetSegmentInfo(i);
                var skip = SkipSegment(isi);
                if (skip)
                    continue;

                // Internal Data : x, y : pos z : height w : renderIndex
                var isv = new JobShapeVertex();
                var ispr = GetSpriteInfo(isi.sgInfo.z);

                var vertexLimit = true;
                var vertexCount = 0;
                var sprIx = isi.sgInfo.z;
                var rpunits = 1.0f / ispr.metaInfo.x;
                var whsize = new float2(ispr.metaInfo.z, ispr.metaInfo.w) * rpunits;
                var border = ispr.border * rpunits;

                var _scp = GetControlPoint(isi.sgInfo.x);
                var _ecp = GetControlPoint(isi.sgInfo.y);

                var useClosure = m_ControlPoints[0].cpData.z == kModeContinous && isi.sgInfo.y == controlPointCount - 1;
                var firstSegment = i == 0 && !isCarpet && !useClosure;
                var validHead = hasSpriteBorder && border.x > 0 && (_scp.exData.z == 0 || firstSegment);
                validHead = _scp.cpData.z == kModeContinous ? validHead && !isCarpet : validHead;
                var finalSegment = i == segmentCount - 1 && !isCarpet && !useClosure;
                var validTail = hasSpriteBorder && border.z > 0 && (_ecp.exData.z == 0 || finalSegment);
                validTail = _ecp.cpData.z == kModeContinous ? validTail && !isCarpet : validTail;

                // Generate the UV Increments.
                float extendUV = 0;
                var stPixelU = border.x;
                var enPixelU = whsize.x - border.z;
                var pxlWidth = enPixelU - stPixelU;
                var segmentD = isi.spriteInfo.w;
                var uIncStep = math.floor(segmentD / pxlWidth);
                uIncStep = uIncStep == 0 ? 1f : uIncStep;
                pxlWidth = isAdaptive ? segmentD / uIncStep : pxlWidth;

                // Check for any invalid Sizes.
                if (pxlWidth < kEpsilon)
                {
                    SetResult(SpriteShapeGeneratorResult.ErrorSpritesWrongBorder);
                    Debug.Log("One of the sprites seem to have Invalid Borders. Please check Input Sprites.");
                    return;
                }

                // Start the Generation.
                var stIx = GetContourIndex(isi.sgInfo.x);
                var enIx = GetEndContourIndexOfSegment(isi);

                // Single Segment Loop.
                if (stIx == 0)
                    validHead = validHead && !disableHead;

                // Do we have a Sprite Head Slice
                if (validHead)
                {
                    var icp = GetContourPoint(stIx);
                    var v1 = icp.position;
                    var v2 = GetContourPoint(stIx + 1).position;
                    isv.pos = v1 + math.normalize(v1 - v2) * border.x;
                    isv.meta.x = icp.ptData.x;
                    isv.sprite.x = sprIx;
                    vertexLimit = AddVertex(ref segVertexData, ref vertexCount, isv);
                }

                // Generate the Strip.
                float sl = 0;
                int it = stIx, nt = 0;
                isv.sprite.z = 0;
                while (it < enIx)
                {
                    nt = it + 1;
                    var icp = GetContourPoint(it);
                    var ncp = GetContourPoint(nt);

                    var sp = icp.position;
                    var ip = sp;
                    var ep = ncp.position;
                    var df = ep - sp;
                    var al = math.length(df);
                    if (al > kEpsilon)
                    {
                        float sh = icp.ptData.x, eh = ncp.ptData.x, hl = 0;
                        sl = sl + al;

                        // Connect previously left out space when sl < pxlWidth
                        var addtail = 0 == vertexCount;
                        var step = math.normalize(df);
                        isv.pos = icp.position;
                        isv.meta.x = icp.ptData.x;
                        isv.sprite.x = sprIx;

                        if (vertexCount > 0)
                        {
                            var dt = math.length(segVertexData[vertexCount - 1].pos - isv.pos);
                            addtail = dt > kEpsilonRelaxed;
                        }

                        if (addtail) vertexLimit = AddVertex(ref segVertexData, ref vertexCount, isv);

                        while (sl > pxlWidth && vertexLimit)
                        {
                            var _uv = pxlWidth - extendUV;
                            var uv = new float2(_uv);
                            ip = sp + step * uv;
                            hl = hl + math.length(ip - sp);

                            isv.pos = ip;
                            isv.meta.x = InterpolateLinear(sh, eh, hl / al);
                            isv.sprite.x = sprIx;
                            if (math.any(segVertexData[vertexCount - 1].pos - isv.pos))
                                vertexLimit = AddVertex(ref segVertexData, ref vertexCount, isv);

                            sl = sl - pxlWidth;
                            sp = ip;
                            extendUV = 0;
                        }

                        extendUV = sl;
                    }

                    it++;
                }

                // The Remains from the above Loop. Finish the Curve.
                if (sl > kEpsilon)
                {
                    var ecp = GetContourPoint(enIx);
                    isv.pos = ecp.position;
                    isv.meta.x = ecp.ptData.x;
                    isv.sprite.x = sprIx;
                    vertexLimit = AddVertex(ref segVertexData, ref vertexCount, isv);
                }

                // Generate Tail
                if (validTail)
                {
                    var icp = GetContourPoint(enIx);
                    var v1 = icp.position;
                    var v2 = GetContourPoint(enIx - 1).position;
                    isv.pos = v1 + math.normalize(v1 - v2) * border.z;
                    isv.meta.x = icp.ptData.x;
                    isv.sprite.x = sprIx;
                    vertexLimit = AddVertex(ref segVertexData, ref vertexCount, isv);
                }

                // Check for any invalid Sizes.
                if (!vertexLimit)
                {
                    SetResult(SpriteShapeGeneratorResult.ErrorVertexLimitReached);
                    Debug.Log("Mesh data has reached Limits. Please try dividing shape into smaller blocks.");
                    return;
                }

                // Generate the Renderer Data.
                var outputCount = 0;
                TessellateSegment(i, ispr, isi, whsize, border, pxlWidth, ref segVertexData, vertexCount, useClosure,
                    validHead, validTail, firstSegment, finalSegment, ref segOutputData, ref outputCount);
                if (outputCount == 0)
                    continue;
                var z = (i + 1) * kEpsilonOrder + isi.sgInfo.z * kEpsilonOrder * 0.001f;
                CopySegmentRenderData(ispr, ref m_PosArray, ref m_Uv0Array, ref m_TanArray, ref m_VertexDataCount,
                    ref m_IndexArray, ref m_IndexDataCount, ref segOutputData, outputCount, z);

                if (hasCollider || hasShadow)
                {
                    var isprc = ispr.metaInfo.x == 0 ? GetSpriteInfo(isi.sgInfo.w) : ispr;
                    outputCount = 0;
                    rpunits = 1.0f / isprc.metaInfo.x;
                    whsize = new float2(isprc.metaInfo.z, isprc.metaInfo.w) * rpunits;
                    border = isprc.border * rpunits;
                    stPixelU = border.x;
                    enPixelU = whsize.x - border.z;
                    pxlWidth = enPixelU - stPixelU;
                    TessellateSegment(i, isprc, isi, whsize, border, pxlWidth, ref segVertexData, vertexCount,
                        useClosure, validHead, validTail, firstSegment, finalSegment, ref segOutputData,
                        ref outputCount);
                    if (hasCollider)
                        ec = UpdateExtraGeometry(isi, isprc, ref segOutputData, outputCount, ref m_ColliderPoints,
                            ref m_ColliderDataCount, colliderPivot);
                    if (hasShadow)
                        ec = UpdateExtraGeometry(isi, isprc, ref segOutputData, outputCount, ref m_ShadowPoints,
                            ref m_ShadowDataCount, shadowPivot);
                }

                // Geom Data
                var geom = m_GeomArray[i + 1];
                geom.geomIndex = i + 1;
                geom.indexCount = m_IndexDataCount - m_ActiveIndexCount;
                geom.vertexCount = m_VertexDataCount - m_ActiveVertexCount;
                geom.spriteIndex = isi.sgInfo.z;
                m_GeomArray[i + 1] = geom;

                // Exit
                m_ActiveIndexCount = m_IndexDataCount;
                m_ActiveVertexCount = m_VertexDataCount;
            }

            segVertexData.Dispose();
            segOutputData.Dispose();

            // Copy Collider, Copy Render Data.
            m_GeomArrayCount = segmentCount + 1;
            m_IndexArrayCount = m_IndexDataCount;
            vertexArrayCount = m_VertexDataCount;
            m_ColliderPointCount = m_ColliderDataCount;
            m_ShadowPointCount = m_ShadowDataCount;
        }

        #endregion

        #region Stretch.

        private bool FetchStretcher(int segmentIndex, JobSpriteInfo sprInfo, JobSegmentInfo segment, float2 whsize,
            bool validHead, bool validTail, ref float4 stretcher)
        {
            bool needsStretchL = false, needsStretchR = false;
            var lastSegmentIndex = segmentCount - 1;
            var prevSegmentIndex = segmentIndex == 0 ? lastSegmentIndex : segmentIndex - 1;
            var nextSegmentIndex = segmentIndex == lastSegmentIndex ? 0 : segmentIndex + 1;

            var prevSegment = GetSegmentInfo(prevSegmentIndex);
            var nextSegment = GetSegmentInfo(nextSegmentIndex);
            var scp = GetControlPoint(segment.sgInfo.x);
            var ecp = GetControlPoint(segment.sgInfo.y);
            var stretchLeft = scp.cpData.y == 2 && math.abs(prevSegment.sgInfo.x - prevSegment.sgInfo.y) == 1;
            var stretchRight = ecp.cpData.y == 2 && math.abs(nextSegment.sgInfo.x - nextSegment.sgInfo.y) == 1;
            var lastControlPoint = controlPointCount - 1;
            if (!isCarpet)
            {
                stretchLeft = stretchLeft && segment.sgInfo.x != 0;
                stretchRight = stretchRight && segment.sgInfo.y != lastControlPoint;
            }

            if (stretchLeft || stretchRight)
            {
                // Get End points for current segment.
                float2 avlt = float2.zero, avlb = float2.zero, avrt = float2.zero, avrb = float2.zero;
                GetLineSegments(sprInfo, segment, whsize, ref avlt, ref avlb, ref avrt, ref avrb);
                float2 _avlt = avlt, _avlb = avlb, _avrt = avrt, _avrb = avrb;
                float2 ltp = avlt, lbt = avlb, rtp = avrt, rbt = avrb;
                ExtendSegment(ref avlt, ref avrt);
                ExtendSegment(ref avlb, ref avrb);

                // Check Neighbor Next
                if (stretchLeft)
                {
                    if (math.any(m_Intersectors[segment.sgInfo.x].top) &&
                        math.any(m_Intersectors[segment.sgInfo.x].bottom))
                    {
                        ltp = m_Intersectors[segment.sgInfo.x].top;
                        lbt = m_Intersectors[segment.sgInfo.x].bottom;
                        needsStretchL = true;
                    }
                    else
                    {
                        // Check end-points match for start and prev.
                        if (1 == scp.exData.z)
                        {
                            // Intersection Test
                            float2 pvlt = float2.zero, pvlb = float2.zero, pvrt = float2.zero, pvrb = float2.zero;
                            GetLineSegments(sprInfo, prevSegment, whsize, ref pvlt, ref pvlb, ref pvrt, ref pvrb);
                            ExtendSegment(ref pvlt, ref pvrt);
                            ExtendSegment(ref pvlb, ref pvrb);
                            var _lt = LineIntersection(kEpsilon, pvlt, pvrt, avlt, avrt, ref ltp);
                            var _lb = LineIntersection(kEpsilon, pvlb, pvrb, avlb, avrb, ref lbt);
                            needsStretchL = _lt && _lb;
                        }

                        if (needsStretchL)
                        {
                            var ip = m_Intersectors[segment.sgInfo.x];
                            ip.top = ltp;
                            ip.bottom = lbt;
                            m_Intersectors[segment.sgInfo.x] = ip;
                        }
                    }
                }

                // Check Neighbor Next
                if (stretchRight)
                {
                    if (math.any(m_Intersectors[segment.sgInfo.y].top) &&
                        math.any(m_Intersectors[segment.sgInfo.y].bottom))
                    {
                        rtp = m_Intersectors[segment.sgInfo.y].top;
                        rbt = m_Intersectors[segment.sgInfo.y].bottom;
                        needsStretchR = true;
                    }
                    else
                    {
                        // Check end-points match for end and next.
                        if (1 == ecp.exData.z)
                        {
                            // Intersection Test
                            float2 nvlt = float2.zero, nvlb = float2.zero, nvrt = float2.zero, nvrb = float2.zero;
                            GetLineSegments(sprInfo, nextSegment, whsize, ref nvlt, ref nvlb, ref nvrt, ref nvrb);
                            ExtendSegment(ref nvlt, ref nvrt);
                            ExtendSegment(ref nvlb, ref nvrb);
                            var _rt = LineIntersection(kEpsilon, avlt, avrt, nvlt, nvrt, ref rtp);
                            var _rb = LineIntersection(kEpsilon, avlb, avrb, nvlb, nvrb, ref rbt);
                            needsStretchR = _rt && _rb;
                        }

                        if (needsStretchR)
                        {
                            var ip = m_Intersectors[segment.sgInfo.y];
                            ip.top = rtp;
                            ip.bottom = rbt;
                            m_Intersectors[segment.sgInfo.y] = ip;
                        }
                    }
                }

                if (needsStretchL || needsStretchR)
                {
                    var _lm = (_avlt + _avlb) * 0.5f;
                    var _rm = (_avrt + _avrb) * 0.5f;
                    var _m = math.length(_lm - _rm);
                    var _t = math.length(ltp - rtp);
                    var _b = math.length(lbt - rbt);

                    stretcher.x = _t / _m;
                    stretcher.y = _b / _m;
                    stretcher.z = needsStretchL ? 1.0f : 0;
                    stretcher.w = needsStretchR ? 1.0f : 0;
                }
            }

            return needsStretchL || needsStretchR;
        }

        private void StretchCorners(JobSegmentInfo segment, ref Array<JobShapeVertex> vertices, int vertexCount,
            bool validHead, bool validTail, float4 stretcher)
        {
            if (vertexCount > 0)
            {
                var lts = validHead ? 4 : 0;
                float2 lt = vertices[lts].pos, _lt = vertices[lts].pos;
                float2 rt = vertices[vertexCount - 3].pos, _rt = vertices[vertexCount - 3].pos;
                float2 lb = vertices[lts + 2].pos, _lb = vertices[lts + 2].pos;
                float2 rb = vertices[vertexCount - 1].pos, _rb = vertices[vertexCount - 1].pos;

                if (math.any(m_Intersectors[segment.sgInfo.x].top) && math.any(m_Intersectors[segment.sgInfo.x].bottom))
                {
                    lt = m_Intersectors[segment.sgInfo.x].top;
                    lb = m_Intersectors[segment.sgInfo.x].bottom;
                }

                if (math.any(m_Intersectors[segment.sgInfo.y].top) && math.any(m_Intersectors[segment.sgInfo.y].bottom))
                {
                    rt = m_Intersectors[segment.sgInfo.y].top;
                    rb = m_Intersectors[segment.sgInfo.y].bottom;
                }


                for (var i = lts; i < vertexCount; i = i + 4)
                {
                    var v0 = vertices[i + 0];
                    var v1 = vertices[i + 1];
                    var v2 = vertices[i + 2];
                    var v3 = vertices[i + 3];

                    v0.pos = lt + (vertices[i + 0].pos - _lt) * stretcher.x;
                    v1.pos = lt + (vertices[i + 1].pos - _lt) * stretcher.x;
                    v2.pos = lb + (vertices[i + 2].pos - _lb) * stretcher.y;
                    v3.pos = lb + (vertices[i + 3].pos - _lb) * stretcher.y;

                    vertices[i + 0] = v0;
                    vertices[i + 1] = v1;
                    vertices[i + 2] = v2;
                    vertices[i + 3] = v3;
                }

                var vx = vertices[lts];
                var vy = vertices[lts + 2];
                vx.pos = lt;
                vy.pos = lb;
                vertices[lts] = vx;
                vertices[lts + 2] = vy;

                var vz = vertices[vertexCount - 3];
                var vw = vertices[vertexCount - 1];
                vz.pos = rt;
                vw.pos = rb;
                vertices[vertexCount - 3] = vz;
                vertices[vertexCount - 1] = vw;
            }
        }

        #endregion

        #region Corners

        // Extend Segment.
        private void ExtendSegment(ref float2 l0, ref float2 r0)
        {
            float2 _l0 = l0, _r0 = r0;
            var _x = math.normalize(_r0 - _l0);
            r0 = _r0 + _x * kExtendSegment;
            l0 = _l0 + -_x * kExtendSegment;
        }

        private bool GetIntersection(int cp, int ct, JobSpriteInfo ispr, ref float2 lt0, ref float2 lb0, ref float2 rt0,
            ref float2 rb0, ref float2 lt1, ref float2 lb1, ref float2 rt1, ref float2 rb1, ref float2 tp,
            ref float2 bt)
        {
            // Correct Left.
            var zero = new float2(0, 0);
            var pp = cp == 0 ? controlPointCount - 1 : cp - 1;
            var np = (cp + 1) % controlPointCount;
            var pivot = 0.5f - ispr.metaInfo.y;

            var lcp = GetControlPoint(pp);
            var ccp = GetControlPoint(cp);
            var rcp = GetControlPoint(np);

            var rpunits = 1.0f / ispr.metaInfo.x;
            var whsize = new float2(ispr.texRect.z, ispr.texRect.w) * rpunits;
            var border = ispr.border * rpunits;

            // Generate the UV Increments.
            var stPixelV = border.y;
            var enPixelV = whsize.y - border.y;
            var pxlWidth = enPixelV - stPixelV; // pxlWidth is the square size of the corner sprite.

            // Generate the LeftTop, LeftBottom, RightTop & RightBottom for both sides.
            GenerateColumnsBi(lcp.position, ccp.position, whsize, false, ref lb0, ref lt0, ccp.cpInfo.x * 0.5f, pivot);
            GenerateColumnsBi(ccp.position, lcp.position, whsize, false, ref rt0, ref rb0, ccp.cpInfo.x * 0.5f, pivot);

            GenerateColumnsBi(ccp.position, rcp.position, whsize, false, ref lb1, ref lt1, ccp.cpInfo.x * 0.5f, pivot);
            GenerateColumnsBi(rcp.position, ccp.position, whsize, false, ref rt1, ref rb1, ccp.cpInfo.x * 0.5f, pivot);

            rt0 = rt0 + math.normalize(rt0 - lt0) * kExtendSegment;
            rb0 = rb0 + math.normalize(rb0 - lb0) * kExtendSegment;
            lt1 = lt1 + math.normalize(lt1 - rt1) * kExtendSegment;
            lb1 = lb1 + math.normalize(lb1 - rb1) * kExtendSegment;

            // Generate Intersection of the Bottom Line Segments.
            var t = LineIntersection(kEpsilon, lt0, rt0, lt1, rt1, ref tp);
            var b = LineIntersection(kEpsilon, lb0, rb0, lb1, rb1, ref bt);
            if (!b && !t)
                return false;
            return true;
        }

        private bool AttachCorner(int cp, int ct, JobSpriteInfo ispr, ref NativeArray<JobControlPoint> newPoints,
            ref int activePoint)
        {
            // Correct Left.
            var zero = new float2(0, 0);
            float2 tp = zero, bt = zero;
            float2 lt0 = zero, lb0 = zero, rt0 = zero, rb0 = zero, lt1 = zero, lb1 = zero, rt1 = zero, rb1 = zero;
            var pivot = 0.5f - ispr.metaInfo.y;

            var pp = cp == 0 ? controlPointCount - 1 : cp - 1;
            var np = (cp + 1) % controlPointCount;

            var lcp = GetControlPoint(pp);
            var ccp = GetControlPoint(cp);
            var rcp = GetControlPoint(np);

            var rpunits = 1.0f / ispr.metaInfo.x;
            var whsize = new float2(ispr.texRect.z, ispr.texRect.w) * rpunits;
            var border = ispr.border * rpunits;

            // Generate the UV Increments.
            var stPixelV = border.y;
            var enPixelV = whsize.y - border.y;
            var pxlWidth = enPixelV - stPixelV; // pxlWidth is the square size of the corner sprite.

            var intersects = GetIntersection(cp, ct, ispr, ref lt0, ref lb0, ref rt0, ref rb0, ref lt1, ref lb1,
                ref rt1, ref rb1, ref tp, ref bt);
            if (!intersects)
                return false;

            var pt = ccp.position;
            var lt = lcp.position - pt;
            var rt = rcp.position - pt;

            var ld = math.length(lt);
            var rd = math.length(rt);

            if (ld < pxlWidth || rd < pxlWidth)
                return false;

            float lrd = 0, rrd = 0;
            var a = AngleBetweenVector(math.normalize(lcp.position - ccp.position),
                math.normalize(rcp.position - ccp.position));
            if (a > 0)
            {
                lrd = ld - math.distance(lb0, bt);
                rrd = rd - math.distance(bt, rb1);
            }
            else
            {
                lrd = ld - math.distance(lt0, tp);
                rrd = rd - math.distance(tp, rt1);
            }

            var la = pt + math.normalize(lt) * lrd;
            var ra = pt + math.normalize(rt) * rrd;

            ccp.exData.x = ct;
            ccp.exData.z = 2; // Start
            ccp.position = la;
            newPoints[activePoint++] = ccp;

            ccp.exData.x = ct;
            ccp.exData.z = 3; // End
            ccp.position = ra;
            newPoints[activePoint++] = ccp;

            var iscp = m_Corners[m_CornerCount];
            if (a > 0)
            {
                iscp.bottom = bt;
                iscp.top = tp;
                GenerateColumnsBi(la, lcp.position, whsize, false, ref lt0, ref lb0, ccp.cpInfo.x * ispr.metaInfo.y,
                    pivot);
                GenerateColumnsBi(ra, rcp.position, whsize, false, ref lt1, ref lb1, ccp.cpInfo.x * ispr.metaInfo.y,
                    pivot);
                iscp.left = lt0;
                iscp.right = lb1;
            }
            else
            {
                iscp.bottom = tp;
                iscp.top = bt;
                GenerateColumnsBi(la, lcp.position, whsize, false, ref lt0, ref lb0, ccp.cpInfo.x * ispr.metaInfo.y,
                    pivot);
                GenerateColumnsBi(ra, rcp.position, whsize, false, ref lt1, ref lb1, ccp.cpInfo.x * ispr.metaInfo.y,
                    pivot);
                iscp.left = lb0;
                iscp.right = lt1;
            }

            iscp.cornerData.x = ct;
            iscp.cornerData.y = activePoint;
            m_Corners[m_CornerCount] = iscp;

            m_CornerCount++;
            return true;
        }

        private float2 CornerTextureCoordinate(int cornerType, int index)
        {
            var cornerArrayIndex = (cornerType - 1) * 4;
            return m_CornerCoordinates[cornerArrayIndex + index];
        }

        private int CalculateCorner(int index, float angle, float2 lt, float2 rt)
        {
            var slope = SlopeAngle(lt);
            var slopePair0 = new float2(-135.0f, -35.0f);
            var cornerPair0 = new int2(kCornerTypeInnerTopLeft, kCornerTypeOuterBottomLeft);
            if (slope > slopePair0.x && slope < slopePair0.y)
                return angle > 0 ? cornerPair0.x : cornerPair0.y;

            var slopePair1 = new float2(35.0f, 135.0f);
            var cornerPair1 = new int2(kCornerTypeInnerBottomRight, kCornerTypeOuterTopRight);
            if (slope > slopePair1.x && slope < slopePair1.y)
                return angle > 0 ? cornerPair1.x : cornerPair1.y;

            var slopePair2 = new float2(-35.0f, 35.0f);
            var cornerPair2 = new int2(kCornerTypeInnerTopRight, kCornerTypeOuterTopLeft);
            if (slope > slopePair2.x && slope < slopePair2.y)
                return angle > 0 ? cornerPair2.x : cornerPair2.y;

            var slopePair3 = new float2(-135.0f, 135.0f);
            var cornerPair3 = new int2(kCornerTypeInnerBottomLeft, kCornerTypeOuterBottomRight);
            if (slope > slopePair3.x && slope < slopePair3.y)
                return angle > 0 ? cornerPair3.x : cornerPair3.y;

            return angle > 0 ? kCornerTypeInnerBottomLeft : kCornerTypeOuterBottomRight;
        }

        private bool InsertCorner(int index, ref NativeArray<int2> cpSpriteIndices,
            ref NativeArray<JobControlPoint> newPoints, ref int activePoint, ref bool cornerConsidered)
        {
            var i = index == 0 ? controlPointCount - 1 : index - 1;
            var k = (index + 1) % controlPointCount;

            // Check if we have valid Sprites.
            if (cpSpriteIndices[i].x >= spriteCount || cpSpriteIndices[index].x >= spriteCount)
                return false;

            // Check if they have been resolved.
            if (cpSpriteIndices[i].y == 0 || cpSpriteIndices[index].y == 0)
                return false;

            var pcp = GetControlPoint(i);
            var icp = GetControlPoint(index);
            var ncp = GetControlPoint(k);

            // Check if the Mode of control Point and previous neighbor is same. Also check if Corner Toggle is enabled.
            if (icp.cpData.y == 0 || pcp.cpData.z != kModeLinear || icp.cpData.z != kModeLinear ||
                ncp.cpData.z != kModeLinear)
                return false;

            // Check if the Height of the Control Points match
            if (pcp.cpInfo.x != icp.cpInfo.x || icp.cpInfo.x != ncp.cpInfo.x)
                return false;

            var psi = GetSpriteInfo(cpSpriteIndices[i].x);
            var isi = GetSpriteInfo(cpSpriteIndices[index].x);

            // Check if the Sprites Pivot matches. Otherwise not allowed. // psi.uvInfo.w != isi.uvInfo.w &&  psi.metaInfo.y != 0.5f (no more height and pivot checks)
            if (psi.metaInfo.y != isi.metaInfo.y)
                return false;

            // Now perform expensive stuff like angles etc..
            var idir = math.normalize(ncp.position - icp.position);
            var ndir = math.normalize(pcp.position - icp.position);
            var angle = AngleBetweenVector(idir, ndir);

            var angleAbs = math.abs(angle);
            cornerConsidered =
                AngleWithinRange(angleAbs, 90f - m_ShapeParams.curveData.z, 90f + m_ShapeParams.curveData.z) ||
                m_ShapeParams.curveData.z == 90.0f;

            if (cornerConsidered && icp.cpData.y == 1)
            {
                var rdir = math.normalize(icp.position - pcp.position);
                var ct = CalculateCorner(index, angle, rdir, idir);

                // Check if we have a valid Sprite.
                if (ct > 0)
                {
                    var cspr = GetCornerSpriteInfo(ct);
                    return AttachCorner(index, ct, cspr, ref newPoints, ref activePoint);
                }
            }

            return false;
        }

        private void TessellateCorners()
        {
            for (var corner = 1; corner <= kCornerTypeInnerBottomRight; ++corner)
            {
                var isi = GetCornerSpriteInfo(corner);
                if (isi.metaInfo.x == 0)
                    continue;

                var ic = 0;
                var vc = 0;
                var pos = m_PosArray[ic];
                var uv0 = m_Uv0Array[ic];
                var ccw = corner <= kCornerTypeOuterBottomRight;
                var vArrayCount = vertexArrayCount;

                for (var i = 0; i < m_CornerCount; ++i)
                {
                    var isc = m_Corners[i];
                    if (isc.cornerData.x == corner)
                    {
                        // Vertices.
                        pos.x = isc.top.x;
                        pos.y = isc.top.y;
                        uv0.x = CornerTextureCoordinate(corner, 1).x * isi.uvInfo.z + isi.uvInfo.x;
                        uv0.y = CornerTextureCoordinate(corner, 1).y * isi.uvInfo.w + isi.uvInfo.y;
                        m_PosArray[vertexArrayCount] = pos;
                        m_Uv0Array[vertexArrayCount++] = uv0;


                        pos.x = isc.right.x;
                        pos.y = isc.right.y;
                        uv0.x = CornerTextureCoordinate(corner, 0).x * isi.uvInfo.z + isi.uvInfo.x;
                        uv0.y = CornerTextureCoordinate(corner, 0).y * isi.uvInfo.w + isi.uvInfo.y;
                        m_PosArray[vertexArrayCount] = pos;
                        m_Uv0Array[vertexArrayCount++] = uv0;

                        pos.x = isc.left.x;
                        pos.y = isc.left.y;
                        uv0.x = CornerTextureCoordinate(corner, 3).x * isi.uvInfo.z + isi.uvInfo.x;
                        uv0.y = CornerTextureCoordinate(corner, 3).y * isi.uvInfo.w + isi.uvInfo.y;
                        m_PosArray[vertexArrayCount] = pos;
                        m_Uv0Array[vertexArrayCount++] = uv0;

                        pos.x = isc.bottom.x;
                        pos.y = isc.bottom.y;
                        uv0.x = CornerTextureCoordinate(corner, 2).x * isi.uvInfo.z + isi.uvInfo.x;
                        uv0.y = CornerTextureCoordinate(corner, 2).y * isi.uvInfo.w + isi.uvInfo.y;
                        m_PosArray[vertexArrayCount] = pos;
                        m_Uv0Array[vertexArrayCount++] = uv0;

                        // Indices.
                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + 0);
                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + (ccw ? 1 : 3));
                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + (ccw ? 3 : 1));

                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + 0);
                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + (ccw ? 3 : 2));
                        m_IndexArray[m_IndexArrayCount++] = (ushort)(vc + (ccw ? 2 : 3));

                        vc = vc + 4;
                        ic = ic + 6;
                    }
                }

                if (m_TanArray.Length > 1)
                    for (var i = vArrayCount; i < vertexArrayCount; ++i)
                        m_TanArray[i] = new Vector4(1.0f, 0, 0, -1.0f);

                // Geom Data
                if (ic > 0 && vc > 0)
                {
                    var geom = m_GeomArray[m_GeomArrayCount];
                    geom.geomIndex = m_GeomArrayCount;
                    geom.indexCount = ic;
                    geom.vertexCount = vc;
                    geom.spriteIndex = m_SpriteInfos.Length + (corner - 1);
                    m_GeomArray[m_GeomArrayCount++] = geom;
                }
            }
        }

        #endregion

        #region Fast Optimizations

        private bool AreCollinear(float2 a, float2 b, float2 c, float t)
        {
            var ax = (a.y - b.y) * (a.x - c.x);
            var bx = (a.y - c.y) * (a.x - b.x);
            var aa = math.abs(ax - bx);
            return aa < t;
        }

        // Check if points are co linear and reduce.
        private void OptimizePoints(float tolerance, bool tess, ref NativeArray<float2> pointSet, ref int pointCount)
        {
            var kMinimumPointsRequired = 8;
            if (pointCount < kMinimumPointsRequired)
                return;

            var tmpPoints =
                new NativeArray<float2>(pointCount + 8, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            var optimizedColliderPointCount = 0;
            var endColliderPointCount = pointCount - 2;
            var val = true;
            var fst = pointSet[0];
            tmpPoints[0] = fst;
            for (var i = 0; i < endColliderPointCount; ++i)
            {
                var v0 = pointSet[i];
                var v1 = pointSet[i + 1];
                var v2 = pointSet[i + 2];
                do
                {
                    val = AreCollinear(v0, v1, v2, tolerance);
                    if (!val)
                    {
                        tmpPoints[++optimizedColliderPointCount] = v1;
                        break;
                    }

                    i++;
                    v1 = pointSet[i + 1];
                    v2 = pointSet[i + 2];
                } while (val && i < endColliderPointCount);
            }

            // Test for the last 2 points. (N - 2) (N - 1) (N)
            var lb2 = tmpPoints[optimizedColliderPointCount];
            var lb1 = pointSet[endColliderPointCount];
            var lst = pointSet[endColliderPointCount + 1];

            val = AreCollinear(lb2, lb1, lst, tolerance);
            if (!val)
                tmpPoints[++optimizedColliderPointCount] = lb1;

            if (isCarpet)
            {
                if (tess || optimizedColliderPointCount > 2)
                {
                    val = AreCollinear(tmpPoints[optimizedColliderPointCount], lst, fst, tolerance);
                    if (!val)
                        tmpPoints[++optimizedColliderPointCount] = lst;
                }

                tmpPoints[++optimizedColliderPointCount] = fst;
            }
            else
            {
                tmpPoints[++optimizedColliderPointCount] = lst;
            }

            pointCount = optimizedColliderPointCount + 1;
            ModuleHandle.Copy(tmpPoints, pointSet, pointCount);
            tmpPoints.Dispose();
        }

        #endregion

        #region Collider Specific.

        private void AttachCornerToCollider(JobSegmentInfo isi, float pivot, ref NativeArray<float2> points,
            ref int pointCount)
        {
            var zero = new float2(0, 0);
            var cornerIndex = isi.sgInfo.x + 1;
            for (var i = 0; i < m_CornerCount; ++i)
            {
                var isc = m_Corners[i];
                if (cornerIndex == isc.cornerData.y)
                {
                    var cp = zero;
                    var v0 = zero;
                    if (isc.cornerData.x > kCornerTypeOuterBottomRight)
                        v0 = isc.top;
                    else
                        v0 = isc.bottom;

                    var v2 = zero;
                    if (isc.cornerData.x > kCornerTypeOuterBottomRight)
                        v2 = isc.bottom;
                    else
                        v2 = isc.top;
                    cp = (v0 - v2) * pivot;
                    cp = (v2 + cp + v0 + cp) * 0.5f;
                    points[pointCount++] = cp;
                    break;
                }
            }
        }

        private float2 UpdateExtraGeometry(JobSegmentInfo isi, JobSpriteInfo ispr, ref Array<JobShapeVertex> vertices,
            int count, ref NativeArray<float2> points, ref int pointCount, float _pivot)
        {
            var zero = new float2(0, 0);
            float pivot = 0; // 0.5f - ispr.metaInfo.y; // Follow processed geometry and only use ColliderPivot.
            pivot = pivot + _pivot;
            AttachCornerToCollider(isi, pivot, ref points, ref pointCount);

            var cp = zero;
            var v0 = zero;
            var v2 = zero;

            for (var k = 0; k < count; k = k + 4)
            {
                v0 = vertices[k].pos;
                v2 = vertices[k + 2].pos;
                cp = (v0 - v2) * pivot;
                if (vertices[k].sprite.z == 0)
                    points[pointCount++] = (v2 + cp + v0 + cp) * 0.5f;
            }

            var v1 = vertices[count - 1].pos;
            var v3 = vertices[count - 3].pos;
            cp = (v3 - v1) * pivot;
            if (vertices[count - 1].sprite.z == 0)
                points[pointCount++] = (v1 + cp + v3 + cp) * 0.5f;
            return cp;
        }

        private static void TrimOverlaps(int cpCount, bool _isCarpet, int _splineDetail, float _kEpsilon,
            float _kEpsilonRelaxed, ref NativeArray<float2> _colliderPoints, ref int colliderPointCount)
        {
            var kMinimumPointTolerance = 4;
            if (colliderPointCount < kMinimumPointTolerance)
                return;

            var tmpPoints = new NativeArray<float2>(colliderPointCount, Allocator.Temp,
                NativeArrayOptions.UninitializedMemory);
            var trimmedPointCount = 0;
            var i = 0;
            var kColliderPointCountClamped = colliderPointCount / 2;
            var kSplineDetailClamped = math.clamp(_splineDetail * 3, 0, 8);
            var kNeighbors = kSplineDetailClamped > kColliderPointCountClamped
                ? kColliderPointCountClamped
                : kSplineDetailClamped;
            kNeighbors = kNeighbors > cpCount ? cpCount : kNeighbors;

            var testOverlapCount = colliderPointCount;
            if (!_isCarpet)
            {
                tmpPoints[trimmedPointCount++] = _colliderPoints[0];
                testOverlapCount = colliderPointCount - 1;
            }

            while (i < testOverlapCount)
            {
                var h = i > 0 ? i - 1 : colliderPointCount - 1;
                var noIntersection = true;
                var v0 = _colliderPoints[h];
                var v1 = _colliderPoints[i];

                for (var n = kNeighbors; n > 1; --n)
                {
                    var j = (i + n - 1) % colliderPointCount;
                    var k = (i + n) % colliderPointCount;
                    if (k == 0 || i == 0)
                        continue;

                    var v2 = _colliderPoints[j];
                    var v3 = _colliderPoints[k];
                    var vx = v0 - v3;

                    if (math.abs(math.length(vx)) < _kEpsilon)
                        break;

                    var vi = v0;

                    var overLaps = LineIntersection(_kEpsilonRelaxed, v0, v1, v2, v3, ref vi);
                    if (overLaps && IsPointOnLines(_kEpsilonRelaxed, v0, v1, v2, v3, vi))
                    {
                        noIntersection = false;
                        tmpPoints[trimmedPointCount++] = vi;
                        i = i + n;
                        break;
                    }
                }

                if (noIntersection)
                {
                    if (0 != i || _isCarpet)
                        tmpPoints[trimmedPointCount++] = v1;
                    i = i + 1;
                }
            }

            for (; i < colliderPointCount; ++i)
                tmpPoints[trimmedPointCount++] = _colliderPoints[i];

            i = 0;
            _colliderPoints[i++] = tmpPoints[0];
            var prev = tmpPoints[0];
            for (var j = 1; j < trimmedPointCount; ++j)
            {
                var dist = math.length(tmpPoints[j] - prev);
                if (dist > _kEpsilon)
                    _colliderPoints[i++] = tmpPoints[j];
                prev = tmpPoints[j];
            }

            trimmedPointCount = i;

            if (trimmedPointCount > 3 && _isCarpet)
            {
                // Check intersection of first line Segment and last.
                var vin = _colliderPoints[0];
                var endOverLaps = LineIntersection(_kEpsilonRelaxed, _colliderPoints[0], _colliderPoints[1],
                    _colliderPoints[trimmedPointCount - 1], _colliderPoints[trimmedPointCount - 2], ref vin);
                if (endOverLaps)
                    _colliderPoints[0] = _colliderPoints[trimmedPointCount - 1] = vin;
            }

            tmpPoints.Dispose();
            colliderPointCount = trimmedPointCount;
        }

        private void OptimizeCollider()
        {
            if (hasCollider)
            {
                if (kColliderQuality > 0)
                {
                    OptimizePoints(kColliderQuality, false, ref m_ColliderPoints, ref m_ColliderPointCount);
                    TrimOverlaps(controlPointCount - 1, isCarpet, splineDetail, kEpsilon, kEpsilonRelaxed,
                        ref m_ColliderPoints, ref m_ColliderPointCount);
                    m_ColliderPoints[m_ColliderPointCount++] = new float2(0, 0);
                    m_ColliderPoints[m_ColliderPointCount++] = new float2(0, 0);
                }

                // If the resulting Colliders don't have enough points including the last 2 'end-points', just use Contours as Colliders.
                var minimumPointCount = isCarpet ? 5 : 3;
                if (m_ColliderPointCount <= minimumPointCount)
                {
                    for (var i = 0; i < m_TessPointCount; ++i)
                        m_ColliderPoints[i] = m_TessPoints[i];
                    m_ColliderPoints[m_TessPointCount] = new float2(0, 0);
                    m_ColliderPoints[m_TessPointCount + 1] = new float2(0, 0);
                    m_ColliderPointCount = m_TessPointCount + 2;
                }
            }
        }

        private void OptimizeShadow()
        {
            if (hasShadow)
            {
                if (kShadowQuality > 0)
                {
                    OptimizePoints(kShadowQuality, false, ref m_ShadowPoints, ref m_ShadowPointCount);
                    TrimOverlaps(controlPointCount - 1, isCarpet, splineDetail, kEpsilon, kEpsilonRelaxed,
                        ref m_ShadowPoints, ref m_ShadowPointCount);
                    m_ShadowPoints[m_ShadowPointCount++] = new float2(0, 0);
                    m_ShadowPoints[m_ShadowPointCount++] = new float2(0, 0);
                }

                // If the resulting Colliders don't have enough points including the last 2 'end-points', just use Contours as Colliders.
                var minimumPointCount = isCarpet ? 5 : 3;
                if (m_ShadowPointCount <= minimumPointCount)
                {
                    for (var i = 0; i < m_TessPointCount; ++i)
                        m_ShadowPoints[i] = m_TessPoints[i];
                    m_ShadowPoints[m_TessPointCount] = new float2(0, 0);
                    m_ShadowPoints[m_TessPointCount + 1] = new float2(0, 0);
                    m_ShadowPointCount = m_TessPointCount + 2;
                }
            }
        }

        #endregion

        #region Entry, Exit Points.

        [Obsolete]
        public void Prepare(SpriteShapeController controller, SpriteShapeParameters shapeParams, int maxArrayCount,
            NativeArray<ShapeControlPoint> shapePoints, NativeArray<SpriteShapeMetaData> metaData,
            AngleRangeInfo[] angleRanges, Sprite[] segmentSprites, Sprite[] cornerSprites)
        {
            // Prepare Inputs.
            PrepareInput(shapeParams, maxArrayCount, shapePoints, controller.optimizeGeometry,
                controller.autoUpdateCollider, controller.optimizeCollider, controller.colliderOffset,
                controller.colliderDetail, controller.updateShadow, controller.shadowOffset, controller.shadowDetail);
            PrepareSprites(segmentSprites, cornerSprites);
            PrepareAngleRanges(angleRanges);
            var newMetaData = new NativeArray<SplinePointMetaData>(metaData.Length, Allocator.Temp);
            for (var i = 0; i < metaData.Length; ++i)
            {
                var newData = new SplinePointMetaData();
                newData.height = metaData[i].height;
                newData.spriteIndex = metaData[i].spriteIndex;
                newData.cornerMode = metaData[i].corner ? (int)Corner.Automatic : (int)Corner.Disable;
                newMetaData[i] = newData;
            }

            PrepareControlPoints(shapePoints, newMetaData);
            newMetaData.Dispose();

            // Generate Fill. Obsolete API and let's stick with main-thread fill.
            kModeUTess = 0;
            TessellateContourMainThread();
        }

        internal void Prepare(SpriteShapeController controller, SpriteShapeParameters shapeParams, int maxArrayCount,
            NativeArray<ShapeControlPoint> shapePoints, NativeArray<SplinePointMetaData> metaData,
            AngleRangeInfo[] angleRanges, Sprite[] segmentSprites, Sprite[] cornerSprites, bool UseUTess)
        {
            // Prepare Inputs.
            SetResult(SpriteShapeGeneratorResult.Success);

            PrepareInput(shapeParams, maxArrayCount, shapePoints, controller.optimizeGeometry,
                controller.autoUpdateCollider, controller.optimizeCollider, controller.colliderOffset,
                controller.colliderDetail, controller.updateShadow, controller.shadowOffset, controller.shadowDetail);
            PrepareSprites(segmentSprites, cornerSprites);
            PrepareAngleRanges(angleRanges);
            PrepareControlPoints(shapePoints, metaData);

            // Generate Fill.
            kModeUTess = UseUTess ? 1 : 0;
            if (0 == kModeUTess)
                TessellateContourMainThread();
        }

        public void Execute()
        {
            generateGeometry.Begin();
            {
                if (0 != kModeUTess)
                    TessellateContour(Allocator.Temp);

                GenerateSegments();
                UpdateSegments();
                TessellateSegments();
                TessellateCorners();
                CalculateTexCoords();
            }
            generateGeometry.End();

            generateCollider.Begin();
            {
                CalculateBoundingBox();
                OptimizeCollider();
                OptimizeShadow();
            }
            generateCollider.End();
        }

        // Only needed if Burst is disabled.
        // [BurstDiscard]
        public void Cleanup()
        {
            SafeDispose(m_Corners);
            SafeDispose(m_CornerSpriteInfos);
            SafeDispose(m_SpriteInfos);
            SafeDispose(m_AngleRanges);
            SafeDispose(m_Segments);
            SafeDispose(m_ControlPoints);
            SafeDispose(m_ContourPoints);
            SafeDispose(m_GeneratedControlPoints);
            SafeDispose(m_SpriteIndices);
            SafeDispose(m_Intersectors);

            SafeDispose(m_TessPoints);
            SafeDispose(m_CornerCoordinates);
        }

        #endregion
    }
}