using UnityEngine;
using UnityEngine.UI;

public class Clilker : MonoBehaviour
{
    public Text moneyText;
    public double money = 0;
    public double koefmoney = 1;
    public void ButtonClic()
    {
        money = (money + koefmoney);
        string s_money = money.ToString();
        Conventer(money, moneyText);
        //moneyText.text = s_money;
    }
    public void Conventer(double number,Text text)
    {
        double remains = number;
        double toviev = number;
        if(toviev<1000)
        {
            toviev = (int)toviev;
            text.text = toviev.ToString();
        }
        else if (toviev >= 1000000)
        {
            toviev = (int)(toviev / 1000000);
            remains = (int)((remains % 1000000) / 100000);
            Debug.Log(toviev);
            text.text = toviev.ToString()+","+remains + "M";
        }
        else if(toviev >= 1000)
        {
            toviev= (int)(toviev / 1000);
            remains = (int)(remains % 1000) / 100;
            Debug.Log(toviev);
            text.text = toviev.ToString() +"," + remains.ToString() + "K";
        }
        
    }
}
