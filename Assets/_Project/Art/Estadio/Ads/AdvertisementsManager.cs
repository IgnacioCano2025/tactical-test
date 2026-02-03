using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TS
{
    public class AdvertisementsManager : MonoBehaviour
    {
        public int numberOfAds;
        public float intervalTime = 3f;
        public float transitionSpeed = 1f;
        public float scrollSpeed = 0.2f;
        public int numberOfRepetitions = 10;

        private float uvAd;
        private float timeToSwitch;
        private float switching;
        private Material mat;
        private bool isSwitching;
        private float timesChanged;

        private float scrollTime;

        // Start is called before the first frame update
        void Start()
        {
            uvAd = 1f / numberOfAds;  
            
            timesChanged = uvAd;
            switching = 0f;
            mat = GetComponent<MeshRenderer>().sharedMaterial;
            mat.SetFloat("_Interval", 0f);
            mat.SetFloat("_NumberofAds", (float)numberOfAds);
            mat.SetFloat("_Speed", scrollSpeed);
            mat.SetFloat("_NumberofRepetitions", numberOfRepetitions);
        }

        // Update is called once per frame
        void Update()
        {
            scrollTime += Time.deltaTime;

            if (scrollTime >= Mathf.PI * 2) 
            {
                scrollSpeed = 0f;
            }

            if (!isSwitching)
            {
                timeToSwitch += Time.deltaTime;
            }

            if (timeToSwitch >= intervalTime)
            {
                isSwitching = true;
                switching += Time.deltaTime * transitionSpeed;
                mat.SetFloat("_Interval", switching);
            }

            if (switching >= timesChanged)
            {
                timeToSwitch = 0f;
                isSwitching = false;
                timesChanged += uvAd;
            }

            if (switching >= 1f)
            {
                switching = 0f;
                timesChanged = uvAd;
            }
        }
    }
}
