using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Ejercicio_1_3 : MonoBehaviour
{

    public TMP_InputField input_Num1;
    public TMP_InputField input_Num2;
    public TextMeshProUGUI txt_Resultado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlusNumbers (){
        int parseNum1 = int.Parse(input_Num1.text);
        int parseNum2 = int.Parse(input_Num2.text);
        int suma = parseNum1 + parseNum2;
        string resultado = (suma).ToString();
    if (suma > 0 ){
      txt_Resultado.text = "El resultado es " + resultado;
    }else {
        txt_Resultado.text = "ERROR";
    }
    }
}
