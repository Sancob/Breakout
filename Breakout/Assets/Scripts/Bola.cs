using System.Collections;
using UnityEditor.ShaderGraph.Internal;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bola : MonoBehaviour
{
    public float speed = 5f;
    public float ogSpeed;
    public float speedMultiplier = 1.5f;
    public float duration = 10f;

    public int damage = 1;
    public int ogDamage = 1;
    private bool isGameStarted = false;
    private Coroutine efectoCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ogSpeed = speed;
        ogDamage = damage;

        Vector3 posicionInicial = GameObject.FindGameObjectWithTag("Player").transform.position;
        posicionInicial.y += 3;
        this.transform.position = posicionInicial;
        this.transform.SetParent(GameObject.FindGameObjectWithTag("Player").transform);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetButton("Submit") || Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            if(!isGameStarted)
            {
                isGameStarted = true;
                this.transform.SetParent(null);
                GetComponent<Rigidbody>().linearVelocity = speed * Vector3.up;

            }
        }
    }

    public void ActivarBoostVel()
    {
        if (efectoCoroutine != null)
        {
            StopCoroutine(efectoCoroutine);
        }

        efectoCoroutine = StartCoroutine(BoostTemporal(speedMultiplier, duration));
    }

    virtual public IEnumerator BoostTemporal(float speedMultiplier, float duration)
    {
        speed = ogSpeed * speedMultiplier;
        damage = ogDamage = +1;

        yield return new WaitForSeconds(duration);

        speed = ogSpeed;
        damage = ogDamage;
        efectoCoroutine = null;
    }
}
