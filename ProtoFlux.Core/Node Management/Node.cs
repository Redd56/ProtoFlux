using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public interface INode
    {
        NodeRuntime Runtime { get; }
        void Initialize(NodeRuntime runtime, int allocationIndex);
        void Dispose();

        NodeMetadata Metadata { get; }

        int IndexInGroup { get; set; }
        int AllocationIndex { get; }

        string Overload { get; }
        bool IsPassthrough { get; }
        bool ListensToChanges { get; }
        int InputCount { get; }
        int OutputCount { get; }
        int ArgumentCount { get; }
        int ImpulseCount { get; }
        int OperationCount { get; }
        int FixedInputCount { get; }
        int FixedOutputCount { get; }
        int FixedImpulseCount { get; }
        int FixedOperationCount { get; }
        int FixedReferenceCount { get; }
        int FixedGlobalRefCount { get; }
        int DynamicInputCount { get; }
        int DynamicOutputCount { get; }
        int DynamicImpulseCount { get; }
        int DynamicOperationCount { get; }

        void SetInputSource(ElementRef input, IOutput source);

        IOutput GetInputSource(int index);
        void SetInputSource(int index, IOutput source);
        string GetInputName(int index);
        Type GetInputType(int index);
        DataClass GetInputTypeClass(int index);
        object GetInputDefaultValue(int index);
        bool IsInputConditional(int index);
        bool IsInputListeningToChanges(int index);
        CrossRuntimeInputAttribute GetInputCrossRuntime(int index);
        IInputList GetInputList(int index);
        string GetInputListName(int index);
        Type GetInputListTypeConstraint(int index);

        IOutput GetOutput(int index);
        string GetOutputName(int index);
        Type GetOutputType(int index);
        DataClass GetOutputTypeClass(int index);
        bool IsOutputImplicit(int index);
        OutputChangeSource GetOutputChangeType(int index);
        IOutputList GetOutputList(int index);
        string GetOutputListName(int index);

        string GetImpulseName(int index);
        IOperation GetImpulseTarget(int index);
        void SetImpulseTarget(int index, IOperation target);
        IOperation GetOperation(int index);
        string GetOperationName(int index);
        bool IsOperationAsync(int index);
        bool CanOperationContinueTo(int index, string impulseName);
        IImpulseList GetImpulseList(int index);
        string GetImpulseListName(int index);
        bool CanOperationListContinueTo(int index, string impulseName);
        IOperationList GetOperationList(int index);
        string GetOperationListName(int index);
        ImpulseType GetImpulseType(int index);
        bool OperationHasSingleContinuation(int index);
        bool OperationHasSyncAsyncTransition(int index);

        string GetReferenceName(int index);
        Type GetReferenceType(int index);
        INode GetReferenceTarget(int index);
        void SetReferenceTarget(int index, INode target);
        bool TrySetReferenceTarget(int index, INode target);

        string GetGlobalRefName(int index);
        Type GetGlobalRefValueType(int index);
        Global GetGlobalRefBinding(int index);
        void SetGlobalRefBinding(int index, Global binding);
        bool TrySetGlobalRefBinding(int index, Global binding);

        void CopyDynamicOutputLayout(INode source);
        void CopyDynamicOperationLayout(INode source);
    }

    public abstract partial class Node : INode
    {
        public NodeRuntime Runtime { get; private set; }

        // Should hide this? This should never be called by user, but it will require some casting
        public void Initialize(NodeRuntime runtime, int allocationIndex)
        {
            if (Runtime != null)
                throw new InvalidOperationException("Runtime is already assigned to this node");

            Runtime = runtime;
            AllocationIndex = allocationIndex;
        }

        public void Dispose()
        {
            if (Runtime == null)
                throw new InvalidOperationException("Node hasn't been initialized");

            // Unassign all the global refs
            for (int i = 0; i < FixedGlobalRefCount; i++)
                SetGlobalRefBinding(i, null);

            Runtime = null;
        }

        public int IndexInGroup { get; set; }
        public int AllocationIndex { get; private set; }

        public virtual NodeMetadata Metadata => NodeMetadataHelper.GetMetadata(GetType());

        public virtual string Overload => Metadata.Overload;
        public virtual bool IsPassthrough => Metadata.IsPassthrough;
        public virtual bool ListensToChanges => Metadata.IsPotentiallyListeningToChanges;

        public virtual int InputCount
        {
            get
            {
                var metadata = Metadata;

                if (!metadata.HasDynamicInputs)
                    return metadata.FixedInputCount;

                var count = metadata.FixedInputCount;

                for (int i = 0; i < metadata.DynamicInputs.Count; i++)
                    count += GetInputList(i).Count;

                return count;
            }
        }
        public virtual int OutputCount
        {
            get
            {
                var metadata = Metadata;

                if (!metadata.HasDynamicOutputs)
                    return metadata.FixedOutputCount;

                var count = metadata.FixedOutputCount;

                for (int i = 0; i < metadata.DynamicOutputCount; i++)
                    count += GetOutputList(i).Count;

                return count;
            }
        }

        public virtual int ImpulseCount
        {
            get
            {
                var metadata = Metadata;

                if (!metadata.HasDynamicImpulses)
                    return metadata.FixedImpulseCount;

                var count = metadata.FixedImpulseCount;

                for (int i = 0; i < metadata.DynamicImpulses.Count; i++)
                    count += GetImpulseList(i).Count;

                return count;
            }
        }

        public virtual int ArgumentCount
        {
            get
            {
                var metadata = Metadata;

                if (!metadata.HasDynamicInputs)
                    return metadata.FixedArgumentCount;

                var count = metadata.FixedArgumentCount;

                for (int i = 0; i < metadata.DynamicInputCount; i++)
                    if (!metadata.DynamicInputs[i].IsConditional)
                        count += GetInputList(i).Count;

                return count;
            }
        }

        public virtual int OperationCount
        {
            get
            {
                var metadata = Metadata;

                if (!metadata.HasDynamicOperations)
                    return metadata.FixedOperationCount;

                var count = metadata.FixedOperationCount;

                for (int i = 0; i < metadata.DynamicOperationCount; i++)
                    count += GetOperationList(i).Count;

                return count;
            }
        }

        public virtual int FixedInputCount => Metadata.FixedInputCount;
        public virtual int FixedOutputCount => Metadata.FixedOutputCount;
        public virtual int FixedImpulseCount => Metadata.FixedImpulseCount;
        public virtual int FixedOperationCount => Metadata.FixedOperationCount;
        public virtual int FixedReferenceCount => Metadata.FixedReferenceCount;
        public virtual int FixedGlobalRefCount => Metadata.FixedGlobalRefCount;
        public virtual int DynamicInputCount => Metadata.DynamicInputCount;
        public virtual int DynamicOutputCount => Metadata.DynamicOutputCount;
        public virtual int DynamicImpulseCount => Metadata.DynamicImpulseCount;
        public virtual int DynamicOperationCount => Metadata.DynamicOperationCount;

        public virtual IInputList GetDynamicInputList(ref int index, out InputListMetadata listMetadata)
        {
            index -= FixedInputCount;

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            for (int i = 0; i < metadata.DynamicInputCount; i++)
            {
                var list = GetInputList(i);

                if (index < list.Count)
                {
                    listMetadata = metadata.DynamicInputs[i];
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        public virtual IOutputList GetDynamicOutputList(ref int index, out OutputListMetadata listMetadata)
        {
            index -= FixedOutputCount;

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            for (int i = 0; i < metadata.DynamicOutputCount; i++)
            {
                var list = GetOutputList(i);

                if (index < list.Count)
                {
                    listMetadata = metadata.DynamicOutputs[i];
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index), $"Could not find output. FixedOutputCount: {FixedOutputCount}. DynamicOutputCount: {DynamicOutputCount}. Node: {this}");
        }

        public virtual IOutput GetInputSource(int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            if (index < FixedInputCount)
            {
                var field = metadata.FixedInputs[index].Field;
                var value = field.GetValue(this);
                var prop = field.FieldType.GetProperty("Source");

                return prop.GetValue(value) as IOutput;
            }

            var list = GetDynamicInputList(ref index, out _);

            return list.GetInputSource(index);
        }

        public virtual void SetInputSource(ElementRef input, IOutput source)
        {
            if (input.IsDynamic)
            {
                var list = GetInputList(input.listIndex);

                if (input.AddToList)
                    list.AddInput(source);
                else
                    list.SetInputSource(input.index, source);
            }
            else
                SetInputSource(input.index, source);
        }

        public virtual void SetInputSource(int index, IOutput source)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            if(index < FixedInputCount)
            {
                var field = metadata.FixedInputs[index].Field;
                var value = field.GetValue(this);
                var prop = field.FieldType.GetProperty("Source");

                prop.SetValue(value, source);
                field.SetValue(this, value);

                return;
            }

            var list = GetDynamicInputList(ref index, out _);

            list.SetInputSource(index, source);
        }

        public virtual IInputList GetInputList(int index)
        {
            var metadata = Metadata;
            var field = metadata.DynamicInputs[index].Field;

            return field.GetValue(this) as IInputList;
        }

        public virtual string GetInputListName(int index) => Metadata.DynamicInputs[index].Name;
        public virtual Type GetInputListTypeConstraint(int index) => Metadata.DynamicInputs[index].TypeConstraint;

        public virtual IOutput GetOutput(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedOutputCount)
            {
                var field = metadata.FixedOutputs[index].Field;
                var value = field.GetValue(this);

                return value as IOutput;
            }

            var list = GetDynamicOutputList(ref index, out _);

            return list.GetOutput(index);
        }

        public virtual string GetOutputName(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedOutputCount)
                return metadata.FixedOutputs[index].Name;

            GetDynamicOutputList(ref index, out var listMetadata);

            return listMetadata.Name + $".[{index}]";
        }

        public virtual IOutputList GetOutputList(int index)
        {
            var metadata = Metadata;
            var field = metadata.DynamicOutputs[index].Field;

            return field.GetValue(this) as IOutputList;
        }

        public virtual string GetOutputListName(int index) => Metadata.DynamicOutputs[index].Name;

        public virtual string GetInputName(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].Name;

            GetDynamicInputList(ref index, out var listMetadata);

            return listMetadata.Name + $".[{index}]";
        }

        public virtual Type GetInputType(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].InputType;

            var list = GetDynamicInputList(ref index, out _);

            return list.GetInputType(index);
        }

        public virtual DataClass GetInputTypeClass(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].DataClass;

            var list = GetDynamicInputList(ref index, out _);

            return list.GetDataClass(index);
        }

        public virtual object GetInputDefaultValue(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].DefaultValue;

            var list = GetDynamicInputList(ref index, out var listMetadata);

            return listMetadata.DefaultValue ?? list.GetDefaultValue(index);
        }

        public virtual bool IsInputConditional(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].IsConditional;

            GetDynamicInputList(ref index, out var listMetadata);

            return listMetadata.IsConditional;
        }

        public virtual bool IsInputListeningToChanges(int index)
        {
            bool IsListening(InputMetadataBase m)
            {
                if (m.IsListeningToChangesEval != null)
                    return (bool)m.IsListeningToChangesEval.GetValue(this);

                return m.IsListeningToChanges.Value;
            }

            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return IsListening(metadata.FixedInputs[index]);

            GetDynamicInputList(ref index, out var listMetadata);

            return IsListening(listMetadata);
        }

        public virtual CrossRuntimeInputAttribute GetInputCrossRuntime(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedInputCount)
                return metadata.FixedInputs[index].CrossRuntime;

            GetDynamicInputList(ref index, out var listMetadata);

            return listMetadata.CrossRuntime;
        }

        public virtual Type GetOutputType(int index)
        {
            var metadata = Metadata;

            if(index < metadata.FixedOutputCount)
                return metadata.FixedOutputs[index].OutputType;

            var list = GetDynamicOutputList(ref index, out _);

            return list.GetOutputType(index);
        }

        public virtual DataClass GetOutputTypeClass(int index)
        {
            var metadata = Metadata;

            if(index < metadata.FixedOutputCount)
                return metadata.FixedOutputs[index].DataClass;

            var list = GetDynamicOutputList(ref index, out _);

            return list.GetOutputClass(index);
        }

        public virtual bool IsOutputImplicit(int index)
        {
            var metadata = Metadata;

            if(index < metadata.FixedOutputCount)
                return metadata.FixedOutputs[index].IsImplicit;

            // dynamic outputs will never be implicit
            return false;
        }

        public virtual OutputChangeSource GetOutputChangeType(int index)
        {
            OutputChangeSource GetChangeType(OutputMetadataBase m)
            {
                if (m.ChangeTypeEval != null)
                    return (OutputChangeSource)m.ChangeTypeEval.GetValue(this);

                return m.ChangeType;
            }

            var metadata = Metadata;

            if (index < metadata.FixedOutputCount)
                return GetChangeType(metadata.FixedOutputs[index]);

            GetDynamicOutputList(ref index, out var listMetadata);

            return GetChangeType(listMetadata);
        }

        public virtual IOperation GetImpulseTarget(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedImpulseCount)
            {
                var field = metadata.FixedImpulses[index].Field;
                var impulse = field.GetValue(this);
                var prop = field.FieldType.GetProperty("Target");

                return prop.GetValue(impulse) as IOperation;
            }

            var list = GetDynamicImpulseList(ref index, out _);

            return list.GetImpulse(index).Target;
        }

        public virtual string GetImpulseName(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedImpulseCount)
                return metadata.FixedImpulses[index].Name;

            GetDynamicImpulseList(ref index, out var listMetadata);

            return listMetadata.Name + $".[{index}]";
        }

        public virtual void SetImpulseTarget(int index, IOperation target)
        {
            var metadata = Metadata;

            if (index < metadata.FixedImpulseCount)
            {
                var field = metadata.FixedImpulses[index].Field;
                var impulse = field.GetValue(this);
                var prop = field.FieldType.GetProperty("Target");

                prop.SetValue(impulse, target);
                field.SetValue(this, impulse);

                return;
            }

            var list = GetDynamicImpulseList(ref index, out _);

            list.SetImpulseTarget(index, target);
        }

        public virtual IImpulseList GetImpulseList(int index)
        {
            var metadata = Metadata;
            var field = metadata.DynamicImpulses[index].Field;

            return field.GetValue(this) as IImpulseList;
        }

        public virtual IImpulseList GetDynamicImpulseList(ref int index, out ImpulseListMetadata listMetadata)
        {
            index -= FixedImpulseCount;

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            for (int i = 0; i < metadata.DynamicImpulseCount; i++)
            {
                var list = GetImpulseList(i);

                if (index < list.Count)
                {
                    listMetadata = metadata.DynamicImpulses[i];
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        public virtual string GetImpulseListName(int index) => Metadata.DynamicImpulses[index].Name;

        public virtual IOperation GetOperation(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedOperationCount)
            {
                var field = metadata.FixedOperations[index].Field;
                
                // it's an implicit one
                if (field == null)
                    return this as IOperation;

                return field.GetValue(this) as IOperation;
            }

            var list = GetDynamicOperationList(ref index, out _);

            return list.GetOperation(index);
        }

        public virtual string GetOperationName(int index)
        {
            var metadata = Metadata;

            if (index < metadata.FixedOperationCount)
                return metadata.FixedOperations[index].Name;

            GetDynamicOperationList(ref index, out var listMetadata);

            return listMetadata.Name + $".[{index}]";
        }

        public virtual IOperationList GetDynamicOperationList(ref int index, out OperationListMetadata listMetadata)
        {
            index -= FixedOperationCount;

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            var metadata = Metadata;

            for(int i = 0; i < metadata.DynamicOperationCount; i++)
            {
                var list = GetOperationList(i);

                if(index < list.Count)
                {
                    listMetadata = metadata.DynamicOperations[i];
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        public virtual bool IsOperationAsync(int index)
        {
            var metadata = Metadata;

            if(index < metadata.FixedOperationCount)
                return metadata.FixedOperations[index].IsAsync;

            GetDynamicOperationList(ref index, out var listMetadata);

            var list = GetOperationList(listMetadata.Index);

            return list.IsOperationAsync(index);
        }

        public virtual bool CanOperationContinueTo(int index, string impulseName)
        {
            var metadata = Metadata;

            if (index < metadata.FixedOperationCount)
                return metadata.FixedOperations[index]?.PossibleContinuations?.CanContinueTo(impulseName) ?? true;

            GetDynamicOperationList(ref index, out var listMetadata);

            return listMetadata.PossibleContinuations?.CanContinueTo(impulseName) ?? true;
        }

        public virtual bool CanOperationListContinueTo(int index, string impulseName)
        {
            var metadata = Metadata;

            return metadata.DynamicOperations[index]?.PossibleContinuations?.CanContinueTo(impulseName) ?? true;
        }

        public virtual IOperationList GetOperationList(int index)
        {
            var metadata = Metadata;
            var field = metadata.DynamicOperations[index].Field;

            return field.GetValue(this) as IOperationList;
        }

        public virtual string GetOperationListName(int index) => Metadata.DynamicOperations[index].Name;

        public virtual ImpulseType GetImpulseType(int index)
        {
            var metadata = Metadata;

            if(index < metadata.FixedImpulseCount)
                return metadata.FixedImpulses[index].Type;

            GetDynamicImpulseList(ref index, out var listMetadata);

            var list = GetImpulseList(listMetadata.Index);

            return list.GetImpulseType(index);
        }

        public virtual bool OperationHasSingleContinuation(int index)
        {
            var metadata = Metadata;

            if (metadata.FixedContinuationCount == 1 && metadata.DynamicImpulseCount == 0)
            {
                for (int i = 0; i < metadata.FixedImpulseCount; i++)
                    if (metadata.FixedImpulses[i].Type == ImpulseType.Continuation)
                    {
                        if (GetImpulseTarget(i) == null)
                            return false;

                        return CanOperationContinueTo(index, metadata.FixedImpulses[i].Name);
                    }

                throw new Exception("This code should not be reachable, since the node indicated there's one fixed continuation");
            }

            // must actually compute
            bool foundContinuation = false;

            for (int i = 0; i < ImpulseCount; i++)
            {
                if (GetImpulseTarget(i) != null && GetImpulseType(i) == ImpulseType.Continuation)
                {
                    // Check if given operation can pulse this one
                    if (!CanOperationContinueTo(index, GetImpulseName(i)))
                        continue;

                    // found another continuation, must break
                    if (foundContinuation)
                        return false;

                    foundContinuation = true;
                }
            }

            return foundContinuation;
        }

        public virtual bool OperationHasSyncAsyncTransition(int index)
        {
            var metadata = Metadata;

            var isOperationAsync = IsOperationAsync(index);

            // At this point we're sure that it has only one type of operation - sync or async, we must check the impulses
            for(int i = 0; i < ImpulseCount; i++)
            {
                if (GetImpulseType(i) != ImpulseType.Continuation)
                    continue;

                var target = GetImpulseTarget(i);

                if (target == null)
                    continue;

                if (!CanOperationContinueTo(index, GetImpulseName(i)))
                    continue;

                if (target is IAsyncOperation && !isOperationAsync)
                    return true;

                if (target is ISyncOperation && isOperationAsync)
                    return true;
            }

            return false;
        }

        public virtual string GetReferenceName(int index) => Metadata.FixedReferences[index].Name;
        public virtual Type GetReferenceType(int index) => Metadata.FixedReferences[index].ReferenceType;
        public virtual INode GetReferenceTarget(int index)
        {
            var info = Metadata.FixedReferences[index];

            var value = info.Field.GetValue(this);
            var target = info.Field.FieldType.GetField("Target");

            return (INode)target.GetValue(value);
        }
        public virtual void SetReferenceTarget(int index, INode node)
        {
            if (!TrySetReferenceTarget(index, node))
                throw new ArgumentException($"Target is not compatible with the reference type. Node Type: {node.GetType()}. " +
                    $"ReferenceType: {Metadata.FixedReferences[index].ReferenceType}");
        }

        public virtual bool TrySetReferenceTarget(int index, INode node)
        {
            var info = Metadata.FixedReferences[index];

            // check the type
            if (node != null && !info.ReferenceType.IsAssignableFrom(node.GetType()))
                return false;

            var value = info.Field.GetValue(this);
            var target = info.Field.FieldType.GetField("Target");

            target.SetValue(value, node);

            info.Field.SetValue(this, value);

            return true;
        }

        public virtual string GetGlobalRefName(int index) => Metadata.FixedGlobalRefs[index].Name;
        public virtual Type GetGlobalRefValueType(int index) => Metadata.FixedGlobalRefs[index].ValueType;
        public virtual Global GetGlobalRefBinding(int index)
        {
            var info = Metadata.FixedGlobalRefs[index];

            var value = info.Field.GetValue(this);
            var target = info.Field.FieldType.GetProperty("Global");

            return (Global)target.GetValue(value);
        }
        public virtual void SetGlobalRefBinding(int index, Global binding)
        {
            if (!TrySetGlobalRefBinding(index, binding))
                throw new ArgumentException($"Target is not compatible with the binding value type");
        }

        public virtual bool TrySetGlobalRefBinding(int index, Global binding)
        {
            var info = Metadata.FixedGlobalRefs[index];

            // check the type
            if (binding != null && binding.ValueType != info.ValueType)
                return false;

            var value = info.Field.GetValue(this);
            var target = info.Field.FieldType.GetProperty("Global");

            target.SetValue(value, binding);

            return true;
        }

        public void CopyDynamicOutputLayout(INode node)
        {
            var otherMetadata = node.Metadata;

            for(int i = 0; i < DynamicOutputCount; i++)
            {
                var list = GetOutputList(i);
                var name = GetOutputListName(i);

                var otherListData = otherMetadata.GetOutputListByName(name);

                // there's no matching equivalent, skip
                if (otherListData == null)
                    continue;

                var otherList = node.GetOutputList(otherListData.Index);

                if(list is OutputList dynamicList)
                {
                    for (int j = 0; j < otherList.Count; j++)
                        dynamicList.AddOutputAuto(otherList.GetOutputType(j));
                }
                else
                {
                    if (list.Count > otherList.Count)
                        list.Clear();

                    while (list.Count < otherList.Count)
                        list.AddOutput();
                }
            }
        }

        public void CopyDynamicOperationLayout(INode node)
        {
            var otherMetadata = node.Metadata;

            for(int i = 0; i < DynamicOperationCount; i++)
            {
                var list = GetOperationList(i);
                var name = GetOperationListName(i);

                var otherListData = otherMetadata.GetOperationListByName(name);

                // there's no matching equivalent, skip
                if (otherListData == null)
                    continue;

                var otherList = node.GetOperationList(otherListData.Index);

                while(list.Count < otherList.Count)
                    list.AddOperation();

                while (list.Count > otherList.Count)
                    list.RemoveOperation();
            }
        }

        public override string ToString() => $"Node {GetType().Name} ({IndexInGroup}; {AllocationIndex}) (Instance: {GetHashCode()}) on Group {Runtime?.Group?.Name}";
    }
}
