using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class S_Shop : MonoBehaviour
{
    //public Animator shopAnim;
    //public Text t_priceAutoClic;
    public Text t_priceClic;
    public Text t_priceAuto;
    Clilker s_clicker;
    public Animator Shop;
    private bool ShopisOpen;
    private string SHOP = "ShopOpen";
    private double price = 10;
    private double autoprice = 5;
    private double time = 50;
    bool b_isBuyAutoClick = false;
    private double autoclikckoef = 1;

    public void AutoClic()
    {
        s_clicker.Conventer(autoprice, t_priceAuto);
        if(s_clicker.money>=autoprice)
        {
            s_clicker.money = (s_clicker.money - autoprice);
            autoprice = (autoprice * 1.5f);
            b_isBuyAutoClick=true;
            s_clicker.Conventer(s_clicker.money, s_clicker.moneyText);
            s_clicker.Conventer(autoprice, t_priceAuto);
            autoclikckoef = autoclikckoef * 1.3f;

        }
    }
    private void FixedUpdate()
    {
        if (b_isBuyAutoClick)
        {
            if (time > 0)
            {
                time -= 1;
            }
            else
            {
                time = 50;
                s_clicker.money = (s_clicker.money + autoclikckoef);
                s_clicker.Conventer(s_clicker.money, s_clicker.moneyText);
                //s_clicker.moneyText.text = s_clicker.money.ToString();
                Debug.Log("Done");
            }
        }
    }
    private void Start()
    {
        t_priceAuto.text = autoprice.ToString();
        t_priceClic.text = price.ToString();
        s_clicker = GetComponent<Clilker>();
    }
    public void ClickKoef()
    {
        
        int countClikKoef = 0;
        countClikKoef++;
        
        double koef = 1.0f;
        s_clicker.Conventer(price, t_priceClic);

        if (s_clicker.money>=price)
        {
            s_clicker.money = (s_clicker.money - price);
            s_clicker.koefmoney = (s_clicker.koefmoney * 1.2f);
            koef = koef * 1.4f;
            s_clicker.Conventer(s_clicker.money, s_clicker.moneyText);
            price = (price * koef);
            s_clicker.Conventer(price, t_priceClic);
        }
    }
    public void AnimShop()
    {
        if(!ShopisOpen)
        {
            Shop.SetBool(SHOP,true);
            ShopisOpen = true;
        }
        else
        {
            Shop.SetBool(SHOP, false);
            ShopisOpen = false;
        }

    }
}
