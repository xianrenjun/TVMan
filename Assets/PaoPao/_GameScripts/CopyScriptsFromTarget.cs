using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

public class CopyScriptsFromTarget : MonoBehaviour
{
    public GameObject target;

#if UNITY_EDITOR
    [ContextMenu("Copy Scripts From Target")]
    public void CopyAll()
    {
        if (target == null) return;
        var dst = gameObject;
        var map = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
        map[target] = dst;
        map[target.transform] = transform;

        var targetComponents = target.GetComponents<Component>();

        PrepareRequirements(dst, target, targetComponents);

        var created = new List<Component>();
        foreach (var comp in targetComponents)
        {
            if (comp == null) continue;
            if (comp is Transform) continue;
            EnsureRequiredComponents(dst, target, comp);

            ComponentUtility.CopyComponent(comp);
            int before = dst.GetComponents(comp.GetType()).Length;
            bool pasted = ComponentUtility.PasteComponentAsNew(dst);
            var newComps = dst.GetComponents(comp.GetType());
            if (!pasted || newComps.Length <= before)
            {
                var existing = dst.GetComponent(comp.GetType());
                if (existing != null)
                {
                    if (!ComponentUtility.PasteComponentValues(existing))
                    {
                        if (dst.GetComponent<Collider>() == null && dst.GetComponent<CharacterController>() == null)
                        {
                            if (dst.GetComponent<BoxCollider>() == null)
                            {
                                dst.AddComponent<BoxCollider>();
                            }
                        }
                        ComponentUtility.CopyComponent(comp);
                        ComponentUtility.PasteComponentValues(existing);
                    }
                    created.Add(existing);
                    map[comp] = existing;
                    continue;
                }

                if (dst.GetComponent<Collider>() == null && dst.GetComponent<CharacterController>() == null)
                {
                    if (dst.GetComponent<BoxCollider>() == null)
                    {
                        dst.AddComponent<BoxCollider>();
                    }
                }
                before = dst.GetComponents(comp.GetType()).Length;
                pasted = ComponentUtility.PasteComponentAsNew(dst);
                newComps = dst.GetComponents(comp.GetType());
                if (!pasted || newComps.Length <= before) continue;
            }
            Component newComp = newComps[newComps.Length - 1];
            created.Add(newComp);
            map[comp] = newComp;
        }

        foreach (var newComp in created)
        {
            var so = new SerializedObject(newComp);
            var it = so.GetIterator();
            bool enterChildren = true;
            while (it.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (it.propertyType == SerializedPropertyType.ObjectReference)
                {
                    var v = it.objectReferenceValue;
                    if (v == null) continue;
                    UnityEngine.Object mapped;
                    if (map.TryGetValue(v, out mapped))
                    {
                        it.objectReferenceValue = mapped;
                    }
                }
            }
            so.ApplyModifiedProperties();
        }
        EditorUtility.SetDirty(dst);
    }

    [ContextMenu("Copy Scripts From Target (Recursive)")]
    public void CopyAllRecursive()
    {
        if (target == null) return;
        var globalMap = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
        var pairs = new List<(GameObject src, GameObject dst)>();
        if (!BuildTransformPairs(target.transform, transform, globalMap, pairs)) return;

        var created = new List<Component>();
        foreach (var pair in pairs)
        {
            PrepareRequirements(pair.dst, pair.src, pair.src.GetComponents<Component>());
            MapExistingCore(pair.src, pair.dst, globalMap);
            CopyScriptsForPair(pair.src, pair.dst, globalMap, created);
        }

        foreach (var newComp in created)
        {
            var so = new SerializedObject(newComp);
            var it = so.GetIterator();
            bool enterChildren = true;
            while (it.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (it.propertyType == SerializedPropertyType.ObjectReference)
                {
                    var v = it.objectReferenceValue;
                    if (v == null) continue;
                    UnityEngine.Object mapped;
                    if (globalMap.TryGetValue(v, out mapped))
                    {
                        it.objectReferenceValue = mapped;
                    }
                }
            }
            so.ApplyModifiedProperties();
        }
        EditorUtility.SetDirty(gameObject);
    }
#endif

#if UNITY_EDITOR
    static void EnsureRequiredComponents(GameObject dst, GameObject src, Component sourceComp)
    {
        var type = sourceComp.GetType();
        var attrs = (RequireComponent[])type.GetCustomAttributes(typeof(RequireComponent), true);
        foreach (var attr in attrs)
        {
            foreach (var req in GetRequireTypes(attr))
            {
                if (req == null) continue;

                if (typeof(Collider).IsAssignableFrom(req))
                {
                    if (dst.GetComponent<Collider>() == null)
                    {
                        var srcCol = src.GetComponent<Collider>();
                        var useType = srcCol != null ? srcCol.GetType() : typeof(BoxCollider);
                        if (dst.GetComponent(useType) == null)
                        {
                            dst.AddComponent(useType);
                        }
                    }
                    continue;
                }

                if (typeof(Rigidbody).IsAssignableFrom(req))
                {
                    if (dst.GetComponent<Rigidbody>() == null)
                    {
                        dst.AddComponent<Rigidbody>();
                    }
                    continue;
                }

                if (req.IsAbstract || req.IsInterface)
                {
                    var srcComp = src.GetComponent(req);
                    if (srcComp != null)
                    {
                        var derived = srcComp.GetType();
                        if (dst.GetComponent(derived) == null)
                        {
                            dst.AddComponent(derived);
                        }
                    }
                    continue;
                }

                if (dst.GetComponent(req) == null)
                {
                    dst.AddComponent(req);
                }
            }
        }
    }

