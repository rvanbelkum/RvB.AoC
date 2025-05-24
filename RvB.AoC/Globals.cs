#define NEW

#pragma warning disable IDE0005
global using RvB.AoC.Shared;
global using RvB.Collections;
#if NEW
global using RvB.Span;
global using RvBSplitEnumerator = RvB.Span.Iterable<RvB.Span.SplitIterator, System.ReadOnlySpan<char>>;
global using RvBSplitReverseEnumerator = RvB.Span.Iterable<RvB.Span.Reverse<RvB.Span.SplitIterator, System.ReadOnlySpan<char>>, System.ReadOnlySpan<char>>;
#else
global using RvB.Spans;
global using RvBSplitEnumerator = RvB.Spans.SpanSplitEnumerable;
global using RvBSplitReverseEnumerator = System.Collections.Generic.List<string>; // Dummy
#endif
global using RvB.Graphs;
global using RvB.Grids;
global using System.Diagnostics;
global using GridPos = (int Col, int Row);
#pragma warning restore IDE0005
