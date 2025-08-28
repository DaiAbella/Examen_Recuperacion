using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    #region Movement
    public float movX;
    public float movZ;
    public CharacterController charCtrl;
    [SerializeField] private float movSpeed = 5f;
    #endregion

    #region Jump & Gravity
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    [SerializeField] private Vector3 movVert;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float radius = 0.4f;
    [SerializeField] private LayerMask whatIsGround;
    private bool isGrounded;
    #endregion

    void Start()
    {
        charCtrl = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Detectar si estás en el suelo
        isGrounded = Physics.CheckSphere(groundCheck.position, radius, whatIsGround);

        // Resetear Y si estás en el suelo
        if (isGrounded && movVert.y < 0)
        {
            movVert.y = -2f; // un pequeño valor negativo ayuda a que no flote
        }

        // Movimiento horizontal
        movX = Input.GetAxis("Horizontal");
        movZ = Input.GetAxis("Vertical");

        Vector3 movimiento = transform.right * movX + transform.forward * movZ;
        charCtrl.Move(movSpeed * Time.deltaTime * movimiento);

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            movVert.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // Aplicar gravedad mejorada
        if (movVert.y < 0)
        {
            movVert.y += gravity * fallMultiplier * Time.deltaTime;
        }
        else if (movVert.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            movVert.y += gravity * lowJumpMultiplier * Time.deltaTime;
        }
        else
        {
            movVert.y += gravity * Time.deltaTime;
        }

        // Aplicar movimiento vertical
        charCtrl.Move(movVert * Time.deltaTime);
    }
}
