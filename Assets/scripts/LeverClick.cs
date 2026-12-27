using UnityEngine;

public class LeverClick : MonoBehaviour
{
    public spin slotGame;

    private void OnMouseDown()
    {
        slotGame.TrySpin();
    }
}
