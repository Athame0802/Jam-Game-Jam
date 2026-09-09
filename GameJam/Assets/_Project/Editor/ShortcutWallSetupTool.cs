using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>현재 열린 씬의 short_cut 오브젝트를 숏컷 벽으로 자동 구성합니다.</summary>
public static class ShortcutWallSetupTool
{
    private const string TargetName = "short_cut";
    private const string DefaultDestination = "RoyalResidence";
    private const string SessionKey = "GameJam.ShortcutWallSetup.DestinationPrefabV2";
    private const string DestinationPrefabPath = "Assets/_Project/Prefabs/Systems/DestinationPoint.prefab";

    [InitializeOnLoadMethod]
    private static void SetupAfterCompile()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SessionState.GetBool(SessionKey, false))
            return;

        EditorApplication.delayCall += TryAutomaticSetup;
    }

    private static void TryAutomaticSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        GameObject target = GameObject.Find(TargetName);
        if (target == null)
            return;

        Setup(target);
        SessionState.SetBool(SessionKey, true);
    }

    [MenuItem("Tools/Game Jam/Setup Selected Shortcut Wall")]
    private static void SetupSelected()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Shortcut Wall 설정은 플레이 모드가 아닐 때만 실행할 수 있습니다.");
            return;
        }

        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("숏컷 벽으로 설정할 오브젝트를 Hierarchy에서 선택하세요.");
            return;
        }

        Setup(Selection.activeGameObject);
    }

    private static void Setup(GameObject wallObject)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || wallObject == null)
            return;

        Undo.RegisterFullObjectHierarchyUndo(wallObject, "Setup Shortcut Wall");

        int weakBlockLayer = LayerMask.NameToLayer("WeakBlock");
        if (weakBlockLayer >= 0)
            wallObject.layer = weakBlockLayer;

        SpriteRenderer renderer = wallObject.GetComponent<SpriteRenderer>();
        BoxCollider2D wallCollider = wallObject.GetComponent<BoxCollider2D>();
        if (wallCollider == null)
            wallCollider = Undo.AddComponent<BoxCollider2D>(wallObject);
        wallCollider.isTrigger = false;

        ShortcutWall shortcutWall = wallObject.GetComponent<ShortcutWall>();
        if (shortcutWall == null)
            shortcutWall = Undo.AddComponent<ShortcutWall>(wallObject);

        Transform oldExit = wallObject.transform.Find("ShortcutExit");
        if (oldExit != null)
            Undo.DestroyObjectImmediate(oldExit.gameObject);

        GameObject destinationPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DestinationPrefabPath);

        SerializedObject wallSerialized = new SerializedObject(shortcutWall);
        SerializedProperty renderers = wallSerialized.FindProperty("wallRenderers");
        renderers.arraySize = renderer != null ? 1 : 0;
        if (renderer != null)
            renderers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;

        SerializedProperty colliders = wallSerialized.FindProperty("wallColliders");
        colliders.arraySize = 1;
        colliders.GetArrayElementAtIndex(0).objectReferenceValue = wallCollider;
        wallSerialized.FindProperty("destinationPrefab").objectReferenceValue = destinationPrefab;
        wallSerialized.FindProperty("spawnPoint").objectReferenceValue = wallObject.transform;
        wallSerialized.FindProperty("destinationSceneName").stringValue = DefaultDestination;
        wallSerialized.FindProperty("shortcutExit").objectReferenceValue = null;
        wallSerialized.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(wallObject);
        if (wallObject.scene.IsValid() && wallObject.scene.isLoaded)
            EditorSceneManager.MarkSceneDirty(wallObject.scene);
        Selection.activeGameObject = wallObject;
        SceneView.RepaintAll();

        Debug.Log($"'{wallObject.name}' 숏컷 벽 설정 완료. 기본 목적지: {DefaultDestination}", wallObject);
    }
}
