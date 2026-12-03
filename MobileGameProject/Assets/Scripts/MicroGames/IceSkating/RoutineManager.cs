using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using MicrogameCourse.Microgames;



public class RoutineManager : MonoBehaviour
{

    private static RoutineManager routineManager;
    public static RoutineManager Instance => routineManager;

    [Header("Game Set Up - Timers")]
    [SerializeField] private float maxDuration = 15f;
    [SerializeField] private TextMeshProUGUI skillTimerCount;


    [Header("Game Set Up - Skills Selection")]
    [SerializeField] private Transform skillChoices;
    [SerializeField] private GameObject gradingFramePrefab;
    [SerializeField] private Button skillsStartButton;
    [SerializeField] private Transform skillsSelectionArea;
    [SerializeField] private Transform skillMovesArea;
    [SerializeField] private TextMeshProUGUI skillNameText;
    [SerializeField] private float maxSkillDifficulty = 4f;


    [Header("Game Set Up - Skills Action")]
    [SerializeField] private RectTransform skillMovesPlayArea;
    [SerializeField] private GameObject tapPrefab;
    [SerializeField] private GameObject swipePrefab;
    [SerializeField] private GameObject twoFingerTapPrefab;
    // Not yet used
    //[SerializeField] private GameObject twoFingerDragPrefab;
    private RectTransform currentTapTarget;
    private SwipeAction currentSwipeAction;
    private TwoFingerTapAction currentTwoFingerTapAction;
    // Not yet used
    //private TwoFingerDragAction currentTwoFingerDragAction;


    [Header("Game Set Up - Feedback")]
    [SerializeField] private TextMeshProUGUI actionText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private TextMeshProUGUI JudgesScore;
    [SerializeField] private Transform actionTimerFillObject;
    [SerializeField] private Image actionTimerFill;



    [Header("Game Set Up - Skill Data")]
    private List<SkatingSkill> selectedSkills = new();
    public int SelectedSkillCount => selectedSkills.Count;

    [Header("Game Play - Store Timing")]
    private float CurrentDuration = 0;
    public float currentDuration => CurrentDuration;

    [Header("Game Play - Store State for each routine")]
    private SkatingState currentState;
    private int currentSkillIndex;
    private int currentActionIndex;
    private SkatingSkill currentSkill;
    private SkillAction currentAction;
    private Coroutine currentActionTimeoutCoroutine;
    private float currentActionTime;

    [Header("Game Play - Store Result for each routine")]
    private int successfulActions;
    private int failedActions;

    private void Awake()
    {
        // set up instance
        routineManager = this;
        currentState = SkatingState.BuildingRoutine;
    }

    private void Start()
    {
        UpdateSkillTimer();
        UpdateStartButton();
    }


    #region Skill Timer
    private void UpdateSkillTimer()
    {
        skillTimerCount.text = $"{currentDuration:F0} / {maxDuration:F0} seconds";
    }

    #endregion


    #region Skill Management

    public bool CanAddSkill(SkatingSkill skill)
    {
        // Only able to add skills if there is space
        return currentDuration + skill.duration <= maxDuration;
    }

    public void AddSkill(SkatingSkill skill)
    {
        // max skills to fit into UI 3 columns, 2 rows - set up in inspector
        if (selectedSkills.Count >= 6)
            return;

        // Use LINQ for skills count - only allow 2 selections per skill
        if (selectedSkills.Count(s => s == skill) >= 2)
        {
            //Debug.Log($"{skill.skillName} already selected twice");
            return;
        }

        //Debug.Log($"Adding {skill.skillName}");
        if (!CanAddSkill(skill))
            return;

        selectedSkills.Add(skill);
        CurrentDuration += skill.duration;
        UpdateSkillTimer();
        UpdateStartButton();
        InstantiateSkill(skill);
    }

