using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PancaIndra : MonoBehaviour
{
    [Header("Penglihatan")]
    public float viewRadius;
    [Range(0, 360)]
    public float viewAngle;

    [Header("Pendengaran")]
    public float hearingRadius;

    [Header("Penciuman")]
    public float smellRadius; // ✅ Bisa diatur di Inspector

    [Header("Layer Mask")]
    public LayerMask targetMask;
    public LayerMask obstacleMask;
    public LayerMask foodMask;

    [Header("Field of View Settings")]
    public float meshResolution;
    public int edgeResolveIterations;
    public float edgeDstThreshold;

    [Header("Mesh View")]
    public MeshFilter viewMeshFilter;
    Mesh viewMesh;

    [HideInInspector] public List<Transform> visibleTargets = new List<Transform>();
    [HideInInspector] public List<Transform> visibleFood = new List<Transform>();
    [HideInInspector] public List<Transform> audibleTargets = new List<Transform>();
    [HideInInspector] public List<Transform> smellTargets = new List<Transform>(); // ✅ Daftar makanan yang tercium

    void Start()
    {
        viewMesh = new Mesh();
        viewMesh.name = "View Mesh";
        viewMeshFilter.mesh = viewMesh;

        StartCoroutine(FindTargetsWithDelay(0.2f));
    }

    IEnumerator FindTargetsWithDelay(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            FindVisibleTargets();
            FindAudibleTargets();
            FindSmellTargets(); // ✅ Panggil fungsi penciuman
        }
    }

    void Update()
    {
        DrawFieldOfView();
        DrawDebugLines();
    }

    void DrawDebugLines()
    {
        foreach (Transform target in audibleTargets)
        {
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (Physics.Raycast(transform.position, dirToTarget, distanceToTarget, obstacleMask))
            {
                // Terhalang obstacle → hanya dengar
                Debug.DrawLine(transform.position, target.position, Color.blue); // 🔵
            }
            else
            {
                float angleToTarget = Vector3.Angle(transform.forward, dirToTarget);

                if (angleToTarget < viewAngle / 2)
                {
                    if (distanceToTarget <= viewRadius)
                    {
                        Debug.DrawLine(transform.position, target.position, Color.red); // 🔴 Terlihat jelas
                    }
                    else
                    {
                        Debug.DrawLine(transform.position, target.position, new Color(1f, 0.5f, 0.5f)); // 🔴 Muda (Pink)
                    }
                }
                else
                {
                    Debug.DrawLine(transform.position, target.position, Color.blue); // 🔵
                }
            }
        }

        foreach (Transform food in smellTargets)
        {
            Vector3 dirToFood = (food.position - transform.position).normalized;
            float distanceToFood = Vector3.Distance(transform.position, food.position);

            if (Physics.Raycast(transform.position, dirToFood, distanceToFood, obstacleMask))
            {
                // Terhalang obstacle → hanya tercium
                Debug.DrawLine(transform.position, food.position, Color.yellow); // 🟡
            }
            else
            {
                float angleToFood = Vector3.Angle(transform.forward, dirToFood);

                if (angleToFood < viewAngle / 2)
                {
                    if (distanceToFood <= viewRadius)
                    {
                        Debug.DrawLine(transform.position, food.position, Color.green); // 🟢 Terlihat jelas
                    }
                    else
                    {
                        Debug.DrawLine(transform.position, food.position, new Color(0.5f, 1f, 0.5f)); // 🟢 Muda
                    }
                }
                else
                {
                    Debug.DrawLine(transform.position, food.position, Color.yellow); // 🟡
                }
            }
        }
    }

    public void PerbaruiTargetMakanan()
    {
        // Hapus makanan yang sudah dihancurkan dari daftar
        smellTargets.RemoveAll(target => target == null);
    }

    void FindVisibleTargets()
    {
        visibleTargets.Clear();
        visibleFood.Clear();
        Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);
        Collider[] foodInViewRadius = Physics.OverlapSphere(transform.position, viewRadius, foodMask);

        foreach (Collider col in targetsInViewRadius)
        {
            Transform target = col.transform;
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                float dstToTarget = Vector3.Distance(transform.position, target.position);
                if (!Physics.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
                {
                    visibleTargets.Add(target);
                }
            }
        }

        foreach (Collider col in foodInViewRadius)
        {
            Transform food = col.transform;
            Vector3 dirToFood = (food.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dirToFood) < viewAngle / 2)
            {
                float dstToFood = Vector3.Distance(transform.position, food.position);
                if (!Physics.Raycast(transform.position, dirToFood, dstToFood, obstacleMask))
                {
                    visibleFood.Add(food);
                }
            }
        }
    }

    void FindAudibleTargets()
    {
        audibleTargets.Clear();
        Collider[] targetsInHearingRadius = Physics.OverlapSphere(transform.position, hearingRadius, targetMask);

        foreach (Collider col in targetsInHearingRadius)
        {
            Transform target = col.transform;
            audibleTargets.Add(target);
        }
    }

    void FindSmellTargets()
    {
        smellTargets.Clear();
        Collider[] foodInSmellRadius = Physics.OverlapSphere(transform.position, smellRadius, foodMask);

        foreach (Collider col in foodInSmellRadius)
        {
            Transform food = col.transform;
            smellTargets.Add(food);
        }
    }

    void DrawFieldOfView()
    {
        int stepCount = Mathf.RoundToInt(viewAngle * meshResolution);
        float stepAngleSize = viewAngle / stepCount;
        List<Vector3> viewPoints = new List<Vector3>();
        ViewCastInfo oldViewCast = new ViewCastInfo();

        for (int i = 0; i <= stepCount; i++)
        {
            float angle = transform.eulerAngles.y - viewAngle / 2 + stepAngleSize * i;
            ViewCastInfo newViewCast = ViewCast(angle);

            if (i > 0)
            {
                bool edgeDstThresholdExceeded = Mathf.Abs(oldViewCast.dst - newViewCast.dst) > edgeDstThreshold;
                if (oldViewCast.hit != newViewCast.hit || (oldViewCast.hit && newViewCast.hit && edgeDstThresholdExceeded))
                {
                    EdgeInfo edge = FindEdge(oldViewCast, newViewCast);
                    if (edge.pointA != Vector3.zero) viewPoints.Add(edge.pointA);
                    if (edge.pointB != Vector3.zero) viewPoints.Add(edge.pointB);
                }
            }

            viewPoints.Add(newViewCast.point);
            oldViewCast = newViewCast;
        }

        int vertexCount = viewPoints.Count + 1;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[(vertexCount - 2) * 3];

        vertices[0] = Vector3.zero;
        for (int i = 0; i < vertexCount - 1; i++)
        {
            vertices[i + 1] = transform.InverseTransformPoint(viewPoints[i]);
            if (i < vertexCount - 2)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        viewMesh.Clear();
        viewMesh.vertices = vertices;
        viewMesh.triangles = triangles;
        viewMesh.RecalculateNormals();
    }

    void OnDrawGizmos()
    {
        // Hanya tampil di editor saat tidak dalam mode Play
        if (Application.isPlaying) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, smellRadius);
    }


    EdgeInfo FindEdge(ViewCastInfo minViewCast, ViewCastInfo maxViewCast)
    {
        float minAngle = minViewCast.angle;
        float maxAngle = maxViewCast.angle;
        Vector3 minPoint = Vector3.zero;
        Vector3 maxPoint = Vector3.zero;

        for (int i = 0; i < edgeResolveIterations; i++)
        {
            float angle = (minAngle + maxAngle) / 2;
            ViewCastInfo newViewCast = ViewCast(angle);

            bool edgeDstThresholdExceeded = Mathf.Abs(minViewCast.dst - newViewCast.dst) > edgeDstThreshold;
            if (newViewCast.hit == minViewCast.hit && !edgeDstThresholdExceeded)
            {
                minAngle = angle;
                minPoint = newViewCast.point;
            }
            else
            {
                maxAngle = angle;
                maxPoint = newViewCast.point;
            }
        }

        return new EdgeInfo(minPoint, maxPoint);
    }

    ViewCastInfo ViewCast(float globalAngle)
    {
        Vector3 dir = DirFromAngle(globalAngle, true);
        if (Physics.Raycast(transform.position, dir, out RaycastHit hit, viewRadius, obstacleMask))
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle);
        }
        return new ViewCastInfo(false, transform.position + dir * viewRadius, viewRadius, globalAngle);
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal) angleInDegrees += transform.eulerAngles.y;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }

    public struct ViewCastInfo
    {
        public bool hit;
        public Vector3 point;
        public float dst;
        public float angle;

        public ViewCastInfo(bool _hit, Vector3 _point, float _dst, float _angle)
        {
            hit = _hit;
            point = _point;
            dst = _dst;
            angle = _angle;
        }
    }

    public struct EdgeInfo
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public EdgeInfo(Vector3 _pointA, Vector3 _pointB) { pointA = _pointA; pointB = _pointB; }
    }
}
