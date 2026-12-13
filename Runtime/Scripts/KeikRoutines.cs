using System;
using System.Collections;
using UnityEngine;

namespace KeikUtils

{
    public static class KeikRoutines
    {
        public static IEnumerator Fade(Action<float> setter, float initialValue, float targetValue, float duration)
        {
            float elapsedTime = 0f;
            setter?.Invoke(initialValue);
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                setter(Mathf.Lerp(initialValue, targetValue, Mathf.Clamp01(elapsedTime / duration)));
                yield return null;
            }
            setter(targetValue);
        }

        public static IEnumerator Fade(Action<float> setter, float initialValue, float targetValue, float duration, AnimationCurve curve)
        {
            float elapsedTime = 0f;
            setter?.Invoke(initialValue);
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                setter(Mathf.Lerp(initialValue, targetValue, curve.Evaluate(elapsedTime / duration)));
                yield return null;
            }
            setter(targetValue);
        }

        public static IEnumerator Fade(Action<float> easingFunction, float duration)
        {
            float elapsedTime = 0f;
            easingFunction?.Invoke(0);
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                easingFunction?.Invoke(elapsedTime / duration);
                yield return null;
            }
            easingFunction?.Invoke(1f);
        }
    }
}