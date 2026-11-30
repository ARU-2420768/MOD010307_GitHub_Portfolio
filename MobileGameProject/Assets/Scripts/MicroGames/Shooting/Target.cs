using UnityEngine;

public class Target : MonoBehaviour
{


    private TargetState targetState = TargetState.Open;
    public TargetState _TargetState => targetState;
    
    
    public void ChangeTargetState(TargetState state)
    {
        targetState = state;
    }
 
    
}
