using System;
using UnityEngine;

// A covered hand must not release or rearm the other hand's web.
public static class SkylineDualHandChecks
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Dual hand check failed: " + message);
    }

    public static void Run()
    {
        foreach (float rate in new float[] { 45, 72, 90, 120 })
        {
            float dt = 1f / rate;
            var left = new SkylineGesture();
            var right = new SkylineGesture();
            int leftShots = 0, rightShots = 0, leftReleases = 0, rightReleases = 0;

            void Count(SkylineGesture.Change action, ref int shots, ref int releases)
            {
                if (action == SkylineGesture.Change.Fire) shots++;
                if (action == SkylineGesture.Change.Release) releases++;
            }

            void Tick(float seconds, bool leftVisible, bool leftPose, bool leftOpen,
                bool rightPose, bool rightOpen)
            {
                for (int i = 0; i < Mathf.CeilToInt(seconds / dt); i++)
                {
                    Count(left.Update(dt, leftVisible, leftPose, leftPose, leftOpen), ref leftShots, ref leftReleases);
                    Count(right.Update(dt, true, rightPose, rightPose, rightOpen), ref rightShots, ref rightReleases);
                }
            }

            Tick(.15f, true, false, true, false, true);
            Tick(.12f, true, true, false, true, false);
            Check(leftShots == 1 && rightShots == 1 && left.Held && right.Held, "both casts");
            Tick(.30f, false, false, false, true, false);
            Check(leftReleases == 1 && !left.Held && rightReleases == 0 && right.Held, "loss only releases left");
            Tick(.30f, true, true, false, true, false);
            Check(leftShots == 1 && rightShots == 1, "returning in the firing pose does not fire");
            Tick(.15f, true, false, true, true, false);
            Tick(.12f, true, true, false, true, false);
            Check(leftShots == 2 && left.Held && rightShots == 1 && right.Held, "open hand only rearms left");
            left.Reset();
            Tick(.15f, true, false, false, false, true);
            Check(leftReleases == 1 && rightReleases == 1 && !left.Held && !right.Held, "right still releases after left is reset");
        }
        Debug.Log("SKYLINE_DUAL_HAND_OK independent casting and recovery at 45, 72, 90 and 120 Hz");
    }
}
