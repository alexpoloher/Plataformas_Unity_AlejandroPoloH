using UnityEngine;

public class GreenJeansController : MovementController
{
    //Enemigo de clase
    // Update is called once per frame
    protected override void Update()
    {
        desiredMove = Vector2.left;
        base.Update();
    }
}
