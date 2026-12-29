using System;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Utility")]
    [NodeName("Get Inner Types")]
    public class GetGenericTypes : ObjectFunctionNode<ExecutionContext, Type[]>
    {
        public ObjectArgument<Type> Type;
        
        protected override Type[] Compute(ExecutionContext context) => 0.ReadObject<Type>(context).GetGenericArguments();
    }
}