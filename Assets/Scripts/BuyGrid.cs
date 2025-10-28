using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyGrid : MonoBehaviour
{
    public static BuyGrid instance;
    public SpriteRenderer grid;
    public bool inArea = false;
    Color grey= new Color(0.5f, 0.5f, 0.5f, 0.1f);
    Color green = new Color(0f,1f,0f,0.2f);
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
    }
    // make the grid fade from light grey to green to indicate that the player is in the buy zone
    public IEnumerator FadeSprite(Color Start, Color End)
    {
        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime;
            grid.color = Color.Lerp(Start, End, timer / 1f);
            yield return null; // Wait for the next frame
        }

        grid.color = End;
    }
    //trigger when walking in and out 
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag != "Player") return;
        StartCoroutine(FadeSprite(grey,green));
        inArea = true;
        Debug.Log("entered");
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag != "Player") return;
        inArea = false;
        StartCoroutine(FadeSprite(green,grey));
        Debug.Log("exit");
    }
}
