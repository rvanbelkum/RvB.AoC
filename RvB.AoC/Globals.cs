#define NEW

#pragma warning disable IDE0005
global using RvB.AoC.Shared;
global using RvB.Collections;
#if NEW
global using RvB.Spans.SpanLinq;
global using RvBSplitEnumerable = RvB.Spans.SpanLinq.SpanEnumerable<RvB.Spans.SpanLinq.SplitEnumerator, System.ReadOnlySpan<char>>;
global using RvBSplitEnumerator = RvB.Spans.SpanLinq.SpanEnumerator<RvB.Spans.SpanLinq.SplitEnumerator, System.ReadOnlySpan<char>>;
#else
global using RvB.Spans;
global using RvBSplitEnumerable = RvB.Spans.SpanSplitEnumerable;
global using RvBSplitEnumerator = RvB.Spans.SpanSplitEnumerable;
#endif
global using RvB.Graphs;
global using RvB.Grids;
global using System.Diagnostics;
global using GridPos = (int Col, int Row);
#pragma warning restore IDE0005
