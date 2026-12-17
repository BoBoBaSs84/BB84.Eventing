// Copyright: 2026 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
using System.Diagnostics.CodeAnalysis;

namespace BB84.Eventing;

/// <summary>
/// Represents the base class for all events within the system.
/// </summary>
[SuppressMessage("Naming", "CA1716", Justification = "'Event' is the natural domain name; VB consumers can escape it as [Event].")]
public abstract class Event : IEvent
{
	/// <inheritdoc/>
	public Guid Id { get; } = Guid.NewGuid();

	/// <inheritdoc/>
	public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}
