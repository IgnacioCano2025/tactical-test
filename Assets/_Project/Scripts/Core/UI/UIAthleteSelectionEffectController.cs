using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.UI
{
    public class UIAthleteSelectionEffectController: MonoBehaviour
    {
        [SerializeField] private LocalPlayer player;
        [SerializeField] private LocalPlayer opponent;
        [SerializeField] private GameObject selectionObject;
        [SerializeField] private Vector3 offset;
        [SerializeField] private float moveMagnitude;
        [SerializeField] private float rotationAmount;
        
        public void Start()
        {
            player.OnAthleteSelected += AthleteSelected;
            opponent.OnAthleteSelected += AthleteSelected;

            player.OnAthleteDeselected += AthleteDeselected;
            opponent.OnAthleteDeselected += AthleteDeselected;
        }

        private void Release()
        {
            player.OnAthleteSelected -= AthleteSelected;
            opponent.OnAthleteSelected -= AthleteSelected;
            
            player.OnAthleteDeselected -= AthleteDeselected;
            opponent.OnAthleteDeselected -= AthleteDeselected;
        }

        private void AthleteSelected(AthleteBehaviour athlete)
        {
            selectionObject.SetActive(true);
            selectionObject.transform.position = athlete.SelectedPositionPivot.position;
            Move();
        }
        
        private void AthleteDeselected(AthleteBehaviour obj)
        {
            selectionObject.SetActive(false);
        }
        
        [Button("Test Move")]
        private void Move()
        {
            transform.DOKill();
            selectionObject.transform.DOMove(Vector3.up * moveMagnitude + selectionObject.transform.position, 1).SetLoops(-1, LoopType.Yoyo);
            selectionObject.transform.DORotate(new Vector3(0, rotationAmount, 0), 2, RotateMode.FastBeyond360)
                .SetLoops(-1, LoopType.Incremental)
                .SetEase(Ease.InOutSine);
        }
    }
}