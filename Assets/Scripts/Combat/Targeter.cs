using System.Collections.Generic;
using UnityEngine;

public class Targeter : MonoBehaviour
{
    [SerializeField] private float targetingRange = 10f;
    
    private List<Target> targets = new List<Target>();
    public Target CurrentTarget { get; private set; }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Target>(out Target target)) return;
        
        targets.Add(target);
        target.OnDestroyed += RemoveTarget;
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<Target>(out Target target)) return;
        
        RemoveTarget(target);
    }
    
    public bool SelectTarget()
    {
        if (targets.Count == 0)
        {
            CurrentTarget = null;
            return false;
        }
        
        Target closestTarget = null;
        float closestDistance = Mathf.Infinity;
        
        foreach (Target target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target;
            }
        }
        
        CurrentTarget = closestTarget;
        return CurrentTarget != null;
    }
    
    public void Cancel()
    {
        CurrentTarget = null;
    }
    
    private void RemoveTarget(Target target)
    {
        if (CurrentTarget == target)
        {
            CurrentTarget = null;
        }
        
        target.OnDestroyed -= RemoveTarget;
        targets.Remove(target);
    }
}
