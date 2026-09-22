using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PaoPao

{

    public interface IModule
    {

        void OnEnter();
        void OnUpdate();
        void OnExit();
    }
    


}
