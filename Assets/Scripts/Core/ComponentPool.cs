using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Minimal object pool for things spawned many times per second (bullets, debris).
    /// Reusing GameObjects avoids Instantiate/Destroy cost and garbage collection spikes mid-fight.
    /// </summary>
    public class ComponentPool<T> where T : Component
    {
        readonly Func<T> create;
        readonly Stack<T> free = new Stack<T>();
        readonly HashSet<T> active = new HashSet<T>();
        readonly List<T> scratch = new List<T>();

        public int ActiveCount => active.Count;
        public int TotalCreated { get; private set; }

        public ComponentPool(Func<T> create, int prewarm = 0)
        {
            this.create = create ?? throw new ArgumentNullException(nameof(create));
            for (int i = 0; i < prewarm; i++)
            {
                var item = Create();
                item.gameObject.SetActive(false);
                free.Push(item);
            }
        }

        public T Get()
        {
            T item = free.Count > 0 ? free.Pop() : Create();
            active.Add(item);
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null || !active.Remove(item)) return; // ignore double release
            item.gameObject.SetActive(false);
            free.Push(item);
        }

        public void ReleaseAll()
        {
            scratch.Clear();
            scratch.AddRange(active);
            foreach (var item in scratch) Release(item);
        }

        T Create()
        {
            TotalCreated++;
            return create();
        }
    }
}
