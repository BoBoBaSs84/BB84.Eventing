// Copyright: 2026 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Eventing.Tests;

[TestClass]
public sealed class EventServiceTests
{
	private sealed class TestEvent : Event;

	private readonly EventService _service = new();

	public TestContext TestContext { get; set; }

	[TestMethod]
	public void Publish_MessageTypedAsBase_ReachesHandlerOfRuntimeType()
	{
		int calls = 0;
		_ = _service.Subscribe<TestEvent>(_ => calls++);

		_service.Publish<IEvent>(new TestEvent());

		Assert.AreEqual(1, calls);
	}

	[TestMethod]
	public void Subscribe_DisposedSubscription_HandlerNotInvoked()
	{
		int calls = 0;
		IDisposable subscription = _service.Subscribe<TestEvent>(_ => calls++);

		subscription.Dispose();
		subscription.Dispose();
		_service.Publish(new TestEvent());

		Assert.AreEqual(0, calls);
	}

	[TestMethod]
	public void Subscribe_DisposeOneOfTwo_OtherStillInvoked()
	{
		int disposedCalls = 0, keptCalls = 0;
		IDisposable subscription = _service.Subscribe<TestEvent>(_ => disposedCalls++);
		_ = _service.Subscribe<TestEvent>(_ => keptCalls++);

		subscription.Dispose();
		_service.Publish(new TestEvent());

		Assert.AreEqual(0, disposedCalls);
		Assert.AreEqual(1, keptCalls);
	}

	[TestMethod]
	public void Subscribe_AbstractOrInterfaceType_Throws()
	{
		_ = Assert.Throws<ArgumentException>(() => _service.Subscribe<IEvent>(_ => { }));
		_ = Assert.Throws<ArgumentException>(() => _service.SubscribeAsync<Event>((_, _) => Task.CompletedTask));
	}

	[TestMethod]
	public void SubscribeAndPublish_NullArguments_Throw()
	{
		_ = Assert.Throws<ArgumentNullException>(() => _service.Subscribe<TestEvent>(null!));
		_ = Assert.Throws<ArgumentNullException>(() => _service.Publish<TestEvent>(null!));
	}

	[TestMethod]
	public async Task PublishAsync_HandlerThrowsSynchronously_OtherHandlersStillRun()
	{
		int syncCalls = 0, asyncCalls = 0;
		_ = _service.Subscribe<TestEvent>(_ => syncCalls++);
		_ = _service.SubscribeAsync<TestEvent>((_, _) => throw new InvalidOperationException());
		_ = _service.SubscribeAsync<TestEvent>(async (_, ct) => { await Task.Yield(); asyncCalls++; });

		_ = await Assert.ThrowsAsync<InvalidOperationException>(
				() => _service.PublishAsync(new TestEvent(), TestContext.CancellationToken));

		Assert.AreEqual(1, syncCalls);
		Assert.AreEqual(1, asyncCalls);
	}

	[TestMethod]
	public void Subscribe_ConcurrentCalls_NoHandlerLost()
	{
		int calls = 0;

		_ = Parallel.For(0, 1000, _ => _service.Subscribe<TestEvent>(_ => Interlocked.Increment(ref calls)));
		_service.Publish(new TestEvent());

		Assert.AreEqual(1000, calls);
	}
}
