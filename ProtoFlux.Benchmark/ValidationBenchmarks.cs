using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Mono.Cecil.Cil;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

using ProtoFlux.Runtimes.Execution.Nodes;

using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Benchmark;

public class ValidationBenchmarks
{
    // based on test case from: https://github.com/Yellow-Dog-Man/Resonite-Issues/issues/1467#issuecomment-1992595528
    public ExecutionRuntime<ExecutionContext> Instantiate_ProtoFluxIssue49_MultiplexerRuntime(int count)
    {
        var group = new NodeGroup("Group");
        var runtime = group.AddRuntime<ExecutionRuntime<ExecutionContext>>();

        var startRelay = runtime.AddNode<ContinuationRelay>();

        ImpulseMultiplexer? previousImpulse = null;
        for(var i = 0; i < count; i++)
        {
            var impulseMultiplexer = runtime.AddNode<ImpulseMultiplexer>();
            for(var j = 0; j < 10; j++)
            {
                impulseMultiplexer.Impulses.AddImpulse(previousImpulse);
            }
            previousImpulse = impulseMultiplexer;
        }

        runtime.AddImpulseImport(startRelay);

        return runtime;
    }

    [Arguments(1)]
    [Arguments(2)]
    [Arguments(4)]
    [Arguments(8)]
    [Benchmark]
    public void ProtoFluxIssue49_MultiplexerBenchmark(int count)
    {
        var runtime = Instantiate_ProtoFluxIssue49_MultiplexerRuntime(count);
        runtime.ValidateImpulseConnections();
    }
}
