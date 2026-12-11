using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MicrogameCourse.Framework;
using MicrogameCourse.ProgressionFramework;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

namespace MicrogameCourse.Microgames
{
    public class GatesPrefabManager : MonoBehaviour
    {
        [SerializeField] private GateDefinition[] gatesPrefabs;
        [SerializeField] private GateDefinition gatesPrefabsSSS;
        [SerializeField] private GateDefinition gatesPrefabsSS;
        [SerializeField] private GateDefinition gatesPrefabsSC;
        [SerializeField] private GateDefinition gatesPrefabsTC;
        [SerializeField] private GateDefinition gatesPrefabsTCR;
        [SerializeField] private GateDefinition gatesPrefabsTS;
        [SerializeField] private GateDefinition gatesPrefabsSFS;

        [SerializeField] private int location = 7;
        [SerializeField] private Transform playArea;
        //[SerializeField] private Vector3 lastGateSpawnLocation = new Vector3(0f,0.45f,0f);
        [SerializeField] private Vector3 newGateSpawnLocation;
        [SerializeField] private float laneWidth = 0.06f;

        private SlalomGame game;
        private int biasDirection = 1;
        private float offsetSpawnY = -0.1f;

        private void Awake()
        {
            game = FindFirstObjectByType<SlalomGame>();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {

            // Create Start Game
            CreateSpecificGateFromPrefab(gatesPrefabsSSS);
            CreateSpecificGateFromPrefab(gatesPrefabsSSS);

            // Generate 60 new gates
            for(int i = 0; i < 9; i++){
                CreateNewGateFromPrefab();
            }
            game.lastGateSpawnLocation += new Vector3(0f, -offsetSpawnY, 0f);
        }

        private void CreateSpecificGateFromPrefab(GateDefinition gatePrefabDefinition)
        {
            // The initial gates should be generated so the game doesn't start on a turn
            GameObject gate = Instantiate(gatePrefabDefinition.prefab, playArea);
            
            PrefabManager gatePrefabManager = gate.GetComponent<PrefabManager>();
            AttachGateExitListener(gatePrefabManager);

            int direction = Random.value < 0.5f ? -1 : 1;
            float yRotation = direction == 1 ? 0f : 180f;

            location += direction;

            gate.transform.localPosition = game.lastGateSpawnLocation;
            gate.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);

            float horizontalShift = (gatePrefabDefinition.nextOffset * laneWidth * direction);
            game.lastGateSpawnLocation += new Vector3(horizontalShift,offsetSpawnY,0f);
        }

        private void AttachGateExitListener(PrefabManager gatePrefabManager)
        {
            gatePrefabManager.OnGateExitedTop += HandleGateExitedTop;
        }

        private void HandleGateExitedTop(PrefabManager exitedGate)
        {
            offsetSpawnY = 0f;
            CreateNewGateFromPrefab();
        }

        private void CreateNewGateFromPrefab()
        {
            List<GateDefinition> matchedConnections = new();

            // Convert location to binary
            GateConnection requiredConnection = (GateConnection)(1 << (location - 1));

            // Loop through each gateprefab - determine if the gatePrwefab is allowed in the position location 
            foreach(var gatePrefab in gatesPrefabs)
            {
                if (gatePrefab.allowedLocations.HasFlag(requiredConnection))
                {
                    matchedConnections.Add(gatePrefab);
                }
            }


            // From the allowed prefabs, choose one at ramdom and choose direction at random - unless the gate is at the egde of the screen, in which case head back towards the middle
            if (matchedConnections.Count > 0)
            {
                GateDefinition selectedGate = matchedConnections[Random.Range(0, matchedConnections.Count)];

                // determine that if the location is further fron the center, then there is less bias towards moving to the outer egdes
                float biasStrength = Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f);

                if (location >= 12)
                {
                    biasDirection = -1;
                }
                else if (location <= 2)
                {
                    biasDirection = 1;
                }

                // Even when the gate is at the edge there is still a random chance the gate will go off the edge of the map
                int direction; // = Random.value < biasStrength ? biasDirection : -biasDirection;
                
                if (location >= 12)
                {
                    direction = -1;
                }
                else if (location <= 2)
                {
                    direction = 1;
                }
                else
                {
                    direction = Random.value < biasStrength? biasDirection : -biasDirection;
                }

                // rotate the gate if required
                float yRotation = direction == 1 ? 0f : 180f;

                GameObject gate = Instantiate(selectedGate.prefab, playArea);

                PrefabManager gatePrefabManager = gate.GetComponent<PrefabManager>();
                AttachGateExitListener(gatePrefabManager);

                gate.transform.localPosition = game.lastGateSpawnLocation;
                gate.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
                foreach(var g in gate.GetComponentsInChildren<GateSuccess>())
                    g.onGateTriggered.AddListener(game.GateTriggered);

                foreach(var slowdownTrigger in gate.GetComponentsInChildren<SlowdownTriggerManager>())
                    slowdownTrigger.onSlowdownTriggerEntered.AddListener(game.SlowdownTriggered);

                //Debug.Log($"Spawned: {selectedGate.prefab.name}");
                location += selectedGate.nextOffset * direction;
                game.lastGateSpawnLocation += new Vector3(0.06f * (selectedGate.nextOffset) * direction, offsetSpawnY, 0f);

            }
        }

    }

}
