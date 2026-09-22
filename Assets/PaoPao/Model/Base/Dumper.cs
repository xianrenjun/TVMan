using System;
using System.Collections;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace PaoPao
{
    public static class Dumper
    {
        private static readonly StringBuilder _text = new StringBuilder("", 1024);



        private static void DoDump(object obj, int stack = 0)
        {

            if (obj == null)
            {
                _text.Append("null");

                return;
            }

            Type t = obj.GetType();

            //repeat field
            if (obj is IList)
            {
                /*
                _text.Append(t.FullName);
               
                AppendIndent(1);
                */

                IList list = obj as IList;
                if (list.Count == 0)
                {
                    _text.Append("[");
                    _text.Append("]");
                    return;
                }
                _text.Append("[");
                for (int i = 0; i < list.Count; i++)
                {
                    DoDump(list[i], stack + 1);
                    if (i != list.Count - 1)
                    {
                        _text.Append(",");
                    }
                }

                _text.Append("]");

            }
            else if (t.IsValueType)
            {
                _text.Append(obj);

            }
            else if (obj is string)
            {
                _text.Append("\"");
                _text.Append(obj);
                _text.Append("\"");

            }
            else if (t.IsArray)
            {
                Array a = (Array)obj;
                _text.Append("[");
                for (int i = 0; i < a.Length; i++)
                {
                    _text.Append(i);
                    _text.Append(":");
                    DoDump(a.GetValue(i), stack + 1);
                    if (i != a.Length - 1)
                    {
                        _text.Append(",");
                    }
                }

                _text.Append("]");

            }
            else if (t == typeof(Exception) || t.IsSubclassOf(typeof(Exception)))
            {
                Exception exception = (Exception)obj;
                _text.Append("Dumper Exception:");
                _text.Append(exception.Message);
                _text.Append(exception.StackTrace);

            }
            else if (obj is IDictionary dictionary)
            {
                _text.Append($"{t}({dictionary.Count}) ");
                _text.Append("{ ");
                foreach (DictionaryEntry entry in dictionary)
                {
                    DoDump(entry.Key, stack + 1);

                    _text.Append(" => ");

                    DoDump(entry.Value, stack + 1);

                    _text.Append(",");
                }
                if (dictionary.Count > 0)
                {
                    _text.Length--;//移除逗号
                }
                _text.Append(" }");
            }
            else if (t.IsClass)
            {
                if (t == typeof(Transform) || t == typeof(GameObject) || t == typeof(RectTransform))
                {
                    _text.Append(obj);
                }
                else if (t.IsSubclassOf(typeof(MonoBehaviour)) || t == typeof(MonoBehaviour))
                {
                    _text.Append(obj);
                }
                else if (t == typeof(Type).GetType())
                {
                    _text.Append(obj);
                }
                else
                {
                    _text.Append($"<{t.Name}>");
                    if (stack < 1)
                    {
                        _text.Append("{");
                        var props = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        if (props.Length > 0)
                        {
                            foreach (PropertyInfo info in props)
                            {
                                _text.Append("\"");
                                _text.Append(info.Name);
                                _text.Append("\"");
                                _text.Append(":");
                                try
                                {
                                    object value = info.GetGetMethod().Invoke(obj, null);
                                    DoDump(value, stack + 1);
                                }
                                catch (Exception e)
                                {
                                    _text.Append(e.Message);
                                }
                                _text.Append(", ");
                            }
                        }
                        var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance);
                        if (fields.Length > 0)
                        {
                            foreach (FieldInfo info in fields)
                            {
                                _text.Append("\"");
                                _text.Append(info.Name);
                                _text.Append("\"");
                                _text.Append(":");
                                object value = info.GetValue(obj);
                                DoDump(value, stack + 1);
                                _text.Append(", ");
                            }
                        }
                        _text.Append("}");
                    }
                   
                }
                //else
                //{
                //    _text.Append($"<{t.Name}>");
                //    _text.Append("{");
                //    if (t.Name.ToString().Contains("ET."))
                //    {
                //        var fields = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                //        if (fields.Length > 0)
                //        {
                //            foreach (PropertyInfo info in fields)
                //            {
                //                _text.Append(info.Name);
                //                _text.Append(":");
                //                object value = info.GetGetMethod().Invoke(obj, null);
                //                DoDump(value);
                //            }
                //        }
                //    }
                //    _text.Append("}");
                //}

            }
            else
            {
                Debug.LogWarning("unsupport type: " + t.FullName);
                _text.Append(obj);

            }
        }

        public static string DumpAsString(object obj, string hint = "")
        {
            _text.Clear();
            _text.Append(hint);
            DoDump(obj);

            return _text.ToString();
        }
    }
}