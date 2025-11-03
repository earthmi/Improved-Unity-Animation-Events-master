    using UnityEngine;

    [UnityEditor.CustomEditor(typeof(AnimatorStateEventTrigger))]
    public class AnimationStateEventEditor:UnityEditor.Editor
    {
        public override void OnInspectorGUI() {
            DrawDefaultInspector();

            if (GUILayout.Button("testBtn"))
            {
                
            }
        }
    }
