using System;
using UnityEngine;

public class MuestraSuscriptor : MonoBehaviour
{

    MuestraEvento subscriptor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        subscriptor = GetComponent<MuestraEvento>();
        subscriptor.OnSpacePressed += MensajeEscuchadoPorElSubscriptor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void MensajeEscuchadoPorElSubscriptor(object sender, EventArgs e)
    {
        Debug.Log("Mensaje escuchado desde otra clase");
        subscriptor.OnSpacePressed -= MensajeEscuchadoPorElSubscriptor; // Se desuscribe del evento
    }
}
