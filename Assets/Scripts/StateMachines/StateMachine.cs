using UnityEngine;

public abstract class StateMachine : MonoBehaviour
{
    protected State activeState;

    protected void Update()
    {
        if (activeState != null)
        {
            activeState.Tick(Time.deltaTime);
        }
    }

    public void SwitchState(State nextState)
    {
        if (activeState != null)
        {
            activeState.Exit();
        }

        activeState = nextState;
        activeState.Enter();
    }
}
