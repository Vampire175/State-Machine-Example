using Unity.VisualScripting;
using UnityEngine;

public class StateManager : MonoBehaviour
{
    BaseState currentState;
    public Run run=new Run();
    public bool idleTimeOver=false;
    Idle idle=new Idle();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState=idle;
        currentState.EnterState(this);
    }

    

    public void SwitchState(BaseState state)
    {
        currentState=state;
        state.EnterState(this);
    }

    private void Update()
    {
        Invoke("IdleTimeOver",5f);
        currentState.UpdateState(this);
    }

    private void IdleTimeOver()
    {
           idleTimeOver=true;
    }
}
