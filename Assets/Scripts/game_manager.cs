using UnityEngine;
using UnityEngine.UI;

public class game_manager : MonoBehaviour
{
    public Image[] cuadrados;
    public int monedasRecogidas = 0;
    public Color color_Inicial = Color.gray;
    public Color color_Recogido = Color.white;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void RecogerMonedas()
    {
        if (monedasRecogidas < cuadrados.Length)
        {
            cuadrados[monedasRecogidas].color = color_Recogido;
            monedasRecogidas++;

            Debug.Log("Monedas recogidas: " + monedasRecogidas);
        }
    }

    
}
