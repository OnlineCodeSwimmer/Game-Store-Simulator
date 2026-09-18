using GLTFast.Schema;
using UnityEngine;

public class CardBoardBox : MonoBehaviour
{
    //Size
    public Vector3 orignalSize;

    //Component
    protected Animator animator;


    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        ResetToClosedState();
    }


    public void OpenBox(bool needOpen)
    {
        animator.SetBool("Open", needOpen);
    }


    private void ResetToClosedState()
    {
        OpenBox(false);
        animator.Play("Base Layer.Cardboard Box Close", 0, 1f);
        animator.Update(0f);
    }
}
