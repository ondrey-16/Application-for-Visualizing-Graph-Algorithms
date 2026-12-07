using AVGA.GraphLibrary;
namespace AVGA.GraphVisControlLibrary;

public class VisNetwork<N, T> : VisGraph<N, T>, IVisNetwork<T>
    where N : Network<T>
    where T : INumber<T>
{
    public VisNetwork(N graph) : base(graph) { }
    public void ModifyEdgeFlow(int u, int v, T w) => InvokeEvent(new EdgeFlowModified<T>(u, v, w));
    public void ModifyMaxFlow(T flow) => InvokeEvent(new MaxFlowModified<T>(flow));
}
