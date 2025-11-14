//========= Copyright 2016-2024, HTC Corporation. All rights reserved. ===========

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace HTC.UnityPlugin.Utility
{
    /// <summary>
    /// Generic object pool for reducing GC allocations
    /// Maintains a pool of reusable objects to avoid repeated allocation and garbage collection
    /// Thread-safe operations are not guaranteed - use from single thread only
    /// </summary>
    /// <typeparam name="T">The type of objects to pool</typeparam>
    public class ObjectPool<T>
    {
        private readonly Stack<T> stack = new Stack<T>();
        private readonly Func<T> actionOnNew;
        private readonly UnityAction<T> actionOnGet;
        private readonly UnityAction<T> actionOnRelease;

        /// <summary>Total number of objects created (both active and inactive)</summary>
        public int CountAll { get; private set; }

        /// <summary>Number of objects currently in the pool (available for reuse)</summary>
        public int CountInactive { get { return stack.Count; } }

        /// <summary>Number of objects currently in use (obtained but not released)</summary>
        public int CountActive { get { return CountAll - CountInactive; } }

        /// <summary>
        /// Create a new object pool
        /// </summary>
        /// <param name="onNew">Factory function to create new objects when pool is empty</param>
        /// <param name="onGet">Optional callback when an object is retrieved from pool</param>
        /// <param name="onRelease">Optional callback when an object is released back to pool</param>
        public ObjectPool(Func<T> onNew, UnityAction<T> onGet = null, UnityAction<T> onRelease = null)
        {
            actionOnNew = onNew;
            actionOnGet = onGet;
            actionOnRelease = onRelease;
        }

        /// <summary>
        /// Get an object from the pool
        /// Creates a new object if pool is empty
        /// Invokes onGet callback if provided
        /// </summary>
        /// <returns>An object from the pool</returns>
        public T Get()
        {
            T element;
            if (stack.Count == 0)
            {
                // Pool is empty - create new object
                element = actionOnNew == null ? default(T) : actionOnNew.Invoke();
                CountAll++;
            }
            else
            {
                // Reuse pooled object
                element = stack.Pop();
            }

            if (actionOnGet != null) { actionOnGet.Invoke(element); }
            return element;
        }

        /// <summary>
        /// Release an object back to the pool for reuse
        /// Invokes onRelease callback if provided
        /// WARNING: Releasing the same object twice will cause corruption
        /// </summary>
        /// <param name="element">The object to return to the pool</param>
        public void Release(T element)
        {
            // Basic sanity check: detect if top of stack is the same object
            // Note: This only catches immediate double-release, not all cases
            if (stack.Count > 0 && ReferenceEquals(stack.Peek(), element))
            {
                Debug.LogError("ObjectPool: Attempting to release an object that is already at the top of the pool. " +
                              "This indicates a double-release bug. Object type: " + typeof(T).Name);
                return; // Don't add it again to avoid corruption
            }

            // Invoke release callback to reset object state
            if (actionOnRelease != null) { actionOnRelease.Invoke(element); }

            stack.Push(element);

            // Update count if we somehow have more pooled objects than total
            // This can happen if objects are released without being obtained
            if (stack.Count > CountAll)
            {
                CountAll = stack.Count;
            }
        }
    }
}