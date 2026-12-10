// <copyright file="MemoryLimitExceededException.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

namespace DecisionDiagrams
{
    using System;

    /// <summary>
    /// The exception that is thrown when a <see cref="DDManager{T}"/> cannot allocate the memory
    /// to grow its node table, its unique table or its caches. The manager and every decision
    /// diagram created before stay valid and the manager keeps the sizes it had; an operation that
    /// needed the new node has not completed.
    /// </summary>
    public sealed class MemoryLimitExceededException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MemoryLimitExceededException"/> class.
        /// </summary>
        /// <param name="requestedEntries">The number of entries of the table that could not be allocated.</param>
        /// <param name="inner">The out of memory error the runtime raised, if any.</param>
        public MemoryLimitExceededException(long requestedEntries, Exception inner)
            : base($"The manager could not allocate a table of {requestedEntries} entries", inner)
        {
            this.RequestedEntries = requestedEntries;
        }

        /// <summary>
        /// Gets the number of entries of the table that could not be allocated.
        /// </summary>
        public long RequestedEntries { get; }
    }
}
