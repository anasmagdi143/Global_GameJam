using System.ComponentModel;
using UnityEditor.Animations;
using UnityEngine;

public class heartSystem : MonoBehaviour

{
    public Mask_Logic player;
    public GameObject heart;
    public Transform container;

    private int lastHealth = -1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (lastHealth != player.currentHealth)
        {
            drawHearts();
            lastHealth = player.currentHealth;
        }
        void drawHearts()
        {
            foreach (Transform child in container)
            {
                Destroy (child.gameObject);
            }
            int heartsCount = player.currentHealth / 5;

            for (int i = 0; i < heartsCount; i++)
            {
                Instantiate(heart, container);
            }
        }
    }
}

