using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NUnit.Framework;
using Woerkflow.Data;

namespace Woerkflow.Tests.Data.Tests.Editor
{
    public class DataOperationsTests
    {
        // ---------------------------
        // Map
        // ---------------------------

        [Test]
        public void Map_CreatesImmutableDictionaryWithFields()
        {
            const string leaf1Key = "leaf1";
            const string leaf1Value = "string";
            const string leaf2Key = "leaf2";
            const int leaf2Value = 2;

            var data = DataOperations.Map(
                (
                    Key: leaf1Key,
                    Value: leaf1Value
                ),
                (
                    Key: leaf2Key,
                    Value: leaf2Value
                )
            );

            Assert.That(
                actual: data,
                expression: Is.InstanceOf<ImmutableDictionary<string, object>>()
            );

            Assert.That(
                actual: data[leaf1Key],
                expression: Is.EqualTo(leaf1Value)
            );

            Assert.That(
                actual: data[leaf2Key],
                expression: Is.EqualTo(leaf2Value)
            );
        }

        [Test]
        public void Map_WithMaximumFieldCount_CreatesMap()
        {
            var fields = new (string Key, object Value)[
                DataOperations.MaxFieldsPerMapCreation
            ];

            for (var i = 0; i < fields.Length; i++)
            {
                fields[i] = ($"field-{i}", i);
            }

            var data = DataOperations.Map(fields);

            Assert.That(
                actual: data.Count,
                expression: Is.EqualTo(
                    DataOperations.MaxFieldsPerMapCreation
                )
            );
        }

        [Test]
        public void Map_WithNoFields_ReturnsEmptyMap()
        {
            Assert.That(
                actual: DataOperations.Map(),
                expression: Is.EqualTo(ImmutableDictionary<string, object>.Empty)
            );
        }

        [Test]
        public void Map_WithDuplicateKey_UsesLastValue()
        {
            const string leafKey = "leaf";
            const int leafSecondValue = 5;

            var data = DataOperations.Map(
                (
                    Key: leafKey,
                    Value: 10
                ),
                (
                    Key: leafKey,
                    Value: leafSecondValue
                )
            );

            Assert.That(
                actual: data[leafKey],
                expression: Is.EqualTo(leafSecondValue)
            );
        }

        [Test]
        public void Map_WithNullFields_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Map(
                    fields: null
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void Map_WithInvalidKey_Throws(
            string key
        ) {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Map(
                    (
                        Key: key,
                        Value: "value"
                    )
                )
            );
        }

