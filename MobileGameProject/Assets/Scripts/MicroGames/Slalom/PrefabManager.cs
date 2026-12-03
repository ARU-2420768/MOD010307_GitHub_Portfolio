using System;
using UnityEngine;
using MicrogameCourse.Framework;
using MicrogameCourse.Microgames;
using Unity.VisualScripting;


namespace MicrogameCourse.Framework
{
    public class PrefabManager : MicrogameBehaviour
    {

        public event Action<PrefabManager> OnGateExitedTop;

        private SlalomGame game;
        private MicrogameSession session;

        private GameObject playArea;
        private float playAreaTopBoundary;

        

        private void Awake()
        {
            session = FindFirstObjectByType<MicrogameSession>();
            game = FindFirstObjectByType<SlalomGame>();
            playArea = GameObject.Find("PlayAreaSlope");
            playAreaTopBoundary = playArea.GetComponent<SpriteRenderer>().bounds.max.y;
        }

        private void Update()
        {
            if (!session.isTimerStarted) return;

            transform.position += Mathf.Clamp(game.gateMoveSpeed,game.gateMinMoveSpeed, game.gateMaxMoveSpeed) * Time.deltaTime * Vector3.up;

            if(transform.position.y >= playAreaTopBoundary + 0.25)
            {
                OnGateExitedTop?.Invoke(this);
                Destroy(gameObject);
                return;
            }
        }


    }
}