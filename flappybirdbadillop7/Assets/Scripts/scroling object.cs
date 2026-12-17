using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrolingobject : MonoBehaviour
{
    //create a Rigidbody2D  variable to hold the Rigidbody2D conponent of the object
    private Rigidbody2D rb2d;


  // Start is called before the first frame update
    void Start()
    {
        //get the Rigidbody2D component of the object   
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.velocity = new Vector2(gamecontroller.instance.scrollSpeed, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (gamecontroller.instance.gameOver == true)
        {
            rb2d.velocity = Vector2.zero;
        }
    }
}
