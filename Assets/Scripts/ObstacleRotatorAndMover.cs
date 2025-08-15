using System.Collections;
using UnityEngine;

public class ObstacleRotatorAndMover : MonoBehaviour
{
    [SerializeField]
    private Vector3 _rotate = 180f * Vector3.up;
    private Vector3 _min;
    private Vector3 _max;
    private Vector3 _goal;

    IEnumerator Start()
    {
        _min = new Vector3(-10f, 1.12f, -24f);
        _max = new Vector3(10f, 1.12f, 24f);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;            
        }
        while (true)
        {
            rb.MoveRotation(rb.rotation * Quaternion.Euler(_rotate * Time.deltaTime));
            yield return new WaitForEndOfFrame();
        }
    }


    private void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (_goal == null || _goal == transform.position)
        {
            _goal = new Vector3(Random.Range(_min.x, _max.x), 1.12f, Random.Range(_min.z, _max.z));
        }
        rb.MovePosition(Vector3.MoveTowards(rb.position, _goal, 5f * Time.fixedDeltaTime));
    }
}
