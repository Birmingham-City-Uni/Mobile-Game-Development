
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.IO;
using System.Text;

public static class SceneContextExporter
{
    [MenuItem("Tools/Export Scene Context")]
    public static void ExportScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        StringBuilder output = new StringBuilder();

        output.AppendLine("UNITY SCENE CONTEXT");
        output.AppendLine("====================");
        output.AppendLine("Scene: " + scene.name);
        output.AppendLine("Unity Version: " + Application.unityVersion);
        output.AppendLine();

        output.AppendLine("SCENE HIERARCHY");
        output.AppendLine("====================");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            ExportHierarchy(root, output, 0);
        }

        output.AppendLine();
        output.AppendLine("GAMEOBJECT DETAILS");
        output.AppendLine("====================");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            ExportGameObject(root, output);
        }

        string path = EditorUtility.SaveFilePanel(
            "Export Scene Context",
            "",
            scene.name + "_Context.txt",
            "txt"
        );

        if (!string.IsNullOrEmpty(path))
        {
            File.WriteAllText(path, output.ToString());

            Debug.Log("Scene context exported to: " + path);

            EditorUtility.DisplayDialog(
                "Export Complete",
                "Scene context exported successfully.",
                "OK"
            );
        }
    }

    private static void ExportHierarchy(
        GameObject obj, StringBuilder output, int depth)
    {
        string indent = new string(' ', depth * 4);

        output.AppendLine(
            indent + "- " + obj.name +
            (obj.activeInHierarchy ? "" : " [Inactive]")
        );

        foreach (Transform child in obj.transform)
        {
            ExportHierarchy(child.gameObject, output, depth + 1);
        }
    }

    private static void ExportGameObject(
        GameObject obj, StringBuilder output)
    {
        output.AppendLine();
        output.AppendLine("--------------------------------");
        output.AppendLine("GameObject: " + obj.name);
        output.AppendLine("Path: " + GetPath(obj.transform));
        output.AppendLine("Active Self: " + obj.activeSelf);
        output.AppendLine("Active In Hierarchy: " + obj.activeInHierarchy);
        output.AppendLine("Tag: " + obj.tag);
        output.AppendLine("Layer: " + LayerMask.LayerToName(obj.layer));
        output.AppendLine("Components:");

        foreach (Component component in obj.GetComponents<Component>())
        {
            if (component == null)
            {
                output.AppendLine("  - Missing Script");
                continue;
            }

            output.AppendLine();
            output.AppendLine("  - " + component.GetType().Name);

            SerializedObject serializedObject =
            new SerializedObject(component);

            SerializedProperty property =
            serializedObject.GetIterator();

            while (property.NextVisible(true))
            {
                if (property.propertyPath == "m_Script")
                    continue;

                if (property.propertyType ==
                    SerializedPropertyType.Generic)
                    continue;

                output.AppendLine(
                    "      " + property.propertyPath +
                    ": " + GetPropertyValue(property)
                );
            }
        }

        foreach (Transform child in obj.transform)
        {
            ExportGameObject(child.gameObject, output);
        }
    }

    private static string GetPropertyValue(
        SerializedProperty property)
    {
        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer:
                return property.longValue.ToString();

            case SerializedPropertyType.Boolean:
                return property.boolValue.ToString();

            case SerializedPropertyType.Float:
                return property.doubleValue.ToString();

            case SerializedPropertyType.String:
                return property.stringValue;

            case SerializedPropertyType.Color:
                return property.colorValue.ToString();

            case SerializedPropertyType.Vector2:
                return property.vector2Value.ToString();

            case SerializedPropertyType.Vector3:
                return property.vector3Value.ToString();

            case SerializedPropertyType.Vector4:
                return property.vector4Value.ToString();

            case SerializedPropertyType.Rect:
                return property.rectValue.ToString();

            case SerializedPropertyType.Enum:
                int index = property.enumValueIndex;

                if (index >= 0 &&
                    index < property.enumDisplayNames.Length)
                {
                    return property.enumDisplayNames[index];
                }

                return property.intValue.ToString();

            case SerializedPropertyType.ArraySize:
                return property.intValue.ToString();

            case SerializedPropertyType.ObjectReference:
                Object reference = property.objectReferenceValue;

                if (reference == null)
                    return "None";

            if (reference is GameObject go)
                return GetPath(go.transform);

            if (reference is Component comp)
                return GetPath(comp.transform) +
                " (" + comp.GetType().Name + ")";

            string assetPath =
            AssetDatabase.GetAssetPath(reference);

            return reference.name +
            (string.IsNullOrEmpty(assetPath)
            ? ""
            : " [" + assetPath + "]");

            default:
                try
                {
                    return property.boxedValue?.ToString() ?? "None";
                }
                catch
                {
                    return "[" + property.propertyType + "]";
                }
        }
    }

    private static string GetPath(Transform transform)
    {
        if (transform.parent == null)
            return transform.name;

        return GetPath(transform.parent) + "/" + transform.name;
    }
}
