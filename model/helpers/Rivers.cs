namespace model;

/// <summary>
/// A node of a river tree. Rivers grow from the sea into the land, so the root of a tree sits
/// in the sea and the flow runs from the leaves to the root.
/// </summary>
/// <param name="Position">The position of the node.</param>
/// <param name="Parent">The index of the node downstream, or -1 for the root of a tree.</param>
/// <param name="Flow">The attractors reached at this node and upstream of it. It stands in for drainage area and discharge.</param>
/// <param name="Wet">The node lies over ocean (the hidden stretch between the root and the coast).</param>
/// <param name="Tree">The index of the root of the node's tree. One tree is one river system.</param>
public readonly record struct RiverNode(WorldPoint Position, int Parent, int Flow, bool Wet, int Tree)
{
    public bool IsRoot => Parent < 0;
}

/// <summary>
/// The rivers of a kingdom. A river never runs on the land of another kingdom, except in a
/// landlocked kingdom whose rivers cross a neighbour to reach an ocean.
/// </summary>
/// <param name="Nodes">All river nodes of the kingdom. A parent always has a smaller index than its children.</param>
/// <param name="CrossesNeighbours">The kingdom is landlocked and its rivers may cross the land of neighbouring kingdoms.</param>
public sealed record Rivers(IReadOnlyList<RiverNode> Nodes, bool CrossesNeighbours);
