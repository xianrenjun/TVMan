using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BakeMesh : MonoBehaviour
{
    [ContextMenu("Bake Mesh")]
    void Bake()
    {
        var smr = GetComponent<SkinnedMeshRenderer>();
        var mesh = new Mesh();
        smr.BakeMesh(mesh);
        GetComponent<MeshFilter>().mesh = mesh;
    }
}
