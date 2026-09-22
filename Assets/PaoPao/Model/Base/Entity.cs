using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PaoPao
{

    public class Entity : MonoBehaviour
    {

        public A AddComponent<A>() where A : Entity
        {
            var com = gameObject.AddComponent<A>();
            Game.ComponentSystem.Awake(com);
            return com;
        }
        public A AddComponent<A, B>(B b) where A : Entity
        {
            var com = gameObject.AddComponent<A>();
            Game.ComponentSystem.Awake(com, b);
            return com;
        }
        public A AddComponent<A, B, C>(B b, C c) where A : Entity
        {
            var com = gameObject.AddComponent<A>();
            Game.ComponentSystem.Awake(com, b, c);
            return com;
        }
        public A AddComponent<A, B, C, D>(B b, C c, D d) where A : Entity
        {
            var com = gameObject.AddComponent<A>();
            Game.ComponentSystem.Awake(com, b, c, d);
            return com;
        }
        public new T GetComponent<T>() where T : Entity
        {
            return gameObject.GetComponent<T>();
        }

    }
}


