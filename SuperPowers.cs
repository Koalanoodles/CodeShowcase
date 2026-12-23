using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SuperPowers : MonoBehaviour
{
    [Header("Powers")]
    private InputAction primaryAction;
    private InputAction secondaryAction;

    //Enum to choose what part of the codes character's have access to
    private enum character { hydrogen, water, mercury, chromium, copper}
    [SerializeField] private character myCharacter;

    //Hydrogen's inhale/exhale ability variables
    [SerializeField] private GameObject InhaleParticles;
    [SerializeField] private GameObject ExhaleParticles;
    [SerializeField] private float Offset; //Offset is used to try to counteract moving boxes that are behind you

    //Water and Mercury's liquify ability variables
    [SerializeField] private bool Liquified;
    [SerializeField] private bool IsInPipe;

    [SerializeField] private SpriteMask Mask;
    [SerializeField] private GameObject SuperHeroSprites;
    [SerializeField] private GameObject LiquifySprite;

    // Water's remove fire ability variables
    [SerializeField] private bool removingfire;
    [SerializeField] private GameObject DropParticle;

    // Coppers's Generator ability variables
    [SerializeField] private bool NearGen;

    [Header("Bosses")]
    [SerializeField] private RatBoss Rat;
    [SerializeField] private bool CanInteractLithmus; //Rat Boss lithmus paper puzzle
    [SerializeField] private GameObject Plate;
    [SerializeField] private GameObject Paper;

    [Header("Sounds")]
    [SerializeField] private GameObject GameManager;

    [Header("Panels")]
    [SerializeField] public GameObject DeathScreen;

    private void Start()
    {
        GameManager = GameObject.FindGameObjectWithTag("GameManager");
        Rat = FindFirstObjectByType<RatBoss>();

        //Get reference to the 2 keybinds for doing abilites. Primary is e, secondary is q
        primaryAction = InputSystem.actions.FindAction("PrimaryAction");

        if(primaryAction != null)
        {
            primaryAction.started += PrimaryAction_started;
        }

        secondaryAction = InputSystem.actions.FindAction("SecondaryAction");

        if (secondaryAction != null)
        {
            secondaryAction.started += SecondaryAction_started;
        }
    }

    // Remove functions from the input action to stop incorrect function calls when characters have been switched
    private void OnDisable()
    {
        if (primaryAction != null)
        {
            primaryAction.started -= PrimaryAction_started;
        }

        if (secondaryAction != null)
        {
            secondaryAction.started -= SecondaryAction_started;
        }
    }

    private void PrimaryAction_started(InputAction.CallbackContext obj)
    {
        switch (myCharacter) // Call correct ability for character when they press the input
        {
            case character.hydrogen:
                InhaleParticles.SetActive(true);

                // Calculate angle between character and the mouse to display the particles in the correct order
                Vector3 mousePos = Mouse.current.position.ReadValue();
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
                Vector3 rotateDirection = (worldPos - InhaleParticles.transform.position).normalized;
                rotateDirection.z = 0;
                float angle = Mathf.Atan2(rotateDirection.y, rotateDirection.x) * Mathf.Rad2Deg;

                InhaleParticles.transform.rotation = Quaternion.Euler(0, 0, angle);

                Vector2 startPos = transform.position + rotateDirection.normalized * Offset;

                Vector2 boxSize = new Vector2(5f, 2f);
                RaycastHit2D[] hit = Physics2D.BoxCastAll(startPos, boxSize, angle, rotateDirection, 7f); // Raycast all objects in a box in front of the player to sort through


                var IdNotMe = -1;
                for (int i = 0; i < hit.Length; i++)
                {
                    if (hit[i].transform.gameObject != transform.gameObject && !hit[i].transform.GetComponent<PuzzleController>() && !hit[i].transform.GetComponent<ReflectorPad>() && !hit[i].transform.GetComponent<Collider2D>().isTrigger && !hit[i].transform.CompareTag("Aluminum") && !hit[i].transform.CompareTag("Ignore"))
                    {
                        IdNotMe = i; // Find the first object that isn't the player or an obstacle that should be ignore ex. invisible boundary should be ignored
                        break;
                    }
                }

                if (IdNotMe >= 0)
                {
                    if (hit[IdNotMe])
                    {
                        if (hit[IdNotMe].transform.gameObject.GetComponent<PushableBox>())
                        {
                            hit[IdNotMe].transform.gameObject.GetComponent<PushableBox>().PushBox(-(hit[IdNotMe].transform.position - transform.position).normalized);  // Call function to move the box
                        }
                    }
                }

                StartCoroutine(DisableObject(InhaleParticles, 0.5f)); // Hide particles after some time
                return;

            case character.copper:
                if (NearGen)
                {
                    NearGen = false;
                    FindFirstObjectByType<CircuitPuzzleLogic>().StartPuzzle(); // Shows the circuit UI and handles all the logic involved with setting the puzzle up
                    Time.timeScale = 0f;
                }
                return;

            case character.chromium:

                RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, 2f, transform.forward); // Look for any reflector pads that haven't been activated yet around the player
                for (int i = 0; i < hits.Length; i++)
                {
                    var tempPad = hits[i].transform.GetComponent<ReflectorPad>();

                    if (tempPad != null)
                    {
                        if (!tempPad.IsReflective)
                        {
                            tempPad.CoatChromium(); // If a pad is found, activate it
                            break; // Only 1 pad is made reflective per key press
                        }
                    }
                }
                return;

            case character.water:
                removingfire = !removingfire; // Toggle the bool to activate/deactivate the fire
                GameManager.GetComponent<SoundManager>().Sound(19);
                DropParticle.SetActive(removingfire);
                return;
        }

        if (CanInteractLithmus) // All characters can use the lithmus paper so it's outside of the switch-case statement
        {
            if (Paper.gameObject.GetComponent<LithmusPaper>().IsRed && Rat.Acid > 0)
            {
                Paper.gameObject.GetComponent<LithmusPaper>().Amount = Rat.Acid;
            }

            if (!Paper.gameObject.GetComponent<LithmusPaper>().IsRed && Rat.Alkaline > 0)
            {
                Paper.gameObject.GetComponent<LithmusPaper>().Amount = Rat.Alkaline;
            }
        }
    }

    private void SecondaryAction_started(InputAction.CallbackContext obj)
    {
        switch (myCharacter)
        {
            case character.hydrogen:
                ExhaleParticles.SetActive(true);

                Vector3 mousePos = Mouse.current.position.ReadValue();
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                Vector3 rotateDirection = (worldPos - ExhaleParticles.transform.position).normalized;
                rotateDirection.z = 0;

                float angle = Mathf.Atan2(rotateDirection.y, rotateDirection.x) * Mathf.Rad2Deg;

                ExhaleParticles.transform.rotation = Quaternion.Euler(0, 0, angle);

                Vector2 startPos = transform.position + rotateDirection.normalized * Offset;
                Vector2 boxSize = new Vector2(5f, 2f);
                RaycastHit2D[] hit = Physics2D.BoxCastAll(startPos, boxSize, angle, rotateDirection, 7f);

                var IdNotMe = -1;
                for (int i = 0; i < hit.Length; i++)
                {
                    if (hit[i].transform.gameObject != transform.gameObject && !hit[i].transform.GetComponent<PuzzleController>() && !hit[i].transform.GetComponent<ReflectorPad>() && !hit[i].transform.GetComponent<Collider2D>().isTrigger && !hit[i].transform.CompareTag("Aluminum") && !hit[i].transform.CompareTag("Ignore"))
                    {
                        IdNotMe = i;
                        break;
                    }
                }

                if (IdNotMe >= 0)
                {
                    if (hit[IdNotMe])
                    {
                        if (hit[IdNotMe].transform.gameObject.GetComponent<PushableBox>())
                        {
                            hit[IdNotMe].transform.gameObject.GetComponent<PushableBox>().PushBox((hit[IdNotMe].transform.position - transform.position).normalized);
                        }
                    }
                }

                StartCoroutine(DisableObject(ExhaleParticles, 0.5f));
                return;

            case character.water:
                liquify();
                return;

            case character.mercury:
                liquify();
                return;
        }
    }

    private void liquify()
    {
        if (IsInPipe && Liquified) // Disable turning back to normal if in pipe as it would lead to clipping out of bounds
        {
            return;
        }

        Liquified = !Liquified;
        GameManager.GetComponent<SoundManager>().Sound(17);

        SuperHeroSprites.SetActive(!Liquified);
        LiquifySprite.SetActive(Liquified);
        Mask.enabled = Liquified; // Activate mask and sprites according to what liquify state is currently set
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Lithmus Paper"))
        {
            CanInteractLithmus = true;
            Paper = other.gameObject;
        }

        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = Liquified;
            if (other.GetComponent<PlatformEffector2D>())
            {
                other.GetComponent<PlatformEffector2D>().enabled = Liquified; // Enable the platform effector for pipes, only if you are liquified
            }
            else
            {
                other.GetComponent<Collider2D>().isTrigger = Liquified; // Turn crate as passable if you are liquified
            }
        }

        if (other.CompareTag("FireRemove"))
        {
            if (removingfire)
            {
                Destroy(other.gameObject); // Remove fire if player is throwing water
            }
        }

        if (other.gameObject.CompareTag("DeathCrystal") || other.gameObject.CompareTag("Arsenic") || other.gameObject.CompareTag("Iodine")) // If you collide with the bosses death item any character can die
        {
            Die();
        }

        if (other.gameObject.CompareTag("Acid")) // Picking up acid objects for the Rat bossfight
        {
            Rat.Acid++;
            other.GetComponent<RatItemCollection>().Item.color = Color.white;
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Alk")) // Picking up alkaline objects for the Rat bossfight
        {
            Rat.Alkaline++;
            other.GetComponent<RatItemCollection>().Item.color = Color.white;
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Generator")) // Finding generator for Copper to activate
        {
            if (!other.GetComponent<PuzzleController>().Powered)
            {
                NearGen = true;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = Liquified;
            if (other.GetComponent<PlatformEffector2D>())
            {
                other.GetComponent<PlatformEffector2D>().enabled = Liquified;
            }
            else
            {
                other.GetComponent<Collider2D>().isTrigger = Liquified;
            }
        }
    }

    private void OnCollisionStay2D (Collision2D other)
    {
        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = Liquified;
            if (other.gameObject.GetComponent<PlatformEffector2D>())
            {
                other.gameObject.GetComponent<PlatformEffector2D>().enabled = Liquified;
            }
            else
            {
                other.gameObject.GetComponent<Collider2D>().isTrigger = Liquified;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Lithmus Paper"))
        {
            CanInteractLithmus = false;
        }

        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = false;

            if (other.GetComponent<PlatformEffector2D>())
            {
                other.GetComponent<PlatformEffector2D>().enabled = false;
            }
            else
            {
                other.GetComponent<Collider2D>().isTrigger = false;
            }
        }

        if (other.gameObject.CompareTag("Generator"))
        {
            NearGen = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Aluminum"))
        {
            if (myCharacter == character.mercury)
            {
                other.transform.GetComponent<Animator>().SetTrigger("Dissolve");
            }
        }

        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = Liquified;
            if (other.gameObject.GetComponent<PlatformEffector2D>())
            {
                other.gameObject.GetComponent<PlatformEffector2D>().enabled = Liquified;
            }
            else
            {
                other.gameObject.GetComponent<Collider2D>().isTrigger = Liquified;
            }
        }

        if (other.gameObject.CompareTag("Fire")) // Kill water if they walk in fire
        {
            if (myCharacter == character.water)
            {
                GameManager.GetComponent<SoundManager>().Sound(10);
                Die();
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Liquify"))
        {
            IsInPipe = false;

            if (other.gameObject.GetComponent<PlatformEffector2D>())
            {
                other.gameObject.GetComponent<PlatformEffector2D>().enabled = false;
            }
            else
            {
                other.gameObject.GetComponent<Collider2D>().isTrigger = false;
            }
        }
    }

    private IEnumerator DisableObject(GameObject Obj, float Time)
    {
        yield return new WaitForSeconds(Time);
        Obj.SetActive(false);
    }

    private void Die()
    {
        DeathScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}