// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.

using Microsoft.Extensions.Configuration;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Shared.Projects
{
    public class IntHasherTests
    {
        private static IntHasher CreateHasher() =>
            new(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Hashing:Salt"] = Convert.ToBase64String("analytics-test-salt"u8.ToArray())
                })
                .Build());

        [Fact]
        public void HashInt_IsDeterministicAndFixedLength()
        {
            var hasher = CreateHasher();

            var first = hasher.HashInt(123);
            var second = hasher.HashInt(123);

            Assert.Equal(first, second);
            Assert.Equal(12, first.Length);
            Assert.DoesNotContain("123", first);
        }

        [Fact]
        public void HashInt_DiffersForDifferentIdentifiers()
        {
            var hasher = CreateHasher();

            Assert.NotEqual(hasher.HashInt(123), hasher.HashInt(124));
        }
    }
}
