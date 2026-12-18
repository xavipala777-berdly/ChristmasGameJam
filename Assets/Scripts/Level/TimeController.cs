using System;
using UnityEngine;

namespace Xmas
{
    public class TimeController : MonoBehaviour
    {
        public static TimeEra currentEra = TimeEra.Past;
        public static Action OnChangeTime;
        [SerializeField] private GameObject pastGrid;
        [SerializeField] private GameObject futureGrid;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        
        private void OnEnable()
        {
            OnChangeTime += ChangeEra;
        }
        private void OnDisable()
        {
            OnChangeTime -= ChangeEra;
        }
        private void ChangeEra()
        {
            switch (currentEra)//If it was pastEra before, now its future and vicebersa
            {
                case TimeEra.Future:
                    currentEra = TimeEra.Past;
                    pastGrid.SetActive(true);
                    futureGrid.SetActive(false);
                    break;
                case TimeEra.Past:
                    currentEra = TimeEra.Future;
                    futureGrid.SetActive(true);
                    pastGrid.SetActive(false);
                    break;
                default:
                    break;
            }

            // Update is called once per frame
            void Update()
            {

            }
        }
    }
}