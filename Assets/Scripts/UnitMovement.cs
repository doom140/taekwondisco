using UnityEngine;

public class UnitMovement : MonoBehaviour
{

    [Header("Parameters")] 
    [SerializeField] private float moveSpeed = 0.2f;
    
    [Header("Setup")]
    [SerializeField] private Renderer floorPlane;
    
    public enum MoveDir
    {
        Left, 
        Right,
        Up,
        Down
    }
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void MoveRestricted(MoveDir dir)
    {
        switch (dir)
        {
            //case MoveDir.Left:
                
        }
    }

    private float GetPlaneWorldBound(MoveDir dir)
    {
        switch (dir)
        {
            case MoveDir.Left:
                return floorPlane.bounds.center.x - (floorPlane.bounds.size.x / 2);
                break;
            
            default:
                return 0;
        }
    }
}
