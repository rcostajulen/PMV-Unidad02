using UnityEngine;
//Garantiza que se dispone de los componentes Rigidbody y Renderer
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class PlayerMovement : MonoBehaviour {
    [Header("Movimiento")]
    public float moveForce = 15f;
    public float maxSpeed = 50f;
    private Rigidbody rb;
    private Renderer render;

    //Obtiene las referencias de Renderer y Rigidbody
    void Awake() {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();
    }

    //Se ejecuta cada ciclo y actualiza la posición de los jugadores
    void FixedUpdate() {
            Vector3 force = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            MoveRequest(force);
    }
    private void MoveRequest(Vector3 direction) {
        rb.AddForce(direction * moveForce, ForceMode.Force);
        if (rb.linearVelocity.magnitude > maxSpeed) {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }
}