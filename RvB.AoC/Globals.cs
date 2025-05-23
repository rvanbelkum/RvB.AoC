#define NEW

#pragma warning disable IDE0005
global using RvB.AoC.Shared;
global using RvB.Collections;
#if NEW
global using RvB.Span;
global using RvBSplitEnumerable = RvB.Span.SpanEnumerable<RvB.Span.SplitEnumerator, System.ReadOnlySpan<char>>;
global using RvBSplitEnumerator = RvB.Span.SpanEnumerator<RvB.Span.SplitEnumerator, System.ReadOnlySpan<char>>;
global using RvBSplitReverseEnumerable = RvB.Span.SpanEnumerable<RvB.Span.Reverse<RvB.Span.SplitEnumerator, System.ReadOnlySpan<char>>, System.ReadOnlySpan<char>>;
#else
global using RvB.Spans;
global using RvBSplitEnumerable = RvB.Spans.SpanSplitEnumerable;
global using RvBSplitEnumerator = RvB.Spans.SpanSplitEnumerable;
global using RvBSplitReverseEnumerable = System.Collections.Generic.List<string>; // Dummy
#endif
global using RvB.Graphs;
global using RvB.Grids;
global using System.Diagnostics;
global using GridPos = (int Col, int Row);
#pragma warning restore IDE0005
