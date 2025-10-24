using UnityEngine;
using SHG.AnimatorCoder;
using System.Collections;
using System;

public class Idle : BaseState
{
    private GameObject enemy;
    private AnimationControl animationControl;


    public override void EnterState(StateManager state)
    {
        enemy = GameObject.FindGameObjectWithTag("Enemy");
        animationControl=enemy.GetComponent<AnimationControl>();
        animationControl.PlayAnimation(new(Animations.IDLE));
        Debug.Log("Entered Idle State");
        
    }

    public override void UpdateState(StateManager state)
    {
        if (state.idleTimeOver)
        {
            Debug.Log("Idle time over, switching to Run State");
            Changestate(state);
        }
    }

    private void Changestate(StateManager state)
    {
        state.SwitchState(state.run);
    }

    #region unused
    public override void ExitState(StateManager state)
    {
        
    }
    
    #endregion

}
