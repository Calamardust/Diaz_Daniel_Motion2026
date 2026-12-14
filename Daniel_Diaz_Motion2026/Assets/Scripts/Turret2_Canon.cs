using UnityEngine;

public class Turret2_Canon : MonoBehaviour
{
    public Transform targetTransform;
    public float rotationSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(transform.position, transform.position + transform.right, Color.red);

    Vector2 directionToTarget = targetTransform.position - transform.position;
    float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
    Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

    transform.rotation = Quaternion.RotateTowards(
        transform.rotation,
        targetRotation,
        rotationSpeed * Time.deltaTime);
            
    }
}
