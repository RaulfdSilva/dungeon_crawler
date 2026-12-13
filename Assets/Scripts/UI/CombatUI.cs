using UnityEngine;
using TMPro;

public class CombatUI : MonoBehaviour
{
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private TMP_Text energyText;

    private void Update()
    {
        energyText.text = "Energy: " +
            combatManager.CurrentEnergy + "/" +
            combatManager.MaxEnergy;
    }
}

