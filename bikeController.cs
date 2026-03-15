using System.Threading;
using System.Timers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class bikeController : MonoBehaviour
{
    //Inputs
    private InputAction pedalInput;
    private InputAction steerInput;
    private InputAction RestartInput;

    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontWheel;
    [SerializeField] private WheelCollider backWheel;



    [Header("Bike Variables")]
    [SerializeField] private float MotorForce;
    [SerializeField] private float BrakingForce;

    [Space]

    [SerializeField] private float maxSteerAngle;

    //Value of the inputs
    private float pedalInp;
    private float steerInp;

    private float currentSteer;
    private float t;
    [SerializeField] private float steerMaxTime;

    [Space]

    [Header("Checkpoints")]
    [SerializeField] private checkpointSystem[] checkpoints;
    [SerializeField] private Animator checkpointTextAnim;

    [SerializeField] private bool useCheckpoints;

    //Check to make sure restarting only happens once
    private bool restarted = false;

    [Space]

    [Header("Animations")]
    [SerializeField] private Animator anim;

    [SerializeField] private float IdleTimer;
    [SerializeField] private float IdleTimeMin;
    [SerializeField] private float IdleTimeMax;

    [Space]
    [Header("Mouse")]
    [SerializeField] private bool hideMouse = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Getting reference to the inputs from the Input Action
        pedalInput = InputSystem.actions.FindAction("Pedal");
        steerInput = InputSystem.actions.FindAction("Steer");
        RestartInput = InputSystem.actions.FindAction("Restart");

        //Assigning the restart function when pressing the button
        RestartInput.performed += RestartInput_performed;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        //Handling checkpoints
        if (useCheckpoints)
        {
            //Placing player in the checkpoint position
            transform.position = checkpoints[PlayerPrefs.GetInt("Checkpoint")].checkpointPos;
            transform.rotation = Quaternion.Euler(checkpoints[PlayerPrefs.GetInt("Checkpoint")].checkpointRot);
            Destroy(checkpoints[PlayerPrefs.GetInt("Checkpoint")]);

            //Add system to make sure things that happened before stay after restart ex. gate opening and boss dying
        }
        else
        {
            transform.position = checkpoints[0].checkpointPos;
            transform.rotation = Quaternion.Euler(checkpoints[0].checkpointRot);
        }

        IdleTimer = Random.Range(IdleTimeMin, IdleTimeMax);

        if (hideMouse)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void RestartInput_performed(InputAction.CallbackContext obj)
    {
        Die();
    }

    // Update is called once per frame
    void Update()
    {
        //Reading the value of the inputs
        pedalInp = pedalInput.ReadValue<float>();
        steerInp = steerInput.ReadValue<float>();

        //Making the tyres slowly turn to place when holding down the steer button
        if (steerInput.WasPressedThisFrame())
        {
            t = 0;
        }

        //Die if you go lower than the death plane
        if(transform.position.y < 20)
        {
            Die();
        }

        //Playing a move animation depending on the movement.
        anim.SetFloat("speed", frontWheel.motorTorque);

        //Idle animation plays once a while when the bike isn't moving
        if(frontWheel.motorTorque == 0)
        {
            if(IdleTimer <= 0)
            {
                if(anim.GetInteger("randIdle") == -1)
                {
                    anim.SetInteger("randIdle", Random.Range(0, 3));
                }
                else
                {
                    anim.SetInteger("randIdle", -1);
                    IdleTimer = Random.Range(IdleTimeMin, IdleTimeMax);
                }
            }
            else
            {
                IdleTimer -= Time.deltaTime;
            }
        }
    }

    private void FixedUpdate()
    {
        //Applying a force on the wheels
        frontWheel.motorTorque = pedalInp * MotorForce;
        backWheel.motorTorque = pedalInp * MotorForce;

        frontWheel.brakeTorque = 0;
        backWheel.brakeTorque = 0;

        //Applying brake force when not moving (Currently disabled from inspector)
        if (pedalInp == 0)
        {
            frontWheel.brakeTorque = BrakingForce;
            backWheel.brakeTorque = BrakingForce;
        }

        //Smoothly steer the bike
        t += Time.fixedDeltaTime;
        currentSteer = Mathf.Lerp(currentSteer, steerInp, Mathf.Clamp(t, 0, steerMaxTime));
        frontWheel.steerAngle = maxSteerAngle * currentSteer;
    }

    public void SetCheckpoint(int id)
    {
        //Set checkpoint and show checkpoint UI
        PlayerPrefs.SetInt("Checkpoint", id);
        checkpointTextAnim.SetTrigger("pop");
    }

    public void Die()
    {
        if (!restarted)
        {
            //Save death counter and timer and restart scene
            PlayerPrefs.SetFloat("PlayerTimer", FindFirstObjectByType<GameCanvasController>().timer);
            PlayerPrefs.SetFloat("PlayerDeaths", PlayerPrefs.GetFloat("PlayerDeaths", 0) + 1);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            restarted = true;
        }
    }
}