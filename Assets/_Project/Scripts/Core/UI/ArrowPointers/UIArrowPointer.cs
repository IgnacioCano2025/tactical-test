using System.Collections;
using System.Collections.Generic;
using Cogobyte.SmartProceduralIndicators;
using DG.Tweening;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;
using UnityEngine.Serialization;

namespace TS._Project.Scripts.Core.UI.ArrowPointers
{
    
    public interface IArrowPointer
    {
        public void Show();
        public void Hide();
        public void DrawCurveArrowBetween(Vector3 from, Vector3 to);
        public void DrawStraightLineBetween(Vector3 from, Vector3 to);
    }

    public enum ArrowPointerType
    {
        Movement,
        Pass,
        Strike,
        Tackle,
        Mark
    }
    
    [RequireComponent(typeof(Renderer))]
    public class UIArrowPointer : MonoBehaviour, IArrowPointer
    {
        [Header("Dependencies")] [SerializeField]
        private SmartArrow _smartArrow;

        [SerializeField] private BezierArrowPath _arrowPath;
        
        [Header("Settings")] [SerializeField] private float curveLineUpFactor;
        [SerializeField] private float straightLineUpFactor;
        [SerializeField] private float scrollingSpeed;
        [SerializeField] private float arrowFillTime;
        [SerializeField] private Vector3 offset;
        [MinMaxSlider(0,1)]
        [SerializeField] private Vector2 pathPercentageThresholds;

        [SerializeField] private bool useCustomArrowTip;
        [FormerlySerializedAs("pointerTip")]
        [ShowIf("useCustomArrowTip")][FoldoutGroup("Custom Arrow Tip")]
        [SerializeField] private GameObject customArrowTip;
        [ShowIf("useCustomArrowTip")] [Range(-0.5f, 0.5f)][FoldoutGroup("Custom Arrow Tip")]
        [SerializeField] private float directionOffsetMultiplier;
        [ShowIf("useCustomArrowTip")] [Range(-0.5f, 0.5f)][FoldoutGroup("Custom Arrow Tip")]
        [SerializeField] private float yDirectionOffsetMultiplier;
        
        // TODO: Remove After
        [Header("Debugging")] [SerializeField] private TileBehaviour TileA;
        [SerializeField] private TileBehaviour TileB;
        
        public bool InUse { get; set; }
        
        private Renderer _arrowRenderer;
        //private List<Vector3>
        
        [Button("Test Straight Arrow")]
        public void Test()
        {
            Init();
            DrawStraightLineBetween(TileA.WorldPosition, TileB.WorldPosition);
            Show();
        }
        
        [Button("Test Curved Arrow")]
        public void TestB()
        {
            Init();
            DrawCurveArrowBetween(TileA.WorldPosition, TileB.WorldPosition);
            Show();
        }
        
        public void Init()
        {
            _arrowRenderer = GetComponent<Renderer>();
            
            _arrowPath.bezierSpline.points.Clear();
            _arrowPath.bezierSpline.points.Add(new BezierArrowPath.BezierSplinePoint());
            _arrowPath.bezierSpline.points.Add(new BezierArrowPath.BezierSplinePoint());

            if (useCustomArrowTip)
            {
                _smartArrow.arrowHead = null;
                customArrowTip.SetActive(false);
            }
        }

        public void Show()
        {
            _arrowRenderer.enabled = true;
            StopAllCoroutines();
            StartCoroutine(FillArrow());
            StartCoroutine(ScrollArrowBody());
        }

        public void Hide()
        {
            _arrowRenderer.enabled = false;
            StopAllCoroutines();

            if (useCustomArrowTip)
            {
                customArrowTip.SetActive(false);
            }
        }

        public void DrawCurveArrowBetween(Vector3 from, Vector3 to)
        {
            from += offset;
            to += offset;
            
            _arrowPath.bezierSpline.points[0].position = from;
            _arrowPath.bezierSpline.points[0].outTangent = from;
            _arrowPath.bezierSpline.points[1].position = to;

            var tangentPosition = Vector3.Lerp(from, to, 0.5f);
            tangentPosition += Vector3.up * curveLineUpFactor * Vector3.Distance(from, to);
            _arrowPath.bezierSpline.points[1].inTangent = tangentPosition;
            _smartArrow.UpdateArrow();
        }

        public void DrawStraightLineBetween(Vector3 from, Vector3 to)
        {
            from += offset;
            to += offset;
            
            _arrowPath.bezierSpline.points[0].position = from;
            _arrowPath.bezierSpline.points[0].outTangent = from;
            _arrowPath.bezierSpline.points[1].position = to;

            var tangentPosition = Vector3.Lerp(from, to, 0.5f);
            tangentPosition += Vector3.up * straightLineUpFactor;
            _arrowPath.bezierSpline.points[1].inTangent = tangentPosition;
            _smartArrow.UpdateArrow();
        }

        protected IEnumerator FillArrow()
        {
            _smartArrow.EndPercentage = 0;
            _smartArrow.StartPercentage = pathPercentageThresholds.x;
            _smartArrow.UpdateArrow();
            
            DOTween.To(x => _smartArrow.EndPercentage = x, 0, pathPercentageThresholds.y, arrowFillTime).SetEase(Ease.OutCubic);

            if (useCustomArrowTip)
            {
                customArrowTip.SetActive(true);

                Vector3[] path = new Vector3[_arrowPath.bezierSpline.points.Count];

                for (int i = 0; i < path.Length; i++)
                {
                    path[i] = _arrowPath.bezierSpline.points[i].position;
                }
             
                var to =  path[Mathf.Max(path.Length-1,0)];
                var direction = (to - path[0]).normalized;
                to += Vector3.up*yDirectionOffsetMultiplier + (direction * directionOffsetMultiplier) ;
               
                path[Mathf.Max(path.Length - 1, 0)] = to;

                customArrowTip.transform.position = path[0];
                customArrowTip.transform.DOPath(path, arrowFillTime - 0.1f);

                customArrowTip.transform.LookAt(customArrowTip.transform.position + direction);
            }
            
            float elapsedTime = 0;
            while (elapsedTime < arrowFillTime)
            {
                elapsedTime += Time.deltaTime;
                _smartArrow.UpdateArrow();
                yield return null;
            }
        }

        protected IEnumerator ScrollArrowBody()
        {
            while (_arrowRenderer.enabled == true)
            {
                _smartArrow.bodyRenderers[0].displacement += Time.deltaTime * scrollingSpeed;
                _smartArrow.UpdateArrow();
                yield return null;
            }
        }
    }
}