    static void PrepareRequirements(GameObject dst, GameObject src, Component[] comps)
    {
        foreach (var comp in comps)
        {
            if (comp == null || comp is Transform) continue;
            EnsureRequiredComponents(dst, src, comp);
        }
    }

    static void MapExistingCore(GameObject src, GameObject dst, Dictionary<UnityEngine.Object, UnityEngine.Object> map)
    {
        var srcCol = src.GetComponent<Collider>();
        var dstCol = dst.GetComponent<Collider>();
        if (srcCol != null && dstCol != null) map[srcCol] = dstCol;

        var srcRb = src.GetComponent<Rigidbody>();
        var dstRb = dst.GetComponent<Rigidbody>();
        if (srcRb != null && dstRb != null) map[srcRb] = dstRb;

        var srcAnim = src.GetComponent<Animator>();
        var dstAnim = dst.GetComponent<Animator>();
        if (srcAnim != null && dstAnim != null) map[srcAnim] = dstAnim;
    }

    static void CopyScriptsForPair(GameObject src, GameObject dst, Dictionary<UnityEngine.Object, UnityEngine.Object> map, List<Component> created)
    {
        var targetComponents = src.GetComponents<Component>();
        foreach (var comp in targetComponents)
        {
            if (comp == null) continue;
            if (comp is Transform) continue;

            EnsureRequiredComponents(dst, src, comp);

            ComponentUtility.CopyComponent(comp);
            int before = dst.GetComponents(comp.GetType()).Length;
            bool pasted = ComponentUtility.PasteComponentAsNew(dst);
            var newComps = dst.GetComponents(comp.GetType());
            if (!pasted || newComps.Length <= before)
            {
                var existing = dst.GetComponent(comp.GetType());
                if (existing != null)
                {
                    if (!ComponentUtility.PasteComponentValues(existing))
                    {
                        if (dst.GetComponent<Collider>() == null && dst.GetComponent<CharacterController>() == null)
                        {
                            if (dst.GetComponent<BoxCollider>() == null)
                            {
                                dst.AddComponent<BoxCollider>();
                            }
                        }
                        ComponentUtility.CopyComponent(comp);
                        ComponentUtility.PasteComponentValues(existing);
                    }
                    created.Add(existing);
                    map[comp] = existing;
                    continue;
                }

                if (dst.GetComponent<Collider>() == null && dst.GetComponent<CharacterController>() == null)
                {
                    if (dst.GetComponent<BoxCollider>() == null)
                    {
                        dst.AddComponent<BoxCollider>();
                    }
                }
                before = dst.GetComponents(comp.GetType()).Length;
                pasted = ComponentUtility.PasteComponentAsNew(dst);
                newComps = dst.GetComponents(comp.GetType());
                if (!pasted || newComps.Length <= before) continue;
            }
            Component newComp = newComps[newComps.Length - 1];
            created.Add(newComp);
            map[comp] = newComp;
        }
    }

    static bool BuildTransformPairs(Transform src, Transform dst, Dictionary<UnityEngine.Object, UnityEngine.Object> map, List<(GameObject src, GameObject dst)> pairs)
    {
        if (src.name != dst.name) return false;
        map[src.gameObject] = dst.gameObject;
        map[src] = dst;
        pairs.Add((src.gameObject, dst.gameObject));

        // 允许子节点数量或顺序不同，仅匹配同名子节点
        var dstChildrenByName = new Dictionary<string, Transform>();
        for (int j = 0; j < dst.childCount; j++)
        {
            var dchild = dst.GetChild(j);
            dstChildrenByName[dchild.name] = dchild;
        }

        for (int i = 0; i < src.childCount; i++)
        {
            var schild = src.GetChild(i);
            Transform dmatch;
            if (!dstChildrenByName.TryGetValue(schild.name, out dmatch))
            {
                continue;
            }
            BuildTransformPairs(schild, dmatch, map, pairs);
        }
        return true;
    }

    static IEnumerable<Type> GetRequireTypes(RequireComponent attr)
    {
        var t = attr.GetType();
        yield return (Type)t.GetField("m_Type0", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(attr);
        yield return (Type)t.GetField("m_Type1", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(attr);
        yield return (Type)t.GetField("m_Type2", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(attr);
    }
#endif
}