    public void RemoveSkill(SkatingSkill skill)
    {
        if (!selectedSkills.Contains(skill))
            return;
        selectedSkills.Remove(skill);
        CurrentDuration -= skill.duration;
        UpdateSkillTimer();
        UpdateStartButton();
    }

    private void InstantiateSkill(SkatingSkill skill)
    {
        GameObject choice = Instantiate(gradingFramePrefab, skillChoices);
        // reduce scale so it fits nicely within the target area
        choice.transform.localScale = Vector3.one * 0.75f;
        // Initialse the object - add llisteners for OnClick event
        // Set up enum that allows the skill to be removed
        choice.GetComponent<SkillDisplay>().Initialise(skill, SkillDisplayMode.Remove);
    }

    #endregion


    #region Start Button

    private void UpdateStartButton()
    {
        // Skill button only works if there are some skills selected
        skillsStartButton.interactable = SelectedSkillCount > 0;
    }

    #endregion

    #region Routine Management

    // Called from start button in game
    public void StartRoutine()
    {
        // Defensive code - the start button should only be active if a skill is selected
        if (selectedSkills.Count == 0)
        {
            Debug.Log("Start button should not be active if no skills are selected");
            return;
        }

        // show the correct areas
        skillsSelectionArea.gameObject.SetActive(false);
        skillsStartButton.gameObject.SetActive(false);
        skillNameText.gameObject.SetActive(true);
        actionText.gameObject.SetActive(true);
        progressText.gameObject.SetActive(true);
        feedbackText.gameObject.SetActive(true);
        skillTimerCount.gameObject.SetActive(false);
        actionTimerFillObject.gameObject.SetActive(true);

        // reset gane references
        currentSkillIndex = 0;
        currentActionIndex = 0;
        successfulActions = 0;
        failedActions = 0;
        currentState = SkatingState.Countdown;
        StartCoroutine(BeginRoutine());
    }

    private IEnumerator BeginRoutine()
    {
        skillsStartButton.gameObject.SetActive(true);
        skillsStartButton.GetComponent<TextMeshProUGUI>().text = "3";
        yield return new WaitForSeconds(1);

        skillsStartButton.GetComponent<TextMeshProUGUI>().text = "2";
        yield return new WaitForSeconds(1);

        skillsStartButton.GetComponent<TextMeshProUGUI>().text = "1";
        yield return new WaitForSeconds(1);

        skillsStartButton.gameObject.SetActive(false);
        StartNextSkill();
    }

    private void StartNextSkill()
    {
        if (currentSkillIndex >= selectedSkills.Count)
        {
            currentState = SkatingState.Results;
            ShowResults();
            return;
        }

        // a routine contains multiple skills, which contain multiple actions - reset the actions
        currentActionIndex = 0;

        // Get the current skill within the routine
        currentSkill = selectedSkills[currentSkillIndex];
        skillNameText.text = currentSkill.skillName;

        StartNextAction();
    }

    private void StartNextAction()
    {
        // check if we have completed the actions within the skill
        if (currentActionIndex >= currentSkill.requiredActions.Length)
        {
            currentState = SkatingState.NextSkill;
            currentSkillIndex++;
            StartNextSkill();
            return;
        }

        // Show feedback to the player
        actionText.text = $"Action: {currentSkill.requiredActions[currentActionIndex].ToString()}";
        progressText.text = $"{currentActionIndex + 1} / {currentSkill.requiredActions.Length}";

        // GHet the current action
        // Removed as out of scope for game deliverables
//        currentAction = currentSkill.requiredActions[currentActionIndex];

        currentAction = SkillAction.Tap;
        ClearExistingTargets();

        switch (currentAction)
        {
            case SkillAction.Tap:
            case SkillAction.Swipe:
            case SkillAction.TwoFingerTap:
            case SkillAction.TwoFingerDrag:
                SpawnTapTarget();
                break;
            // Removed as out of scope for game deliverables
            /*
            case SkillAction.Swipe:
                SpawnSwipeTarget();
                break;
            case SkillAction.TwoFingerTap:
                SpawnTwoFingerTapTarget();
                break;
            case SkillAction.TwoFingerDrag:
                SpawnTwoFingerDragTarget();
                break;
            */
            default:
                break;
        }

        currentState = SkatingState.WaitingForAction;

        // Start countdown timer for actionTimer 
        if (currentActionTimeoutCoroutine != null)
        {
            StopCoroutine(currentActionTimeoutCoroutine);
        }
        currentActionTimeoutCoroutine = StartCoroutine(ActionTimeout());
    }

