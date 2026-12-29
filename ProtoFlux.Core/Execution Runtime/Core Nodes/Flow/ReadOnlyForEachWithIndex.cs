using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow")]
    [NodeName("ForEachWithIndex")]
    public abstract class ReadOnlyForEachWithIndex<TCollection, TElement> : ActionNode<ExecutionContext>
        where TCollection : IReadOnlyList<TElement>
    {
        public override bool CanBeEvaluated => false;

        public ObjectInput<TCollection> Collection;
        public ValueInput<bool> Reverse;

        public Call LoopStart;
        public Call LoopIteration;

        public Continuation LoopFailed;
        public Continuation LoopEnd;

        public readonly ValueOutput<int> Index;

        protected override IOperation Run(ExecutionContext context)
        {
            var _collection = Collection.Evaluate(context) as IReadOnlyList<TElement>;
            var _reverse = Reverse.Evaluate(context);

            LoopStart.Execute(context);

            bool failed = false;

            if (_collection != null)
            {
                try
                {
                    var count = _collection.Count;

                    for (int i = 0; i < count; i++)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, false,
                                $"Foreach Collection: {_collection}, Reverse: {_reverse}");

                        int index = i;

                        if (_reverse)
                            index = count - i - 1;

                        Index.Write(index, context);
                        WriteElement(_collection[index], context);

                        LoopIteration.Execute(context);
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    // This means elements were removed during iteration
                    failed = true;
                }
                catch (InvalidOperationException invalidOperationEx)
                {
                    // TODO!!! Is this going to be same on different locales?
                    if (invalidOperationEx.Message.Contains("Collection was modified"))
                        failed = true;
                    else
                        throw;
                }

                WriteElement(default, context);
            }

            return failed ? LoopFailed.Target : LoopEnd.Target;
        }

        protected abstract void WriteElement(TElement element, ExecutionContext context);
    }

    [NodeOverload("Core.ForEachWithIndex")]
    public class ReadOnlyForEachWithIndexValue<TCollection, TElement> : ReadOnlyForEachWithIndex<TCollection, TElement>
        where TElement : unmanaged
        where TCollection : IReadOnlyList<TElement>
    {
        public readonly ValueOutput<TElement> Element;

        protected override void WriteElement(TElement element, ExecutionContext context) => Element.Write(element, context);
    }

    [NodeOverload("Core.ForEachWithIndex")]
    public class ReadOnlyForEachWithIndexObject<TCollection, TElement> : ReadOnlyForEachWithIndex<TCollection, TElement>
        where TCollection : IReadOnlyList<TElement>
    {
        public readonly ObjectOutput<TElement> Element;

        protected override void WriteElement(TElement element, ExecutionContext context) => Element.Write(element, context);
    }
}
