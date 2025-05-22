#define NEW

#pragma warning disable IDE0005
global using RvB.AoC.Shared;
global using RvB.Collections;
#if NEW
global using RvB.Spans.SpanLinq;
global using SplitEnumerable = RvB.Spans.SpanLinq.ValueEnumerable<RvB.Spans.SpanLinq.Split, System.ReadOnlySpan<char>>;
global using SplitEnumerator = RvB.Spans.SpanLinq.ValueEnumerator<RvB.Spans.SpanLinq.Split, System.ReadOnlySpan<char>>;
#else
global using RvB.Spans;
global using SplitEnumerable = RvB.Spans.SpanSplitEnumerable;
global using SplitEnumerator = RvB.Spans.SpanSplitEnumerable;
#endif
global using RvB.Graphs;
global using RvB.Grids;
global using System.Diagnostics;
global using GridPos = (int Col, int Row);
#pragma warning restore IDE0005
