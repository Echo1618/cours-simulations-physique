using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PressurePlate : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator animator;

    private bool pressed;
    private float pressTime;
    private float pressDuration = 1.5f;

    // Exercice 1.3: d�commentez ce code
    public void OnPointerClick(PointerEventData eventData)
    {
        PressAndRelease();
    }

    private void PressAndRelease()
    {
        StartCoroutine(RefreshCoroutine());
    }

    IEnumerator RefreshCoroutine()
    {
        yield return new WaitForSeconds(pressDuration);
        animator.SetBool("Pressed", false);
    }


    // Exercice 1.2: d�commentez ce code
    public void OnPointerEnter(PointerEventData eventData)
    {
        //  animator.SetBool("Pressed", true);
    }

    // Exercice 1.2: d�commentez ce code
    public void OnPointerExit(PointerEventData eventData)
    {
        //animator.SetBool("Pressed", false);
    }
}
