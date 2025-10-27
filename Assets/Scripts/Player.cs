using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("플레이어 설정")]
    public float JumpForce;

    [Header("레퍼런스")]
    public Rigidbody2D PlayerRigidBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            PlayerRigidBody.AddForceY(JumpForce, ForceMode2D.Impulse);
            // PlayerRigidBody.linearVelocityX = 0;
            // PlayerRigidBody.linearVelocityY = JumpForce;
        }
    }
}
