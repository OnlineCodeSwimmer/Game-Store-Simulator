using UnityEngine;

public class GameManager : MonoBehaviour
{
   public static GameManager instance;
    //Player
    public PlayerController playerController;


    //NormalUI
    public Canvas hud;
    public Canvas boxInformationHUD;

    //Check Out
    public Checkout checkOut;

    //Customer Desire Growth Switch
    public bool enableDesireByDay = true;
    private void Awake()
    {
        instance = this; 
    }
}
