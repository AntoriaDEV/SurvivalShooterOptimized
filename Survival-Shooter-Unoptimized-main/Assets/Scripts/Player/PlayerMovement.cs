using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	[SerializeField] InputActionReference movementInput;
	[SerializeField] InputActionReference aimInput;
    public float speed = 6f;

	private Vector3 movement;
	private Animator anim;
	private Rigidbody playerRigidbody;
	private int floorMask;
	private float camRayLength = 100f;

	void Awake()
	{
		floorMask = LayerMask.GetMask("Floor");
		anim = GetComponent<Animator>();
		playerRigidbody = GetComponent<Rigidbody>();
	}

	void FixedUpdate()
	{
		Vector2 input = movementInput.action.ReadValue<Vector2>();

		Move(input.x, input.y);
		Turning();
		Animating(input.x, input.y);
    }

    private void OnEnable()
    {
        movementInput.action.Enable();
        aimInput.action.Enable();
    }

	private void OnDisable()
    {
        movementInput.action.Disable();
        aimInput.action.Disable();
    }

    void Move(float h, float v)
	{
		movement.Set(h, 0f, v);
		movement = movement.normalized * speed * Time.deltaTime;

		playerRigidbody.MovePosition(transform.position + movement);
	}

	void Turning()
	{
		Vector2 mousePos = aimInput.action.ReadValue<Vector2>();
        Ray camRay = Camera.main.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0f));
        RaycastHit floorHit;

		if (Physics.Raycast(camRay, out floorHit, camRayLength, floorMask)) {
			Vector3 playerToMouse = floorHit.point - transform.position;
			playerToMouse.y = 0f;

			Quaternion newRotation = Quaternion.LookRotation(playerToMouse);
			playerRigidbody.MoveRotation(newRotation);
		}
		Debug.Log("Mouse Position: " + mousePos);
    }

	void Animating(float h, float v)
	{
		bool walking = h != 0f || v != 0f;

		anim.SetBool("IsWalking", walking);
	}
}
