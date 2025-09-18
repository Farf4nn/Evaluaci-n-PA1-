using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float velocity;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private KeyCode jumpKeyCode = KeyCode.Space;
    [SerializeField] private bool canJump = false;




    private CapsuleCollider2D _cpc2D;
    private float _direction;
    float maxDistance = 10f;

    private void Awake()
    {
        _cpc2D = GetComponent<CapsuleCollider2D>();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        _direction = Input.GetAxis("Horizontal");
        _direction = Input.GetAxis("Vertical");



        if (Input.GetKeyDown(jumpKeyCode))
        {

        }
    }
    private void FixedUpdate()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.TransformDirection(Vector3.forward);
        if (Physics.Raycast(origin, direction, maxDistance))
        {
            Debug.Log("al frente puede ser");
        }
        else
        {
            Debug.Log("no hay ni asd");
        }
    }
}
    
