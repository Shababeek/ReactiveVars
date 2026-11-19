using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;

namespace Shababeek.ReactiveVars.EditorTests
{
    [TestFixture]
    public class RxTests
    {
        private static readonly Regex DeadSubscriberWarning = new("whose object was destroyed");

        private sealed class Listener : MonoBehaviour
        {
            public int Received;

            public void Handle(int value) => Received++;
        }

        [Test]
        public void Subject_DeliversToEverySubscriber_UntilDisposed()
        {
            var subject = new Subject<int>();
            var first = new List<int>();
            var second = new List<int>();
            var firstSubscription = subject.Subscribe(first.Add);
            subject.Subscribe(second.Add);

            subject.OnNext(1);
            firstSubscription.Dispose();
            subject.OnNext(2);

            CollectionAssert.AreEqual(new[] { 1 }, first);
            CollectionAssert.AreEqual(new[] { 1, 2 }, second);
        }

        [Test]
        public void Subject_SubscriberCanUnsubscribeDuringTheCall()
        {
            var subject = new Subject<int>();
            IDisposable subscription = null;
            int firstCalls = 0, secondCalls = 0;
            subscription = subject.Subscribe(_ =>
            {
                firstCalls++;
                subscription.Dispose();
            });
            subject.Subscribe(_ => secondCalls++);

            subject.OnNext(1);
            subject.OnNext(2);

            Assert.AreEqual(1, firstCalls);
            Assert.AreEqual(2, secondCalls);
        }

        [Test]
        public void Subject_ThrowingSubscriber_IsLoggedAndTheRestStillReceive()
        {
            var subject = new Subject<int>();
            int throwerCalls = 0, afterCalls = 0;
            subject.Subscribe(_ =>
            {
                throwerCalls++;
                throw new InvalidOperationException("listener failed");
            });
            subject.Subscribe(_ => afterCalls++);
            LogAssert.Expect(LogType.Exception, new Regex("listener failed"));
            LogAssert.Expect(LogType.Exception, new Regex("listener failed"));

            subject.OnNext(1);
            subject.OnNext(2);

            Assert.AreEqual(2, afterCalls);
            Assert.AreEqual(2, throwerCalls, "a subscriber that throws stays subscribed");
        }

        [Test]
        public void Subject_ThrowInsideAnOperatorChain_DoesNotDetachTheChain()
        {
            var subject = new Subject<int>();
            var received = new List<int>();
            subject.Where(value => value > 0)
                .Select(value => 10 / (value - 1))
                .Subscribe(received.Add);
            LogAssert.Expect(LogType.Exception, new Regex("DivideByZero"));

            subject.OnNext(1);
            subject.OnNext(3);

            CollectionAssert.AreEqual(new[] { 5 }, received);
        }

        [Test]
        public void Subject_DestroyedComponentSubscriber_IsRemoved()
        {
            var subject = new Subject<int>();
            var listener = new GameObject("Listener").AddComponent<Listener>();
            subject.Subscribe(listener.Handle);
            subject.OnNext(1);
            Assert.AreEqual(1, listener.Received);

            UnityEngine.Object.DestroyImmediate(listener.gameObject);
            LogAssert.Expect(LogType.Warning, DeadSubscriberWarning);
            subject.OnNext(2);

            Assert.IsFalse(subject.HasObservers);
        }

        [Test]
        public void Subject_DestroyedComponentBehindDo_IsRemoved()
        {
            var subject = new Subject<int>();
            var listener = new GameObject("Listener").AddComponent<Listener>();
            subject.Do(listener.Handle).Subscribe();

            UnityEngine.Object.DestroyImmediate(listener.gameObject);
            LogAssert.Expect(LogType.Warning, DeadSubscriberWarning);
            subject.OnNext(1);

            Assert.IsFalse(subject.HasObservers);
        }

        [Test]
        public void Subject_ClosureOverDestroyedObject_IsRemovedWhenItThrowsMissingReference()
        {
            var subject = new Subject<int>();
            var target = new GameObject("Target");
            subject.Subscribe(value => target.transform.position = Vector3.one * value);

            UnityEngine.Object.DestroyImmediate(target);
            LogAssert.Expect(LogType.Warning, DeadSubscriberWarning);
            subject.OnNext(1);

            Assert.IsFalse(subject.HasObservers);
        }

        [Test]
        public void Subject_AfterDispose_IgnoresValuesAndCompletesNewSubscribers()
        {
            var subject = new Subject<int>();
            int calls = 0;
            bool completed = false;
            subject.Subscribe(_ => calls++);

            subject.Dispose();
            subject.OnNext(1);
            subject.Subscribe(_ => calls++, () => completed = true);

            Assert.AreEqual(0, calls);
            Assert.IsTrue(completed);
        }

        [Test]
        public void Do_Where_Select_ComposeInOrder()
        {
            var subject = new Subject<int>();
            var seen = new List<int>();
            var results = new List<string>();
            subject.Do(seen.Add).Where(value => value % 2 == 0).Select(value => "v" + value).Subscribe(results.Add);

            subject.OnNext(1);
            subject.OnNext(2);

            CollectionAssert.AreEqual(new[] { 1, 2 }, seen);
            CollectionAssert.AreEqual(new[] { "v2" }, results);
        }

