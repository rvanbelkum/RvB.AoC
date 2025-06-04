#define NEW1

#pragma warning disable IDE0005
global using RvB.AoC.Shared;
global using RvB.Collections;
#if NEW
global using RvB.Span;
#else
global using RvB.Spans;
#endif
global using RvB.Graphs;
global using RvB.Grids;
global using System.Diagnostics;
global using GridPos = (int Col, int Row);
#pragma warning restore IDE0005
