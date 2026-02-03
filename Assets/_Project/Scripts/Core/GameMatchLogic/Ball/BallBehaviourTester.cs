using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Ball
{
    public class BallBehaviourTester : MonoBehaviour
    {
        [Title("Dependencies")]
        [SerializeField] private BallBehaviour ball;
        [SerializeField] private Transform resetPosition;
        
        [Title("Low Pass Settings")] 
        [SerializeField] private List<Transform> lowPassDestinations;
        
        [Title("High Pass Settings")] 
        [SerializeField] private List<Transform> highPassDestinations;
        
        [Title("Shoot Pass Settings")] 
        [SerializeField] private Transform shootDestinations;

        [Title("Actions", "Ball possible movement")] 
        [Button("Reset Position")]
        public void ResetPosition()
        {
            var transform1 = ball.transform;
            transform1.position = resetPosition.position;
            transform1.rotation = Quaternion.identity;
        }
        
        [Button("Low Pass")]
        public void TestLowPass()
        {
            var randomIndex = Random.Range(0, lowPassDestinations.Count - 1);
            ball.ExecuteLowPass(lowPassDestinations[randomIndex].position);
        }
        
        [Button("High Pass")]
        public void TestHighPass()
        {
            var randomIndex = Random.Range(0, highPassDestinations.Count - 1);
            ball.ExecuteHighPass(highPassDestinations[randomIndex].position);
        }
                
        [Button("Shoot")]
        public void TestShoot()
        {
            ball.ExecuteShoot(shootDestinations.position);
        }
        
        [Button("Shoot with bounce")]
        public void TestShootWithBounce()
        {
            ball.ExecuteShootWithBounce(shootDestinations.position);
        }
    }
}