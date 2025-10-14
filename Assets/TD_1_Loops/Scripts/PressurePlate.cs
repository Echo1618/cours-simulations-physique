using UnityEngine;
using UnityEngine.EventSystems;

public class PressurePlate : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator animator;

    private bool pressed;
    private float pressTime;
    private float pressDuration = 1.5f;

    // Exercice 1.3: décommentez ce code
    public void OnPointerClick(PointerEventData eventData)
    {
        //PressAndRelease();
    }

    private void PressAndRelease()
    {
        pressed = true;
        pressTime = Time.time;
        animator.SetBool("Pressed", true);
    }

    void Update()
    {
        if (pressed)
        {
            if (Time.time > pressTime + pressDuration)
            {
                pressed = false;
                animator.SetBool("Pressed", false);
            }
        }
    }


    // Exercice 1.2: décommentez ce code
    public void OnPointerEnter(PointerEventData eventData)
    {
        //animator.SetBool("Pressed", true);
    }

    // Exercice 1.2: décommentez ce code
    public void OnPointerExit(PointerEventData eventData)
    {
        //animator.SetBool("Pressed", false);
    }
}
