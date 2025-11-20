using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways] // para actualizar también en modo editor
public class TeleportLink : MonoBehaviour
{
    [Tooltip("El destino al que se teletransportará el jugador al mirar este punto.")]
    public GameObject destinoTeleport;

    [HideInInspector] public List<GameObject> todosLosTeleports = new List<GameObject>();

    private void OnValidate()
    {
        // Solo actualiza en modo editor
        if (!Application.isPlaying)
            ActualizarLista();
    }

    private void ActualizarLista()
    {
        todosLosTeleports.Clear();
        GameObject[] teleports = GameObject.FindGameObjectsWithTag("TeleportPoint");
        foreach (GameObject tp in teleports)
        {
            if (tp != this.gameObject)
                todosLosTeleports.Add(tp);
        }
    }
}
