using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPerzonalizados : MonoBehaviour
{

    public float num1;
    public float num2;
    public float resultado1;
    public float resultado2;
    public float resultado3;
    public float resultado4;
    
    // Start is called before the first frame update
    void Start()
    {
        resultado1 = num1 + num2;
        resultado2 = num1 - num2;
        resultado3 = num1*num2;
        resultado4 = num1/num2;
        Debug.Log("El resultado de la suma entre" + num1 + " y " + num2 + " es: " + resultado1);
        Debug.Log("El resultado de la resta entre" + num1 + " y " + num2 + " es: " + resultado2);
        Debug.Log("El resultado de la multiplicacion entre" + num1 + " y " + num2 + " es: " + resultado3);
        Debug.Log("El resultado de la division entre" + num1 + " y " + num2 + " es: " + resultado4);
    }

}
