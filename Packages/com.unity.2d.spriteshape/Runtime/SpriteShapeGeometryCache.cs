using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.U2D;

[Serializable]
internal struct SpriteShapeGeometryInfo
{
    [SerializeField] internal int geomIndex;
    [SerializeField] internal int indexCount;
    [SerializeField] internal int vertexCount;
    [SerializeField] internal int spriteIndex;
}

// Simple Cache for SpriteShape Geometry Data.
[AddComponentMenu("")]
internal class SpriteShapeGeometryCache : MonoBehaviour
{
    // Serialized Data.
    [SerializeField] [HideInInspector] private int m_MaxArrayCount;

    [SerializeField] [HideInInspector] private Vector3[] m_PosArray;

    [SerializeField] [HideInInspector] private Vector2[] m_Uv0Array;

    [SerializeField] [HideInInspector] private Vector4[] m_TanArray;

    [SerializeField] [HideInInspector] private ushort[] m_IndexArray;

    [SerializeField] [HideInInspector] private SpriteShapeGeometryInfo[] m_GeomArray;

    private NativeArray<SpriteShapeSegment> m_GeomArrayCache;
    private NativeArray<ushort> m_IndexArrayCache;
    private NativeSlice<Vector3> m_PosArrayCache;

    // Update set.
    private NativeSlice<Vector4> m_TanArrayCache;
    private NativeSlice<Vector2> m_Uv0ArrayCache;

    internal ushort[] indexArray => m_IndexArray;

    internal Vector3[] posArray => m_PosArray;

    public Vector4[] tanArray => m_TanArray;

    internal int maxArrayCount => m_MaxArrayCount;

    internal bool requiresUpdate { get; private set; }

    internal bool requiresUpload { get; private set; }

    private void OnEnable()
    {
        requiresUpload = true;
        requiresUpdate = false;
    }

    // Set Geometry Cache. Fix Tangent Cache.
    internal void SetGeometryCache(int _maxArrayCount, NativeSlice<Vector3> _posArray, NativeSlice<Vector2> _uv0Array,
        NativeSlice<Vector4> _tanArray, NativeArray<ushort> _indexArray, NativeArray<SpriteShapeSegment> _geomArray)
    {
        requiresUpdate = true;
        m_PosArrayCache = _posArray;
        m_Uv0ArrayCache = _uv0Array;
        m_TanArrayCache = _tanArray;
        m_GeomArrayCache = _geomArray;
        m_IndexArrayCache = _indexArray;
        m_MaxArrayCount = _maxArrayCount;
    }

    // Update GeometryCache.
    internal void UpdateGeometryCache()
    {
        var updateCache = requiresUpdate && m_GeomArrayCache.IsCreated;
        updateCache = updateCache && m_IndexArrayCache.IsCreated;
        if (updateCache)
        {
            var geomCount = 0;
            var indexCount = 0;
            var vertexCount = 0;

            for (var i = 0; i < m_GeomArrayCache.Length; ++i)
            {
                var geom = m_GeomArrayCache[i];
                indexCount += geom.indexCount;
                vertexCount += geom.vertexCount;
                if (geom.vertexCount > 0)
                    geomCount = i + 1;
            }

            m_GeomArray = new SpriteShapeGeometryInfo[geomCount];
            var geomInfoArray = m_GeomArrayCache.Reinterpret<SpriteShapeGeometryInfo>();
            SpriteShapeCopyUtility<SpriteShapeGeometryInfo>.Copy(m_GeomArray, geomInfoArray, geomCount);

            m_PosArray = new Vector3[vertexCount];
            m_Uv0Array = new Vector2[vertexCount];
            m_IndexArray = new ushort[indexCount];

            SpriteShapeCopyUtility<ushort>.Copy(m_IndexArray, m_IndexArrayCache, indexCount);
            SpriteShapeCopyUtility<Vector3>.Copy(m_PosArray, m_PosArrayCache, vertexCount);
            SpriteShapeCopyUtility<Vector2>.Copy(m_Uv0Array, m_Uv0ArrayCache, vertexCount);

            // Do not store Tangent data if not enabled. Just store a stub.
            m_TanArray = new Vector4[m_TanArrayCache.Length >= vertexCount ? vertexCount : 1];
            if (m_TanArrayCache.Length >= vertexCount)
                SpriteShapeCopyUtility<Vector4>.Copy(m_TanArray, m_TanArrayCache, vertexCount);

            m_MaxArrayCount = vertexCount > indexCount ? vertexCount : indexCount;
            requiresUpdate = false;
        }
    }

    internal JobHandle Upload(SpriteShapeRenderer sr, SpriteShapeController sc)
    {
        JobHandle jobHandle = default;
        if (requiresUpload)
        {
            // Update Geometries.
            var geomArray = sr.GetSegments(m_GeomArray.Length);
            var geomInfoArray = geomArray.Reinterpret<SpriteShapeGeometryInfo>();
            geomInfoArray.CopyFrom(m_GeomArray);

            // Update Mesh Data.
            NativeSlice<Vector3> posArray;
            NativeSlice<Vector2> uv0Array;
            NativeArray<ushort> indexArray;

            if (sc.enableTangents && m_TanArray.Length > 1)
            {
                NativeSlice<Vector4> tanArray;
                sr.GetChannels(m_MaxArrayCount, out indexArray, out posArray, out uv0Array, out tanArray);
                SpriteShapeCopyUtility<Vector4>.Copy(tanArray, m_TanArray, m_TanArray.Length);
            }
            else
            {
                sr.GetChannels(m_MaxArrayCount, out indexArray, out posArray, out uv0Array);
            }

            SpriteShapeCopyUtility<Vector3>.Copy(posArray, m_PosArray, m_PosArray.Length);
            SpriteShapeCopyUtility<Vector2>.Copy(uv0Array, m_Uv0Array, m_Uv0Array.Length);
            SpriteShapeCopyUtility<ushort>.Copy(indexArray, m_IndexArray, m_IndexArray.Length);
            sr.Prepare(jobHandle, sc.spriteShapeParameters, sc.spriteArray);
            requiresUpload = false;
        }

        return jobHandle;
    }
}