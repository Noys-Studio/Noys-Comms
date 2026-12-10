using System.Collections.Generic;
using NUnit.Framework;

namespace Noys.Comms.Tests
{
    /// <summary>NoysAction: a plain C# event with RemoveAllListeners.</summary>
    public class NoysActionTests
    {
        [Test]
        public void Invoke_CallsListeners()
        {
            NoysAction action = new NoysAction();
            int calls = 0;
            action.AddListener(() => calls++);

            action.Invoke();
            action.Invoke();

            Assert.AreEqual(2, calls);
        }

        [Test]
        public void GenericInvoke_PassesValue()
        {
            NoysAction<string> action = new NoysAction<string>();
            List<string> heard = new List<string>();
            action.AddListener(heard.Add);

            action.Invoke("hello");

            CollectionAssert.AreEqual(new[] { "hello" }, heard);
        }

        [Test]
        public void RemovedListener_IsNotCalled()
        {
            NoysAction<int> action = new NoysAction<int>();
            List<int> heard = new List<int>();
            action.AddListener(heard.Add);
            action.RemoveListener(heard.Add);

            action.Invoke(1);

            CollectionAssert.IsEmpty(heard);
        }

        [Test]
        public void RemoveAllListeners_RemovesEveryListener()
        {
            NoysAction action = new NoysAction();
            int calls = 0;
            action.AddListener(() => calls++);
            action.AddListener(() => calls++);

            action.RemoveAllListeners();
            action.Invoke();

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Invoke_WithoutListeners_DoesNothing()
        {
            Assert.DoesNotThrow(() => new NoysAction().Invoke());
            Assert.DoesNotThrow(() => new NoysAction<int>().Invoke(1));
        }
    }
}
