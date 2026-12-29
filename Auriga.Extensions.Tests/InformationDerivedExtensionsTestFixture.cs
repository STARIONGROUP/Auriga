// ------------------------------------------------------------------------------------------------
// <copyright file="InformationDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>information</c> and of its packages
    /// <c>communication</c>, <c>datatype</c> and <c>datavalue</c>.
    /// </summary>
    [TestFixture]
    public class InformationDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_sequence_messages_that_call_an_operation_are_found()
        {
            var type = new Class { Id = "type" };
            var service = new Service { Id = "service" };
            var unused = new Service { Id = "unused" };
            type.OwnedFeatures.Add(service);
            type.OwnedFeatures.Add(unused);

            var scenario = new Scenario { Id = "scenario" };
            var receipt = new EventReceiptOperation { Id = "receipt", Operation = service };
            var sent = new EventSentOperation { Id = "sent", Operation = service };
            var sendingEnd = new MessageEnd { Id = "sendingEnd", Event = sent };
            var receivingEnd = new MessageEnd { Id = "receivingEnd", Event = receipt };
            var secondReceivingEnd = new MessageEnd { Id = "secondReceivingEnd", Event = receipt };
            var message = new SequenceMessage { Id = "message", SendingEnd = sendingEnd, ReceivingEnd = receivingEnd };
            var second = new SequenceMessage { Id = "second", ReceivingEnd = secondReceivingEnd };
            scenario.OwnedEvents.Add(receipt);
            scenario.OwnedEvents.Add(sent);
            scenario.OwnedInteractionFragments.Add(sendingEnd);
            scenario.OwnedInteractionFragments.Add(receivingEnd);
            scenario.OwnedInteractionFragments.Add(secondReceivingEnd);
            scenario.OwnedMessages.Add(message);
            scenario.OwnedMessages.Add(second);

            var index = ModelIndex.Create(new IAurigaElement[] { type, scenario });

            Assert.Multiple(() =>
            {
                Assert.That(service.QueryInvokingSequenceMessages(index), Is.EqualTo(new[] { message, second }));
                Assert.That(unused.QueryInvokingSequenceMessages(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_instance_roles_of_an_instance_are_found()
        {
            var component = new LogicalComponent { Id = "component" };
            var part = new Part { Id = "part" };
            var unused = new Part { Id = "unused" };
            component.OwnedFeatures.Add(part);
            component.OwnedFeatures.Add(unused);

            var scenario = new Scenario { Id = "scenario" };
            var role = new InstanceRole { Id = "role", RepresentedInstance = part };
            scenario.OwnedInstanceRoles.Add(role);

            var index = ModelIndex.Create(new IAurigaElement[] { component, scenario });

            Assert.Multiple(() =>
            {
                Assert.That(part.QueryRepresentingInstanceRoles(index), Is.EqualTo(new[] { role }));
                Assert.That(unused.QueryRepresentingInstanceRoles(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_between_classes_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var realizing = new Class { Id = "realizing" };
            var realized = new Class { Id = "realized" };
            var realization = new InformationRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var trace = new GenericTrace { Id = "trace", SourceElement = realizing, TargetElement = realized };
            root.OwnedClasses.Add(realizing);
            root.OwnedClasses.Add(realized);
            realizing.OwnedInformationRealizations.Add(realization);
            realizing.OwnedTraces.Add(trace);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryRealizedClasses(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingClasses(index), Is.Empty);
                Assert.That(realized.QueryRealizingClasses(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedClasses(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_features_of_a_classifier_are_found_by_kind()
        {
            var collection = new Collection { Id = "collection" };
            var collectionService = new Service { Id = "collectionService" };
            collection.OwnedFeatures.Add(new Property { Id = "collectionProperty" });
            collection.OwnedFeatures.Add(collectionService);

            var union = new Union { Id = "union" };
            var unionProperty = new UnionProperty { Id = "unionProperty" };
            union.OwnedFeatures.Add(new Property { Id = "plainProperty" });
            union.OwnedFeatures.Add(unionProperty);

            var message = new Message { Id = "message" };
            var property = new Property { Id = "property" };
            var special = new UnionProperty { Id = "special" };
            message.OwnedFeatures.Add(property);
            message.OwnedFeatures.Add(new Service { Id = "messageService" });
            message.OwnedFeatures.Add(special);

            var index = ModelIndex.Create(new IAurigaElement[] { collection, union, message });

            Assert.Multiple(() =>
            {
                Assert.That(collection.QueryContainedOperations(index), Is.EqualTo(new[] { collectionService }));
                Assert.That(new Collection().QueryContainedOperations(index), Is.Empty);
                Assert.That(union.QueryContainedUnionProperties(index), Is.EqualTo(new[] { unionProperty }));
                Assert.That(new Union().QueryContainedUnionProperties(index), Is.Empty);
                Assert.That(message.QueryProperties(index), Is.EqualTo(new IProperty[] { property, special }));
                Assert.That(new Signal().QueryProperties(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_interfaces_and_the_realizations_of_an_exchange_item_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var item = new ExchangeItem { Id = "item" };
            var realizing = new ExchangeItem { Id = "realizing" };
            var realization = new InformationRealization { Id = "realization", SourceElement = realizing, TargetElement = item };
            root.OwnedExchangeItems.Add(item);
            root.OwnedExchangeItems.Add(realizing);
            realizing.OwnedInformationRealizations.Add(realization);

            var first = new Interface { Id = "first" };
            var second = new Interface { Id = "second" };
            first.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "firstAllocation", AllocatedItem = item });
            second.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "secondAllocation", AllocatedItem = item });

            // An allocation that no interface owns has no allocating interface.
            var orphan = new ExchangeItemAllocation { Id = "orphan", AllocatedItem = item };

            var index = ModelIndex.Create(new IAurigaElement[] { root, first, second, orphan });

            Assert.Multiple(() =>
            {
                Assert.That(item.QueryAllocatorInterfaces(index), Is.EqualTo(new[] { first, second }));
                Assert.That(realizing.QueryAllocatorInterfaces(index), Is.Empty);
                Assert.That(realizing.QueryRealizedExchangeItems(index), Is.EqualTo(new[] { item }));
                Assert.That(realizing.QueryRealizingExchangeItems(index), Is.Empty);
                Assert.That(item.QueryRealizingExchangeItems(index), Is.EqualTo(new[] { realizing }));
                Assert.That(item.QueryRealizedExchangeItems(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_operations_that_realize_an_exchange_item_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var item = new ExchangeItem { Id = "item" };
            var type = new Class { Id = "type" };
            var service = new Service { Id = "service" };
            var realization = new ExchangeItemRealization { Id = "realization", SourceElement = service, TargetElement = item };
            var empty = new ExchangeItemRealization { Id = "empty" };
            root.OwnedExchangeItems.Add(item);
            root.OwnedClasses.Add(type);
            type.OwnedFeatures.Add(service);
            service.OwnedExchangeItemRealizations.Add(realization);
            service.OwnedExchangeItemRealizations.Add(empty);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(item.QueryRealizingOperations(index), Is.EqualTo(new[] { service }));
                Assert.That(new ExchangeItem().QueryRealizingOperations(index), Is.Empty);
                Assert.That(service.QueryRealizedExchangeItems(index), Is.EqualTo(new[] { item }));
                Assert.That(new Service().QueryRealizedExchangeItems(index), Is.Empty);
                Assert.That(realization.QueryRealizedItem(index), Is.SameAs(item));
                Assert.That(realization.QueryRealizingOperation(index), Is.SameAs(service));
                Assert.That(empty.QueryRealizedItem(index), Is.Null);
                Assert.That(empty.QueryRealizingOperation(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_allocations_between_operations_are_found()
        {
            var type = new Class { Id = "type" };
            var allocating = new Service { Id = "allocating" };
            var allocated = new Service { Id = "allocated" };
            var allocation = new OperationAllocation { Id = "allocation", SourceElement = allocating, TargetElement = allocated };
            var empty = new OperationAllocation { Id = "empty" };
            type.OwnedFeatures.Add(allocating);
            type.OwnedFeatures.Add(allocated);
            allocating.OwnedOperationAllocation.Add(allocation);
            allocating.OwnedOperationAllocation.Add(empty);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(allocating.QueryAllocatedOperations(index), Is.EqualTo(new[] { allocated }));
                Assert.That(allocating.QueryAllocatingOperations(index), Is.Empty);
                Assert.That(allocated.QueryAllocatingOperations(index), Is.EqualTo(new[] { allocating }));
                Assert.That(allocated.QueryAllocatedOperations(index), Is.Empty);
                Assert.That(allocation.QueryAllocatedOperation(index), Is.SameAs(allocated));
                Assert.That(allocation.QueryAllocatingOperation(index), Is.SameAs(allocating));
                Assert.That(empty.QueryAllocatedOperation(index), Is.Null);
                Assert.That(empty.QueryAllocatingOperation(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_allocations_and_the_realizations_of_a_port_are_found()
        {
            var component = new LogicalComponent { Id = "component" };
            var first = new ComponentPort { Id = "first" };
            var second = new ComponentPort { Id = "second" };
            var allocation = new PortAllocation { Id = "allocation", SourceElement = first, TargetElement = second };
            var realization = new PortRealization { Id = "realization", SourceElement = first, TargetElement = second };
            var emptyAllocation = new PortAllocation { Id = "emptyAllocation" };
            var emptyRealization = new PortRealization { Id = "emptyRealization" };
            component.OwnedFeatures.Add(first);
            component.OwnedFeatures.Add(second);
            first.OwnedPortAllocations.Add(allocation);
            first.OwnedPortAllocations.Add(emptyAllocation);
            first.OwnedPortRealizations.Add(realization);
            first.OwnedPortRealizations.Add(emptyRealization);

            var index = ModelIndex.Create(component);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoingPortAllocations(index), Is.EqualTo(new[] { allocation }));
                Assert.That(first.QueryOutgoingPortRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(first.QueryIncomingPortAllocations(index), Is.Empty);
                Assert.That(first.QueryIncomingPortRealizations(index), Is.Empty);
                Assert.That(second.QueryIncomingPortAllocations(index), Is.EqualTo(new[] { allocation }));
                Assert.That(second.QueryIncomingPortRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(second.QueryOutgoingPortAllocations(index), Is.Empty);
                Assert.That(second.QueryOutgoingPortRealizations(index), Is.Empty);
                Assert.That(allocation.QueryAllocatingPort(index), Is.SameAs(first));
                Assert.That(allocation.QueryAllocatedPort(index), Is.SameAs(second));
                Assert.That(realization.QueryRealizingPort(index), Is.SameAs(first));
                Assert.That(realization.QueryRealizedPort(index), Is.SameAs(second));
                Assert.That(emptyAllocation.QueryAllocatingPort(index), Is.Null);
                Assert.That(emptyAllocation.QueryAllocatedPort(index), Is.Null);
                Assert.That(emptyRealization.QueryRealizingPort(index), Is.Null);
                Assert.That(emptyRealization.QueryRealizedPort(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_association_of_a_property_is_found()
        {
            var root = new DataPkg { Id = "root" };
            var type = new Class { Id = "type" };
            var navigable = new Property { Id = "navigable" };
            var plain = new Property { Id = "plain" };
            var association = new Association { Id = "association" };
            var second = new Association { Id = "second" };
            root.OwnedClasses.Add(type);
            root.OwnedAssociations.Add(association);
            root.OwnedAssociations.Add(second);
            type.OwnedFeatures.Add(navigable);
            type.OwnedFeatures.Add(plain);
            association.NavigableMembers.Add(navigable);
            second.NavigableMembers.Add(navigable);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(navigable.QueryAssociation(index), Is.SameAs(association));
                Assert.That(plain.QueryAssociation(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_messages_of_a_service_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var type = new Class { Id = "type" };
            var service = new Service { Id = "service" };
            var message = new Message { Id = "message" };
            var reference = new MessageReference { Id = "reference", Message = message };
            var empty = new MessageReference { Id = "empty" };
            root.OwnedClasses.Add(type);
            root.OwnedMessages.Add(message);
            root.OwnedMessageReferences.Add(reference);
            root.OwnedMessageReferences.Add(empty);
            type.OwnedFeatures.Add(service);
            service.MessageReferences.Add(empty);
            service.MessageReferences.Add(reference);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(service.QueryMessages(index), Is.EqualTo(new[] { message }));
                Assert.That(new Service().QueryMessages(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_communication_links_of_an_element_are_found_by_kind()
        {
            var component = new LogicalComponent { Id = "component" };
            var access = new CommunicationLink { Id = "access", Kind = CommunicationLinkKind.ACCESS };
            var acquire = new CommunicationLink { Id = "acquire", Kind = CommunicationLinkKind.ACQUIRE };
            var call = new CommunicationLink { Id = "call", Kind = CommunicationLinkKind.CALL };
            var consume = new CommunicationLink { Id = "consume", Kind = CommunicationLinkKind.CONSUME };
            var execute = new CommunicationLink { Id = "execute", Kind = CommunicationLinkKind.EXECUTE };
            var produce = new CommunicationLink { Id = "produce", Kind = CommunicationLinkKind.PRODUCE };
            var receive = new CommunicationLink { Id = "receive", Kind = CommunicationLinkKind.RECEIVE };
            var send = new CommunicationLink { Id = "send", Kind = CommunicationLinkKind.SEND };
            var secondSend = new CommunicationLink { Id = "secondSend", Kind = CommunicationLinkKind.SEND };
            var transmit = new CommunicationLink { Id = "transmit", Kind = CommunicationLinkKind.TRANSMIT };
            var write = new CommunicationLink { Id = "write", Kind = CommunicationLinkKind.WRITE };

            foreach (var link in new[] { access, acquire, call, consume, execute, produce, receive, send, transmit, write, secondSend })
            {
                component.OwnedCommunicationLinks.Add(link);
            }

            component.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "unset", Kind = CommunicationLinkKind.UNSET });
            component.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "notStored" });

            var index = ModelIndex.Create(component);

            Assert.Multiple(() =>
            {
                Assert.That(component.QueryAccess(index), Is.EqualTo(new[] { access }));
                Assert.That(component.QueryAcquire(index), Is.EqualTo(new[] { acquire }));
                Assert.That(component.QueryCall(index), Is.EqualTo(new[] { call }));
                Assert.That(component.QueryConsume(index), Is.EqualTo(new[] { consume }));
                Assert.That(component.QueryExecute(index), Is.EqualTo(new[] { execute }));
                Assert.That(component.QueryProduce(index), Is.EqualTo(new[] { produce }));
                Assert.That(component.QueryReceive(index), Is.EqualTo(new[] { receive }));
                Assert.That(component.QuerySend(index), Is.EqualTo(new[] { send, secondSend }));
                Assert.That(component.QueryTransmit(index), Is.EqualTo(new[] { transmit }));
                Assert.That(component.QueryWrite(index), Is.EqualTo(new[] { write }));
                Assert.That(new LogicalComponent().QuerySend(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_default_and_the_null_value_of_a_data_type_are_found()
        {
            var booleanDefault = new LiteralBooleanValue { Id = "booleanDefault" };
            var booleanType = new BooleanType { Id = "booleanType", OwnedDefaultValue = booleanDefault };
            var stringDefault = new LiteralStringValue { Id = "stringDefault" };
            var stringNull = new LiteralStringValue { Id = "stringNull" };
            var stringType = new StringType { Id = "stringType", OwnedDefaultValue = stringDefault, OwnedNullValue = stringNull };
            var enumerationDefault = new EnumerationReference { Id = "enumerationDefault" };
            var enumerationNull = new EnumerationReference { Id = "enumerationNull" };
            var enumeration = new Enumeration { Id = "enumeration", OwnedDefaultValue = enumerationDefault, OwnedNullValue = enumerationNull };
            var numericDefault = new LiteralNumericValue { Id = "numericDefault" };
            var numericNull = new LiteralNumericValue { Id = "numericNull" };
            var numericType = new NumericType { Id = "numericType", OwnedDefaultValue = numericDefault, OwnedNullValue = numericNull };
            var quantityDefault = new LiteralNumericValue { Id = "quantityDefault" };
            var quantityNull = new LiteralNumericValue { Id = "quantityNull" };
            var quantity = new PhysicalQuantity { Id = "quantity", OwnedDefaultValue = quantityDefault, OwnedNullValue = quantityNull };

            var index = ModelIndex.Create(new IAurigaElement[] { booleanType, stringType, enumeration, numericType, quantity });

            Assert.Multiple(() =>
            {
                Assert.That(booleanType.QueryDefaultValue(index), Is.SameAs(booleanDefault));
                Assert.That(booleanType.QueryNullValue(index), Is.Null);
                Assert.That(stringType.QueryDefaultValue(index), Is.SameAs(stringDefault));
                Assert.That(stringType.QueryNullValue(index), Is.SameAs(stringNull));
                Assert.That(enumeration.QueryDefaultValue(index), Is.SameAs(enumerationDefault));
                Assert.That(enumeration.QueryNullValue(index), Is.SameAs(enumerationNull));
                Assert.That(numericType.QueryDefaultValue(index), Is.SameAs(numericDefault));
                Assert.That(numericType.QueryNullValue(index), Is.SameAs(numericNull));
                Assert.That(quantity.QueryDefaultValue(index), Is.SameAs(quantityDefault));
                Assert.That(quantity.QueryNullValue(index), Is.SameAs(quantityNull));
                Assert.That(new NumericType().QueryDefaultValue(index), Is.Null);
                Assert.That(new NumericType().QueryNullValue(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_between_data_types_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var realizing = new NumericType { Id = "realizing" };
            var realized = new NumericType { Id = "realized" };
            var realization = new InformationRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            root.OwnedDataTypes.Add(realizing);
            root.OwnedDataTypes.Add(realized);
            realizing.OwnedInformationRealizations.Add(realization);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryRealizedDataTypes(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingDataTypes(index), Is.Empty);
                Assert.That(realized.QueryRealizingDataTypes(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedDataTypes(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_type_of_a_value_is_found_by_kind()
        {
            var root = new DataPkg { Id = "root" };
            var booleanType = new BooleanType { Id = "booleanType" };
            var stringType = new StringType { Id = "stringType" };
            var enumeration = new Enumeration { Id = "enumeration" };
            var numericType = new NumericType { Id = "numericType" };
            var type = new Class { Id = "type" };
            root.OwnedDataTypes.Add(booleanType);
            root.OwnedDataTypes.Add(stringType);
            root.OwnedDataTypes.Add(enumeration);
            root.OwnedDataTypes.Add(numericType);
            root.OwnedClasses.Add(type);

            var booleanValue = new LiteralBooleanValue { Id = "booleanValue", AbstractType = booleanType };
            var stringValue = new LiteralStringValue { Id = "stringValue", AbstractType = stringType };
            var enumerationValue = new EnumerationReference { Id = "enumerationValue", AbstractType = enumeration };
            var numericValue = new LiteralNumericValue { Id = "numericValue", AbstractType = numericType };
            var complexValue = new ComplexValue { Id = "complexValue", AbstractType = type };
            var expression = new BinaryExpression { Id = "expression", AbstractType = numericType };
            var classExpression = new UnaryExpression { Id = "classExpression", AbstractType = type };

            foreach (var value in new IDataValue[] { booleanValue, stringValue, enumerationValue, numericValue, complexValue, expression, classExpression })
            {
                root.OwnedDataValues.Add(value);
            }

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(booleanValue.QueryBooleanType(index), Is.SameAs(booleanType));
                Assert.That(booleanValue.QueryType(index), Is.SameAs(booleanType));
                Assert.That(stringValue.QueryStringType(index), Is.SameAs(stringType));
                Assert.That(enumerationValue.QueryEnumerationType(index), Is.SameAs(enumeration));
                Assert.That(numericValue.QueryNumericType(index), Is.SameAs(numericType));
                Assert.That(complexValue.QueryComplexType(index), Is.SameAs(type));
                Assert.That(expression.QueryExpressionType(index), Is.SameAs(numericType));
                Assert.That(expression.QueryNumericType(index), Is.SameAs(numericType));

                // The type of the expression is none of these kinds.
                Assert.That(expression.QueryBooleanType(index), Is.Null);
                Assert.That(expression.QueryStringType(index), Is.Null);
                Assert.That(expression.QueryEnumerationType(index), Is.Null);
                Assert.That(expression.QueryComplexType(index), Is.Null);
                Assert.That(classExpression.QueryExpressionType(index), Is.Null);
                Assert.That(classExpression.QueryNumericType(index), Is.Null);
                Assert.That(new LiteralNumericValue().QueryType(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_an_expression_without_an_operator_gives_the_text_that_was_typed()
        {
            var binary = new BinaryExpression { Id = "binary", Name = "sum", UnparsedExpression = "a + b" };
            var unary = new UnaryExpression { Id = "unary", Operator = UnaryOperator.UNSET, UnparsedExpression = "not a" };
            var index = ModelIndex.Create(new IAurigaElement[] { binary, unary });

            Assert.Multiple(() =>
            {
                Assert.That(binary.QueryExpression(index), Is.EqualTo("a + b"));
                Assert.That(unary.QueryExpression(index), Is.EqualTo("not a"));
                Assert.That(new BinaryExpression { Operator = BinaryOperator.UNSET }.QueryExpression(index), Is.Null);
                Assert.That(new UnaryExpression().QueryExpression(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_an_expression_with_an_operator_is_written_out()
        {
            var product = new BinaryExpression
            {
                Id = "product",
                Name = "product",
                Operator = BinaryOperator.MUL,
                OwnedLeftOperand = new LiteralNumericValue { Id = "two", Name = "two", Value = "2" },
                OwnedRightOperand = new LiteralNumericValue { Id = "three" },
            };

            var sum = new BinaryExpression
            {
                Id = "sum",
                Name = "sum",
                Operator = BinaryOperator.ADD,
                OwnedLeftOperand = new LiteralNumericValue { Id = "one", Value = "1" },
                OwnedRightOperand = product,
            };

            var negation = new UnaryExpression
            {
                Id = "negation",
                Operator = UnaryOperator.NOT,
                OwnedOperand = new LiteralBooleanValue { Id = "flag", Name = "flag", Value = true },
            };

            // The operand of a unary expression is shown by its name when it has one.
            var named = new UnaryExpression
            {
                Id = "named",
                Operator = UnaryOperator.POS,
                OwnedOperand = new BinaryExpression { Id = "inner", Name = "inner", Operator = BinaryOperator.SUB },
            };

            // An operand of a binary expression is written out; without an operator of its own, the text for a
            // missing value stands in its place.
            var mixed = new BinaryExpression
            {
                Id = "mixed",
                Operator = BinaryOperator.MAX,
                OwnedLeftOperand = new UnaryExpression { Id = "left", Name = "left", OwnedOperand = new LiteralBooleanValue { Id = "off" } },
                OwnedRightOperand = new UnaryExpression { Id = "right", UnparsedExpression = "typed" },
            };

            var index = ModelIndex.Create(new IAurigaElement[] { sum, negation, named, mixed });

            Assert.Multiple(() =>
            {
                Assert.That(sum.QueryExpression(index), Is.EqualTo("ADD(1, MUL(2, ))"));
                Assert.That(product.QueryExpression(index), Is.EqualTo("MUL(2, )"));
                Assert.That(negation.QueryExpression(index), Is.EqualTo("NOT(flag = TRUE)"));
                Assert.That(named.QueryExpression(index), Is.EqualTo("POS(inner)"));
                Assert.That(mixed.QueryExpression(index), Is.EqualTo("MAX(<undefined>( = FALSE), typed)"));
                Assert.That(new BinaryExpression { Operator = BinaryOperator.EQU }.QueryExpression(index), Is.EqualTo("EQU(<undefined>, <undefined>)"));
                Assert.That(new UnaryExpression { Operator = UnaryOperator.VAL }.QueryExpression(index), Is.EqualTo("VAL(<undefined>)"));
                Assert.That(new UnaryExpression { Operator = UnaryOperator.SUC, OwnedOperand = new UnaryExpression { Operator = UnaryOperator.PRE } }.QueryExpression(index), Is.EqualTo("SUC(PRE(<undefined>))"));
            });
        }

        [Test]
        public void Verify_that_the_operands_of_an_expression_are_shown_by_their_kind()
        {
            var type = new Class { Id = "type", Name = "Engine" };
            var property = new Property { Id = "property", Name = "power" };
            var loose = new Property { Id = "loose", Name = "loose" };
            type.OwnedFeatures.Add(property);

            var colour = new Enumeration { Id = "colour", Name = "Colour" };
            var red = new EnumerationLiteral { Id = "red", Name = "RED" };
            colour.OwnedLiterals.Add(red);

            var index = ModelIndex.Create(new IAurigaElement[] { type, colour });

            Assert.Multiple(() =>
            {
                Assert.That(Show(new EnumerationLiteral { Name = "GREEN" }, index), Is.EqualTo("GREEN"));
                Assert.That(Show(new EnumerationLiteral(), index), Is.EqualTo("null"));
                Assert.That(Show(new EnumerationReference { Name = "e", ReferencedValue = red }, index), Is.EqualTo("e -> Colour.RED"));
                Assert.That(Show(new EnumerationReference { Name = "e", ReferencedValue = new EnumerationLiteral() }, index), Is.EqualTo("e -> null.null"));
                Assert.That(Show(new EnumerationReference { Name = "e", ReferencedProperty = property }, index), Is.EqualTo("e -> Engine::power"));
                Assert.That(Show(new EnumerationReference(), index), Is.EqualTo(" -> <undefined>"));

                Assert.That(Show(new LiteralBooleanValue { Name = "b", Value = false }, index), Is.EqualTo("b = FALSE"));
                Assert.That(Show(new BooleanReference { Name = "b", ReferencedValue = new LiteralBooleanValue { Name = "on", Value = true } }, index), Is.EqualTo("b -> on = TRUE"));
                Assert.That(Show(new BooleanReference { Name = "b", ReferencedProperty = loose }, index), Is.EqualTo("b -> loose"));
                Assert.That(Show(new BooleanReference { Name = "b" }, index), Is.EqualTo("b -> <undefined>"));

                Assert.That(Show(new ComplexValue { Name = "c" }, index), Is.EqualTo("c"));
                Assert.That(Show(new ComplexValue(), index), Is.EqualTo("null"));
                Assert.That(Show(new ComplexValueReference { Name = "c", ReferencedValue = new ComplexValue { Name = "value" } }, index), Is.EqualTo("c -> value"));
                Assert.That(Show(new ComplexValueReference { Name = "c", ReferencedValue = new ComplexValue { Name = "value" }, ReferencedProperty = property }, index), Is.EqualTo("c -> Engine::power"));
                Assert.That(Show(new ComplexValueReference { Name = "c" }, index), Is.EqualTo("c -> <undefined>"));

                Assert.That(Show(new LiteralNumericValue { Name = "n", Value = "42" }, index), Is.EqualTo("42"));
                Assert.That(Show(new NumericReference { Name = "n", ReferencedValue = new LiteralNumericValue { Name = "pi", Value = "3.14" } }, index), Is.EqualTo("n -> pi"));
                Assert.That(Show(new NumericReference { Name = "n", ReferencedValue = new LiteralNumericValue { Value = "3.14" } }, index), Is.EqualTo("n -> null"));
                Assert.That(Show(new NumericReference { Name = "n", ReferencedProperty = property }, index), Is.EqualTo("n -> Engine::power"));
                Assert.That(Show(new NumericReference { Name = "n" }, index), Is.EqualTo("n -> <undefined>"));

                Assert.That(Show(new LiteralStringValue { Name = "s", Value = "text" }, index), Is.EqualTo("s"));
                Assert.That(Show(new LiteralStringValue { Value = "text" }, index), Is.EqualTo("\"text\""));
                Assert.That(Show(new LiteralStringValue(), index), Is.EqualTo("<undefined>"));
                Assert.That(Show(new StringReference { Name = "s", ReferencedValue = new LiteralStringValue { Value = "text" } }, index), Is.EqualTo("s -> \"text\""));
                Assert.That(Show(new StringReference { Name = "s", ReferencedProperty = new Property() }, index), Is.EqualTo("s -> <undefined>"));
                Assert.That(Show(new StringReference { Name = "s" }, index), Is.EqualTo("s -> <undefined>"));

                Assert.That(Show(new CollectionValue { Name = "items" }, index), Is.EqualTo("items"));
                Assert.That(Show(new CollectionValue(), index), Is.EqualTo(string.Empty));
                Assert.That(Show(new CollectionValueReference { Name = "items" }, index), Is.EqualTo("<undefined>"));
            });
        }

        [Test]
        public void Verify_that_a_property_of_a_classifier_without_a_name_is_not_shown()
        {
            var type = new Class { Id = "type" };
            var property = new Property { Id = "property", Name = "power" };
            type.OwnedFeatures.Add(property);

            var index = ModelIndex.Create(type);

            Assert.That(Show(new NumericReference { Name = "n", ReferencedProperty = property }, index), Is.EqualTo("n -> <undefined>"));
        }

        [Test]
        public void Verify_that_values_that_refer_to_each_other_in_a_circle_end()
        {
            var first = new BooleanReference { Id = "first", Name = "first" };
            var second = new BooleanReference { Id = "second", Name = "second", ReferencedValue = first };
            first.ReferencedValue = second;

            var index = ModelIndex.Create(new IAurigaElement[] { first, second });

            var text = Show(first, index);

            Assert.Multiple(() =>
            {
                Assert.That(text, Does.StartWith("first -> second -> first -> "));
                Assert.That(text, Does.EndWith(" -> <undefined>"));
            });
        }

        /// <summary>
        /// Gives the text of a value as an operand: the text of the expression <c>VAL(value)</c> without the
        /// operator and the brackets.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the text of the value</returns>
        private static string Show(IDataValue value, IModelIndex index)
        {
            var expression = new UnaryExpression { Operator = UnaryOperator.VAL, OwnedOperand = value };
            var text = expression.QueryExpression(index);

            Assert.That(text, Does.StartWith("VAL(").And.EndWith(")"));

            return text!.Substring(4, text.Length - 5);
        }
    }
}
