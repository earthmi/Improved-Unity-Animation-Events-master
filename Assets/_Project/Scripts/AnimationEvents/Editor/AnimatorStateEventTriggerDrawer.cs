#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(AnimatorStateEventTrigger))]
public class AnimatorStateEventTriggerDrawer : PropertyDrawer
{
    // public AnimatorStateEventTriggerDrawer()
    // {
    //     Debug.Log($"hello");
    // }
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // base.OnGUI(position,property,label);
        EditorGUI.BeginProperty(position, label, property);
        
        // 计算各个字段的位置
        // float buttonWidth = 60f;
        float fieldSpacing = 2f;
        
        Rect eventNameRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        Rect triggerTimeRect = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + fieldSpacing, position.width, EditorGUIUtility.singleLineHeight);
        Rect buttonRect = new Rect(position.x, position.y+EditorGUIUtility.singleLineHeight*2 + fieldSpacing*2, position.width, EditorGUIUtility.singleLineHeight);
        
        // 绘制字段
        SerializedProperty eventNameProp = property.FindPropertyRelative("eventName");
        SerializedProperty triggerTimeProp = property.FindPropertyRelative("triggerTime");
        
        EditorGUI.PropertyField(eventNameRect, eventNameProp, GUIContent.none);
        EditorGUI.PropertyField(triggerTimeRect, triggerTimeProp, GUIContent.none);
        object targetObject = GetTargetObject(property);
        if (targetObject is AnimatorStateEventTrigger trigger)
        {
            if (GUI.Button(buttonRect,trigger.isPreviewing ? "StopPreview": "Preview"))
            {
                trigger.isPreviewing = !trigger.isPreviewing;
                trigger.onPreviewClick?.Invoke(trigger);
            }
        }
        // 绘制按钮

        
        EditorGUI.EndProperty();
    }
    
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 3 + 6f; // 两个字段高度 + 间距
    }
    
    private object GetTargetObject(SerializedProperty property)
    {
        string path = property.propertyPath;
        object obj = property.serializedObject.targetObject;
        string[] elements = path.Split('.');
        string targetFieldName = elements[0];
        foreach (string element in elements)
        {
            if (element.Contains("["))
            {
                // 处理数组
                // string elementName = element.Substring(0, element.IndexOf("["));
                int index = int.Parse(element.Substring(element.IndexOf("[")).Replace("[", "").Replace("]", ""));
                obj = GetValue(obj, targetFieldName, index);
            }
        }
        return obj;
    }
    
    private object GetValue(object source, string name, int index = -1)
    {
        if (source == null) return null;
        
        System.Type type = source.GetType();
        
        if (index >= 0)
        {
            // 数组或列表
            System.Collections.IEnumerable enumerable = type.GetField(name).GetValue(source) as System.Collections.IEnumerable;
            if (enumerable != null)
            {
                System.Collections.IEnumerator enumerator = enumerable.GetEnumerator();
                int currentIndex = 0;
                while (enumerator.MoveNext())
                {
                    if (currentIndex == index)
                    {
                        return enumerator.Current;
                    }
                    currentIndex++;
                }
            }
            return null;
        }
        else
        {
            return type.GetField(name).GetValue(source);
        }
    }
}
#endif