    private IEnumerator ActionTimeout()
    {
        // Each action has a different difficulty which speeds up how long is available to complete the action
        currentActionTime = GetActionWindow();

        float remainingTime = currentActionTime;

        actionTimerFill.fillAmount = 1f;

        while (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;

            float percentRemaining = remainingTime / currentActionTime;
            actionTimerFill.fillAmount = percentRemaining;

            // change colour as the timer bar goes down
            if (percentRemaining > 0.6f)
            {
                actionTimerFill.color = Color.green;
            }
            else if (percentRemaining > 0.3f)
            {
                actionTimerFill.color = Color.yellow;
            }
            else
            {
                actionTimerFill.color = Color.red;
            }

            yield return null;
        }

        actionTimerFill.fillAmount = 0f;

        if (currentState != SkatingState.WaitingForAction)
            yield break;

        failedActions++;

        feedbackText.color = Color.red;
        feedbackText.text = "TOO SLOW";

        currentActionIndex++;

        StartNextAction();
    }


    #endregion



    #region Spawn Targets

    private void SpawnTapTarget()
    {
        Debug.Log("SpawnTapTarget");
        GameObject target = Instantiate(tapPrefab, skillMovesPlayArea);

        currentTapTarget = target.GetComponent<RectTransform>();
    }


    #endregion

    #region Register Player Action

    public void RegisterPlayerAction(SkillAction action)
    {

        if (currentState != SkatingState.WaitingForAction)
            return;

        if (currentActionTimeoutCoroutine != null)
        {
            StopCoroutine(currentActionTimeoutCoroutine);
        }

        // reset timer whether correct or not
        actionTimerFill.fillAmount = 0f;

        currentState = SkatingState.EvaluatingAction;

        // check this is in the correct action
        if (action == currentAction)
        {
            feedbackText.text = "Action Correct";
            successfulActions++;
            Debug.Log("Correct Action");
        }
        else
        {
            feedbackText.text = "Action Wrong";
            failedActions++;
            Debug.Log("Incorrect Action");
        }
        currentActionIndex++;
        StartNextAction();
    }

    #endregion


    #region Results

    private void ShowResults()
    {
        // The skills and thier actions have been completed - generate results
        currentState = SkatingState.Results;

        float accuracy = (float)successfulActions / (successfulActions + failedActions);

        feedbackText.text = "Routine Complete";

        Dictionary<JudgeData, float> scores = CalculateJudgesScores(selectedSkills, accuracy);

        DisplayResults(scores);
    }
     public Dictionary<JudgeData, float> CalculateJudgesScores(IReadOnlyList<SkatingSkill> routine, float accuracy)
    {
        Dictionary<JudgeData, float> scores = new();

        foreach (var judge in JudgeManager.Instance.judges)
        {
            scores.Add(judge, CalculateJudgeScore(judge, routine, accuracy));
        }

        return scores;
    }

    public float CalculateJudgeScore(JudgeData judge, IReadOnlyList<SkatingSkill> routine, float accuracy)
    {

        float totalDuration = GetRoutineDuration(routine);
        float coverageRatio = Mathf.Clamp01(totalDuration / maxDuration);

        // accuracy is a percentage - refactor to calculate a score with a maximum of 10
        float executionScore = accuracy * coverageRatio * 10f;

        float difficultyScore = CalculateDifficultyScore(routine);

        float judgeBias = CalculateJudgeBias(judge, routine);

        float finalScore = 0;

        finalScore += executionScore * JudgeManager.Instance.GetWeighting(JudgeScoreCategory.Execution) * judgeBias;
        finalScore += difficultyScore * JudgeManager.Instance.GetWeighting(JudgeScoreCategory.Difficulty) * 10f;

        finalScore *= Mathf.Lerp(1.2f, 0.8f, judge.strictness);

        return Mathf.Clamp(finalScore, 0f, 10f);
    }



