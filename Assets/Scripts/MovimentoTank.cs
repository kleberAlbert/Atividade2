using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentoTank : MonoBehaviour
{
    public float velocidadeMovimento = 5f;
    public Transform torre;
    public float giroSpeed = 90f;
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


        if (!Mathf.Approximately(mover, 0f))
        {
            transform.position += transform.forward * (mover * velocidadeMovimento * Time.deltaTime);
        }
        if (!Mathf.Approximately(girar, 0f))
        {
            transform.position += transform.right * (girar * velocidadeMovimento * Time.deltaTime);
        }
        float direcao = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.isPressed)
            {
                direcao = -1f;
            }
            else if (Keyboard.current.eKey.isPressed)
            {
                direcao = 1f;
            }
        }
        if (Mathf.Approximately(direcao, 0f)) return;

        float angulo = direcao * giroSpeed * Time.deltaTime;

        Quaternion rotacaoAdicional = Quaternion.AngleAxis(angulo, Vector3.forward);

        torre.localRotation = torre.localRotation * rotacaoAdicional;
    }
}
