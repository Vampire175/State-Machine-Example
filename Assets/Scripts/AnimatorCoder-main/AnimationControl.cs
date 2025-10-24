using UnityEngine;
using SHG.AnimatorCoder;

public class AnimationControl : AnimatorCoder
{
    public static AnimationControl instance;
    
    private void Awake()
    {
        instance = this;
        Initialize();
    }
    

    public override void DefaultAnimation(int layer=0)
    {
        PlayAnimation(new(Animations.IDLE));
    }

    public void PlayAnimation(AnimationData data){
        Play(data);
    }
}
