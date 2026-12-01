using UnityEngine;
using UnityEngine.InputSystem;

public class girarTorreTank : MonoBehaviour
{
    public Transform torre;
    public float giroSpeed = 90f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
