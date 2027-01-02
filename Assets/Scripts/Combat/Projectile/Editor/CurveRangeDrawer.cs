using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(CurveRangeAttribute))]
public class CurveRangeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.AnimationCurve)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        CurveRangeAttribute curveRange = (CurveRangeAttribute)attribute;
        EditorGUI.CurveField(position, property, Color.green, curveRange.Range, label);
    }
}