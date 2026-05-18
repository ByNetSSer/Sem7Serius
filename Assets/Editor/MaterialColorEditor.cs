using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SkinnedMaterialColorEditor : EditorWindow
{
    public List<GameObject> objetosConSkin = new List<GameObject>();
    public Color nuevoColor = Color.white;

    [MenuItem("Tools/Cambiar color de materiales (SkinnedMeshRenderer)")]
    public static void ShowWindow()
    {
        GetWindow<SkinnedMaterialColorEditor>("Cambiar color (Skinned)");
    }

    void OnGUI()
    {
        GUILayout.Label("Editor de materiales de SkinnedMeshRenderer", EditorStyles.boldLabel);
        nuevoColor = EditorGUILayout.ColorField("Nuevo color:", nuevoColor);

        SerializedObject so = new SerializedObject(this);
        SerializedProperty objetosProperty = so.FindProperty("objetosConSkin");
        EditorGUILayout.PropertyField(objetosProperty, true);
        so.ApplyModifiedProperties();

        if (GUILayout.Button("Aplicar color a materiales"))
        {
            CambiarColorSkinned();
        }
    }

    void CambiarColorSkinned()
    {
        if (objetosConSkin == null || objetosConSkin.Count == 0)
        {
            Debug.LogWarning("No se han asignado GameObjects.");
            return;
        }

        foreach (GameObject go in objetosConSkin)
        {
            if (go == null) continue;

            SkinnedMeshRenderer smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr != null)
            {
                Material mat = smr.sharedMaterial;
                if (mat != null && mat.HasProperty("_Color"))
                {
                    Undo.RecordObject(mat, "Cambiar color del material");
                    mat.color = nuevoColor;
                    EditorUtility.SetDirty(mat);
                    Debug.Log($"Color cambiado en: {go.name}");
                }
                else
                {
                    Debug.LogWarning($"El GameObject {go.name} no tiene un material con propiedad _Color.");
                }
            }
            else
            {
                Debug.LogWarning($"No se encontró SkinnedMeshRenderer en {go.name}.");
            }
        }

        Debug.Log("Proceso completado.");
    }
}
