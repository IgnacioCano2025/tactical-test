using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public class SquadManager: MonoBehaviour
    {
        [AssetsOnly]
        [SerializeField] private List<GameObject> athleteBehaviourPrefabs;
        [SerializeField] private SquadSettings squadSettings; //TODO: This will be provide by a service

        public List<AthleteBehaviour> AthletesInSquad { get; private set; }
        public Dictionary<AthleteBehaviour, Vector2Int> _pitchFormationLeft;
        public Dictionary<AthleteBehaviour, Vector2Int> _pitchFormationRight;

        private Transform _athleteParentTransform;
        private Vector3 _spawnPosition = new Vector3(9.5f,0f,5.5f);
        
        //TODO: Using a Object Pool and only setting up the GameObjects.

        public void Init(LocalPlayer player)
        {
            AthletesInSquad = new List<AthleteBehaviour>();
            _athleteParentTransform = new GameObject($"{player.name} Athletes").GetComponent<Transform>();

            int prefabIndex = 0;
            foreach (var athleteData in squadSettings.squadAthletes)
            {
                var newAthlete = Instantiate(athleteBehaviourPrefabs[prefabIndex], _spawnPosition, Quaternion.identity)
                    .GetComponent<AthleteBehaviour>();

                //TODO: This might be better in other system. To be decided.
                if (player.IsVisitant)
                    newAthlete.transform.rotation = Quaternion.LookRotation(Vector3.back);

                newAthlete.transform.SetParent(_athleteParentTransform);

                AthletesInSquad.Add(newAthlete);
                prefabIndex++;
            }

            InitFormation(player);
        }

        private void InitFormation(LocalPlayer player)
        {
            _pitchFormationLeft = new Dictionary<AthleteBehaviour, Vector2Int >();
            _pitchFormationRight = new Dictionary<AthleteBehaviour, Vector2Int >();
            var athletesPositions = new List<Vector2Int>();

            for (int i = 0; i <= squadSettings.SquadPositionIndexes.GetUpperBound(0); i++)
            {
                for (int j = 0; j <= squadSettings.SquadPositionIndexes.GetUpperBound(1); j++)
                {
                    if (squadSettings.SquadPositionIndexes[i, j] == true)
                        athletesPositions.Add(new Vector2Int(i, j)); // TODO: Review this values for the matrix transformation
                }
            }
            
            // TODO: This need to validate the amount of players related to the amount of positions, there might be unwanted discrepancies.
            // Of course that might be solved by a prover provider or services which validates the formations(most likely the preferable choice)
            for (int i = 0; i < athletesPositions.Count; i++)
            {
                _pitchFormationLeft.Add(AthletesInSquad[i], athletesPositions[i]); 
                _pitchFormationRight.Add(AthletesInSquad[i], ArrayUtils.GetReflexElementOf(athletesPositions[i], ref squadSettings.SquadPositionIndexes)); 
                AthletesInSquad[i].Init(squadSettings.squadAthletes[i].GetAthleteData(), player);
            }

            AthletesInSquad[squadSettings.kickoffAthleteIndex].IsKickOffAthlete = true;
        }

        public Dictionary<AthleteBehaviour, Vector2Int> GetLeftFormation()
        {
            return new Dictionary<AthleteBehaviour, Vector2Int>(_pitchFormationLeft);
        }
        
        // TODO: Maybe will be more performant that each athlete know his own left and right positions when initialized
        public Dictionary<AthleteBehaviour, Vector2Int> GetRightFormation()
        {
            return new Dictionary<AthleteBehaviour, Vector2Int>(_pitchFormationRight);
        }
        
        public AthleteBehaviour GetKickoffAthlete()
        {
            // TODO: Validate that "index from end" expression is supported. 
            return AthletesInSquad[squadSettings.kickoffAthleteIndex];
        }

        public AthleteBehaviour GetAthleteWithTheBall()
        {
            var athleteWithBall = AthletesInSquad.FirstOrDefault(athlete => athlete.HasTheBall);

            if (athleteWithBall == null)
                Debug.LogWarning("The ball is not in your possession.");
            
            return athleteWithBall;
        }

        //TODO: After this should check if they are on the field
        public List<AthleteBehaviour> GetAthletesOnTheField()
        {
            var athletesOnThePitch = new List<AthleteBehaviour>();

            foreach (var athlete in AthletesInSquad)
                athletesOnThePitch.Add(athlete);
            
            return athletesOnThePitch;
        }
    }
}