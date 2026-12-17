// Copyright: 2026 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Eventing;

/// <summary>
/// Represents a event contract that has occurred within the system.
/// </summary>
public interface IEvent
{
	/// <summary>
	/// Gets the unique identifier of the event.
	/// </summary>
	Guid Id { get; }

	/// <summary>
	/// Gets the timestamp when the event occurred.
	/// </summary>
	DateTimeOffset OccurredAt { get; }
}
