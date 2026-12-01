using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoTank : MonoBehaviour
{
    public float velocidadeMovimento = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
        {
        if (Keyboard.current == null) return;

        float mover = 0f;
        float girar = 0f;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            mover += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            mover -= 1f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            girar -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            girar += 1f;


        // Deslocamento para a frente/trás na direção local do tanque
        if (!Mathf.Approximately(mover, 0f))
        {
            transform.position += transform.forward * (mover * velocidadeMovimento * Time.deltaTime);
        }
    }
}
