using UnityEngine;

public class GazeTeleport : MonoBehaviour
{
    public float gazeTime = 2f; // segundos
    private float gazeCounter = 0f;
    private Transform currentTarget;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null) Debug.LogError("No se encontró Main Camera en la escena.");
    }

    void Update()
    {
        if (mainCamera == null) return;

        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("TeleportPoint"))
            {
                TeleportPoint tpPoint = hit.collider.GetComponent<TeleportPoint>();
                TeleportLink link = hit.collider.GetComponent<TeleportLink>();

                if (currentTarget != hit.transform)
                {
                    // Apagar highlight anterior
                    if (currentTarget != null)
                    {
                        TeleportPoint lastTP = currentTarget.GetComponent<TeleportPoint>();
                        if (lastTP != null) lastTP.SetHighlight(false);
                    }

                    currentTarget = hit.transform;
                    gazeCounter = 0f;

                    if (tpPoint != null) tpPoint.SetHighlight(true);
                }

                gazeCounter += Time.deltaTime;

                if (gazeCounter >= gazeTime)
                {
                    Vector3 destinationPos;
                    string debugMsg;

                    if (link != null && link.destinoTeleport != null)
                    {
                        destinationPos = link.destinoTeleport.transform.position;
                        debugMsg = $"{hit.collider.name} tiene TeleportLink -> destino: {link.destinoTeleport.name}";
                    }
                    else
                    {
                        destinationPos = hit.collider.transform.position;
                        debugMsg = $"{hit.collider.name} no tiene destino configurado. Teleportando a sí mismo (fallback).";
                    }

                    // Evitar teleportar a sí mismo
                    if (link != null && link.destinoTeleport == hit.collider.gameObject)
                    {
                        Debug.LogWarning($"El TeleportLink de {hit.collider.name} apunta a sí mismo. No se realizará teletransporte.");
                    }
                    else
                    {
                        TeleportTo(destinationPos);
                        Debug.Log(debugMsg);
                    }

                    gazeCounter = 0f;
                    if (tpPoint != null) tpPoint.SetHighlight(false);
                    currentTarget = null;
                }
            }
            else
            {
                ResetTarget();
            }
        }
        else
        {
            ResetTarget();
        }
    }

    void ResetTarget()
    {
        if (currentTarget != null)
        {
            TeleportPoint tp = currentTarget.GetComponent<TeleportPoint>();
            if (tp != null) tp.SetHighlight(false);
        }
        currentTarget = null;
        gazeCounter = 0f;
    }

    void TeleportTo(Vector3 position)
    {
        Transform player = mainCamera.transform.parent;
        if (player != null)
        {
            // Teletransportar a la posición destino +1 en Y
            Vector3 newPos = new Vector3(position.x, position.y + 1f, position.z);
            player.position = newPos;
        }
        else
        {
            Vector3 newPos = new Vector3(position.x, position.y + 1f, position.z);
            mainCamera.transform.position = newPos;
        }
    }
}
