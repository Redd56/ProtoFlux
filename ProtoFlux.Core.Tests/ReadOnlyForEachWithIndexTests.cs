using ProtoFlux.Core.TestNodes;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.Tests
{
    [TestClass]
    public class ReadOnlyForEachWithIndexTests
    {
        [TestMethod]
        public void IteratesFromFirstToLast()
        {
            CollectionAssert.AreEqual(new[] { "start", "0", "A", "1", "B", "2", "C", "end" }, RunLoop(reverse: false));
        }

        [TestMethod]
        public void IteratesFromLastToFirstWhenReversed()
        {
            CollectionAssert.AreEqual(new[] { "start", "2", "C", "1", "B", "0", "A", "end" }, RunLoop(reverse: true));
        }

        static List<string> RunLoop(bool reverse)
        {
            var sequence = new List<string>();

            var group = new NodeGroup("Group");
            var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

            var loop = runtime.AddNode<ReadOnlyForEachWithIndexObject<IReadOnlyList<string>, string>>();
            var collection = runtime.AddNode<ObjectConstant<IReadOnlyList<string>>>();
            var reverseInput = runtime.AddNode<ValueConstant<bool>>();
            var loopStart = runtime.AddNode<TestImpulseNode>();
            var loopEnd = runtime.AddNode<TestImpulseNode>();
            var index = runtime.AddNode<TestEvaluateValueOnImpulseNode<int>>();
            var element = runtime.AddNode<TestEvaluateObjectOnImpulseNode<string>>();

            collection.Value = new List<string> { "A", "B", "C" };
            reverseInput.Value = reverse;

            loopStart.OnTriggered += () => sequence.Add("start");
            loopEnd.OnTriggered += () => sequence.Add("end");
            index.OnTriggered += value => sequence.Add(value.ToString());
            element.OnTriggered += value => sequence.Add(value);

            loop.Collection.Source = collection;
            loop.Reverse.Source = reverseInput;
            loop.LoopStart.Target = loopStart;
            loop.LoopIteration.Target = index;
            loop.LoopEnd.Target = loopEnd;

            index.Value.Source = loop.Index;
            index.Next.Target = element;
            element.Value.Source = loop.Element;

            runtime.AddImpulseImport(loop);

            runtime.Rebuild();

            var context = new ExecutionContext();

            runtime.BeginStackFrame(context);
            runtime.ExecuteImpulseImport(0, context);
            runtime.EndStackFrame(context);

            return sequence;
        }
    }
}
