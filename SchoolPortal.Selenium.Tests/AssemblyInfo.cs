// Run Selenium tests one at a time: each test opens a real browser window,
// and running many in parallel makes them slow and flaky on a laptop.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
