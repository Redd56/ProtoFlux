using ProtoFlux.Core.TestNodes;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ProtoFlux.Runtimes.Execution.Nodes.Collections;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class SetAtObjectTests
    {
        [TestMethod]
        public void SetsLastElement()
        {
            var list = new List<string> { "A", "B" };

            Assert.AreEqual("OnSet", SetAt(list, index: 1));
            CollectionAssert.AreEqual(new[] { "A", "X" }, list);
        }

        [TestMethod]
        public void FailsWhenIndexEqualsCount()
        {
            var list = new List<string> { "A", "B" };

            Assert.AreEqual("OnFail", SetAt(list, index: 2));
            CollectionAssert.AreEqual(new[] { "A", "B" }, list);
        }

        static string? SetAt(List<string> list, int index)
        {
            string? result = null;

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var setAt = runtime.AddNode<SetAtObject<IList<string>, string>>();
            var collection = runtime.AddNode<ObjectConstant<IList<string>>>();
            var indexInput = runtime.AddNode<ValueConstant<int>>();
            var element = runtime.AddNode<ObjectConstant<string>>();
            var onSet = runtime.AddNode<TestImpulseNode>();
            var onFail = runtime.AddNode<TestImpulseNode>();

            collection.Value = list;
            indexInput.Value = index;
            element.Value = "X";

            onSet.OnTriggered += () => result = "OnSet";
            onFail.OnTriggered += () => result = "OnFail";

            setAt.Collection.Source = collection;
            setAt.Index.Source = indexInput;
            setAt.Element.Source = element;
            setAt.OnSet.Target = onSet;
            setAt.OnFail.Target = onFail;

            runtime.AddImpulseImport(setAt);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.EndStackFrame(context);

            return result;
        }
    }
}
