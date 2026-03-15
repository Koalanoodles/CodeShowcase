using UnityEngine;

public class repeatHillScript : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField] private Vector3 EndPos; // Where hills finish their loop
    [SerializeField] private Vector3 StartPos; // Where the hills will spawn from once completing a loop

    [SerializeField] private float speed;

    // Update is called once per frame
    void Update()
    {
        //Checks if the hills are close to the end position
        if (Vector3.Distance(transform.position, EndPos) <= 0.5f)
        {
            //Place the hill at the start position
            transform.position = StartPos;
        }

        //Move the hill closer to the end position
        transform.Translate(new Vector3(speed, 0, 0));
    }
}
