using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class AnimatorStateEventTrigger
{
    public string eventName;
    [Range(0f, 1f)] public float triggerTime;
    public bool hasTriggered;
    public float lastTriggerTime=-1;

    public bool isPreviewing;
    public Action<AnimatorStateEventTrigger> onPreviewClick;
}
public class AnimationEventStateBehaviour : StateMachineBehaviour
{
    [SerializeField] public List<AnimatorStateEventTrigger> eventTriggers;
    public Action onEventTriggersChange;
    // public string eventName;
    // [Range(0f, 1f)] public float triggerTime;
    // bool hasTriggered;
    AnimationEventReceiver receiver;
    private float _lastTriggerTime=-1;

    private int _triggersCount;
    
    private void OnEnable()
    {
        _triggersCount = eventTriggers.Count;
    }

    private void OnValidate()
    {
        if (_triggersCount == eventTriggers.Count)
        {
            return;
        }
        _triggersCount = eventTriggers.Count;
        onEventTriggersChange?.Invoke();
        // eventTriggersHash = eventTriggersHash.GetHashCode();
        // Debug.Log($"修改了AnimationEventStateBehaviour内容:{eventTriggers.GetHashCode()}");
    }

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        foreach (var VARIABLE in eventTriggers)
        {
            VARIABLE.hasTriggered = false;
        }
        receiver = animator.GetComponent<AnimationEventReceiver>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        
        
        float currentTime = stateInfo.normalizedTime % 1f;

        foreach (var eventTrigger in eventTriggers)
        {
            if (eventTrigger.hasTriggered && eventTrigger.lastTriggerTime> currentTime)
            {
                eventTrigger.hasTriggered = false;
            }
            // Debug.Log($"stateInfo.normalizedTime{stateInfo.normalizedTime},currentTime:{currentTime}");
            if (!eventTrigger.hasTriggered && currentTime >= eventTrigger.triggerTime) {
                NotifyReceiver(animator,eventTrigger);
                eventTrigger.hasTriggered = true;
                eventTrigger.lastTriggerTime = currentTime;
            }
        }
        // if (hasTriggered && _lastTriggerTime> currentTime)
        // {
        //     hasTriggered = false;
        // }
        // // Debug.Log($"stateInfo.normalizedTime{stateInfo.normalizedTime},currentTime:{currentTime}");
        // if (!hasTriggered && currentTime >= triggerTime) {
        //     NotifyReceiver(animator);
        //     hasTriggered = true;
        //     _lastTriggerTime = currentTime;
        // }
    }

    void NotifyReceiver(Animator animator,AnimatorStateEventTrigger trigger) {
        if (receiver != null) {
            receiver.OnAnimationEventTriggered(trigger.eventName);
        }
    }
}
