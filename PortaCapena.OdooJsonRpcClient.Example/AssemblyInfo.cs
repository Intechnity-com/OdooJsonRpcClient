using Xunit;

// integration tests share one Odoo server per version - run them one after another
[assembly: CollectionBehavior(DisableTestParallelization = true)]
