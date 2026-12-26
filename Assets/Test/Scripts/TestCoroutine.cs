using System.Collections;
using System.Collections.Generic;
using Framework;
using UnityEngine;

namespace Test
{
    public class TestCoroutine : MonoBehaviour
    {
        public float _timeScale = 1;
        public float _delay = 1;
        public bool _useRealTime;

        void Start()
        {
            StartCoroutine(RunCoroutine());
        }

        private IEnumerator RunCoroutine()
        {
            while (true)
            {
                yield return GetWaitForSeconds(_delay);
                Debug.Log("等待完毕");
            }
        }

        protected object GetWaitForSeconds(float time)
        {
            if (_useRealTime)
            {
                return Yielder.WaitForSecondsRealtime(time);
            }
            return Yielder.WaitForSeconds(time);
        }

        private void OnValidate()
        {
            Time.timeScale = _timeScale;
        }
    }
}