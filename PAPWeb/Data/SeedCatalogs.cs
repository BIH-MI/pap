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

using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Helper;

namespace PAP.Web.Data
{
    public static class SeedCatalogs
    {
        private static readonly string FILEPATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Catalogs");
        private static readonly Material MATERIAL_OTHER = new()
        {
            ID = Material.OTHER_ID,
            Name = "OTHER",
            Description = "Anderes Material"
        };

        private static readonly Material MATERIAL_LIST = new()
        {
            ID = Material.LIST_ID,
            Name = "LIST",
            Description = "Probenliste"
        };

        public static async Task Seed(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<PAPContext>();
            await context.Database.MigrateAsync();

            if (!await context.Materials.AnyAsync())
            {
                await EnsureSamplesTypes(context, Path.Combine(FILEPATH, "Sampletypes.csv"));
            }

            if (!await context.Quantity.AnyAsync())
            {
                await EnsureQuantities(context);
            }

            if (!await context.Diseases.AnyAsync())
            {
                await EnsureIcd(context, Path.Combine(FILEPATH, "ICD10-2023.csv"));
            }

            if (!await context.Centrums.AnyAsync())
            {
                await EnsureOrganisations(context, Path.Combine(FILEPATH, "Organisations.csv"));
            }

            // Catalogs have been seeded
        }

        private static async Task<bool> EnsureIcd(PAPContext context, string filepath)
        {
            var config = new BulkConfig
            {
                BatchSize = 5000,
                SetOutputIdentity = false
            };

            var list = FileHelper.ReadCSVFile(filepath, ';', true);

            var diseaseList = list.Select(d => new Disease() 
            { 
                Name = d[0], 
                Description = d[0] == "R69" 
                    ? "Unbekannte und nicht näher bezeichnete Krankheitsursachen (siehe Kommentar)" 
                    : d[1] 
            });

            await context.BulkInsertAsync(diseaseList, config);
            return true;
        }

        private static async Task<bool> EnsureOrganisations(PAPContext context, string filepath)
        {
            var list = FileHelper.ReadCSVFile(filepath, ';', false);

            var organisationalList = list.Select(d => new Centrum() { Name = d[0] });

            await context.Centrums.AddRangeAsync(organisationalList);

            return await context.SaveChangesAsync() > 0;
        }

        private static async Task<bool> EnsureSamplesTypes(PAPContext context, string filepath)
        {
            var list = FileHelper.ReadCSVFile(filepath, ';', true);

            var materialList = list.Select(d => new Material() { Name = d[0], Description = d[1] })
                .Append(MATERIAL_OTHER) // alternative materials
                .Append(MATERIAL_LIST); // uploaded list of materials

            await context.Materials.AddRangeAsync(materialList);

            return await context.SaveChangesAsync() > 0;
        }

        private static async Task<bool> EnsureQuantities(PAPContext context)
        {
            var quantities = new List<Quantity>()
            {
                new() { Name = "uL" },
                new() { Name = "mL" },
                new() { Name = "cL" },
                new() { Name = "pc" },
            };

            await context.Quantity.AddRangeAsync(quantities);

            return await context.SaveChangesAsync() > 0;
        }
    }
}