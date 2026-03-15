using UnityEngine;

public class buoyancyScript : MonoBehaviour
{
    private float Area; //Variables object will find
    private float Depth;
    private Vector3 surfaceCoords;

    [Header("Variables")]
    [SerializeField] private float densityOfFluid;
    [SerializeField] private float gravity;

    [Space]

    [SerializeField] private Rigidbody rb;

    private bool collidedWithFluid;
    
    //Potential idea?
    //Make the planks increase in density and sink and then rise back up
    //Maybe make a cool bubble shader for the sinking and splashes and all


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Area of the plank is roughly found
        Area = transform.localScale.x * transform.localScale.z;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Once collided with the fluid the plank applies a bouyancy force
        if (collidedWithFluid)
        {
            Depth = surfaceCoords.y - transform.position.y;
            var upwardForce = densityOfFluid * gravity * (Area * Depth);

            rb.AddForce(new Vector3(0, upwardForce, 0));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Once triggering with water the surface cords are found
        if (other.CompareTag("Water"))
        {
            surfaceCoords = transform.position;
            collidedWithFluid = true;
        }
    }
}
