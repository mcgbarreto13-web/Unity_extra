using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Cherry))]
public class CherryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        Cherry myTarget = (Cherry)target;
        myTarget.cherryPrefab = (GameObject)EditorGUILayout.ObjectField(myTarget.cherryPrefab, typeof(GameObject), true);
        myTarget.sweetness = EditorGUILayout.IntField("doçura", myTarget.sweetness);
        myTarget.redness = EditorGUILayout.IntField("cor", myTarget.redness);

        EditorGUILayout.LabelField("saborzinho", myTarget.Taste.ToString());

        EditorGUILayout.HelpBox("Será que a cereja está boa?", MessageType.Info);

        if(myTarget.Taste < 50)
        {
            EditorGUILayout.HelpBox("Eca, que cereja ruim!", MessageType.Error);
        }

        if(GUILayout.Button("grow cherry"))
        {
            myTarget.CreateCherry();
        }
    
    }
}
