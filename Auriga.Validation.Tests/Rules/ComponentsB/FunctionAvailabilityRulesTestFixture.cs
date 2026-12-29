// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionAvailabilityRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsB
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Fa;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the check on the modes and states in which a function is available, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class FunctionAvailabilityRulesTestFixture : ComponentsBTestFixture
    {
        /// <summary>
        /// A state in which a functional chain is available.
        /// </summary>
        private State flying = null!;

        /// <summary>
        /// Another state.
        /// </summary>
        private State parked = null!;

        /// <summary>
        /// A function that takes part in a functional chain.
        /// </summary>
        private LogicalFunction function = null!;

        /// <summary>
        /// The functional chain the function takes part in.
        /// </summary>
        private FunctionalChain chain = null!;

        [SetUp]
        public void SetUp()
        {
            this.flying = new State { Id = "flying", Name = "Flying" };
            this.parked = new State { Id = "parked", Name = "Parked" };

            this.function = new LogicalFunction { Id = "Navigate", Name = "Navigate" };
            this.LogicalRoot.OwnedFunctions.Add(this.function);

            this.chain = new FunctionalChain { Id = "chain", Name = "Flight" };
            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "involvement", Involved = this.function });
            this.LogicalRoot.OwnedFunctionalChains.Add(this.chain);
        }

        [Test]
        [Breaks("DWF_DC_35")]
        public void Verify_that_a_function_without_a_state_of_its_chain_breaks_DWF_DC_35()
        {
            this.chain.AvailableInStates.Add(this.flying);

            var results = RuleRunner.Run("DWF_DC_35", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.function }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Navigate' is available in none of the modes and states in which the functional chains it takes part in are available."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.chain }));
            });
        }

        [Test]
        [Breaks("DWF_DC_35")]
        public void Verify_that_a_function_in_another_state_than_its_chain_breaks_DWF_DC_35()
        {
            this.chain.AvailableInStates.Add(this.flying);
            this.function.AvailableInStates.Add(this.parked);

            Assert.That(RuleRunner.Run("DWF_DC_35", this.Project).Select(result => result.Element), Is.EqualTo(new[] { this.function }));
        }

        [Test]
        [Breaks("DWF_DC_35")]
        public void Verify_that_a_chain_with_a_state_of_a_file_that_is_not_loaded_breaks_DWF_DC_35()
        {
            AddReferenceToUnloadedFile(this.chain, nameof(IFunctionalChain.AvailableInStates));
            this.function.AvailableInStates.Add(this.parked);
            AddReferenceToUnloadedFile(this.function, nameof(IAbstractFunction.AvailableInStates));

            var results = RuleRunner.Run("DWF_DC_35", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.function }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.chain }));
            });
        }

        [Test]
        [Meets("DWF_DC_35")]
        public void Verify_that_a_function_in_a_state_of_one_of_its_chains_meets_DWF_DC_35()
        {
            this.chain.AvailableInStates.Add(this.flying);
            this.chain.AvailableInStates.Add(this.parked);
            this.function.AvailableInStates.Add(this.parked);

            Assert.That(RuleRunner.Run("DWF_DC_35", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_35")]
        public void Verify_that_a_function_of_a_chain_without_states_meets_DWF_DC_35()
        {
            this.function.AvailableInStates.Add(this.parked);

            Assert.That(RuleRunner.Run("DWF_DC_35", this.Project), Is.Empty);
        }
    }
}
