using UnityEditor;
using UnityEngine;

public class MenuItems
{
    [MenuItem("Tools/Find Missing Referinces &m")]
    private static void FindMissing()
    {
        GameObject[] gos = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        int count = 0;

        foreach (GameObject go in gos)
        {
            Component[] components = go.GetComponents<Component>();
            for (int i = 0; i < components.Length; ++i)
            {
                if (components[i] == null)
                {
                    Debug.LogWarning($"Missing component on object: {go.name}", go);
                    count++;
                }
            }
        }
        Debug.Log($"Check complete. Missing references found: {count}");
    }

    [MenuItem("Tools/Reset Selected Transforms &t")]
    private static void ResetTransforms()
    {
        foreach (GameObject go in Selection.gameObjects)
        {
            Undo.RecordObject(go.transform, "Reset Transform");
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
        }
    }

    [MenuItem("Tools/Toggle Active Selected &a")]
    private static void ToggleActive()
    {
        foreach (GameObject go in Selection.gameObjects)
        {
            Undo.RecordObject(go.transform, "Toggle Active");
            go.SetActive(!go.activeSelf);
        }
    }

    [MenuItem("Tools/Measure Distance &d")]
    private static void Measure()
    {
        if (Selection.gameObjects.Length != 2)
        {
            Debug.LogWarning("Only two objects can be selected");
            return;
        }

        Transform t1 = Selection.gameObjects[0].transform;
        Transform t2 = Selection.gameObjects[1].transform;

        float distance = Vector3.Distance(t1.position, t2.position);

        Debug.Log($"The distance between {t1.name} and {t2.name} is equal to: {distance:F2}");
        Debug.DrawLine(t1.position, t2.position, Color.green, 5f);
    }

    [MenuItem("Tools/Group Selected %g")]
    private static void GroupSelected()
    {
        if (Selection.transforms.Length == 0)
        {
            Debug.LogWarning("You cannot select fewer than one object");
            return;
        }

        GameObject groupParent = new GameObject("Group");
        Undo.RegisterCreatedObjectUndo(groupParent, "Group Selected");

        groupParent.transform.position = Selection.transforms[0].position;

        foreach (Transform t in Selection.transforms)
        {
            Undo.SetTransformParent(t, groupParent.transform, "Group Selected");
        }

        Selection.activeGameObject = groupParent;
    }
}
