using UnityEngine;

// سطح دریاچه: صفحه‌ی ۱۰۰۰ متری با موج‌های ساده‌ی CPU (ارزان برای موبایل)
public class WaterSurface : MonoBehaviour
{
    const int N = 48;
    const float Size = 1000f;

    Mesh mesh;
    Vector3[] baseVertices;

    public static WaterSurface Create()
    {
        var go = new GameObject("LakeWater");
        go.transform.position = new Vector3(RaskWorld.LakeCenter.x, RaskWorld.WaterLevel, RaskWorld.LakeCenter.y);
        var ws = go.AddComponent<WaterSurface>();
        ws.Build();
        return ws;
    }

    void Build()
    {
        mesh = new Mesh { name = "LakeWaterMesh" };
        int count = (N + 1) * (N + 1);
        var vertices = new Vector3[count];
        var uvs = new Vector2[count];
        for (int z = 0; z <= N; z++)
        {
            for (int x = 0; x <= N; x++)
            {
                int i = z * (N + 1) + x;
                float fx = x / (float)N;
                float fz = z / (float)N;
                vertices[i] = new Vector3((fx - 0.5f) * Size, 0f, (fz - 0.5f) * Size);
                uvs[i] = new Vector2(fx * 20f, fz * 20f);
            }
        }
        var triangles = new int[N * N * 6];
        int t = 0;
        for (int z = 0; z < N; z++)
        {
            for (int x = 0; x < N; x++)
            {
                int a = z * (N + 1) + x;
                int b = a + 1;
                int c = a + (N + 1);
                int d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }
        }
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        baseVertices = (Vector3[])vertices.Clone();

        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = CreateMaterial();
    }

    static Material CreateMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        var mat = new Material(shader)
        {
            color = new Color(0.05f, 0.3f, 0.42f, 0.78f),
            renderQueue = 3000
        };
        // شفاف‌سازی URP (تنظیمات Lit): نیاز به تأیید در ویرایشگر دارد
        mat.SetFloat("_Surface", 1f);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.SetFloat("_Smoothness", 0.9f);
        return mat;
    }

    void Update()
    {
        if (mesh == null) return;
        float t = Time.time;
        var v = new Vector3[baseVertices.Length];
        for (int i = 0; i < v.Length; i++)
        {
            Vector3 b = baseVertices[i];
            float y = Mathf.Sin(b.x * 0.045f + t * 1.1f) * 0.15f
                    + Mathf.Sin(b.z * 0.06f - t * 0.9f) * 0.12f
                    + Mathf.Sin((b.x + b.z) * 0.027f + t * 1.7f) * 0.08f;
            v[i] = new Vector3(b.x, y, b.z);
        }
        mesh.vertices = v;
        mesh.RecalculateNormals();
    }
}
