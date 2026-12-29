// ------------------------------------------------------------------------------------------------
// <copyright file="ActivityDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Activity;

    /// <summary>
    /// Calculates the derived features of the package <c>activity</c>. The generated properties for them are
    /// always empty, because Auriga holds a model as it is stored; these queries give what Capella shows for
    /// them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class ActivityDerivedExtensions
    {
        /// <summary>
        /// The structured nodes of an activity (<c>AbstractActivity.ownedStructuredNodes</c>): the groups it
        /// owns that are a structured node.
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the structured nodes</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IStructuredActivityNode> QueryOwnedStructuredNodes(this IAbstractActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.OwnedGroups.OfType<IStructuredActivityNode>();
        }

        /// <summary>
        /// The partition an edge is in (<c>ActivityEdge.inActivityPartition</c>): its container.
        /// </summary>
        /// <param name="edge">the edge</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a partition</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="edge"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IActivityPartition? QueryInActivityPartition(this IActivityEdge edge, IModelIndex index)
        {
            Guard.NotNull(edge, nameof(edge));
            Guard.NotNull(index, nameof(index));

            return edge.Container as IActivityPartition;
        }

        /// <summary>
        /// The interruptible region an edge is in (<c>ActivityEdge.inInterruptibleRegion</c>): its container.
        /// </summary>
        /// <param name="edge">the edge</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not an interruptible region</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="edge"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterruptibleActivityRegion? QueryInInterruptibleRegion(this IActivityEdge edge, IModelIndex index)
        {
            Guard.NotNull(edge, nameof(edge));
            Guard.NotNull(index, nameof(index));

            return edge.Container as IInterruptibleActivityRegion;
        }

        /// <summary>
        /// The structured node an edge is in (<c>ActivityEdge.inStructuredNode</c>): its container.
        /// </summary>
        /// <param name="edge">the edge</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a structured node</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="edge"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStructuredActivityNode? QueryInStructuredNode(this IActivityEdge edge, IModelIndex index)
        {
            Guard.NotNull(edge, nameof(edge));
            Guard.NotNull(index, nameof(index));

            return edge.Container as IStructuredActivityNode;
        }

        /// <summary>
        /// The edges that realize an exchange (<c>ActivityExchange.realizingActivityFlows</c>): the
        /// relationships among its realizations that are an edge of an activity.
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityEdge> QueryRealizingActivityFlows(this IActivityExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.Realizations.OfType<IActivityEdge>();
        }

        /// <summary>
        /// The partition a node is in (<c>ActivityNode.inActivityPartition</c>): its container.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a partition</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IActivityPartition? QueryInActivityPartition(this IActivityNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            return node.Container as IActivityPartition;
        }

        /// <summary>
        /// The interruptible region a node is in (<c>ActivityNode.inInterruptibleRegion</c>): its container.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not an interruptible region</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterruptibleActivityRegion? QueryInInterruptibleRegion(this IActivityNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            return node.Container as IInterruptibleActivityRegion;
        }

        /// <summary>
        /// The structured node a node is in (<c>ActivityNode.inStructuredNode</c>): its container, when that
        /// is a structured node.
        /// </summary>
        /// <remarks>
        /// The metamodel gives this feature the type of an interruptible region, while Capella calculates it
        /// as a structured node. The container is therefore only given when it is both; the metamodel has no
        /// class that is, so for a model that was read there is no value.
        /// </remarks>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the container, or <c>null</c> when it is not a structured node that is an interruptible region
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterruptibleActivityRegion? QueryInStructuredNode(this IActivityNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            return node.Container is IStructuredActivityNode ? node.Container as IInterruptibleActivityRegion : null;
        }

        /// <summary>
        /// The edges that arrive at a node (<c>ActivityNode.incoming</c>): those that have it as their target.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        /// <remarks>
        /// A function with input ports gives the edges that arrive at those ports instead, as Capella does.
        /// </remarks>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityEdge> QueryIncoming(this IActivityNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            if (node is Auriga.Model.Fa.IAbstractFunction function && function.Inputs.Count > 0)
            {
                return function.Inputs.SelectMany(port => index.QueryReferencers<IActivityEdge>(port, nameof(IActivityEdge.Target)));
            }

            return index.QueryReferencers<IActivityEdge>(node, nameof(IActivityEdge.Target));
        }

        /// <summary>
        /// The edges that leave a node (<c>ActivityNode.outgoing</c>): those that have it as their source.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        /// <remarks>
        /// A function with output ports gives the edges that leave those ports instead, as Capella does.
        /// </remarks>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityEdge> QueryOutgoing(this IActivityNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            if (node is Auriga.Model.Fa.IAbstractFunction function && function.Outputs.Count > 0)
            {
                return function.Outputs.SelectMany(port => index.QueryReferencers<IActivityEdge>(port, nameof(IActivityEdge.Source)));
            }

            return index.QueryReferencers<IActivityEdge>(node, nameof(IActivityEdge.Source));
        }

        /// <summary>
        /// The partitions inside a partition (<c>ActivityPartition.subPartitions</c>): the groups it holds
        /// that are a partition.
        /// </summary>
        /// <param name="partition">the partition</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the partitions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="partition"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityPartition> QuerySubPartitions(this IActivityPartition partition, IModelIndex index)
        {
            Guard.NotNull(partition, nameof(partition));
            Guard.NotNull(index, nameof(index));

            return partition.SubGroups.OfType<IActivityPartition>();
        }

        /// <summary>
        /// The partition a partition is inside (<c>ActivityPartition.superPartition</c>): the group that
        /// holds it, when that is a partition.
        /// </summary>
        /// <param name="partition">the partition</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the partition, or <c>null</c> when the partition is not inside another one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="partition"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IActivityPartition? QuerySuperPartition(this IActivityPartition partition, IModelIndex index)
        {
            Guard.NotNull(partition, nameof(partition));
            Guard.NotNull(index, nameof(index));

            return SuperGroupOf(partition) as IActivityPartition;
        }

        /// <summary>
        /// The group that holds a group. A file does not store this end of the containment, so when it is not
        /// set it is the container that has the group among its sub groups.
        /// </summary>
        /// <param name="group">the group</param>
        /// <returns>the group that holds it, or <c>null</c> when there is none</returns>
        private static IActivityGroup? SuperGroupOf(IActivityGroup group)
        {
            if (group.SuperGroup != null)
            {
                return group.SuperGroup;
            }

            return group.Container is IActivityGroup container && container.SubGroups.Contains(group) ? container : null;
        }
    }
}
