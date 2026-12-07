using UnityEngine;
using TMPro;
using MicrogameCourse.Framework;
using MicrogameCourse.ProgressionFramework;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

namespace MicrogameCourse.Microgames
{

    public class CurlingGame : MicrogameBehaviour
    {


        [Header("Game Configuration")]
        [SerializeField] private string gameName = "Curling";
        [SerializeField] private GameConfigurationData gameConfig;

        [Header("Scene References")]
        [SerializeField] private RectTransform playArea;
        [SerializeField] private GameObject playArea3D;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private TextMeshProUGUI resultText;
        [SerializeField] private StoneManager stone;
        [SerializeField] private StoneManager ghostStone;
        [SerializeField] private GameObject whiteCircle;
        [SerializeField] private CalculateScore calculateScore;
        [SerializeField] private TextMeshProUGUI score;
        [SerializeField] private TextMeshProUGUI player;
        [SerializeField] private Transform directionArrow;
        [SerializeField] private LineRenderer aimLine;
        [SerializeField] private Transform arrowHead;
        [SerializeField] private StoneManager stonePrefab;
        [SerializeField] private Material stone1;
        [SerializeField] private Material stone2;


        [SerializeField] private float predictionMaxTime = 20f;
        [SerializeField] private int predictionMaxSteps = 2000;

        [SerializeField] Vector3 stoneStartPosition;
        [SerializeField] private int totalShots = 16;


        [SerializeField] private List<StoneManager> stones = new();


        private int playerTurn;

        private SimulationMode previousMode;

        private bool isDragging;
        private Vector2 dragCurrentPosition;
        private Vector2 dragStartPosition;
        private Vector2 dragFinishPosition;
        
        private Camera mainCamera;
        private MedalThresholdsData thresholds;
        private Vector2 centerTarget;

        public bool hasGameStarted = false;

        private void Awake()
        {
            mainCamera = Camera.main;
            thresholds = gameConfig.medalThresholds;
            // centerTarget is set to world position of white target
            centerTarget = whiteCircle.transform.position;
            if (calculateScore == null)
                calculateScore = GetComponent<CalculateScore>();
            
        }

        public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
        }

        public void StartGame()
        {
            hasGameStarted = true;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            playerTurn = UnityEngine.Random.Range(1, 3);
            UpdatePlayerTurn();
            StartNewStone();
        }

        public void StartNewStone()
        {
            stone = Instantiate(stonePrefab, playArea3D.transform);
            stone.GetComponent<Renderer>().material = playerTurn % 2 == 1 ? stone1 : stone2;
            stone.OnStoneStopped += HandleStoneStopped;
            stone.teamId = playerTurn;
            stones.Add(stone);
            directionArrow.gameObject.SetActive(true);
            stone.IsAbleToPlay = true;
            progressText.text = $"Player {playerTurn}: Shot {MathF.Ceiling((float)stones.Count/2)} / {MathF.Ceiling((float)totalShots/2)}";
        }


        private void HandleStoneStopped()
        {
            stone.IsAbleToPlay = false;
            UpdateScoresAndTurn();
            if(stones.Count < totalShots)
            {
                StartNewStone();
            }
            else
            {
                EndGame();
            }
        }

//             resultText.text = $"Medal awarded: {medal.ToString()} ";


        private void EndGame()
        {
            List<StoneManager> sortedStones = calculateScore.SortStones(stones);
            int teamID = calculateScore.WinningTeam(sortedStones[0]);
            progressText.text = $"Game Over - Player {teamID} Won!";
            MedalType medal = CalculateMedal();
            Debug.Log("Medal awarded: {medal.ToString()} ");
            resultText.text = "Medal awarded: {medal.ToString()} ";
            MedalManager.Instance.AwardMedal(gameName, medal);
            Debug.Log("End Game");
            Win();
        }

        private MedalType CalculateMedal()
        {
            int score = CalculateScore();
            if(score >= thresholds.gold)
                return MedalType.Gold;
            if(score >= thresholds.silver)
                return MedalType.Silver;
            if(score >= thresholds.bronze)
                return MedalType.Bronze;
            return MedalType.Unranked;
        }

        public void UpdatePlayerTurn()
        {
            player.text = $"Turn: Player {playerTurn}";
        }

