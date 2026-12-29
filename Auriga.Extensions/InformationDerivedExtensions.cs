// ------------------------------------------------------------------------------------------------
// <copyright file="InformationDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Calculates the derived features of the package <c>information</c> and of its packages
    /// <c>communication</c>, <c>datatype</c> and <c>datavalue</c>. The generated properties for them are
    /// always empty, because Auriga holds a model as it is stored; these queries give what Capella shows for
    /// them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class InformationDerivedExtensions
    {
        /// <summary>
        /// The text Capella shows where a value or a part of a value is missing.
        /// </summary>
        private const string Undefined = "<undefined>";

        /// <summary>
        /// The number of references from one value to the next that the text of a value follows before it
        /// gives up, so that values that refer to each other in a circle do not keep it busy for ever.
        /// </summary>
        private const int MaximumDepth = 64;

        /// <summary>
        /// The sequence messages that call an operation
        /// (<c>AbstractEventOperation.invokingSequenceMessages</c>): the messages whose receiving end has an
        /// event that receives the operation, then those whose sending end has an event that sends it.
        /// </summary>
        /// <param name="operation">the operation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the messages, each of them once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="operation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISequenceMessage> QueryInvokingSequenceMessages(this IAbstractEventOperation operation, IModelIndex index)
        {
            Guard.NotNull(operation, nameof(operation));
            Guard.NotNull(index, nameof(index));

            var received = index.QueryReferencers<IEventReceiptOperation>(operation, nameof(IEventReceiptOperation.Operation))
                .SelectMany(receipt => index.QueryReferencers<IAbstractEnd>(receipt, nameof(IAbstractEnd.Event)))
                .SelectMany(end => index.QueryReferencers<ISequenceMessage>(end, nameof(ISequenceMessage.ReceivingEnd)));

            var sent = index.QueryReferencers<IEventSentOperation>(operation, nameof(IEventSentOperation.Operation))
                .SelectMany(sending => index.QueryReferencers<IAbstractEnd>(sending, nameof(IAbstractEnd.Event)))
                .SelectMany(end => index.QueryReferencers<ISequenceMessage>(end, nameof(ISequenceMessage.SendingEnd)));

            return received.Concat(sent).Distinct();
        }

        /// <summary>
        /// The instance roles that stand for an instance in a scenario
        /// (<c>AbstractInstance.representingInstanceRoles</c>).
        /// </summary>
        /// <param name="instance">the instance</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the instance roles</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="instance"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInstanceRole> QueryRepresentingInstanceRoles(this IAbstractInstance instance, IModelIndex index)
        {
            Guard.NotNull(instance, nameof(instance));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IInstanceRole>(instance, nameof(IInstanceRole.RepresentedInstance));
        }

        /// <summary>
        /// The classes that a class realizes (<c>Class.realizedClasses</c>): the targets of the information
        /// realizations that leave it.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the classes</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IClass> QueryRealizedClasses(this IClass element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return QueryTargets<IInformationRealization, IClass>(element, index);
        }

        /// <summary>
        /// The classes that realize a class (<c>Class.realizingClasses</c>): the sources of the information
        /// realizations that arrive at it.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the classes</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IClass> QueryRealizingClasses(this IClass element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return QuerySources<IInformationRealization, IClass>(element, index);
        }

        /// <summary>
        /// The operations of a collection (<c>Collection.containedOperations</c>): its own features that are
        /// an operation.
        /// </summary>
        /// <param name="collection">the collection</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operations, in the order of the features</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="collection"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperation> QueryContainedOperations(this ICollection collection, IModelIndex index)
        {
            Guard.NotNull(collection, nameof(collection));
            Guard.NotNull(index, nameof(index));

            return collection.OwnedFeatures.OfType<IOperation>();
        }

        /// <summary>
        /// The interfaces that carry an exchange item (<c>ExchangeItem.allocatorInterfaces</c>): the
        /// interfaces that own an allocation of it.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces, one for each allocation that an interface owns</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryAllocatorInterfaces(this IExchangeItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IExchangeItemAllocation>(item, nameof(IExchangeItemAllocation.AllocatedItem)).Select(AllocatingInterfaceOf).OfType<IInterface>();
        }

        /// <summary>
        /// The exchange items that an exchange item realizes (<c>ExchangeItem.realizedExchangeItems</c>):
        /// the targets of the information realizations that leave it.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeItem> QueryRealizedExchangeItems(this IExchangeItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return QueryTargets<IInformationRealization, IExchangeItem>(item, index);
        }

        /// <summary>
        /// The exchange items that realize an exchange item (<c>ExchangeItem.realizingExchangeItems</c>):
        /// the sources of the information realizations that arrive at it.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeItem> QueryRealizingExchangeItems(this IExchangeItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return QuerySources<IInformationRealization, IExchangeItem>(item, index);
        }

        /// <summary>
        /// The operations that realize an exchange item (<c>ExchangeItem.realizingOperations</c>): the
        /// operations at the start of the exchange item realizations that arrive at it.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperation> QueryRealizingOperations(this IExchangeItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return item.QueryIncomingTraces(index).OfType<IExchangeItemRealization>().Select(realization => realization.QueryRealizingOperation(index)).OfType<IOperation>();
        }

        /// <summary>
        /// The exchange item that is realized (<c>ExchangeItemRealization.realizedItem</c>): the target of
        /// the realization.
        /// </summary>
        /// <param name="realization">the exchange item realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange item, or <c>null</c> when the target is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractExchangeItem? QueryRealizedItem(this IExchangeItemRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IAbstractExchangeItem;
        }

        /// <summary>
        /// The operation that realizes an exchange item (<c>ExchangeItemRealization.realizingOperation</c>):
        /// the source of the realization.
        /// </summary>
        /// <param name="realization">the exchange item realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operation, or <c>null</c> when the source is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperation? QueryRealizingOperation(this IExchangeItemRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IOperation;
        }

        /// <summary>
        /// The operations that an operation is allocated to (<c>Operation.allocatedOperations</c>): the
        /// operations at the end of the operation allocations that leave it.
        /// </summary>
        /// <param name="operation">the operation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="operation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperation> QueryAllocatedOperations(this IOperation operation, IModelIndex index)
        {
            Guard.NotNull(operation, nameof(operation));
            Guard.NotNull(index, nameof(index));

            return operation.QueryOutgoingTraces(index).OfType<IOperationAllocation>().Select(allocation => allocation.QueryAllocatedOperation(index)).OfType<IOperation>();
        }

        /// <summary>
        /// The operations that are allocated to an operation (<c>Operation.allocatingOperations</c>): the
        /// operations at the start of the operation allocations that arrive at it.
        /// </summary>
        /// <param name="operation">the operation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="operation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperation> QueryAllocatingOperations(this IOperation operation, IModelIndex index)
        {
            Guard.NotNull(operation, nameof(operation));
            Guard.NotNull(index, nameof(index));

            return operation.QueryIncomingTraces(index).OfType<IOperationAllocation>().Select(allocation => allocation.QueryAllocatingOperation(index)).OfType<IOperation>();
        }

        /// <summary>
        /// The exchange items that an operation realizes (<c>Operation.realizedExchangeItems</c>): the
        /// exchange items at the end of the exchange item realizations that leave it.
        /// </summary>
        /// <param name="operation">the operation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="operation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeItem> QueryRealizedExchangeItems(this IOperation operation, IModelIndex index)
        {
            Guard.NotNull(operation, nameof(operation));
            Guard.NotNull(index, nameof(index));

            return operation.QueryOutgoingTraces(index).OfType<IExchangeItemRealization>().Select(realization => realization.QueryRealizedItem(index)).OfType<IExchangeItem>();
        }

        /// <summary>
        /// The operation at the end of an allocation (<c>OperationAllocation.allocatedOperation</c>): the
        /// target of the allocation.
        /// </summary>
        /// <param name="allocation">the operation allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operation, or <c>null</c> when the target is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperation? QueryAllocatedOperation(this IOperationAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IOperation;
        }

        /// <summary>
        /// The operation at the start of an allocation (<c>OperationAllocation.allocatingOperation</c>): the
        /// source of the allocation.
        /// </summary>
        /// <param name="allocation">the operation allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operation, or <c>null</c> when the source is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperation? QueryAllocatingOperation(this IOperationAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IOperation;
        }

        /// <summary>
        /// The port allocations that arrive at a port (<c>Port.incomingPortAllocations</c>).
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPortAllocation> QueryIncomingPortAllocations(this IPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryIncomingTraces(index).OfType<IPortAllocation>();
        }

        /// <summary>
        /// The port realizations that arrive at a port (<c>Port.incomingPortRealizations</c>).
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPortRealization> QueryIncomingPortRealizations(this IPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryIncomingTraces(index).OfType<IPortRealization>();
        }

        /// <summary>
        /// The port allocations that leave a port (<c>Port.outgoingPortAllocations</c>).
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPortAllocation> QueryOutgoingPortAllocations(this IPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryOutgoingTraces(index).OfType<IPortAllocation>();
        }

        /// <summary>
        /// The port realizations that leave a port (<c>Port.outgoingPortRealizations</c>).
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPortRealization> QueryOutgoingPortRealizations(this IPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryOutgoingTraces(index).OfType<IPortRealization>();
        }

        /// <summary>
        /// The port at the end of an allocation (<c>PortAllocation.allocatedPort</c>): the target of the
        /// allocation.
        /// </summary>
        /// <param name="allocation">the port allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the target is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryAllocatedPort(this IPortAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IPort;
        }

        /// <summary>
        /// The port at the start of an allocation (<c>PortAllocation.allocatingPort</c>): the source of the
        /// allocation.
        /// </summary>
        /// <param name="allocation">the port allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the source is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryAllocatingPort(this IPortAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IPort;
        }

        /// <summary>
        /// The port that is realized (<c>PortRealization.realizedPort</c>): the target of the realization.
        /// </summary>
        /// <param name="realization">the port realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the target is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryRealizedPort(this IPortRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IPort;
        }

        /// <summary>
        /// The port that realizes another (<c>PortRealization.realizingPort</c>): the source of the
        /// realization.
        /// </summary>
        /// <param name="realization">the port realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the source is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryRealizingPort(this IPortRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IPort;
        }

        /// <summary>
        /// The association a property is an end of (<c>Property.association</c>): the first association that
        /// names it among its navigable members.
        /// </summary>
        /// <param name="property">the property</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the association, or <c>null</c> when no association can be navigated to the property</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="property"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAssociation? QueryAssociation(this IProperty property, IModelIndex index)
        {
            Guard.NotNull(property, nameof(property));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAssociation>(property, nameof(IAssociation.NavigableMembers)).FirstOrDefault();
        }

        /// <summary>
        /// The messages of a service (<c>Service.messages</c>): those its message references name.
        /// </summary>
        /// <param name="service">the service</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the messages, in the order of the references; a reference without a message gives none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="service"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IMessage> QueryMessages(this IService service, IModelIndex index)
        {
            Guard.NotNull(service, nameof(service));
            Guard.NotNull(index, nameof(index));

            return service.MessageReferences.Select(reference => reference.Message).Where(message => message != null);
        }

        /// <summary>
        /// The properties of a union that are a choice of it (<c>Union.containedUnionProperties</c>): its
        /// own features that are a union property.
        /// </summary>
        /// <param name="union">the union</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the union properties, in the order of the features</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="union"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IUnionProperty> QueryContainedUnionProperties(this IUnion union, IModelIndex index)
        {
            Guard.NotNull(union, nameof(union));
            Guard.NotNull(index, nameof(index));

            return union.OwnedFeatures.OfType<IUnionProperty>();
        }

        /// <summary>
        /// The properties of a communication item (<c>CommunicationItem.properties</c>): its own features
        /// that are a property of any kind.
        /// </summary>
        /// <param name="item">the communication item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the properties, in the order of the features</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IProperty> QueryProperties(this ICommunicationItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return item.OwnedFeatures.OfType<IProperty>();
        }

        /// <summary>
        /// The links of an element that access an exchange item (<c>CommunicationLinkExchanger.access</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryAccess(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.ACCESS);
        }

        /// <summary>
        /// The links of an element that acquire an exchange item (<c>CommunicationLinkExchanger.acquire</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryAcquire(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.ACQUIRE);
        }

        /// <summary>
        /// The links of an element that call an exchange item (<c>CommunicationLinkExchanger.call</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryCall(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.CALL);
        }

        /// <summary>
        /// The links of an element that consume an exchange item (<c>CommunicationLinkExchanger.consume</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryConsume(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.CONSUME);
        }

        /// <summary>
        /// The links of an element that execute an exchange item (<c>CommunicationLinkExchanger.execute</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryExecute(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.EXECUTE);
        }

        /// <summary>
        /// The links of an element that produce an exchange item (<c>CommunicationLinkExchanger.produce</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryProduce(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.PRODUCE);
        }

        /// <summary>
        /// The links of an element that receive an exchange item (<c>CommunicationLinkExchanger.receive</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryReceive(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.RECEIVE);
        }

        /// <summary>
        /// The links of an element that send an exchange item (<c>CommunicationLinkExchanger.send</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QuerySend(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.SEND);
        }

        /// <summary>
        /// The links of an element that transmit an exchange item
        /// (<c>CommunicationLinkExchanger.transmit</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryTransmit(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.TRANSMIT);
        }

        /// <summary>
        /// The links of an element that write an exchange item (<c>CommunicationLinkExchanger.write</c>).
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links of that kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchanger"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICommunicationLink> QueryWrite(this ICommunicationLinkExchanger exchanger, IModelIndex index)
        {
            Guard.NotNull(exchanger, nameof(exchanger));
            Guard.NotNull(index, nameof(index));

            return LinksOfKind(exchanger, CommunicationLinkKind.WRITE);
        }

        /// <summary>
        /// The value a data type has when none is given (<c>DataType.defaultValue</c>): the default value
        /// that a boolean type, a string type, an enumeration or a numeric type owns.
        /// </summary>
        /// <param name="type">the data type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the default value, or <c>null</c> when the type owns none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IDataValue? QueryDefaultValue(this IDataType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return type switch
            {
                IBooleanType booleanType => booleanType.OwnedDefaultValue,
                IStringType stringType => stringType.OwnedDefaultValue,
                IEnumeration enumeration => enumeration.OwnedDefaultValue,
                INumericType numericType => numericType.OwnedDefaultValue,
                _ => null,
            };
        }

        /// <summary>
        /// The value of a data type that stands for no value (<c>DataType.nullValue</c>): the null value
        /// that a string type, an enumeration or a numeric type owns.
        /// </summary>
        /// <remarks>
        /// A boolean type has no null value.
        /// </remarks>
        /// <param name="type">the data type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the null value, or <c>null</c> when the type owns none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IDataValue? QueryNullValue(this IDataType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return type switch
            {
                IStringType stringType => stringType.OwnedNullValue,
                IEnumeration enumeration => enumeration.OwnedNullValue,
                INumericType numericType => numericType.OwnedNullValue,
                _ => null,
            };
        }

        /// <summary>
        /// The data types that a data type realizes (<c>DataType.realizedDataTypes</c>): the targets of the
        /// information realizations that leave it.
        /// </summary>
        /// <param name="type">the data type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the data types</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IDataType> QueryRealizedDataTypes(this IDataType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return QueryTargets<IInformationRealization, IDataType>(type, index);
        }

        /// <summary>
        /// The data types that realize a data type (<c>DataType.realizingDataTypes</c>): the sources of the
        /// information realizations that arrive at it.
        /// </summary>
        /// <param name="type">the data type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the data types</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IDataType> QueryRealizingDataTypes(this IDataType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return QuerySources<IInformationRealization, IDataType>(type, index);
        }

        /// <summary>
        /// The type of a value (<c>DataValue.type</c>): its abstract type, when that is a type of Capella.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the type, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IType? QueryType(this IDataValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IType;
        }

        /// <summary>
        /// The boolean type of a value (<c>AbstractBooleanValue.booleanType</c>): its abstract type, when
        /// that is a boolean type.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the boolean type, or <c>null</c> when the value has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IBooleanType? QueryBooleanType(this IAbstractBooleanValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IBooleanType;
        }

        /// <summary>
        /// The classifier of a value (<c>AbstractComplexValue.complexType</c>): its abstract type, when that
        /// is a classifier.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the classifier, or <c>null</c> when the value has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IClassifier? QueryComplexType(this IAbstractComplexValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IClassifier;
        }

        /// <summary>
        /// The enumeration of a value (<c>AbstractEnumerationValue.enumerationType</c>): its abstract type,
        /// when that is an enumeration.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the enumeration, or <c>null</c> when the value has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumeration? QueryEnumerationType(this IAbstractEnumerationValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IEnumeration;
        }

        /// <summary>
        /// The string type of a value (<c>AbstractStringValue.stringType</c>): its abstract type, when that
        /// is a string type.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the string type, or <c>null</c> when the value has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStringType? QueryStringType(this IAbstractStringValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IStringType;
        }

        /// <summary>
        /// The numeric type of a value (<c>NumericValue.numericType</c>): its abstract type, when that is a
        /// numeric type.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the numeric type, or <c>null</c> when the value has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static INumericType? QueryNumericType(this INumericValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as INumericType;
        }

        /// <summary>
        /// The data type of an expression (<c>AbstractExpressionValue.expressionType</c>): its abstract
        /// type, when that is a data type.
        /// </summary>
        /// <param name="value">the expression</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the data type, or <c>null</c> when the expression has another type or none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IDataType? QueryExpressionType(this IAbstractExpressionValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return value.AbstractType as IDataType;
        }

        /// <summary>
        /// The text of an expression (<c>AbstractExpressionValue.expression</c>). An expression without an
        /// operator gives the text that was typed for it. An expression with an operator is written out as
        /// the operator and its operands between brackets, such as <c>ADD(1, MUL(2, 3))</c>.
        /// </summary>
        /// <remarks>
        /// An operand that is itself an expression is written out in the same way; any other operand is
        /// shown as Capella labels a value of its kind, and a missing one as <c>&lt;undefined&gt;</c>. Where
        /// Capella puts a name that is not set into the text, it reads <c>null</c>, and so it does here. An
        /// expression that is neither a unary nor a binary one has no text.
        /// </remarks>
        /// <param name="value">the expression</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the text, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static string? QueryExpression(this IAbstractExpressionValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            switch (value)
            {
                case IBinaryExpression binary:
                    return IsUnset(binary.Operator) ? binary.UnparsedExpression : DescribeExpression(binary, true, 0);
                case IUnaryExpression unary:
                    return IsUnset(unary.Operator) ? unary.UnparsedExpression : DescribeExpression(unary, true, 0);
                default:
                    return null;
            }
        }

        /// <summary>
        /// The ends of the traces of a kind that leave an element, for those ends that have the type asked
        /// for.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <typeparam name="TEnd">the type of the ends</typeparam>
        /// <param name="element">the element at the start of the traces</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the targets of the traces</returns>
        private static IEnumerable<TEnd> QueryTargets<TTrace, TEnd>(ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            return element.QueryOutgoingTraces(index).OfType<TTrace>().Select(trace => trace.TargetElement).OfType<TEnd>();
        }

        /// <summary>
        /// The starts of the traces of a kind that arrive at an element, for those starts that have the type
        /// asked for.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <typeparam name="TEnd">the type of the starts</typeparam>
        /// <param name="element">the element at the end of the traces</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sources of the traces</returns>
        private static IEnumerable<TEnd> QuerySources<TTrace, TEnd>(ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            return element.QueryIncomingTraces(index).OfType<TTrace>().Select(trace => trace.SourceElement).OfType<TEnd>();
        }

        /// <summary>
        /// The interface that allocates an exchange item through an allocation: the container of the
        /// allocation. It stands in for the derived feature <c>ExchangeItemAllocation.allocatingInterface</c>
        /// of the package <c>cs</c>.
        /// </summary>
        /// <param name="allocation">the allocation of an exchange item</param>
        /// <returns>the interface, or <c>null</c> when the container is not one</returns>
        private static IInterface? AllocatingInterfaceOf(IExchangeItemAllocation allocation)
        {
            return allocation.Container as IInterface;
        }

        /// <summary>
        /// The communication links of a kind that an element owns.
        /// </summary>
        /// <param name="exchanger">the element that owns the links</param>
        /// <param name="kind">the kind of link</param>
        /// <returns>the links, in the order in which the element owns them</returns>
        private static IEnumerable<ICommunicationLink> LinksOfKind(ICommunicationLinkExchanger exchanger, CommunicationLinkKind kind)
        {
            return exchanger.OwnedCommunicationLinks.Where(link => link.Kind == kind);
        }

        /// <summary>
        /// Tells whether a binary expression has no operator. An operator that is not stored is the first
        /// one of the metamodel, which stands for none.
        /// </summary>
        /// <param name="binaryOperator">the operator as it is stored</param>
        /// <returns><c>true</c> when there is no operator</returns>
        private static bool IsUnset(BinaryOperator? binaryOperator)
        {
            return binaryOperator == null || binaryOperator == BinaryOperator.UNSET;
        }

        /// <summary>
        /// Tells whether a unary expression has no operator. An operator that is not stored is the first one
        /// of the metamodel, which stands for none.
        /// </summary>
        /// <param name="unaryOperator">the operator as it is stored</param>
        /// <returns><c>true</c> when there is no operator</returns>
        private static bool IsUnset(UnaryOperator? unaryOperator)
        {
            return unaryOperator == null || unaryOperator == UnaryOperator.UNSET;
        }

        /// <summary>
        /// The text of an expression as Capella labels it.
        /// </summary>
        /// <param name="expression">the expression</param>
        /// <param name="expand"><c>true</c> to write the operator and the operands also when the expression has a name</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the text; <c>null</c> for an expression of an unknown kind that had to be written out</returns>
        private static string? DescribeExpression(IAbstractExpressionValue expression, bool expand, int depth)
        {
            switch (expression)
            {
                case IUnaryExpression unary:
                    return DescribeUnary(unary, expand, depth);
                case IBinaryExpression binary:
                    return DescribeBinary(binary, expand, depth);
                default:
                    return expand ? null : Undefined;
            }
        }

        /// <summary>
        /// The text of a binary expression: what was typed for it when it has neither a name nor an
        /// operator, its name when it has one and need not be written out, and otherwise the operator with
        /// both operands.
        /// </summary>
        /// <param name="expression">the binary expression</param>
        /// <param name="expand"><c>true</c> to write the operator and the operands also when the expression has a name</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the text</returns>
        private static string DescribeBinary(IBinaryExpression expression, bool expand, int depth)
        {
            var named = !string.IsNullOrEmpty(expression.Name);
            var unset = IsUnset(expression.Operator);

            if (!named && unset)
            {
                return expression.UnparsedExpression ?? string.Empty;
            }

            if (!expand && named)
            {
                return expression.Name;
            }

            var operatorName = unset ? Undefined : expression.Operator.ToString();

            return $"{operatorName}({DescribeOperand(expression.OwnedLeftOperand, depth)}, {DescribeOperand(expression.OwnedRightOperand, depth)})";
        }

        /// <summary>
        /// The text of a unary expression: what was typed for it when it has neither a name nor an operator,
        /// its name when it has one and need not be written out, and otherwise the operator with its operand.
        /// </summary>
        /// <param name="expression">the unary expression</param>
        /// <param name="expand"><c>true</c> to write the operator and the operand also when the expression has a name</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the text</returns>
        private static string DescribeUnary(IUnaryExpression expression, bool expand, int depth)
        {
            var named = !string.IsNullOrEmpty(expression.Name);
            var unset = IsUnset(expression.Operator);

            if (!named && unset)
            {
                return expression.UnparsedExpression ?? string.Empty;
            }

            if (!expand && named)
            {
                return expression.Name;
            }

            var operatorName = unset ? Undefined : expression.Operator.ToString();

            return $"{operatorName}({Shown(DescribeValue(expression.OwnedOperand, depth))})";
        }

        /// <summary>
        /// The text of an operand of a binary expression: an expression is written out, any other value is
        /// shown by its label.
        /// </summary>
        /// <param name="operand">the operand, which may be missing</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the text</returns>
        private static string DescribeOperand(IDataValue? operand, int depth)
        {
            return Shown(operand is IAbstractExpressionValue expression ? DescribeExpression(expression, true, depth) : DescribeValue(operand, depth));
        }

        /// <summary>
        /// The label of a value, which depends on the kind of value.
        /// </summary>
        /// <param name="value">the value, which may be missing</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the label; <c>null</c> when it is a name that is not set</returns>
        private static string? DescribeValue(IDataValue? value, int depth)
        {
            if (depth > MaximumDepth)
            {
                return Undefined;
            }

            switch (value)
            {
                case IEnumerationLiteral literal:
                    return literal.Name;
                case IAbstractExpressionValue expression:
                    return DescribeExpression(expression, false, depth);
                case ILiteralBooleanValue literal:
                    return $"{literal.Name} = {(literal.Value == true ? "TRUE" : "FALSE")}";
                case IComplexValue complex:
                    return complex.Name;
                case ILiteralNumericValue literal:
                    return literal.Value ?? string.Empty;
                case ILiteralStringValue literal:
                    return DescribeLiteralString(literal);
                case ICollectionValue collection:
                    return collection.Name ?? string.Empty;
                default:
                    return DescribeReference(value, depth);
            }
        }

        /// <summary>
        /// The label of a literal string: its name when it has one, and otherwise its text between quotation
        /// marks.
        /// </summary>
        /// <param name="literal">the literal string</param>
        /// <returns>the label</returns>
        private static string DescribeLiteralString(ILiteralStringValue literal)
        {
            if (!string.IsNullOrEmpty(literal.Name))
            {
                return literal.Name;
            }

            return literal.Value == null ? Undefined : $"\"{literal.Value}\"";
        }

        /// <summary>
        /// The label of a value that refers to another value or to a property: its name, an arrow and what
        /// it refers to.
        /// </summary>
        /// <param name="value">the value, which may be missing or of another kind</param>
        /// <param name="depth">the number of references that were followed to get here</param>
        /// <returns>the label; the text for a missing value when it is not a reference</returns>
        private static string DescribeReference(IDataValue? value, int depth)
        {
            switch (value)
            {
                case IEnumerationReference reference:
                    return Arrow(reference, reference.ReferencedValue == null ? null : $"{Shown((reference.ReferencedValue.Container as IAbstractNamedElement)?.Name)}.{Shown(reference.ReferencedValue.Name)}", reference.ReferencedProperty);
                case IBooleanReference reference:
                    return Arrow(reference, reference.ReferencedValue == null ? null : Shown(DescribeValue(reference.ReferencedValue, depth + 1)), reference.ReferencedProperty);
                case IComplexValueReference reference:
                    // Here the property comes before the value.
                    return Arrow(reference, reference.ReferencedProperty == null && reference.ReferencedValue != null ? Shown(DescribeValue(reference.ReferencedValue, depth + 1)) : null, reference.ReferencedProperty);
                case INumericReference reference:
                    return Arrow(reference, reference.ReferencedValue == null ? null : Shown(reference.ReferencedValue.Name), reference.ReferencedProperty);
                case IStringReference reference:
                    return Arrow(reference, reference.ReferencedValue == null ? null : Shown(DescribeValue(reference.ReferencedValue, depth + 1)), reference.ReferencedProperty);
                default:
                    return Undefined;
            }
        }

        /// <summary>
        /// The label of a reference: its name, an arrow, and the label of the value it refers to, or else
        /// that of the property it refers to, or else the text for a missing value.
        /// </summary>
        /// <param name="reference">the value that refers</param>
        /// <param name="referencedValue">the label of the value that is referred to, when there is one</param>
        /// <param name="referencedProperty">the property that is referred to, when there is one</param>
        /// <returns>the label</returns>
        private static string Arrow(IDataValue reference, string? referencedValue, IProperty? referencedProperty)
        {
            return $"{reference.Name} -> {referencedValue ?? DescribeProperty(referencedProperty)}";
        }

        /// <summary>
        /// The label of a property that a value refers to: its name, after the name of the classifier that
        /// owns it.
        /// </summary>
        /// <param name="property">the property, which may be missing</param>
        /// <returns>the label; the text for a missing value when the property or its classifier has no name</returns>
        private static string DescribeProperty(IProperty? property)
        {
            if (property?.Name == null)
            {
                return Undefined;
            }

            if (property.Container is IClassifier classifier)
            {
                return classifier.Name == null ? Undefined : $"{classifier.Name}::{property.Name}";
            }

            return property.Name;
        }

        /// <summary>
        /// A text as it reads inside a longer text: one that is not set reads <c>null</c>, as it does in
        /// Capella.
        /// </summary>
        /// <param name="text">the text, which may not be set</param>
        /// <returns>the text to show</returns>
        private static string Shown(string? text)
        {
            return text ?? "null";
        }
    }
}
