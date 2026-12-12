using System;
using UnityEngine;

public class MuestraEvento : MonoBehaviour
{
    public event EventHandler OnSpacePressed;
    public UnityEngine.Events.UnityEvent myUnityEvent; // Se declara el evento de Unity

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnSpacePressed += EventoEscuchado; // Se suscribe al evento
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            OnSpacePressed?.Invoke(this, EventArgs.Empty); // Se coloca el nombre + ? para verificar que no sea nulo, lo que va después es en caso de que no lo sea.
            myUnityEvent?.Invoke();
        }
    }

    public void EventoEscuchado(object sender, EventArgs e)
    {
        Debug.Log("Evento escuchado");
    }

    public void UnityEventDisparado()
    {
        Debug.Log("Evento de Unity disparado");
    }
}
