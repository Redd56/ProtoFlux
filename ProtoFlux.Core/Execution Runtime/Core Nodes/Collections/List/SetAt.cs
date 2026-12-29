using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Collections
{
    [NodeCategory("Collections")]
    [NodeName("SetAt")]
    [NodeOverload("Core.Collections.SetAt")]
    public class SetAtValue<TCollection, TValue> : ActionNode<ExecutionContext>
        where TValue : unmanaged
        where TCollection : IList<TValue>
    {
        public Continuation OnSet;
        public Continuation OnFail;

        public ValueInput<TValue> Element;
        public ValueInput<int> Index;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var index = Index.Evaluate(context);

            if (index < 0 || index >= collection.Count)
                return OnFail.Target;

            collection[index] = Element.Evaluate(context);

            return OnSet.Target;
        }
    }

    [NodeCategory("Collections")]
    [NodeName("SetAt")]
    [NodeOverload("Core.Collections.SetAt")]
    public class SetAtObject<TCollection, TValue> : ActionNode<ExecutionContext>
        where TCollection : IList<TValue>
    {
        public Continuation OnSet;
        public Continuation OnFail;

        public ObjectInput<TValue> Element;
        public ValueInput<int> Index;
        public ObjectInput<TCollection> Collection;

        protected override IOperation Run(ExecutionContext context)
        {
            var collection = Collection.Evaluate(context);

            if (collection == null || collection.IsReadOnly)
                return OnFail.Target;

            var index = Index.Evaluate(context);

            if (index < 0 || index >= collection.Count)
                return OnFail.Target;

            collection[index] = Element.Evaluate(context);

            return OnSet.Target;
        }
    }
}
