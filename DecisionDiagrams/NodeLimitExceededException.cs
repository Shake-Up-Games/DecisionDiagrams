// <copyright file="NodeLimitExceededException.cs" company="Microsoft">
// Copyright (c) Microsoft. All rights reserved.
// </copyright>

namespace DecisionDiagrams
{
    using System;

    /// <summary>
    /// The exception that is thrown when a <see cref="DDManager{T}"/> is asked to
    /// allocate a node beyond its node limit (see <see cref="DDManager{T}.MaxNodes"/>).
    /// The manager and every decision diagram created before stay valid.
    /// </summary>
    public sealed class NodeLimitExceededException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeLimitExceededException"/> class.
        /// </summary>
        /// <param name="maxNodes">The node limit that was reached.</param>
        public NodeLimitExceededException(int maxNodes)
            : base($"The manager reached its limit of {maxNodes} nodes")
        {
            this.MaxNodes = maxNodes;
        }

        /// <summary>
        /// Gets the node limit that was reached.
        /// </summary>
        public int MaxNodes { get; }
    }
}
