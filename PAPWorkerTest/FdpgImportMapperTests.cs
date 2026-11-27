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

using PAPIntegration.Contracts;
using PAPIntegration.Dtos;
using PAPIntegration.Mapping;

namespace PAPWorker.Test
{
    public class FdpgImportMapperTests
    {
        [Fact]
        public void DataDescription_StartsWithTheDataInfo()
        {
            var payload = FdpgImportMapper.ToDataRequestPayload(new ProposalDetailsDto
            {
                RequestedData = new RequestedDataDto
                {
                    DataInfo = "<p>Labor</p>",
                    PatientInfo = "<p>Patienten</p>",
                    DesiredDataAmount = 10
                }
            });

            Assert.Equal("<p>Labor</p>\n<p>Patienten</p>\nAnzahl:10", payload.DataDescription);
        }
    }
}
