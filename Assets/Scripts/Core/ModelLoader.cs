using System.IO;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

// بارگذاری glTF در زمان اجرا با glTFast از StreamingAssets/Models
public static class ModelLoader
{
    public static async Task<GameObject> LoadAsync(string fileName, string objectName, Transform parent)
    {
        string url = Path.Combine(Application.streamingAssetsPath, "Models", fileName);
        var gltf = new GltfImport();
        bool loaded = await gltf.Load(url);
        if (!loaded)
        {
            Debug.LogError("glTF load failed: " + url);
            return null;
        }

        var root = new GameObject(objectName);
        root.transform.SetParent(parent, false);
        // نام API نسخه‌ی glTFast را هنگام کامپایل بررسی کنید
        bool instantiated = await gltf.InstantiateMainSceneAsync(root.transform);
        if (!instantiated)
        {
            Debug.LogError("glTF instantiate failed: " + url);
        }
        return root;
    }

    // برای هر مش، کولایدر مش ساخته می‌شود تا روی آن بتوان راه رفت
    public static void AddMeshColliders(GameObject root)
    {
        foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            var mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
        }
    }
}
