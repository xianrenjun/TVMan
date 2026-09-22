using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PaoPao
{
    [CreateAssetMenu(fileName = "TiliResource", menuName = "PaoPao/TiliResource", order = 2)]
    public class TiliResource : ScriptableObject
    {
      
        static TiliResource instance;
        public static TiliResource Instance
        {
            get
            {
                if (instance == null)
                {
                    Log.Debug("==Resources.Load<TiliResource>==");
                    instance = Resources.Load<TiliResource>("TiliResource");
                }
                return instance;
            }
        }

        /// <summary>
        /// 体力不足的对话框
        /// </summary>
        public Canvas TiliMessageBoxPanel;
    }
}