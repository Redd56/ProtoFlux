using System;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Utility")]
    [NodeName("Is Generic Type")]
    public class IsGenericType : ValueFunctionNode<ExecutionContext, bool>
    {
        public ObjectArgument<Type> Type;
        
        protected override bool Compute(ExecutionContext context) => Type.ReadObject(context).IsGenericType;
    }
}