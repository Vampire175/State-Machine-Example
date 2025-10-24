using UnityEngine;
using SHG.AnimatorCoder;

public class Run : BaseState
{
    private GameObject enemy;
    private AnimationControl animationControl;
    public override void EnterState(StateManager state)
    {
        enemy = GameObject.FindGameObjectWithTag("Enemy");
        animationControl = enemy.GetComponent<AnimationControl>();
        Debug.Log("Entered Run State");
    }

   
    public override void UpdateState(StateManager state)
    {
        animationControl.PlayAnimation(new(Animations.RUN));
    }

    #region unused
    public override void ExitState(StateManager state)
    {

    }

    #endregion
}
