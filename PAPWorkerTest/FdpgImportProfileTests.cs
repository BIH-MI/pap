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

using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;
using PAPWorker.Mapping;

namespace PAPWorker.Test
{
    public class FdpgImportProfileTests
    {
        [Fact]
        public void DataDescription_StartsWithTheDataInfo()
        {
            var mapper = new MapperConfiguration(
                cfg => cfg.AddProfile<FdpgImportProfile>(), NullLoggerFactory.Instance).CreateMapper();

            var payload = mapper.Map<DataRequestImportPayload>(new ProposalDetailsDto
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
