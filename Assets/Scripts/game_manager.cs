using UnityEngine;
using UnityEngine.UI;

public class game_manager : MonoBehaviour
{
    public Image[] cuadrados;
    public GameObject coinscounter;
    public int monedasRecogidas;
    public int coinscollected;

    
    
    
  public void collectcoin()
    {
     coinscounter.transform.GetChild(coinscollected).GetComponent<Image>().color = Color.white;
        coinscollected++;
    }
        
    
}
