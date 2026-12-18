using System;
using TMPro;
using UnityEngine;

namespace Xmas
{
    public class TurnsUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI turnsText;
        public static Action<int> OnUseOrGetTurns;

        private void Start()
        {
            OnUseOrGetTurns += ModifyTurns;
            turnsText.text = "Turns left: 0";
        }

        private void Init(int startingTurns)
        {
            turnsText.text = "Turns left: " + startingTurns;
        }

        public void ModifyTurns(int actualTurns)
        {
            turnsText.text = "Turns left: " + actualTurns;
        }
    }
}
