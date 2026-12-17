using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static UnityEditor.Rendering.FilterWindow;

[CustomEditor(typeof(AudioSourceSequence))]
public class AudioSourceSequenceEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty audioEvents = serializedObject.FindProperty("audioEvents");

        EditorGUILayout.LabelField("Audio Events", EditorStyles.boldLabel);

        SerializedProperty audioSourceSerialized = serializedObject.FindProperty("audioSource");
        EditorGUILayout.PropertyField(audioSourceSerialized, true);

        for (int i = 0; i < audioEvents.arraySize; i++)
        {
            SerializedProperty element = audioEvents.GetArrayElementAtIndex(i);

            EditorGUILayout.BeginVertical("box");

            NameElement(element);

            //EditorGUILayout.PropertyField(element, true);



            if (GUILayout.Button("Remove"))
            {
                audioEvents.DeleteArrayElementAtIndex(i);
                break;
            }

            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("+ Add Audio Event"))
        {
            ShowModuloMenu();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void ShowModuloMenu()
    {
        GenericMenu menu = new GenericMenu();

        var types = TypeCache.GetTypesDerivedFrom<AudioSourceEvent>().Where(t => !t.IsAbstract && !t.IsGenericType && t.IsSerializable);

        foreach (Type type in types)
        {
            menu.AddItem(new GUIContent(type.Name), false, () => AddAudioEvent(type));
        }

        menu.ShowAsContext();
    }

    private void AddAudioEvent(Type type)
    {
        serializedObject.Update();

        SerializedProperty audioEventsSerialized = serializedObject.FindProperty("audioEvents");

        int index = audioEventsSerialized.arraySize;

        audioEventsSerialized.InsertArrayElementAtIndex(index);

        SerializedProperty element = audioEventsSerialized.GetArrayElementAtIndex(index);

        element.managedReferenceValue = Activator.CreateInstance(type);

        serializedObject.ApplyModifiedProperties();
    }

    void NameElement(SerializedProperty element)
    {
        string elementName = "Missing Type";

        if (element.managedReferenceValue != null)
        {
            elementName = element.managedReferenceValue.GetType().Name;
        }

        element.isExpanded = EditorGUILayout.Foldout(
            element.isExpanded,
            elementName,
            true
        );

        if (element.isExpanded)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(element, GUIContent.none, true);
            EditorGUI.indentLevel--;
        }
    }
}
