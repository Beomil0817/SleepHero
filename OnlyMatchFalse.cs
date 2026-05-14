using UnityEngine;

public class OnlyMatchFalse : MonoBehaviour
{
    public float self_False_T;

    private void OnEnable()
    {
        Invoke("Delay_False", self_False_T);
    }

    void Delay_False()
    {
        gameObject.SetActive(false);
    }
}
