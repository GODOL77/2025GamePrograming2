using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameBehavior : MonoBehaviour
{
    private int _enemiesLeft = 10;
    private int _playerHP = 3;
    public int _bullets = 10;
    public int _money = 0;
    private bool isShopOpen = false;
    public GameObject Shop;
    public TMP_Text HealthText;
    public TMP_Text ItemText;
    public TMP_Text BulletsText;
    public TMP_Text ProgressText;
    public TMP_Text MoneyText;
    public Button WinButton;
    public Button LossButton;
    public Button ShopOpen;
    public Button BulletBuy;
    public Button HealthBuy;

    public int Enemies
    {
        get { return _enemiesLeft; }

        set
        {
            _enemiesLeft = value;
            ItemText.text = "Enemies : " + Enemies;
            if (_enemiesLeft == 0)
            {
                ProgressText.text = "You've found all the items!";
                WinButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
                UpdateScene("You've kill all the enemies!");
            }
            Debug.LogFormat("Items : {0}", _enemiesLeft);
        }
    }

    public int HP
    {
        get { return _playerHP; }

        set
        {
            _playerHP = value;
            HealthText.text = "Health : " + HP;

            if (_playerHP <= 0)
            {
                ProgressText.text = "You want another life with that?";
                LossButton.gameObject.SetActive(true);
                UpdateScene("You want another life with that?");
                Time.timeScale = 0;
            }
            else
            {
                ProgressText.text = "Ouch... that's got hurt.";
            }
            Debug.LogFormat("Lives : {0}", _playerHP);
        }
    }

    public int Bullets
    {
        get { return _bullets; }

        set
        {
            _bullets = value;
            BulletsText.text = "Bullets : " + Bullets;
        }
    }

    public int Money
    {
        get { return _money; }

        set
        {
            _money = value;
            MoneyText.text = "Money : " + Money;
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

    public void UpdateScene(string updatedText)
    {
        ProgressText. text = updatedText;
        Time.timeScale = 0f;
    }

    public void ClickShop()
    {
        PlayerBehavior player = FindAnyObjectByType<PlayerBehavior>();

        if (!isShopOpen)
        {
            // Shop 열기
            Shop.SetActive(true);
            isShopOpen = true;

            // ★ FPS 입력 멈추고 커서 보이기
            player.SetCursorMode(true);
        }
        else
        {
            // Shop 닫기
            Shop.SetActive(false);
            isShopOpen = false;

            // ★ FPS 모드 복귀
            player.SetCursorMode(false);
        }
    }

public void BuyBullet()
    {
        if (_money >= 10)
        {
            _money -= 10;
            _bullets += 10;
            MoneyText.text = "Money : " + _money;
            BulletsText.text = "Bullets : " + _bullets;
        }
        else
        {
            Debug.Log("Not enough money to buy bullets");
        }
}

public void BuyHealth()
{
    if (_money >= 100)
    {
        _money -= 100;
        _playerHP += 1;
        MoneyText.text = "Money : " + _money;
        HealthText.text = "Health : " + _playerHP;
    }
    else
    {
        Debug.Log("Not enough money to buy health");
    }
}

    // Start is called before the first frame update
    void Start()
    {
        ItemText.text += _enemiesLeft;
        HealthText.text += _playerHP;
        BulletsText.text += _bullets;
        MoneyText.text += _money;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
