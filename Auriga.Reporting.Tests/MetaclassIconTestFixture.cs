// ------------------------------------------------------------------------------------------------
// <copyright file="MetaclassIconTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;
    using Auriga.Xmi;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    /// <summary>
    /// Tests which icon stands in front of a name: that of the metaclass, or for some metaclasses one
    /// that depends on the element.
    /// </summary>
    [TestFixture]
    public class MetaclassIconTestFixture : ReportingTestFixtureBase
    {
        private readonly CapellaIconRegistry registry = new(NullLoggerFactory.Instance);

        [TestCaseSource(nameof(Elements))]
        public void Verify_the_icon_of_an_element(object element, string expected)
        {
            var path = MetaclassIcon.PathOf(element);

            Assert.Multiple(() =>
            {
                Assert.That(path, Is.EqualTo($"{expected}.gif"));
                Assert.That(this.registry.Resolve(path), Does.StartWith("data:image/gif;base64,"), "the icon is included");
            });
        }

        [Test]
        public void Verify_that_the_functions_of_an_actor_have_an_icon_of_their_own()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);
            var diagram = this.DiagramBuilder.BuildAll(result.Elements.Values).Single(candidate => candidate.Name == "[LAB] [BUILD] All Components, Functions, CEs, FEs");
            var boxes = diagram.Boxes.SelectMany(WithContents).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(IconOf(boxes, "Send Audio Announcements"), Is.EqualTo("ActorLogicalFunction.gif"));
                Assert.That(IconOf(boxes, "Store Digital Media"), Is.EqualTo("LogicalFunction.gif"));
                Assert.That(IconOf(boxes, "Aircraft"), Does.StartWith("LogicalActor"));
                Assert.That(IconOf(boxes, "Media Server"), Is.EqualTo("LogicalComponent.gif"));
            });
        }

        private static IEnumerable<TestCaseData> Elements()
        {
            yield return Case(new Class(), "Class");
            yield return Case(new Part { AbstractType = new LogicalComponent { Actor = true } }, "LogicalActor");
            yield return Case(new Part(), "Part");
            yield return Case(new ExchangeItemAllocation { AllocatedItem = new ExchangeItem { ExchangeMechanism = ExchangeMechanism.OPERATION } }, "ExchangeItemOperation");
            yield return Case(new StateFragment { RelatedAbstractState = new Mode() }, "Mode");
            yield return Case(new StateFragment { RelatedAbstractFunction = new OperationalActivity() }, "OperationalActivity");
            yield return Case(new Entity(), "Entity");
            yield return Case(new Entity { Actor = true }, "OperationalActor");
            yield return Case(new Entity { Actor = true, Human = true }, "Actor");
            yield return Case(new SystemComponent(), "SystemComponent");
            yield return Case(new SystemComponent { Actor = true }, "SystemActor");
            yield return Case(new SystemComponent { Actor = true, Human = true }, "SystemActorHuman");
            yield return Case(new LogicalComponent(), "LogicalComponent");
            yield return Case(new LogicalComponent { Human = true }, "LogicalComponentHuman");
            yield return Case(new LogicalComponent { Actor = true, Human = true }, "LogicalActorHuman");
            yield return Case(new PhysicalComponent(), "PhysicalComponent");
            yield return Case(new PhysicalComponent { Human = true }, "PhysicalComponentHumanUnset");
            yield return Case(new PhysicalComponent { Nature = PhysicalComponentNature.NODE }, "PhysicalComponentNode");
            yield return Case(new PhysicalComponent { Nature = PhysicalComponentNature.NODE, Human = true }, "PhysicalComponentHumanNode");
            yield return Case(new PhysicalComponent { Nature = PhysicalComponentNature.BEHAVIOR }, "PhysicalComponentBehavior");
            yield return Case(new PhysicalComponent { Nature = PhysicalComponentNature.BEHAVIOR, Human = true }, "PhysicalComponentHumanBehavior");
            yield return Case(new PhysicalComponent { Actor = true }, "PhysicalActorNode");
            yield return Case(new PhysicalComponent { Actor = true, Nature = PhysicalComponentNature.BEHAVIOR }, "PhysicalActorBehavior");
            yield return Case(new PhysicalComponent { Actor = true, Human = true }, "PhysicalActorHuman");
            yield return Case(new SystemFunction(), "SystemFunction");
            yield return Case(new LogicalFunction { Kind = FunctionKind.DUPLICATE }, "FunctionKind_Duplicate");
            yield return Case(new LogicalFunction { Kind = FunctionKind.GATHER }, "FunctionKind_Gather");
            yield return Case(new LogicalFunction { Kind = FunctionKind.ROUTE }, "FunctionKind_Route");
            yield return Case(new LogicalFunction { Kind = FunctionKind.SELECT }, "FunctionKind_Select");
            yield return Case(new LogicalFunction { Kind = FunctionKind.SPLIT }, "FunctionKind_Split");
            yield return Case(new FunctionalExchange(), "FunctionalExchange");
            yield return Case(new FunctionalChainInvolvementFunction(), "FunctionalChainInvolvementFunction");
            yield return Case(new FunctionalChainInvolvementFunction { Container = new OperationalProcess() }, "FunctionalChainInvolvementFunction_OA");
            yield return Case(new FunctionalChainInvolvementLink(), "FunctionalChainInvolvementLink_ToExchange");
            yield return Case(new FunctionalChainInvolvementLink { Involved = new SystemFunction() }, "FunctionalChainInvolvementLink_ToFunction");
            yield return Case(new FunctionalChainInvolvementLink { Container = new OperationalProcess() }, "FunctionalChainInvolvementLinkOA_ToExchange");
            yield return Case(new ControlNode { Kind = ControlNodeKind.AND }, "ControlNode_And");
            yield return Case(new ControlNode { Kind = ControlNodeKind.OR }, "ControlNode_Or");
            yield return Case(new ControlNode { Kind = ControlNodeKind.ITERATE }, "ControlNode_Iterate");
            yield return Case(new ExchangeItem(), "ExchangeItem");
            yield return Case(new ExchangeItem { ExchangeMechanism = ExchangeMechanism.EVENT }, "ExchangeItemEvent");
            yield return Case(new ExchangeItem { ExchangeMechanism = ExchangeMechanism.FLOW }, "ExchangeItemFlow");
            yield return Case(new ExchangeItem { ExchangeMechanism = ExchangeMechanism.SHARED_DATA }, "ExchangeItemData");
            yield return Case(new SequenceMessage(), "SequenceMessage");
            yield return Case(new SequenceMessage { Kind = MessageKind.REPLY }, "SequenceMessageReply");
            yield return Case(new SequenceMessage { Kind = MessageKind.CREATE }, "SequenceMessageCreate");
            yield return Case(new SequenceMessage { Kind = MessageKind.DELETE }, "SequenceMessageDelete");
            yield return Case(new SequenceMessage { Kind = MessageKind.ASYNCHRONOUS_CALL, SendingEnd = new MessageEnd() }, "LostMessage");
            yield return Case(new SequenceMessage { Kind = MessageKind.ASYNCHRONOUS_CALL, ReceivingEnd = new MessageEnd() }, "FoundMessage");
            yield return Case(new SequenceMessage { Kind = MessageKind.TIMER, ReceivingEnd = new MessageEnd { Event = new ArmTimerEvent() } }, "SequenceMessageArmTimer");
            yield return Case(new SequenceMessage { Kind = MessageKind.TIMER, ReceivingEnd = new MessageEnd { Event = new CancelTimerEvent() } }, "SequenceMessageCancelTimer");
        }

        private static TestCaseData Case(object element, string icon)
        {
            return new TestCaseData(element, icon).SetName($"the icon {icon} for a {element.GetType().Name}");
        }

        private static string? IconOf(IEnumerable<Box> boxes, string name)
        {
            return boxes.First(box => box.Label?.Text == name).Label!.IconPath;
        }

        private static IEnumerable<Box> WithContents(Box box)
        {
            return box.Children.SelectMany(WithContents).Prepend(box);
        }
    }
}
