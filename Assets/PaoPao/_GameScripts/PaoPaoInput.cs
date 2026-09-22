using System.Collections;
using System.Collections.Generic;
using UnityEngine;



namespace PaoPao
{


    public static class PaoPaoInput
    {
        public static float Sensitivity { get; private set; } = 3;
        public static float Gravity { get; private set; } = 3;
        public static float Horizontal { get; set; }


        public static bool isLeftPressed = false;
        public static bool isRightPressed = false;
        public static float GetAxis(string axisName)
        {
            float target = 0;
            if (isLeftPressed && !isRightPressed)
                target = -1;
            else if (isRightPressed && !isLeftPressed)
                target = 1;

            // 平滑靠近 target
            if (Horizontal < target)
            {
                Horizontal += Sensitivity * Time.deltaTime;
                if (Horizontal > target) Horizontal = target;
            }
            else if (Horizontal > target)
            {
                Horizontal -= Sensitivity * Time.deltaTime;
                if (Horizontal < target) Horizontal = target;
            }
            // 如果没有按下任何按钮，逐渐回到0
            if (target == 0)
            {
                if (Horizontal > 0)
                {
                    Horizontal -= Gravity * Time.deltaTime;
                    if (Horizontal < 0) Horizontal = 0;
                }
                else if (Horizontal < 0)
                {
                    Horizontal += Gravity * Time.deltaTime;
                    if (Horizontal > 0) Horizontal = 0;
                }
            }
            return Horizontal;
        }
    }

}

