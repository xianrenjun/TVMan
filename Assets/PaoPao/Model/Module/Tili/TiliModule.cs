using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace PaoPao
{
    /// <summary>
    /// 体力模块,依赖Notice模块
    /// 开始游戏的时候调用 通过 ModuleManager 调用 ConsumeTili扣除体力,不够体力会自动弹出TiliMessageBoxPanel
    /// 显示体力值和体力恢复时间需要在场景挂载TiliIndicatorPanel
    /// 
    /// 
    /// 要补充字体
    /// 体力不足
    /// 是否补充所有体力
    /// 获取
    /// </summary>
    public class TiliModule : IModule
    {
        private const string TILI_COUNT_KEY = "TiliCount";
        private const string LAST_TILI_TIME_KEY = "LastTiliTime";
        public const int MAX_TILI = 5;
        private const int TILI_RECOVER_MINUTES = 5;

        private int currentTili;
        private DateTime lastTiliTime;
        private bool isRunning = false;

        public void OnEnter()
        {
            Log.Debug("TiliModule OnEnter");
            LoadTiliData();
            UpdateTiliFromTime();
            StartTiliRecovery();
        }

        public void OnExit()
        {
            isRunning = false;
            SaveTiliData();
        }

        public void OnUpdate()
        {
        }

        /// <summary>
        /// 从PlayerPrefs加载体力数据
        /// </summary>
        private void LoadTiliData()
        {
            currentTili = Game.GetInt(TILI_COUNT_KEY, MAX_TILI);

            // 加载上次体力恢复时间
            string timeString = Game.GetString(LAST_TILI_TIME_KEY, "");
            if (string.IsNullOrEmpty(timeString))
            {
                lastTiliTime = DateTime.Now;
            }
            else
            {
                if (!DateTime.TryParse(timeString, out lastTiliTime))
                {
                    lastTiliTime = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// 保存体力数据到PlayerPrefs
        /// </summary>
        private void SaveTiliData()
        {
            Game.SetInt(TILI_COUNT_KEY, currentTili);
            Game.SetString(LAST_TILI_TIME_KEY, lastTiliTime.ToString());
            Game.Save();
        }

        /// <summary>
        /// 根据离线时间更新体力值
        /// </summary>
        private void UpdateTiliFromTime()
        {
            if (currentTili >= MAX_TILI)
            {
                return;
            }

            DateTime now = DateTime.Now;
            TimeSpan timeDiff = now - lastTiliTime;
            int minutesPassed = (int)timeDiff.TotalMinutes;

            if (minutesPassed >= TILI_RECOVER_MINUTES)
            {
                int tiliToAdd = minutesPassed / TILI_RECOVER_MINUTES;
                currentTili = Mathf.Min(currentTili + tiliToAdd, MAX_TILI);

                // 更新最后恢复时间，只保留完整的恢复周期
                int completeCycles = minutesPassed / TILI_RECOVER_MINUTES;
                lastTiliTime = lastTiliTime.AddMinutes(completeCycles * TILI_RECOVER_MINUTES);

                SaveTiliData();
                Log.Debug($"离线恢复体力: {tiliToAdd}, 当前体力: {currentTili}");
            }
        }

        /// <summary>
        /// 开始体力恢复循环
        /// </summary>
        private async void StartTiliRecovery()
        {
            isRunning = true;

            while (isRunning)
            {
                if (currentTili < MAX_TILI)
                {
                    // 计算距离下次恢复还需要多少时间
                    DateTime now = DateTime.Now;
                    TimeSpan timeSinceLastRecover = now - lastTiliTime;
                    TimeSpan recoveryInterval = TimeSpan.FromMinutes(TILI_RECOVER_MINUTES);

                    if (timeSinceLastRecover >= recoveryInterval)
                    {
                        // 可以恢复体力了
                        RecoverOneTili();
                    }
                    else
                    {
                        TimeSpan remainingTime = recoveryInterval - timeSinceLastRecover;
                        //Log.Debug("等待剩余时间", remainingTime);
                        // 等待剩余时间
                        await UniTask.Delay(remainingTime);
                        continue;
                    }
                }

                // 等待5分钟后再次检查
                await UniTask.Delay(TimeSpan.FromMinutes(TILI_RECOVER_MINUTES));
            }
        }

        /// <summary>
        /// 恢复一点体力
        /// </summary>
        private void RecoverOneTili()
        {
            if (currentTili < MAX_TILI)
            {
                currentTili++;
                lastTiliTime = DateTime.Now;
                SaveTiliData();
                Log.Debug($"恢复1点体力，当前体力: {currentTili}");
            }
        }

        /// <summary>
        /// 获取当前体力值
        /// </summary>
        /// <returns>当前体力值</returns>
        public int GetCurrentTili()
        {
            return currentTili;
        }

        /// <summary>
        /// 获取最大体力值
        /// </summary>
        /// <returns>最大体力值</returns>
        public int GetMaxTili()
        {
            return MAX_TILI;
        }

        /// <summary>
        /// 填满体力值
        /// </summary>
        public void FillTili()
        {
            currentTili = MAX_TILI;
            lastTiliTime = DateTime.Now;
            SaveTiliData();
            Log.Debug($"体力已填满: {currentTili}");
        }

        /// <summary>
        /// 扣除一点体力值
        /// </summary>
        /// <returns>是否成功扣除</returns>
        public bool ConsumeTili()
        {
            if (currentTili > 0)
            {
                currentTili--;
                SaveTiliData();
                Log.Debug($"消耗1点体力，当前体力: {currentTili}");

                // 如果体力从满变为不满，开始计时
                if (currentTili == MAX_TILI - 1)
                {
                    lastTiliTime = DateTime.Now;
                    SaveTiliData();
                }

                return true;
            }

            Log.Debug("体力不足，无法消耗");
            TiliMessageBoxPanel.ShowPanel();
            return false;
        }

        /// <summary>
        /// 获取下次体力恢复的剩余时间（秒）
        /// </summary>
        /// <returns>剩余秒数，如果体力已满返回0</returns>
        public int GetNextRecoverTimeInSeconds()
        {
            if (currentTili >= MAX_TILI)
            {
                return 0;
            }

            DateTime now = DateTime.Now;
            TimeSpan timeSinceLastRecover = now - lastTiliTime;
            int remainingSeconds = (TILI_RECOVER_MINUTES * 60) - (int)timeSinceLastRecover.TotalSeconds;

            return Mathf.Max(0, remainingSeconds);
        }
        /// <summary>
        /// 赠送体力
        /// </summary>
        /// <param name="amount">赠送的体力值</param>
        public void AddTili(int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            currentTili += amount;
            SaveTiliData();
            Log.Debug($"赠送{amount}点体力，当前体力: {currentTili}");
        }

        /// <summary>
        /// 检查是否有足够的体力
        /// </summary>
        /// <param name="requiredTili">需要的体力值</param>
        /// <returns>是否有足够体力</returns>
        public bool HasEnoughTili(int requiredTili = 1)
        {
            return currentTili >= requiredTili;
        }
    }
}