        public void UpdateScoresAndTurn()
        {
            List<StoneManager> sortedStones = calculateScore.SortStones(stones);
            int teamID = calculateScore.WinningTeam(sortedStones[0]);
            if(CalculateScore() == 0)
            {
                score.text = "No Score";    
            }
            else
            {
                score.text = $"Score: Player {teamID} - {CalculateScore()}";
            }
            playerTurn = (playerTurn % 2) + 1;
            UpdatePlayerTurn();
        }

        public int CalculateScore()
        {
            List<StoneManager> sortedStones = calculateScore.SortStones(stones);

            Debug.Log($"Winning Team ID: {calculateScore.WinningTeam(sortedStones[0])}");
            Debug.Log($"Score: {calculateScore.Calculate(sortedStones)}");
            return calculateScore.Calculate(sortedStones);

        }






        public override void OnPointerPressed()
        {
            if (!hasGameStarted) { Debug.Log("Blocked: !hasGameStarted"); return; }
            if (stone == null) { Debug.Log("Blocked: stone == null"); return; }
            if (stone.IsMoving) { Debug.Log("Blocked: stone.IsMoving"); return; }
            if (!stone.IsAbleToPlay) { Debug.Log("Blocked: !stone.IsAbleToPlay"); return; }

            dragStartPosition = Pointer.current.position.ReadValue();
            dragCurrentPosition = dragStartPosition;

            isDragging = true;
        }


        public override void OnDrag(Vector2 position)
        {
            if (!hasGameStarted || stone == null)
                    return;

            if (!isDragging)
            {
                if (stone.IsMoving || !stone.IsAbleToPlay)
                    return;

                // Fallback if OnPointerPressed() was skipped in favor of a swipe
                if (dragStartPosition == Vector2.zero && Pointer.current != null)
                    dragStartPosition = Pointer.current.position.ReadValue();

                isDragging = true;
            }

            dragCurrentPosition = position;

            Vector2 dragVector = dragStartPosition - dragCurrentPosition;
            dragVector.y = Mathf.Max(0f, dragVector.y);

            Color c = (dragVector.magnitude <= 160f) ? Color.green : Color.red;
            aimLine.startColor = c;
            aimLine.endColor = c;

            Vector2 launchForce2D = dragVector * 0.05f;
            Vector3 aimOffset = new Vector3(launchForce2D.x, launchForce2D.y, -1f);

            Vector3 startWorld = stone.transform.position;
            Vector3 endWorld = startWorld + aimOffset;

            aimLine.gameObject.SetActive(true);
            aimLine.useWorldSpace = true;
            aimLine.positionCount = 2;
            aimLine.SetPosition(0, startWorld);
            aimLine.SetPosition(1, endWorld);

            if (arrowHead != null)
                {
                    arrowHead.gameObject.SetActive(true);
                    arrowHead.position = endWorld + new Vector3(0f, 0f, -1f);

                    Vector3 direction = (endWorld - startWorld);
                    if (direction.sqrMagnitude > 0.0001f)
                    {
                        arrowHead.up = direction.normalized;
                    }
                }

        }

        public override void OnDragRelease(Vector2 position)
        {
            Debug.Log("Curling Game OnDrag Release");

            if(!hasGameStarted)
                return;
            if (!isDragging)
                return;

            isDragging = false;
            dragFinishPosition = position;

            Vector2 dragVector = dragStartPosition - dragFinishPosition;

            float maxDrag = 5f;
            float currentMagnitude = dragVector.magnitude;
            if (currentMagnitude > 0f)
                {
                    float effectiveMagnitude = maxDrag * (1f - Mathf.Exp(-currentMagnitude / maxDrag));

                    // Apply the smoothed magnitude back to the original drag direction
                    //dragVector = dragVector.normalized * effectiveMagnitude;
                }

            // Must match OnDrag
            Vector2 launchForce2D = dragVector * 0.05f;
            //stone.Launch(new Vector2(0, 4));
            directionArrow.gameObject.SetActive(false);
            stone.Launch(launchForce2D);
        }

        public override void OnTwoFingerDrag(Vector2 position)
        {
            //Debug.Log("Curling Game - OnTwoFingerDrag");
        }

        public override void OnTwoFingerDragRelease(Vector2 position)
        {
            //Debug.Log("Curling Game - OnTwoFingerDragRelease");
        }

        #region Helper Methods

        private bool AreAllStonesStopped()
        {
            foreach (StoneManager stone in stones)
            {
                if (stone.IsMoving)
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region Inspector Validation

        private void OnValidate()
        {
            if (totalShots % 2 != 0)
            {
                totalShots++;
            }
        }
        #endregion

    }
}