using Minerva.Module;
using UnityEditor;
using UnityEngine;

namespace Amlos.Editor
{
    [CustomPropertyDrawer(typeof(TemporaryAttribute))]
    public class TemporaryAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            Debug.LogWarning($"Warning: {label.text} is a temporary solution only, the perminant solution has not yet be implemented yet.");
            EditorGUI.PropertyField(position, property, label);
        }
    }
}