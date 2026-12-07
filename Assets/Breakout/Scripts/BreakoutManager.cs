using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    public int count = 10;
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;

    [Header("brick array vars")]
    public Vector2 brickArrayBounds = Vector2.one;
    public Vector2 brickArrayPadding = Vector2.zero;
    public Transform leftWall, rightWall, topWall;

    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;
        float xLength = Mathf.Abs(leftWall.position.x - rightWall.position.x);
        xLength -= leftWall.localScale.x;
        //find the xScale of the brickPrefab
        float xScale = BrickPrefab.transform.localScale.x;
        float yScale = BrickPrefab.transform.localScale.y;
        //this line of code does a couple of things
        //first, we're just finding the number of bricks that fits into xLength by dividing xLength by xScale
        //THEN we are using a rounding function (Mathf.Floor) to find the nearest int that is LESS THAN (xLentgh)
        //finally we're casting to an int using the (int) shorthand
        int xCount = (int)Mathf.Floor(xLength / xScale);
        //we can use a for loop to spawn all of our bricks at once more efficiently
        for(int i = 0; i < xCount; i++)
        {
            for(int j = 0; j < brickArrayBounds.y; j++)
            {
                //inside the loop we simply instantiate for each new index i value
                //for now we're just generating a random position for each one
                float xPos = (i * xScale) + (i * brickArrayPadding.x);
                float yPos = (j * yScale) + (j * brickArrayPadding.y);
                BrickController b = Instantiate(BrickPrefab, new Vector3(xPos, yPos, 0), Quaternion.identity);
            }
        }

        //This is the code for spawning bricks. It's not very good.
        //How could we make this spawn lots of bricks more efficiently?
        Instantiate(BrickPrefab, new Vector3(0, 1, 0), Quaternion.identity);
        Instantiate(BrickPrefab, new Vector3(0, 1.5f, 0), Quaternion.identity);
    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


    
}
