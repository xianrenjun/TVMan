using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManagerData : MonoBehaviour
{
    [Header("Manager Controller")]
    private LevelManager Manager;
    private CharManager ManagerCharacter;
    private PoolEnermy EnemyPool;
    private UiLobbyManager LobbyController;

    private void Awake()
    {
        Manager = FindAnyObjectByType<LevelManager>();
        ManagerCharacter = FindAnyObjectByType<CharManager>();
        EnemyPool = FindAnyObjectByType<PoolEnermy>();
        LobbyController = FindAnyObjectByType<UiLobbyManager>();
        /// Next Addition
        CheckCurrentLevels();
    }
    void CheckCurrentLevels()
    {
        int levelNumber = LevelProgression.GetChallengeLevelNumber();

        EnemyPool.EnemyUp = false;
        EnemyPool.EnemyLeft = false;
        EnemyPool.EnemyRight = false;

        switch (levelNumber)
        {
            case 1:
                Manager.TotalRound = 130;
                EnemyPool.TotalEnemy = 8;
                EnemyPool.EnemyUp = true;
                break;
            case 2:
                Manager.TotalRound = 240;
                EnemyPool.TotalEnemy = 13;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyRight = true;
                break;
            case 3:
                Manager.TotalRound = 270;
                EnemyPool.TotalEnemy = 16;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                break;
            case 4:
                Manager.TotalRound = 270;
                EnemyPool.TotalEnemy = 15;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            case 5:
                Manager.TotalRound = 290;
                EnemyPool.TotalEnemy = 20;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            case 6:
                Manager.TotalRound = 290;
                EnemyPool.TotalEnemy = 16;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyRight = true;
                break;
            case 7:
                Manager.TotalRound = 290;
                EnemyPool.TotalEnemy = 20;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                break;
            case 8:
                Manager.TotalRound = 300;
                EnemyPool.TotalEnemy = 23;
                EnemyPool.EnemyUp = true;
                break;
            case 9:
                Manager.TotalRound = 320;
                EnemyPool.TotalEnemy = 25;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            case 10:
                Manager.TotalRound = 330;
                EnemyPool.TotalEnemy = 30;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyRight = true;
                break;
            case 11:
                Manager.TotalRound = 350;
                EnemyPool.TotalEnemy = 35;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                break;
            case 12:
                Manager.TotalRound = 370;
                EnemyPool.TotalEnemy = 35;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                break;
            case 13:
                Manager.TotalRound = 400;
                EnemyPool.TotalEnemy = 40;
                EnemyPool.EnemyUp = true;
                break;
            case 14:
                Manager.TotalRound = 420;
                EnemyPool.TotalEnemy = 45;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            case 15:
                Manager.TotalRound = 600;
                EnemyPool.TotalEnemy = 50;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            case 16:
                Manager.TotalRound = 600;
                EnemyPool.TotalEnemy = 50;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
            default:
                Manager.TotalRound = 600;
                EnemyPool.TotalEnemy = 50;
                EnemyPool.EnemyUp = true;
                EnemyPool.EnemyLeft = true;
                EnemyPool.EnemyRight = true;
                break;
        }
    }
}
