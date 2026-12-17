// Copyright: 2026 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Eventing;

/// <summary>
/// Represents a simple event service contract for publishing and subscribing to events.
/// </summary>
public interface IEventService
{
	/// <summary>
	/// Register a handler to be invoked when an event of <typeparamref name="T"/> type is published.
	/// </summary>
	/// <typeparam name="T">
	/// The type of event to publish. Must implement the <see cref="IEvent"/> interface and cannot be null.
	/// </typeparam>
	/// <param name="handler">The handler to invoke when an event of type <typeparamref name="T"/> is published.</param>
	/// <remarks>
	/// Only events whose runtime type is exactly <typeparamref name="T"/> reach the handler; derived types do not.
	/// A publish already in progress may still invoke the handler once after the subscription is disposed.
	/// </remarks>
	/// <returns>A subscription; dispose it to unsubscribe the handler.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="handler"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><typeparamref name="T"/> is an interface or abstract type.</exception>
	IDisposable Subscribe<T>(Action<T> handler) where T : notnull, IEvent;

	/// <summary>
	/// Publish an event of <typeparamref name="T"/> type with the specified message.
	/// </summary>
	/// <typeparam name="T">
	/// The type of event to publish. Must implement the <see cref="IEvent"/> interface and cannot be null.
	/// </typeparam>
	/// <param name="message">The event message to publish.</param>
	/// <remarks>
	/// Handlers are selected by the runtime type of <paramref name="message"/>, not by <typeparamref name="T"/>.
	/// Synchronous handlers run in subscription order; if one throws, the remaining handlers are not invoked.
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
	void Publish<T>(T message) where T : notnull, IEvent;

	/// <summary>
	/// Register an asynchronous handler to be invoked when an event of <typeparamref name="T"/> type is published
	/// via <see cref="PublishAsync{T}(T, CancellationToken)"/>.
	/// </summary>
	/// <typeparam name="T">
	/// The type of event to subscribe to. Must implement the <see cref="IEvent"/> interface and cannot be null.
	/// </typeparam>
	/// <param name="handler">The asynchronous handler to invoke when an event of type <typeparamref name="T"/> is published.</param>
	/// <remarks>
	/// Asynchronous handlers are not invoked by <see cref="Publish{T}(T)"/>. As with <see cref="Subscribe{T}(Action{T})"/>,
	/// only the exact runtime type matches, and a publish in progress may still invoke the handler once after disposal.
	/// </remarks>
	/// <returns>A subscription; dispose it to unsubscribe the handler.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="handler"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><typeparamref name="T"/> is an interface or abstract type.</exception>
	IDisposable SubscribeAsync<T>(Func<T, CancellationToken, Task> handler) where T : notnull, IEvent;

	/// <summary>
	/// Publish an event of <typeparamref name="T"/> type with the specified message, invoking all synchronous
	/// handlers and awaiting all asynchronous handlers.
	/// </summary>
	/// <typeparam name="T">
	/// The type of event to publish. Must implement the <see cref="IEvent"/> interface and cannot be null.
	/// </typeparam>
	/// <param name="message">The event message to publish.</param>
	/// <param name="cancellationToken">The token to observe for cancellation; passed on to every asynchronous handler.</param>
	/// <returns>A task that completes when all asynchronous handlers have completed.</returns>
	/// <remarks>
	/// Synchronous handlers run first, as in <see cref="Publish{T}(T)"/>. Asynchronous handlers then run concurrently;
	/// a failing handler does not stop the others, and the returned task faults once all have finished.
	/// Awaiting it rethrows only the first exception; inspect the task's <see cref="Task.Exception"/> for all of them.
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
	Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : notnull, IEvent;
}
