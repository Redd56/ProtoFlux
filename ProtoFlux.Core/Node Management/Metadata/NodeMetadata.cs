using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class NodeMetadata
    {
        public string Name { get; internal set; }
        public string Overload { get; internal set; }
        public bool IsPassthrough { get; internal set; }
        public bool IsPotentiallyListeningToChanges { get; internal set; }
        public int FixedInputCount => FixedInputs.Count;
        public int FixedOutputCount => FixedOutputs.Count;
        public int FixedImpulseCount => FixedImpulses.Count;
        public int FixedOperationCount => FixedOperations.Count;
        public int FixedReferenceCount => FixedReferences.Count;
        public int FixedGlobalRefCount => FixedGlobalRefs.Count;
        public int DynamicInputCount => DynamicInputs.Count;
        public int DynamicOutputCount => DynamicOutputs.Count;
        public int DynamicImpulseCount => DynamicImpulses.Count;
        public int DynamicOperationCount => DynamicOperations.Count;
        public int DynamicGlobalRefCount => DynamicGlobalRefs.Count;
        public List<InputMetadata> FixedInputs { get; private set; } = new List<InputMetadata>();
        public List<OutputMetadata> FixedOutputs { get; private set; } = new List<OutputMetadata>();
        public List<ImpulseMetadata> FixedImpulses { get; private set; } = new List<ImpulseMetadata>();
        public List<OperationMetadata> FixedOperations { get; private set; } = new List<OperationMetadata>();
        public List<ReferenceMetadata> FixedReferences { get; private set; } = new List<ReferenceMetadata>();
        public List<GlobalRefMetadata> FixedGlobalRefs { get; private set; } = new List<GlobalRefMetadata>();
        public List<InputListMetadata> DynamicInputs { get; private set; } = new List<InputListMetadata>();
        public List<OutputListMetadata> DynamicOutputs { get; private set; } = new List<OutputListMetadata>();
        public List<ImpulseListMetadata> DynamicImpulses { get; private set; } = new List<ImpulseListMetadata>();
        public List<OperationListMetadata> DynamicOperations { get; private set; } = new List<OperationListMetadata>();
        public List<GlobalRefListMetadata> DynamicGlobalRefs { get; private set; } = new List<GlobalRefListMetadata>();
        public bool HasDynamicInputs => DynamicInputs.Count > 0;
        public bool HasDynamicOutputs => DynamicOutputs.Count > 0;
        public bool HasDynamicImpulses => DynamicImpulses.Count > 0;
        public bool HasDynamicOperations => DynamicOperations.Count > 0;
        public bool HasDynamicGlobalRefs => DynamicGlobalRefs.Count > 0;

        public int FixedArgumentCount { get; private set; }
        public int FixedContinuationCount { get; private set; }
        public int FixedCallCount { get; private set; }
        public int FixedAsyncCallCount { get; private set; }

        public int FixedSyncOperationCount { get; private set; }
        public int FixedAsyncOperationCount { get; private set; }

        Dictionary<string, InputMetadata> _inputsByName;
        Dictionary<string, OutputMetadata> _outputsByName;
        Dictionary<string, InputListMetadata> _inputListsByName;
        Dictionary<string, OutputListMetadata> _outputListsByName;
        Dictionary<string, ImpulseMetadata> _impulsesByName;
        Dictionary<string, OperationMetadata> _actionsByName;
        Dictionary<string, ImpulseListMetadata> _impulseListsByName;
        Dictionary<string, OperationListMetadata> _actionListsByName;
        Dictionary<string, ReferenceMetadata> _referencesByName;

        T GetElementByName<T>(string name, List<T> list, ref Dictionary<string, T> dict)
            where T : class, IElementMetadata
        {
            if (list.Count == 0)
                return null;

            if(list.Count < 4)
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Name == name)
                        return list[i];

                return null;
            }

            if(dict == null)
            {
                var _dict = new Dictionary<string, T>();

                foreach (var element in list)
                    _dict.Add(element.Name, element);

                dict = _dict;
            }

            if (dict.TryGetValue(name, out var data))
                return data;

            return null;
        }

        public void ComputeMetadata()
        {
            FixedArgumentCount = FixedInputs.Count(c => !c.IsConditional);

            FixedContinuationCount = FixedImpulses.Count(c => c.Type == ImpulseType.Continuation);
            FixedCallCount = FixedImpulses.Count(c => c.Type == ImpulseType.Call);
            FixedAsyncCallCount = FixedImpulses.Count(c => c.Type == ImpulseType.AsyncCall);

            FixedSyncOperationCount = FixedOperations.Count(c => !c.IsAsync);
            FixedAsyncOperationCount = FixedOperations.Count(c => c.IsAsync);
        }

        public InputMetadata GetInputByName(string name) => GetElementByName(name, FixedInputs, ref _inputsByName);
        public OutputMetadata GetOutputByName(string name) => GetElementByName(name, FixedOutputs, ref _outputsByName);
        public ImpulseMetadata GetImpulseByName(string name) => GetElementByName(name, FixedImpulses, ref _impulsesByName);
        public OperationMetadata GetOperationByName(string name) => GetElementByName(name, FixedOperations, ref _actionsByName);
        public InputListMetadata GetInputListByName(string name) => GetElementByName(name, DynamicInputs, ref _inputListsByName);
        public OutputListMetadata GetOutputListByName(string name) => GetElementByName(name, DynamicOutputs, ref _outputListsByName);
        public ImpulseListMetadata GetImpulseListByName(string name) => GetElementByName(name, DynamicImpulses, ref _impulseListsByName);
        public OperationListMetadata GetOperationListByName(string name) => GetElementByName(name, DynamicOperations, ref _actionListsByName);
        public ReferenceMetadata GetReferenceByName(string name) => GetElementByName(name, FixedReferences, ref _referencesByName);
    }
}
