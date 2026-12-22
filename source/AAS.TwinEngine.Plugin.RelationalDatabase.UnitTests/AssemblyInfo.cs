// Tests listen to the shared static PluginTracing.Source, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
