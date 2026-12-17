// Copyright: 2026 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace BB84.Eventing;

/// <summary>
/// Represents a simple, thread-safe event service for publishing and subscribing to events.
/// </summary>
/// <remarks>
/// Handler arrays are copy-on-write: they are never mutated, only replaced, so publishing
/// always iterates a stable snapshot without locking.
/// </remarks>
public sealed class EventService : IEventService
{
	private readonly ConcurrentDictionary<Type, Action<object>[]> _subscribers = [];
	private readonly ConcurrentDictionary<Type, Func<object, CancellationToken, Task>[]> _asyncSubscribers = [];

	/// <inheritdoc/>
	public IDisposable Subscribe<T>(Action<T> handler) where T : notnull, IEvent
	{
		ArgumentNullException.ThrowIfNull(handler);
		return Add(_subscribers, typeof(T), obj => handler((T)obj));
	}

	/// <inheritdoc/>
	public void Publish<T>(T message) where T : notnull, IEvent
	{
		ArgumentNullException.ThrowIfNull(message);

		if (_subscribers.TryGetValue(message.GetType(), out Action<object>[]? handlers))
			foreach (Action<object> handler in handlers)
				handler(message);
	}

	/// <inheritdoc/>
	public IDisposable SubscribeAsync<T>(Func<T, CancellationToken, Task> handler) where T : notnull, IEvent
	{
		ArgumentNullException.ThrowIfNull(handler);
		// async wrapper turns a synchronous throw into a faulted task, so the other handlers still run.
		return Add(_asyncSubscribers, typeof(T), async (obj, ct) => await handler((T)obj, ct).ConfigureAwait(false));
	}

	/// <inheritdoc/>
	public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : notnull, IEvent
	{
		ArgumentNullException.ThrowIfNull(message);
		cancellationToken.ThrowIfCancellationRequested();

		Publish(message);

		if (_asyncSubscribers.TryGetValue(message.GetType(), out Func<object, CancellationToken, Task>[]? handlers))
			await Task.WhenAll(handlers.Select(handler => handler(message, cancellationToken))).ConfigureAwait(false);
	}

	[SuppressMessage("Usage", "CA2208", Justification = "'T' names the caller's generic type parameter, which is the actual invalid argument.")]
	private static Subscription Add<TDelegate>(ConcurrentDictionary<Type, TDelegate[]> map, Type type, TDelegate handler)
		where TDelegate : Delegate
	{
		// dispatch keys on the concrete runtime type, so an abstract key could never match.
		if (type.IsAbstract)
			throw new ArgumentException($"Cannot subscribe to abstract type or interface '{type}'; subscribe to the concrete event type.", "T");

		_ = map.AddOrUpdate(type, [handler], (_, existing) => [.. existing, handler]);
		return new Subscription(() =>
			map.AddOrUpdate(type, [], (_, existing) => [.. existing.Where(h => !ReferenceEquals(h, handler))]));
	}

	private sealed class Subscription(Action unsubscribe) : IDisposable
	{
		private Action? _unsubscribe = unsubscribe;

		public void Dispose() => Interlocked.Exchange(ref _unsubscribe, null)?.Invoke();
	}
}
