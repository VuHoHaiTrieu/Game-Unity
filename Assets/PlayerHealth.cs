using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 5;
    private int currentHP;

    public GameObject gameOverUI;

    void Start()
    {
        currentHP = maxHP;
        gameOverUI.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        Debug.Log("Player bị trừ máu! HP còn: " + currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player chết!");
        gameOverUI.SetActive(true);
        Destroy(gameObject);
    }
}
