using UnityEngine;

public class landMineScript : MonoBehaviour
{
    [Header("Physics variables")]
    [SerializeField] private float explosiveForce;
    [SerializeField] private float explosiveRadius;

    [Space]

    [Header("Particles")]
    [SerializeField] private ParticleSystem explosion;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("bike"))
        {
            //Add explosive force to player and play animation
            other.transform.parent.parent.GetComponent<Rigidbody>().AddExplosionForce(explosiveForce, transform.position, explosiveRadius);
            explosion.Play();
        }
    }
}
