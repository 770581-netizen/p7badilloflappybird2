using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gamecontroller : MonoBehaviour {

    public static gamecontroller instance;
    public GameObject gameOverText;
    public bool  gameOver = false;

    // Start is called before the first frame update
    void awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
        {

        }
    }
    private void OnDestroy()
    {
        Destroy (gameObject);
    }
    // Update is called once per frame
    void Update() {

    }

    public void BirdDied() 

    {
        gameOverText.SetActive(true);
        gameOver = true;
    }
}