    private float CalculateDifficultyScore(IReadOnlyList<SkatingSkill> routine)
    {

        float score = 0f;
        float maximumScore = maxSkillDifficulty * maxDuration;

        if (maximumScore <= 0f)
            return 0f;

        foreach (var skill in routine)
        {
            // each skill has a difficulty level and a duration
            score += skill.difficultyScore * skill.duration;
        }
        return score / maximumScore;
    }


    private float CalculateJudgeBias(JudgeData judge, IReadOnlyList<SkatingSkill> routine)
    {
        // Calculate duration of all the skills
        float totalDuration = 0f;
        float favouriteSkill = 0f;

        foreach (var skill in routine)
        {
            totalDuration += skill.duration;

            foreach (var value in skill.skillValues)
            {
                if (value.category == judge.favouriteCategory)
                {
                    // if the skill is the judges favourite, calculate how much of the total routine did the skill include and show bias
                    favouriteSkill += value.value * skill.duration;
                }
            }
        }
        if (totalDuration <= 0f)
        {
            return 1f;
        }
        float averageAffinity = favouriteSkill / totalDuration;
        return Mathf.Lerp(1f, judge.favouriteCategoryMultiplier, averageAffinity);
    }

    public void DisplayResults(Dictionary<JudgeData, float> scores)
    {
        ClearExistingTargets();
        JudgesScore.text = "Judges Scores:";
        float finalScore = 0f;

        List<KeyValuePair<JudgeData, float>> sortedScores = new List<KeyValuePair<JudgeData, float>>(scores);

        sortedScores.Sort((a, b) => b.Value.CompareTo(a.Value));

        foreach (KeyValuePair<JudgeData, float> score in sortedScores)
        {
            finalScore += score.Value;
            JudgesScore.text += $"\n {score.Key.judgeName} :{score.Value:F1}";
        }

        IceSkatingGame.Instance.score = (int)finalScore;
        JudgesScore.text += $"\nFinal Score: {finalScore:F1}";
        float averageScore = sortedScores.Count > 0 ? finalScore / sortedScores.Count : 0f;
        JudgesScore.text += $"\nAverage Score: {averageScore:F1}";
        StartCoroutine(EndGame());
    }


    #endregion



    #region End Game

    private IEnumerator EndGame()
    {
        Debug.Log("End Game in 3");
        yield return new WaitForSeconds(1);

        Debug.Log("End Game in 2");
        yield return new WaitForSeconds(1);

        Debug.Log("End Game in 1");
        yield return new WaitForSeconds(1);

        skillsStartButton.gameObject.SetActive(false);
        IceSkatingGame.Instance.CheckForCompletion();
    }

    #endregion



    #region Helper Methods


    private float GetRoutineDuration(IReadOnlyList<SkatingSkill> routine)
        {
            float total = 0f;
            foreach (var skill in routine)
            {
                total += skill.duration;
            }
            return total;
        }


    private float GetActionWindow()
    {
        //return 3f;
        switch (currentSkill.skillDifficulty)
        {
            case Difficulty.Easy:
                return 2f;
            case Difficulty.Intermediate:
                return 1.5f;
            case Difficulty.Advanced:
                return 1f;
            case Difficulty.Expert:
                return 0.5f;
            default:
                return 1f;
        }
    }

    private void ClearExistingTargets()
    {
        foreach (Transform child in skillMovesPlayArea)
        {
            Destroy(child.gameObject);
        }
    }

    #endregion


}
