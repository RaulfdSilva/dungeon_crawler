using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClickDebugger : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("ClickDebugger inicializado!");

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Main Camera não encontrada!");
        }
        else
        {
            Physics2DRaycaster raycaster =
                mainCamera.GetComponent<Physics2DRaycaster>();

            if (raycaster == null)
            {
                Debug.LogError(
                    "Physics 2D Raycaster não encontrado!"
                );
            }
            else
            {
                Debug.Log(
                    "Physics 2D Raycaster encontrado. " +
                    "Ativo: " + raycaster.isActiveAndEnabled
                );
            }
        }

        if (EventSystem.current == null)
        {
            Debug.LogError("EventSystem não encontrado!");
        }
        else
        {
            Debug.Log("EventSystem encontrado!");
        }

        CharacterTarget[] targets =
            FindObjectsByType<CharacterTarget>(
                FindObjectsSortMode.None
            );

        Debug.Log(
            "CharacterTargets encontrados: " +
            targets.Length
        );

        foreach (CharacterTarget target in targets)
        {
            Collider2D col =
                target.GetComponent<Collider2D>();

            Debug.Log(
                "Personagem: " + target.name +
                " | Collider: " + (col != null) +
                " | Collider ativo: " +
                (col != null && col.enabled) +
                " | Script ativo: " +
                target.isActiveAndEnabled
            );
        }
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Debug.Log("========== CLIQUE ==========");

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Debug.Log("Mouse: " + mousePosition);

        CheckEventSystem(mousePosition);
        CheckPhysics(mousePosition);
    }

    private void CheckEventSystem(Vector2 mousePosition)
    {
        if (EventSystem.current == null)
            return;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = mousePosition;

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(
            pointerData,
            results
        );

        if (results.Count == 0)
        {
            Debug.LogWarning(
                "EventSystem: nenhum objeto detectado!"
            );

            return;
        }

        foreach (RaycastResult result in results)
        {
            Debug.Log(
                "EventSystem detectou: " +
                result.gameObject.name +
                " | Tipo: " +
                result.module.GetType().Name,
                result.gameObject
            );
        }
    }

    private void CheckPhysics(Vector2 mousePosition)
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Ray ray =
            mainCamera.ScreenPointToRay(mousePosition);

        RaycastHit2D[] hits =
            Physics2D.GetRayIntersectionAll(
                ray,
                Mathf.Infinity,
                Physics2D.AllLayers
            );

        if (hits.Length == 0)
        {
            Debug.LogWarning(
                "Physics2D: nenhum Collider detectado!"
            );

            return;
        }

        foreach (RaycastHit2D hit in hits)
        {
            Debug.Log(
                "Physics2D detectou: " +
                hit.collider.gameObject.name,
                hit.collider.gameObject
            );
        }
    }
}