using UnityEngine;

namespace Xmas
{
    public class InteractableObject : MonoBehaviour
    {
        [SerializeField] private Sprite sprite;
        [SerializeField] private ObjectType objectType;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            switch (objectType)
            {
                case ObjectType.None:
                    break;
                case ObjectType.Pushable: 
                    break;
                case ObjectType.Consumable: 
                    break;
            }
        }
    }

    public enum ObjectType
    {
        None,
        Pushable,
        Consumable
    }
}
