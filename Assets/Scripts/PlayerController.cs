using PrimeTween;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Xmas
{
    public class PlayerController : MonoBehaviour
    {

        private int turns = 10;
        private int posX = 0;
        private int posY = 0;
        [SerializeField] private Tilemap referenceTilemap;

        [Header("Inputs")]
        [SerializeField] private InputActionReference moveUpInput;
        [SerializeField] private InputActionReference moveDownInput;
        [SerializeField] private InputActionReference moveLeftInput;
        [SerializeField] private InputActionReference moveRightInput;
        [SerializeField] private InputActionReference changeTimelineInput;


        void OnEnable()
        {
            moveUpInput.action.started += MoveUp;
            moveDownInput.action.started += MoveDown;
            moveLeftInput.action.started += MoveLeft;
            moveRightInput.action.started += MoveRight;
            changeTimelineInput.action.started += ChangeTime;
        }
        private void OnDestroy()
        {
            moveUpInput.action.started -= MoveUp;
            moveDownInput.action.started -= MoveDown;
            moveLeftInput.action.started -= MoveLeft;
            moveRightInput.action.started -= MoveRight;
            changeTimelineInput.action.started -= ChangeTime;
        }
        private void ChangeTime(InputAction.CallbackContext context)
        {
            
            TimeController.OnChangeTime?.Invoke();
            if (CheckNextTile(posX, posY) == TileType.Wall)
            {
                TimeController.OnChangeTime?.Invoke();
                return;
            }
            LoseTurn();
        }

        private void Start()
        {
            Vector3 minCoord = GridToWorldPosition(0,0);
            Vector3 maxCoord = GridToWorldPosition(LevelManager.Instance.levels[GameManager.Instance.currentLevel].width-1, LevelManager.Instance.levels[GameManager.Instance.currentLevel].height-1);
            Vector3 newCamPos = (minCoord + maxCoord) * 0.5f;
            newCamPos.z = -10;
            Camera.main.transform.position = newCamPos;
            Init(LevelManager.Instance.levels[GameManager.Instance.currentLevel].startingPosX, LevelManager.Instance.levels[GameManager.Instance.currentLevel].startingPosY, LevelManager.Instance.levels[GameManager.Instance.currentLevel].startingTurns);
        }
        private void MoveRight(InputAction.CallbackContext context)
        {

            if (LevelManager.Instance.levels[GameManager.Instance.currentLevel].IsInside(posX + 1,posY))
            {
                Debug.Log("From: " + posX + ", " + posY);

                posX++;

                if (!TryMove(CheckNextTile(posX, posY)))
                {
                    posX--;
                }
            }
            else
            {
                Debug.Log("Can't Move " + posX + ", " + posY);
            }
        }

        private void MoveLeft(InputAction.CallbackContext context)
        {
            if (LevelManager.Instance.levels[GameManager.Instance.currentLevel].IsInside(posX - 1, posY))
            {
                Debug.Log("From: " + posX + ", " + posY);
                posX--;

                if (!TryMove(CheckNextTile(posX, posY)))
                {
                    posX++;
                }
            }
            else
            {
                Debug.Log("Can't Move " + posX + ", " + posY);
            }
        }

        private void MoveDown(InputAction.CallbackContext context)
        {
            if (LevelManager.Instance.levels[GameManager.Instance.currentLevel].IsInside(posX, posY - 1))
            {
                Debug.Log("From: " + posX + ", " + posY);

                posY--;

                if (!TryMove(CheckNextTile(posX, posY)))
                {
                    posY++;
                }
            }
            else
            {
                Debug.Log("Can't Move " + posX + ", " + posY);
            }
        }

        private void MoveUp(InputAction.CallbackContext context)
        {
            if (LevelManager.Instance.levels[GameManager.Instance.currentLevel].IsInside(posX, posY + 1))
            {
                Debug.Log("From: " + posX + ", " + posY);

                posY++;

                if (!TryMove(CheckNextTile(posX, posY)))
                {
                    posY--;
                }        
            }
            else
            {
                Debug.Log("Can't Move " + posX +  ", " + posY);
            }
        }


        private Vector3 GridToWorldPosition(int x, int y)
        {
            Vector3Int cellPos = new Vector3Int(x, y, 0);
            Vector3 worldPos = referenceTilemap.CellToWorld(cellPos);
            return worldPos + referenceTilemap.cellSize * 0.5f;
        }

        private void LoseTurn()
        {
            turns--;
            TurnsUI.OnUseOrGetTurns(turns);
            if(turns <= 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
        private TileType CheckNextTile(int nextPosX, int nextPosY)
        {
            return TilemapLevelReader.Instance.GetCell(new Vector2Int(nextPosX, nextPosY));
        }

        private bool TryMove(TileType tt)
        {
            bool didMove = false;
            switch (tt)
            {
                case TileType.Wall:
                    //CAN'T PASS maybe use a shake animation or sum
                    break;
                case TileType.Hazard:
                    Tween.Position(gameObject.transform, endValue: GridToWorldPosition(posX, posY), duration: 0.2f, ease: Ease.InOutCubic);
                    LoseTurn();
                    LoseTurn();
                    didMove = true;
                    break;
                case TileType.Berry:
                    //Tween.Position(gameObject.transform, endValue: GridToWorldPosition(posX, posY), duration: 0.2f, ease: Ease.InOutCubic);
                    //turns++;
                    //BERRY WILL BE AN OBJECT LATER ON, NOT A TILE
                    break;
                case TileType.Goal:
                    Tween.Position(gameObject.transform, endValue: GridToWorldPosition(posX, posY), duration: 0.2f, ease: Ease.InOutCubic);
                    //AND GO TO NEXT LVL
                    break;
                case TileType.Empty:
                    Tween.Position(gameObject.transform, endValue: GridToWorldPosition(posX, posY), duration: 0.2f, ease: Ease.InOutCubic);
                    didMove = true;
                    LoseTurn();
                    Debug.Log("To: " + posX + ", " + posY);
                    break;
                default:
                    break;
            }
            return didMove;
        }
        

        public void Init(int startingX, int startingY, int startingTurns)
        {
            turns = startingTurns;
            posX = startingX;
            posY = startingY;
            transform.position = GridToWorldPosition(posX, posY);
            TurnsUI.OnUseOrGetTurns?.Invoke(turns);
        }

    }
}