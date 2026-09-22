using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PaoPao
{

    public class ReferenceCollector : MonoBehaviour
    {
        public List<Object> references = new List<Object>();

        public T Get<T>(string name) where T : Object
        {
            foreach (Object obj in references)
            {
                if (obj.name == name)
                {
                    return obj as T;
                }
            }
            return null;
        }
    }
}