        [Test]
        public void AsUnitObservable_SignalsWithoutTheValue()
        {
            var subject = new Subject<int>();
            int signals = 0;
            subject.AsUnitObservable().Subscribe(_ => signals++);

            subject.OnNext(7);
            subject.OnNext(8);

            Assert.AreEqual(2, signals);
        }

        [Test]
        public void Take_StopsAndUnsubscribesAfterTheCount()
        {
            var subject = new Subject<int>();
            var received = new List<int>();
            bool completed = false;
            subject.Take(2).Subscribe(received.Add, () => completed = true);

            subject.OnNext(1);
            subject.OnNext(2);
            subject.OnNext(3);

            CollectionAssert.AreEqual(new[] { 1, 2 }, received);
            Assert.IsTrue(completed);
            Assert.IsFalse(subject.HasObservers);
        }

        [Test]
        public void Merge_ForwardsBothSources_AndDisposesBoth()
        {
            var first = new Subject<int>();
            var second = new Subject<int>();
            var received = new List<int>();
            var subscription = first.Merge(second).Subscribe(received.Add);

            first.OnNext(1);
            second.OnNext(2);
            subscription.Dispose();
            first.OnNext(3);

            CollectionAssert.AreEqual(new[] { 1, 2 }, received);
            Assert.IsFalse(first.HasObservers);
            Assert.IsFalse(second.HasObservers);
        }

        [Test]
        public void DistinctUntilChanged_DropsRepeats_PerSubscription()
        {
            var subject = new Subject<int>();
            var distinct = subject.DistinctUntilChanged();
            var first = new List<int>();
            var second = new List<int>();
            distinct.Subscribe(first.Add);

            subject.OnNext(1);
            subject.OnNext(1);
            distinct.Subscribe(second.Add);
            subject.OnNext(1);
            subject.OnNext(2);

            CollectionAssert.AreEqual(new[] { 1, 2 }, first);
            CollectionAssert.AreEqual(new[] { 1, 2 }, second);
        }

        [Test]
        public void ThrottleFirst_PassesTheFirstValueAndDropsTheBurst()
        {
            var subject = new Subject<int>();
            var received = new List<int>();
            subject.ThrottleFirst(TimeSpan.FromSeconds(30)).Subscribe(received.Add);

            subject.OnNext(1);
            subject.OnNext(2);
            subject.OnNext(3);

            CollectionAssert.AreEqual(new[] { 1 }, received);
        }

        [Test]
        public void Empty_CompletesWithoutValues()
        {
            int values = 0;
            bool completed = false;

            Observable.Empty<int>().Subscribe(_ => values++, () => completed = true);

            Assert.AreEqual(0, values);
            Assert.IsTrue(completed);
        }

        [Test]
        public void CompositeDisposable_Clear_DisposesAndStaysUsable()
        {
            var group = new CompositeDisposable();
            int disposed = 0;
            Disposable.Create(() => disposed++).AddTo(group);

            group.Clear();
            Disposable.Create(() => disposed++).AddTo(group);

            Assert.AreEqual(1, disposed);
            Assert.AreEqual(1, group.Count);
        }

        [Test]
        public void CompositeDisposable_AfterDispose_DisposesNewItemsImmediately()
        {
            var group = new CompositeDisposable();
            int disposed = 0;

            group.Dispose();
            Disposable.Create(() => disposed++).AddTo(group);

            Assert.AreEqual(1, disposed);
            Assert.AreEqual(0, group.Count);
        }

        [Test]
        public void UnityEvent_AsObservable_ForwardsUntilDisposed()
        {
            var unityEvent = new UnityEvent<int>();
            var received = new List<int>();
            var subscription = unityEvent.AsObservable().Subscribe(received.Add);

            unityEvent.Invoke(4);
            subscription.Dispose();
            unityEvent.Invoke(5);

            CollectionAssert.AreEqual(new[] { 4 }, received);
        }

        [Test]
        public void UnityEvent_ThrowingSubscriber_DoesNotBlockLaterListeners()
        {
            var unityEvent = new UnityEvent();
            int later = 0;
            unityEvent.AsObservable().Subscribe(_ => throw new InvalidOperationException("listener failed"));
            unityEvent.AsObservable().Subscribe(_ => later++);
            LogAssert.Expect(LogType.Exception, new Regex("listener failed"));

            unityEvent.Invoke();

            Assert.AreEqual(1, later);
        }

        [Test]
        public void AddTo_GameObject_DisposesWhenItIsDestroyed()
        {
            var owner = new GameObject("Owner");
            var subject = new Subject<int>();
            subject.Subscribe(_ => { }).AddTo(owner);
            Assert.IsTrue(subject.HasObservers);

            UnityEngine.Object.DestroyImmediate(owner);

            Assert.IsFalse(subject.HasObservers);
        }
    }
}
