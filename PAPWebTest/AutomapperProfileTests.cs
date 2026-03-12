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
using Microsoft.Extensions.Logging;
using PAP.Web.Models.Profiles;

namespace PAP.Web.Test
{
    public class AutomapperProfileTests
    {
        [Fact]
        public void ValidateMappingConfigurationTest()
        {
            var loggerFactory = LoggerFactory.Create(builder => { });

            // the following order is mandantory
            var mapperConfig = new MapperConfiguration(
                cfg =>
                {
                    cfg.AddProfile<CommitteeProfile>();

                    cfg.AddProfile<PersonProfile>();
                    cfg.AddProfile<MaterialProfile>();
                    cfg.AddProfile<AbstractionProfile>();
                    cfg.AddProfile<ProjectProfile>();

                    cfg.AddProfile<UserProfile>();

                    cfg.AddProfile<StagingImportProfile>();
                },
                loggerFactory);

            var mapper = mapperConfig.CreateMapper();

            mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }
    }
}