using UnityEngine;
using UnityEngine.AI;

public class Controller : MonoBehaviour
{
    public Pawn pawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void MakeDecisions()
    {
        // Decision-making logic goes here
        if (Input.GetMouseButtonDown(0))
        {
           pawn.SetDestination();
           Debug.Log("Making decisions...");
        }
        pawn.SetAgentDestination();
    }

    // Update is called once per frame
    void Update()
    {
        MakeDecisions();
    }
}
