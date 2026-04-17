using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{

    public int numeroEntero = 4;
    public float numeroDecimal = 1;
    public string texto = "Hola Mundo";
    public bool si_O_No = true;

    // Start is called before the first frame update
    void Start()
    {
      Debug.Log(numeroEntero);
      Debug.Log(numeroDecimal);
      Debug.Log(texto);
      Debug.Log(si_O_No);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
