using System;
using UnityEngine;

namespace CCLBStudio.Extensions
{
    public static class AnimationCurveExtender
    {
        private const float NormalizationTolerance = 1e-5f;
        
        public static AnimationCurve RemapX01(this AnimationCurve curve)
        {
            if (curve == null)
            {
                throw new ArgumentNullException(nameof(curve));
            }

            int length = curve.length;
            if (length == 0)
            {
                return new AnimationCurve();
            }

            Keyframe[] sourceKeys = curve.keys;
            Keyframe[] newKeys = new Keyframe[length];

            float minTime = sourceKeys[0].time;
            float maxTime = sourceKeys[length - 1].time;
            float duration = maxTime - minTime;

            if (length == 1 || Mathf.Approximately(duration, 0f))
            {
                for (int i = 0; i < length; i++)
                {
                    Keyframe k = sourceKeys[i];
                    k.time = 0f;
                    k.inTangent = 0f;
                    k.outTangent = 0f;
                    newKeys[i] = k;
                }
            }
            else
            {
                for (int i = 0; i < length; i++)
                {
                    Keyframe k = sourceKeys[i];

                    k.time = (k.time - minTime) / duration;

                    k.inTangent *= duration;
                    k.outTangent *= duration;

                    newKeys[i] = k;
                }
            }

            return new AnimationCurve(newKeys)
            {
                preWrapMode = curve.preWrapMode,
                postWrapMode = curve.postWrapMode
            };
        }
        
        public static bool IsNormalizedOnX(this AnimationCurve curve)
        {
            if (curve == null)
            {
                throw new ArgumentNullException(nameof(curve));
            }

            int length = curve.length;
            if (length < 2)
            {
                return false;
            }
            
            float firstTime = curve[0].time;
            float lastTime = curve[length - 1].time;

            return Mathf.Abs(firstTime) <= NormalizationTolerance && Mathf.Abs(lastTime - 1f) <= NormalizationTolerance;
        }
    }
}