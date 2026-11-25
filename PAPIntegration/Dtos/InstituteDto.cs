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

using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// InstituteDto
    /// </summary>
    public class InstituteDto
    {
        /// <summary>
        /// Defines Country
        /// </summary>
        public enum CountryEnum
        {
            /// <summary>
            /// Enum AD for value: AD
            /// </summary>
            AD = 1,

            /// <summary>
            /// Enum AT for value: AT
            /// </summary>
            AT = 2,

            /// <summary>
            /// Enum AU for value: AU
            /// </summary>
            AU = 3,

            /// <summary>
            /// Enum BE for value: BE
            /// </summary>
            BE = 4,

            /// <summary>
            /// Enum BG for value: BG
            /// </summary>
            BG = 5,

            /// <summary>
            /// Enum BR for value: BR
            /// </summary>
            BR = 6,

            /// <summary>
            /// Enum CA for value: CA
            /// </summary>
            CA = 7,

            /// <summary>
            /// Enum CH for value: CH
            /// </summary>
            CH = 8,

            /// <summary>
            /// Enum CZ for value: CZ
            /// </summary>
            CZ = 9,

            /// <summary>
            /// Enum DE for value: DE
            /// </summary>
            DE = 10,

            /// <summary>
            /// Enum DK for value: DK
            /// </summary>
            DK = 11,

            /// <summary>
            /// Enum DZ for value: DZ
            /// </summary>
            DZ = 12,

            /// <summary>
            /// Enum EE for value: EE
            /// </summary>
            EE = 13,

            /// <summary>
            /// Enum ES for value: ES
            /// </summary>
            ES = 14,

            /// <summary>
            /// Enum FI for value: FI
            /// </summary>
            FI = 15,

            /// <summary>
            /// Enum FR for value: FR
            /// </summary>
            FR = 16,

            /// <summary>
            /// Enum GB for value: GB
            /// </summary>
            GB = 17,

            /// <summary>
            /// Enum GR for value: GR
            /// </summary>
            GR = 18,

            /// <summary>
            /// Enum HR for value: HR
            /// </summary>
            HR = 19,

            /// <summary>
            /// Enum HU for value: HU
            /// </summary>
            HU = 20,

            /// <summary>
            /// Enum ID for value: ID
            /// </summary>
            ID = 21,

            /// <summary>
            /// Enum IE for value: IE
            /// </summary>
            IE = 22,

            /// <summary>
            /// Enum IL for value: IL
            /// </summary>
            IL = 23,

            /// <summary>
            /// Enum IN for value: IN
            /// </summary>
            IN = 24,

            /// <summary>
            /// Enum IR for value: IR
            /// </summary>
            IR = 25,

            /// <summary>
            /// Enum IS for value: IS
            /// </summary>
            IS = 26,

            /// <summary>
            /// Enum IT for value: IT
            /// </summary>
            IT = 27,

            /// <summary>
            /// Enum JP for value: JP
            /// </summary>
            JP = 28,

            /// <summary>
            /// Enum KE for value: KE
            /// </summary>
            KE = 29,

            /// <summary>
            /// Enum LI for value: LI
            /// </summary>
            LI = 30,

            /// <summary>
            /// Enum LT for value: LT
            /// </summary>
            LT = 31,

            /// <summary>
            /// Enum LU for value: LU
            /// </summary>
            LU = 32,

            /// <summary>
            /// Enum LV for value: LV
            /// </summary>
            LV = 33,

            /// <summary>
            /// Enum MT for value: MT
            /// </summary>
            MT = 34,

            /// <summary>
            /// Enum MX for value: MX
            /// </summary>
            MX = 35,

            /// <summary>
            /// Enum NL for value: NL
            /// </summary>
            NL = 36,

            /// <summary>
            /// Enum NO for value: NO
            /// </summary>
            NO = 37,

            /// <summary>
            /// Enum NZ for value: NZ
            /// </summary>
            NZ = 38,

            /// <summary>
            /// Enum PL for value: PL
            /// </summary>
            PL = 39,

            /// <summary>
            /// Enum PR for value: PR
            /// </summary>
            PR = 40,

            /// <summary>
            /// Enum PT for value: PT
            /// </summary>
            PT = 41,

            /// <summary>
            /// Enum RO for value: RO
            /// </summary>
            RO = 42,

            /// <summary>
            /// Enum RU for value: RU
            /// </summary>
            RU = 43,

            /// <summary>
            /// Enum SA for value: SA
            /// </summary>
            SA = 44,

            /// <summary>
            /// Enum SE for value: SE
            /// </summary>
            SE = 45,

            /// <summary>
            /// Enum SI for value: SI
            /// </summary>
            SI = 46,

            /// <summary>
            /// Enum TN for value: TN
            /// </summary>
            TN = 47,

            /// <summary>
            /// Enum TW for value: TW
            /// </summary>
            TW = 48,

            /// <summary>
            /// Enum UA for value: UA
            /// </summary>
            UA = 49,

            /// <summary>
            /// Enum US for value: US
            /// </summary>
            US = 50,

            /// <summary>
            /// Enum ZA for value: ZA
            /// </summary>
            ZA = 51,

            /// <summary>
            /// Enum ZM for value: ZM
            /// </summary>
            ZM = 52
        }

        /// <summary>
        /// Returns a <see cref="CountryEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static CountryEnum CountryEnumFromString(string value)
        {
            if (value.Equals("AD"))
                return CountryEnum.AD;

            if (value.Equals("AT"))
                return CountryEnum.AT;

            if (value.Equals("AU"))
                return CountryEnum.AU;

            if (value.Equals("BE"))
                return CountryEnum.BE;

            if (value.Equals("BG"))
                return CountryEnum.BG;

            if (value.Equals("BR"))
                return CountryEnum.BR;

            if (value.Equals("CA"))
                return CountryEnum.CA;

            if (value.Equals("CH"))
                return CountryEnum.CH;

            if (value.Equals("CZ"))
                return CountryEnum.CZ;

            if (value.Equals("DE"))
                return CountryEnum.DE;

            if (value.Equals("DK"))
                return CountryEnum.DK;

            if (value.Equals("DZ"))
                return CountryEnum.DZ;

            if (value.Equals("EE"))
                return CountryEnum.EE;

            if (value.Equals("ES"))
                return CountryEnum.ES;

            if (value.Equals("FI"))
                return CountryEnum.FI;

            if (value.Equals("FR"))
                return CountryEnum.FR;

            if (value.Equals("GB"))
                return CountryEnum.GB;

            if (value.Equals("GR"))
                return CountryEnum.GR;

            if (value.Equals("HR"))
                return CountryEnum.HR;

            if (value.Equals("HU"))
                return CountryEnum.HU;

            if (value.Equals("ID"))
                return CountryEnum.ID;

            if (value.Equals("IE"))
                return CountryEnum.IE;

            if (value.Equals("IL"))
                return CountryEnum.IL;

            if (value.Equals("IN"))
                return CountryEnum.IN;

            if (value.Equals("IR"))
                return CountryEnum.IR;

            if (value.Equals("IS"))
                return CountryEnum.IS;

            if (value.Equals("IT"))
                return CountryEnum.IT;

            if (value.Equals("JP"))
                return CountryEnum.JP;

            if (value.Equals("KE"))
                return CountryEnum.KE;

            if (value.Equals("LI"))
                return CountryEnum.LI;

            if (value.Equals("LT"))
                return CountryEnum.LT;

            if (value.Equals("LU"))
                return CountryEnum.LU;

            if (value.Equals("LV"))
                return CountryEnum.LV;

            if (value.Equals("MT"))
                return CountryEnum.MT;

            if (value.Equals("MX"))
                return CountryEnum.MX;

            if (value.Equals("NL"))
                return CountryEnum.NL;

            if (value.Equals("NO"))
                return CountryEnum.NO;

            if (value.Equals("NZ"))
                return CountryEnum.NZ;

            if (value.Equals("PL"))
                return CountryEnum.PL;

            if (value.Equals("PR"))
                return CountryEnum.PR;

            if (value.Equals("PT"))
                return CountryEnum.PT;

            if (value.Equals("RO"))
                return CountryEnum.RO;

            if (value.Equals("RU"))
                return CountryEnum.RU;

            if (value.Equals("SA"))
                return CountryEnum.SA;

            if (value.Equals("SE"))
                return CountryEnum.SE;

            if (value.Equals("SI"))
                return CountryEnum.SI;

            if (value.Equals("TN"))
                return CountryEnum.TN;

            if (value.Equals("TW"))
                return CountryEnum.TW;

            if (value.Equals("UA"))
                return CountryEnum.UA;

            if (value.Equals("US"))
                return CountryEnum.US;

            if (value.Equals("ZA"))
                return CountryEnum.ZA;

            if (value.Equals("ZM"))
                return CountryEnum.ZM;

            throw new NotImplementedException($"Could not convert value to type CountryEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="CountryEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static CountryEnum? CountryEnumFromStringOrDefault(string value)
        {
            if (value.Equals("AD"))
                return CountryEnum.AD;

            if (value.Equals("AT"))
                return CountryEnum.AT;

            if (value.Equals("AU"))
                return CountryEnum.AU;

            if (value.Equals("BE"))
                return CountryEnum.BE;

            if (value.Equals("BG"))
                return CountryEnum.BG;

            if (value.Equals("BR"))
                return CountryEnum.BR;

            if (value.Equals("CA"))
                return CountryEnum.CA;

            if (value.Equals("CH"))
                return CountryEnum.CH;

            if (value.Equals("CZ"))
                return CountryEnum.CZ;

            if (value.Equals("DE"))
                return CountryEnum.DE;

            if (value.Equals("DK"))
                return CountryEnum.DK;

            if (value.Equals("DZ"))
                return CountryEnum.DZ;

            if (value.Equals("EE"))
                return CountryEnum.EE;

            if (value.Equals("ES"))
                return CountryEnum.ES;

            if (value.Equals("FI"))
                return CountryEnum.FI;

            if (value.Equals("FR"))
                return CountryEnum.FR;

            if (value.Equals("GB"))
                return CountryEnum.GB;

            if (value.Equals("GR"))
                return CountryEnum.GR;

            if (value.Equals("HR"))
                return CountryEnum.HR;

            if (value.Equals("HU"))
                return CountryEnum.HU;

            if (value.Equals("ID"))
                return CountryEnum.ID;

            if (value.Equals("IE"))
                return CountryEnum.IE;

            if (value.Equals("IL"))
                return CountryEnum.IL;

            if (value.Equals("IN"))
                return CountryEnum.IN;

            if (value.Equals("IR"))
                return CountryEnum.IR;

            if (value.Equals("IS"))
                return CountryEnum.IS;

            if (value.Equals("IT"))
                return CountryEnum.IT;

            if (value.Equals("JP"))
                return CountryEnum.JP;

            if (value.Equals("KE"))
                return CountryEnum.KE;

            if (value.Equals("LI"))
                return CountryEnum.LI;

            if (value.Equals("LT"))
                return CountryEnum.LT;

            if (value.Equals("LU"))
                return CountryEnum.LU;

            if (value.Equals("LV"))
                return CountryEnum.LV;

            if (value.Equals("MT"))
                return CountryEnum.MT;

            if (value.Equals("MX"))
                return CountryEnum.MX;

            if (value.Equals("NL"))
                return CountryEnum.NL;

            if (value.Equals("NO"))
                return CountryEnum.NO;

            if (value.Equals("NZ"))
                return CountryEnum.NZ;

            if (value.Equals("PL"))
                return CountryEnum.PL;

            if (value.Equals("PR"))
                return CountryEnum.PR;

            if (value.Equals("PT"))
                return CountryEnum.PT;

            if (value.Equals("RO"))
                return CountryEnum.RO;

            if (value.Equals("RU"))
                return CountryEnum.RU;

            if (value.Equals("SA"))
                return CountryEnum.SA;

            if (value.Equals("SE"))
                return CountryEnum.SE;

            if (value.Equals("SI"))
                return CountryEnum.SI;

            if (value.Equals("TN"))
                return CountryEnum.TN;

            if (value.Equals("TW"))
                return CountryEnum.TW;

            if (value.Equals("UA"))
                return CountryEnum.UA;

            if (value.Equals("US"))
                return CountryEnum.US;

            if (value.Equals("ZA"))
                return CountryEnum.ZA;

            if (value.Equals("ZM"))
                return CountryEnum.ZM;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="CountryEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string CountryEnumToJsonValue(CountryEnum? value)
        {
            if (value == CountryEnum.AD)
                return "AD";

            if (value == CountryEnum.AT)
                return "AT";

            if (value == CountryEnum.AU)
                return "AU";

            if (value == CountryEnum.BE)
                return "BE";

            if (value == CountryEnum.BG)
                return "BG";

            if (value == CountryEnum.BR)
                return "BR";

            if (value == CountryEnum.CA)
                return "CA";

            if (value == CountryEnum.CH)
                return "CH";

            if (value == CountryEnum.CZ)
                return "CZ";

            if (value == CountryEnum.DE)
                return "DE";

            if (value == CountryEnum.DK)
                return "DK";

            if (value == CountryEnum.DZ)
                return "DZ";

            if (value == CountryEnum.EE)
                return "EE";

            if (value == CountryEnum.ES)
                return "ES";

            if (value == CountryEnum.FI)
                return "FI";

            if (value == CountryEnum.FR)
                return "FR";

            if (value == CountryEnum.GB)
                return "GB";

            if (value == CountryEnum.GR)
                return "GR";

            if (value == CountryEnum.HR)
                return "HR";

            if (value == CountryEnum.HU)
                return "HU";

            if (value == CountryEnum.ID)
                return "ID";

            if (value == CountryEnum.IE)
                return "IE";

            if (value == CountryEnum.IL)
                return "IL";

            if (value == CountryEnum.IN)
                return "IN";

            if (value == CountryEnum.IR)
                return "IR";

            if (value == CountryEnum.IS)
                return "IS";

            if (value == CountryEnum.IT)
                return "IT";

            if (value == CountryEnum.JP)
                return "JP";

            if (value == CountryEnum.KE)
                return "KE";

            if (value == CountryEnum.LI)
                return "LI";

            if (value == CountryEnum.LT)
                return "LT";

            if (value == CountryEnum.LU)
                return "LU";

            if (value == CountryEnum.LV)
                return "LV";

            if (value == CountryEnum.MT)
                return "MT";

            if (value == CountryEnum.MX)
                return "MX";

            if (value == CountryEnum.NL)
                return "NL";

            if (value == CountryEnum.NO)
                return "NO";

            if (value == CountryEnum.NZ)
                return "NZ";

            if (value == CountryEnum.PL)
                return "PL";

            if (value == CountryEnum.PR)
                return "PR";

            if (value == CountryEnum.PT)
                return "PT";

            if (value == CountryEnum.RO)
                return "RO";

            if (value == CountryEnum.RU)
                return "RU";

            if (value == CountryEnum.SA)
                return "SA";

            if (value == CountryEnum.SE)
                return "SE";

            if (value == CountryEnum.SI)
                return "SI";

            if (value == CountryEnum.TN)
                return "TN";

            if (value == CountryEnum.TW)
                return "TW";

            if (value == CountryEnum.UA)
                return "UA";

            if (value == CountryEnum.US)
                return "US";

            if (value == CountryEnum.ZA)
                return "ZA";

            if (value == CountryEnum.ZM)
                return "ZM";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Country
        /// </summary>
        [JsonPropertyName("country")]
        public CountryEnum? Country { get; set; }

        /// <summary>
        /// _id to be used for adding tasks. Changes will be ignored
        /// </summary>
        /// <value>_id to be used for adding tasks. Changes will be ignored</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Changes will be ignored
        /// </summary>
        /// <value>Changes will be ignored</value>
        [JsonPropertyName("isDone")]
        public bool? IsDone { get; set; }

        /// <summary>
        /// Gets or Sets MiiLocation
        /// </summary>
        [JsonPropertyName("miiLocation")]
        public string? MiiLocation { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or Sets StreetAddress
        /// </summary>
        [JsonPropertyName("streetAddress")]
        public string? StreetAddress { get; set; }

        /// <summary>
        /// Gets or Sets HouseNumber
        /// </summary>
        [JsonPropertyName("houseNumber")]
        public string? HouseNumber { get; set; }

        /// <summary>
        /// Gets or Sets PostalCode
        /// </summary>
        [JsonPropertyName("postalCode")]
        public string? PostalCode { get; set; }

        /// <summary>
        /// Gets or Sets City
        /// </summary>
        [JsonPropertyName("city")]
        public string? City { get; set; }

        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }
}