        [Test]
        public void Map_WithNullValue_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Map(
                    (
                        Key: "leaf",
                        Value: null
                    )
                )
            );
        }

        [Test]
        public void Map_ExceedingMaximumFieldCount_Throws()
        {
            var fields = new (string Key, object Value)[
                DataOperations.MaxFieldsPerMapCreation + 1
            ];

            for (var i = 0; i < fields.Length; i++)
            {
                fields[i] = ($"field-{i}", i);
            }

            Assert.Throws<ArgumentOutOfRangeException>(
                () => DataOperations.Map(fields)
            );
        }

        // ---------------------------
        // Get
        // ---------------------------

        [Test]
        public void Get_ReturnsValue()
        {
            const int value = 10;
            const string leafKey = "leaf";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: value
                );

            Assert.That(
                actual: DataOperations.Get<int>(
                    data: data,
                    key: leafKey
                ),
                expression: Is.EqualTo(value)
            );
        }

        [Test]
        public void Get_NestedPath_ReturnsValue()
        {
            const int value = 10;
            const string branchKey = "leaf";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: value
                );

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.That(
                actual: DataOperations.Get<int>(
                    data: data,
                    branchKey,
                    leafKey
                ),
                expression: Is.EqualTo(value)
            );
        }

        [Test]
        public void Get_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Get<int>(
                    data: null,
                    key: "leaf"
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void Get_WithInvalidKey_Throws(
            string key
        ) {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Get<int>(
                    data: ImmutableDictionary<string,object>.Empty,
                    key: key
                )
            );
        }

        [Test]
        public void Get_WithMissingKey_Throws()
        {
            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Get<int>(
                    data: ImmutableDictionary<string,object>.Empty,
                    key: "leaf"
                )
            );
        }

        [Test]
        public void Get_WithWrongType_Throws()
        {
            const string leafKey = "leaf";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            Assert.Throws<InvalidCastException>(
                () => DataOperations.Get<string>(
                    data: data,
                    key: leafKey
                )
            );
        }

        [Test]
        public void GetPath_WithMaximumPathDepth_ReturnsValue()
        {
            var initial = CreateMaximumDepthMap();

            var value = DataOperations.Get<double>(
                data: initial.Data,
                path: initial.Path
            );

            Assert.That(
                actual: value,
                expression: Is.EqualTo(42d)
            );
        }

        [Test]
        public void GetPath_RejectsMutableNestedMap()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = new Dictionary<string, object>
            {
                [leafKey] = 10
            };

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Get<int>(
                    data: data,
                    branchKey,
                    leafKey
                )
            );
        }

        [Test]
        public void GetPath_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Get<int>(
                    data: null,
                    "branch",
                    "leaf"
                )
            );
        }

        [Test]
        public void GetPath_WithNullPath_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Get<int>(
                    data: ImmutableDictionary<string,object>.Empty,
                    path: null
                )
            );
        }

        [Test]
        public void GetPath_WithEmptyPath_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Get<int>(
                    data: ImmutableDictionary<string,object>.Empty,
                    path: Array.Empty<string>()
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void GetPath_WithInvalidKeyInPath_Throws(
            string key
        ) {
            const string branchKey = "branch";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: ImmutableDictionary<string,object>.Empty
                );

            Assert.Throws<ArgumentException>(
                () => DataOperations.Get<int>(
                    data: data,
                    branchKey,
                    key
                )
            );
        }

        [Test]
        public void GetPath_WhenPathCannotBeTraversed_Throws()
        {
            const string leafKey = "leaf";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Get<int>(
                    data: data,
                    leafKey,
                    "leaf"
                )
            );
        }

        [Test]
        public void GetPath_WithMissingKeyInPath_Throws()
        {
            const string branchKey = "branch";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: "leaf1",
                    value: 10
                );

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Get<int>(
                    data: data,
                    branchKey,
                    "leaf2"
                )
            );
        }

        [Test]
        public void GetPath_WithWrongTypeAtPath_Throws()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<InvalidCastException>(
                () => DataOperations.Get<string>(
                    data: data,
                    branchKey,
                    leafKey
                )
            );
        }

        [Test]
        public void GetPath_WithNullIntermediateValue_Throws()
        {
            var data = ImmutableDictionary<string, object>.Empty
                .Add(
                    key: "branch",
                    value: null
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Get<int>(
                    data: data,
                    "branch",
                    "leaf"
                )
            );
        }

        [TestCase(0)]
        [TestCase(42)]
        public void TryGet_WithExistingKey_ReturnsValue(
            int expected
        ) {
            var data = DataOperations.Map(("leaf", expected));

            var found = DataOperations.TryGet<int>(
                data: data,
                key: "leaf",
                value: out var value
            );

            Assert.That(found, Is.True);
            Assert.That(value, Is.EqualTo(expected));
        }

        [Test]
        public void TryGet_WithReferenceType_ReturnsSameInstance()
        {
            var branch = DataOperations.Map(("leaf", 42));
            var data = DataOperations.Map(("branch", branch));

            var found = DataOperations.TryGet<ImmutableDictionary<string, object>>(
                data: data,
                key: "branch",
                value: out var value
            );

            Assert.That(
                actual: found,
                expression: Is.True
            );

            Assert.That(
                actual: value,
                expression: Is.SameAs(branch)
            );
        }

        [Test]
        public void TryGet_WithMissingKey_ReturnsFalse()
        {
            var data = DataOperations.Map();

            var found = DataOperations.TryGet<int>(
                data: data,
                key: "leaf",
                value: out var value
            );

            Assert.That(found, Is.False);
            Assert.That(value, Is.EqualTo(default(int)));
        }

        [Test]
        public void TryGet_WithWrongType_Throws()
        {
            var data = DataOperations.Map(("leaf", "value"));

            Assert.Throws<InvalidCastException>(
                () => DataOperations.TryGet<int>(
                    data: data,
                    key: "leaf",
                    value: out _
                )
            );
        }

        [Test]
        public void TryGet_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.TryGet<int>(
                    data: null,
                    key: "leaf",
                    value: out _
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void TryGet_WithInvalidKey_Throws(
            string key
        ) {
            Assert.Throws<ArgumentException>(
                () => DataOperations.TryGet<int>(
                    data: ImmutableDictionary<string, object>.Empty,
                    key: key,
                    value: out _
                )
            );
        }

        [Test]
        public void TryGet_WithNullValue_Throws()
        {
            var data = ImmutableDictionary<string, object>.Empty
                .Add(
                    key: "leaf",
                    value: null
                );

            Assert.Throws<InvalidCastException>(
                () => DataOperations.TryGet<string>(
                    data: data,
                    key: "leaf",
                    value: out _
                )
            );
        }

        // ---------------------------
        // Set
        // ---------------------------

        [Test]
        public void Set_ReplacesValue_DoesNotModifyOriginal()
        {
            const int currentValue = 10;
            const int nextValue = 5;
            const string leafKey = "leaf";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: currentValue
                );

            var next = DataOperations.Set(
                data: original,
                key: leafKey,
                value: nextValue
            );

            Assert.That(
                actual: original[leafKey],
                expression: Is.EqualTo(currentValue)
            );

            Assert.That(
                actual: next[leafKey],
                expression: Is.EqualTo(nextValue)
            );
        }

        [Test]
        public void Set_CanAddNewKey()
        {
            const int originalValue = 10;
            const int newValue = 15;
            const string leaf1Key = "leaf1";
            const string leaf2Key = "leaf2";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf1Key,
                    value: originalValue
                );

            var next = DataOperations.Set(
                data: original,
                key: leaf2Key,
                value: newValue
            );

            Assert.That(
                actual: next[leaf1Key],
                expression: Is.EqualTo(originalValue)
            );

            Assert.That(
                actual: next[leaf2Key],
                expression: Is.EqualTo(newValue)
            );
        }

        [Test]
        public void Set_ReturnsDifferentImmutableDictionaryInstance()
        {
            const string leafKey = "leaf";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var next = DataOperations.Set(
                data: original,
                key: leafKey,
                value: 5
            );

            Assert.That(
                actual: next,
                expression: Is.InstanceOf<ImmutableDictionary<string, object>>()
            );

            Assert.That(
                actual: next,
                expression: Is.Not.SameAs(original)
            );
        }

        [Test]
        public void Set_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Set(
                    data: null,
                    key: "leaf",
                    value: 10
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void Set_WithInvalidKey_Throws(
            string key
        ) {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Set(
                    data: ImmutableDictionary<string,object>.Empty,
                    key: key,
                    value: 10
                )
            );
        }

        [Test]
        public void Set_WithNullValue_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Set(
                    data: ImmutableDictionary<string,object>.Empty,
                    key: "leaf",
                    value: null
                )
            );
        }

        [Test]
        public void SetPath_WithMaximumPathDepth_UpdatesValue()
        {
            var initial = CreateMaximumDepthMap();

            var next = DataOperations.Set(
                data: initial.Data,
                value: 84d,
                path: initial.Path
            );

            Assert.That(
                actual: DataOperations.Get<double>(
                    data: next,
                    path: initial.Path
                ),
                expression: Is.EqualTo(84d)
            );

            Assert.That(
                actual: DataOperations.Get<double>(
                    data: initial.Data,
                    path: initial.Path
                ),
                expression: Is.EqualTo(42d)
            );
        }

        [Test]
        public void SetPath_NestedPath_ReplacesValue()
        {
            const int originalValue = 10;
            const int nextValue = 15;
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: originalValue
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Set(
                data: original,
                value: nextValue,
                branchKey,
                leafKey
            );

            var originalBranch = (ImmutableDictionary<string, object>)original[branchKey];
            var nextBranch = (ImmutableDictionary<string, object>)next[branchKey];

            Assert.That(
                actual: originalBranch[leafKey],
                expression: Is.EqualTo(originalValue)
            );

            Assert.That(
                actual: nextBranch[leafKey],
                expression: Is.EqualTo(nextValue)
            );
        }

        [Test]
        public void SetPath_NestedPath_CopiesChangedBranch()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Set(
                data: original,
                value: 5,
                branchKey,
                leafKey
            );

            Assert.That(
                actual: next[branchKey],
                expression: Is.Not.SameAs(original[branchKey])
            );
        }

        [Test]
        public void SetPath_NestedPath_SharesUnchangedBranch()
        {
            const string branch1Key = "branch1";
            const string branch2Key = "branch2";
            const string leaf1Key = "leaf1";
            const string leaf2Key = "leaf2";

            var branch1 = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf1Key,
                    value: 10
                );

            var branch2 = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf2Key,
                    value: 5
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branch1Key,
                    value: branch1
                )
                .Add(
                    key: branch2Key,
                    value: branch2
                );

            var next = DataOperations.Set(
                data: original,
                value: 5,
                branch1Key,
                leaf1Key
            );

            Assert.That(
                actual: next[branch2Key],
                expression: Is.SameAs(original[branch2Key])
            );
        }

        [Test]
        public void SetPath_NestedPath_CanAddLeafKey()
        {
            const string branchKey = "branch";
            const string leaf1Key = "leaf1";
            const string leaf2Key = "leaf2";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf1Key,
                    value: 10
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Set(
                data: original,
                value: 15,
                branchKey,
                leaf2Key
            );

            var nextBranch = (ImmutableDictionary<string, object>)next[branchKey];

            Assert.That(
                actual: nextBranch[leaf2Key],
                expression: Is.EqualTo(15)
            );
        }

        [Test]
        public void SetPath_RejectsMutableNestedMap()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = new Dictionary<string, object>
            {
                [leafKey] = 10
            };

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Set(
                    data: original,
                    value: 5,
                    branchKey,
                    leafKey
                )
            );
        }

        [Test]
        public void SetPath_SingleKey_ReturnsImmutableDictionary()
        {
            const string leafKey = "leaf";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var next = DataOperations.Set(
                data: original,
                value: 5,
                path: new[] { leafKey }
            );

            Assert.That(
                actual: next,
                expression: Is.InstanceOf<ImmutableDictionary<string, object>>()
            );

            Assert.That(
                actual: next[leafKey],
                expression: Is.EqualTo(5)
            );
        }

        [Test]
        public void SetPath_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Set(
                    data: null,
                    value: 15,
                    "branch",
                    "leaf"
                )
            );
        }

        [Test]
        public void SetPath_WithNullValue_Throws()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Set(
                    data: data,
                    value: null,
                    branchKey,
                    leafKey
                )
            );
        }

        [Test]
        public void SetPath_WithNullPath_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Set(
                    data: ImmutableDictionary<string,object>.Empty,
                    value: 10,
                    path: null
                )
            );
        }

        [Test]
        public void SetPath_WithEmptyPath_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Set(
                    data: ImmutableDictionary<string,object>.Empty,
                    value: 10,
                    path: Array.Empty<string>()
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void SetPath_WithInvalidKeyInPath_Throws(
            string key
        ) {
            const string branchKey = "branch";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: ImmutableDictionary<string,object>.Empty
                );

            Assert.Throws<ArgumentException>(
                () => DataOperations.Set(
                    data: data,
                    value: 10,
                    branchKey,
                    key
                )
            );
        }

        [Test]
        public void Set_WithMissingIntermediateKey_Throws()
        {
            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Set(
                    data: ImmutableDictionary<string,object>.Empty,
                    value: 10,
                    "branch",
                    "leaf"
                )
            );
        }

        [Test]
        public void Set_WhenIntermediateValueIsNotMap_Throws()
        {
            const string leafKey = "leaf";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Set(
                    data: data,
                    value: 5,
                    leafKey,
                    "leaf"
                )
            );
        }

        // ---------------------------
        // Remove
        // ---------------------------

        [Test]
        public void Remove_RemovesKey()
        {
            const string leaf2Key = "leaf2";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: "leaf1",
                    value: 10
                )
                .Add(
                    key: leaf2Key,
                    value: 5
                );

            var next = DataOperations.Remove(
                data: original,
                key: leaf2Key
            );

            Assert.That(
                actual: next.ContainsKey(leaf2Key),
                expression: Is.False
            );
        }

        [Test]
        public void Remove_DoesNotModifyOriginal()
        {
            const string leafKey = "leaf";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 5
                );

            var next = DataOperations.Remove(
                data: original,
                key: leafKey
            );

            Assert.That(
                actual: original.ContainsKey(leafKey),
                expression: Is.True
            );

            Assert.That(
                actual: next.ContainsKey(leafKey),
                expression: Is.False
            );
        }

        [Test]
        public void Remove_ReturnsDifferentImmutableDictionaryInstance()
        {
            const string leafKey = "leaf";

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var next = DataOperations.Remove(
                data: original,
                key: leafKey
            );

            Assert.That(
                actual: next,
                expression: Is.InstanceOf<ImmutableDictionary<string, object>>()
            );

            Assert.That(
                actual: next,
                expression: Is.EqualTo(ImmutableDictionary<string, object>.Empty)
            );

            Assert.That(
                actual: next,
                expression: Is.Not.SameAs(original)
            );
        }

        [Test]
        public void Remove_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Remove(
                    data: null,
                    key: "leaf"
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void Remove_WithInvalidKey_Throws(
            string key
        ) {
            var data = ImmutableDictionary<string,object>.Empty;

            Assert.Throws<ArgumentException>(
                () => DataOperations.Remove(
                    data: data,
                    key: key
                )
            );
        }

        [Test]
        public void Remove_WithMissingKey_Throws()
        {
            var data = ImmutableDictionary<string,object>.Empty;

            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Remove(
                    data: data,
                    key: "leaf"
                )
            );
        }

        [Test]
        public void RemovePath_SingleKey_RemovesValue()
        {
            var original = DataOperations.Map(
                ("leaf1", 10),
                ("leaf2", 20)
            );

            var next = DataOperations.Remove(
                data: original,
                path: new[] { "leaf1" }
            );

            Assert.That(
                actual: next.ContainsKey("leaf1"),
                expression: Is.False
            );

            Assert.That(
                actual: next["leaf2"],
                expression: Is.EqualTo(20)
            );

            Assert.That(
                actual: original["leaf1"],
                expression: Is.EqualTo(10)
            );
        }

        [Test]
        public void RemovePath_WithMaximumPathDepth_RemovesValue()
        {
            var initial = CreateMaximumDepthMap();

            var next = DataOperations.Remove(
                data: initial.Data,
                path: initial.Path
            );

            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Get<double>(
                    data: next,
                    path: initial.Path
                )
            );

            Assert.That(
                actual: DataOperations.Get<double>(
                    data: initial.Data,
                    path: initial.Path
                ),
                expression: Is.EqualTo(42d)
            );
        }

        [Test]
        public void RemovePath_NestedPath_RemovesKey()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Remove(
                data: original,
                branchKey,
                leafKey
            );

            var nextBranch = (ImmutableDictionary<string, object>)next[branchKey];

            Assert.That(
                actual: nextBranch.ContainsKey(leafKey),
                expression: Is.False
            );
        }

        [Test]
        public void RemovePath_NestedPath_DoesNotModifyOriginal()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Remove(
                data: original,
                branchKey,
                leafKey
            );

            var originalBranch = (ImmutableDictionary<string, object>)original[branchKey];
            var nextBranch = (ImmutableDictionary<string, object>)next[branchKey];

            Assert.That(
                actual: originalBranch.ContainsKey(leafKey),
                expression: Is.True
            );

            Assert.That(
                actual: nextBranch.ContainsKey(leafKey),
                expression: Is.False
            );
        }

        [Test]
        public void RemovePath_NestedPath_CopiesChangedBranch()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 10
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            var next = DataOperations.Remove(
                data: original,
                branchKey,
                leafKey
            );

            var originalBranch = original[branchKey];
            var nextBranch = next[branchKey];

            Assert.That(
                actual: nextBranch,
                expression: Is.Not.SameAs(originalBranch)
            );
        }

        [Test]
        public void RemovePath_NestedPath_SharesUnchangedBranch()
        {
            const string branch1Key = "branch1";
            const string branch2Key = "branch2";
            const string leaf1Key = "leaf1";
            const string leaf2Key = "leaf2";

            var branch1 = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf1Key,
                    value: 10
                );

            var branch2 = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leaf2Key,
                    value: 5
                );

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branch1Key,
                    value: branch1
                )
                .Add(
                    key: branch2Key,
                    value: branch2
                );

            var next = DataOperations.Remove(
                data: original,
                branch1Key,
                leaf1Key
            );

            var originalBranch2 = original[branch2Key];
            var nextBranch2 = next[branch2Key];

            Assert.That(
                actual: nextBranch2,
                expression: Is.SameAs(originalBranch2)
            );
        }

        [Test]
        public void RemovePath_RejectsMutableNestedMap()
        {
            const string branchKey = "branch";
            const string leafKey = "leaf";

            var branch = new Dictionary<string, object>
            {
                [leafKey] = 1
            };

            var original = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Remove(
                    data: original,
                    branchKey,
                    leafKey
                )
            );
        }

        [Test]
        public void RemovePath_WithNullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Remove(
                    data: null,
                    "branch",
                    "leaf"
                )
            );
        }

        [Test]
        public void RemovePath_WithNullPath_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => DataOperations.Remove(
                    data: ImmutableDictionary<string,object>.Empty,
                    path: null
                )
            );
        }

        [Test]
        public void RemovePath_WithEmptyPath_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => DataOperations.Remove(
                    data: ImmutableDictionary<string,object>.Empty,
                    path: Array.Empty<string>()
                )
            );
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(null)]
        public void RemovePath_WithInvalidKeyInPath_Throws(
            string key
        ) {
            const string branchKey = "branch";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: ImmutableDictionary<string,object>.Empty
                );

            Assert.Throws<ArgumentException>(
                () => DataOperations.Remove(
                    data: data,
                    branchKey,
                    key
                )
            );
        }

        [Test]
        public void RemovePath_WithMissingIntermediateKey_Throws()
        {
            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Remove(
                    data: ImmutableDictionary<string,object>.Empty,
                    "branch",
                    "leaf"
                )
            );
        }

        [Test]
        public void RemovePath_WhenIntermediateValueIsNotMap_Throws()
        {
            const string leafKey = "leaf1";

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: leafKey,
                    value: 2
                );

            Assert.Throws<InvalidOperationException>(
                () => DataOperations.Remove(
                    data: data,
                    leafKey,
                    "leaf2"
                )
            );
        }

        [Test]
        public void RemovePath_WithMissingLeafKey_Throws()
        {
            const string branchKey = "branch";

            var branch = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: "leaf1",
                    value: 10
                );

            var data = ImmutableDictionary
                .Create<string, object>()
                .Add(
                    key: branchKey,
                    value: branch
                );

            Assert.Throws<KeyNotFoundException>(
                () => DataOperations.Remove(
                    data: data,
                    branchKey,
                    "leaf2"
                )
            );
        }

        // ---------------------------
        // Integration
        // ---------------------------

        [Test]
        public void PathOperations_ExceedingMaximumPathDepth_Throw()
        {
            var data = ImmutableDictionary<string, object>.Empty;
            var path = new string[DataOperations.MaxPathDepth + 1];

            for (var i = 0; i < path.Length; i++)
            {
                path[i] = $"level-{i}";
            }

            Assert.Throws<ArgumentOutOfRangeException>(
                () => DataOperations.Get<double>(
                    data: data,
                    path: path
                )
            );

            Assert.Throws<ArgumentOutOfRangeException>(
                () => DataOperations.Set(
                    data: data,
                    value: 42d,
                    path: path
                )
            );

            Assert.Throws<ArgumentOutOfRangeException>(
                () => DataOperations.Remove(
                    data: data,
                    path: path
                )
            );
        }

        // ---------------------------
        // Helper
        // ---------------------------

        private static (
            ImmutableDictionary<string, object> Data,
            string[] Path
        ) CreateMaximumDepthMap()
        {
            var path = new string[DataOperations.MaxPathDepth];

            for (var i = 0; i < path.Length; i++)
            {
                path[i] = $"level-{i}";
            }

            var data = DataOperations.Map(
                (path[path.Length - 1], 42d)
            );

            for (var i = path.Length - 2; i >= 0; i--)
            {
                data = DataOperations.Map(
                    (path[i], data)
                );
            }

            return (Data: data, Path: path);
        }
    }
}
