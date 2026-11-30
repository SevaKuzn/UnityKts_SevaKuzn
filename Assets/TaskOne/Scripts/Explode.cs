using System.Runtime.CompilerServices;
using UnityEngine;
using System.Collections;


public class Exploder : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject explodePoint;
    public float force = 500f;
    public float radius = 5f;

    private void Start()
    {
        explodePoint.SetActive(false);
    }

    private void Explode()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        ExplodeAnim(true);
        foreach (var col in colliders)
        {
            Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = rb.position - (Vector2)transform.position;
                rb.AddForce(direction.normalized * force);
            }
        }
        ExplodeAnim(false);
        StartCoroutine(Delay());
    }

    public void ExplodeAnim(bool isAnim)
    {
        explodePoint.SetActive(true);
        anim.SetBool("isExplode", isAnim);
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(0.5f);
        explodePoint.SetActive(false);
    }
}