using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Shababeek.ReactiveVars.Tests
{
    /// <summary>
    /// Builds components the way the Inspector would: fields are set while the object is inactive,
    /// then it is activated so Awake and OnEnable see the configured values.
    /// </summary>
    public abstract class BinderTestBase
    {
        private readonly List<Object> _created = new();

        [TearDown]
        public void DestroyCreatedObjects()
        {
            foreach (var created in _created)
                if (created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        protected T Variable<T>() where T : ScriptableObject
        {
            var variable = ScriptableObject.CreateInstance<T>();
            _created.Add(variable);
            return variable;
        }

        protected FloatVariable Float(float value)
        {
            var variable = Variable<FloatVariable>();
            variable.SetValueWithoutNotify(value);
            return variable;
        }

        protected BoolVariable Bool(bool value)
        {
            var variable = Variable<BoolVariable>();
            variable.SetValueWithoutNotify(value);
            return variable;
        }

        protected GameObject NewObject(string name = "Object")
        {
            var created = new GameObject(name);
            _created.Add(created);
            return created;
        }

        protected GameObject InactiveObject(string name = "Host")
        {
            var host = NewObject(name);
            host.SetActive(false);
            return host;
        }

        protected static void Set(object instance, string fieldName, object value)
        {
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            for (Type type = instance.GetType(); type != null; type = type.BaseType)
            {
                var field = type.GetField(fieldName, flags);
                if (field == null) continue;
                field.SetValue(instance, value);
                return;
            }

            Assert.Fail($"{instance.GetType().Name} has no field named {fieldName}");
        }
    }
}
