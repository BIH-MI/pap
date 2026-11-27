// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using PAP.Web.Test.Mapping;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;
using PAPIntegration.Mapping;

namespace PAPWorker.Test.Mapping
{
    /// <summary>The FDPG import mappings of the worker, called the way <c>ProposalImportService</c> calls them.</summary>
    public interface IFdpgMappingUnderTest
    {
        ProposalImportPayload ToPayload(ProposalDetailsDto details, Guid tenantId, IReadOnlyCollection<ImportedFilePayload> files);
        ProjectImportPayload ToProjectPayload(ProposalDetailsDto details);
        DataRequestImportPayload ToDataRequestPayload(ProposalDetailsDto details);
        ImportedFilePayload ToFilePayload(UploadGetDto upload);
    }

    public static class FdpgMappingCatalogue
    {
        private static readonly (FillMode Mode, int Seed)[] Variants = [(FillMode.Full, 1), (FillMode.Full, 2), (FillMode.Full, 3), (FillMode.Sparse, 1)];

        public static IEnumerable<object[]> CaseNames => Cases.Keys.Order(StringComparer.Ordinal).Select(name => new object[] { name });

        public static readonly IReadOnlyDictionary<string, Func<IFdpgMappingUnderTest, string>> Cases = new Dictionary<string, Func<IFdpgMappingUnderTest, string>>
        {
            ["Fdpg.Payload"] = m => Each<ProposalDetailsDto>(d => m.ToPayload(d, new Guid("6f2a9c1e-0000-0000-0000-000000000001"),
                [ObjectFiller.Create<ImportedFilePayload>(FillMode.Full, 1)])),
            ["Fdpg.Project"] = m => Each<ProposalDetailsDto>(m.ToProjectPayload),
            ["Fdpg.DataRequest"] = m => Each<ProposalDetailsDto>(m.ToDataRequestPayload),
            ["Fdpg.File"] = m => Each<UploadGetDto>(m.ToFilePayload),
        };

        private static string Each<TSource>(Func<TSource, object?> map)
            => SnapshotWriter.Run(Variants.Select(v => ($"{v.Mode} {v.Seed}", (Func<object?>)(() => map(ObjectFiller.Create<TSource>(v.Mode, v.Seed))))));
    }

    /// <summary>The written-out FDPG mapping, called the way the worker calls it.</summary>
    public sealed class FdpgMapperUnderTest : IFdpgMappingUnderTest
    {
        public ProposalImportPayload ToPayload(ProposalDetailsDto details, Guid tenantId, IReadOnlyCollection<ImportedFilePayload> files)
            => new ProposalImportPayloadMapper().Map(details, tenantId, files);
        public ProjectImportPayload ToProjectPayload(ProposalDetailsDto details) => FdpgImportMapper.ToProjectPayload(details);
        public DataRequestImportPayload ToDataRequestPayload(ProposalDetailsDto details) => FdpgImportMapper.ToDataRequestPayload(details);
        public ImportedFilePayload ToFilePayload(UploadGetDto upload) => FdpgImportMapper.ToFilePayload(upload);
    }

    public sealed class FdpgMapperSnapshotTests
    {
        [Theory]
        [MemberData(nameof(FdpgMappingCatalogue.CaseNames), MemberType = typeof(FdpgMappingCatalogue))]
        public void MappingMatchesSnapshot(string caseName)
            => SnapshotAssert.Matches(caseName, FdpgMappingCatalogue.Cases[caseName](new FdpgMapperUnderTest()));
    }
}
