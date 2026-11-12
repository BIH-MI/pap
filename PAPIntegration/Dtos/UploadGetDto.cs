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
    /// UploadGetDto
    /// </summary>
    public class UploadGetDto
    {
        /// <summary>
        /// Defines Mimetype
        /// </summary>
        public enum MimetypeEnum
        {
            /// <summary>
            /// Enum ApplicationJson for value: application/json
            /// </summary>
            ApplicationJson = 1,

            /// <summary>
            /// Enum ApplicationZip for value: application/zip
            /// </summary>
            ApplicationZip = 2,

            /// <summary>
            /// Enum ApplicationMsexcel for value: application/msexcel
            /// </summary>
            ApplicationMsexcel = 3,

            /// <summary>
            /// Enum ApplicationMspowerpoint for value: application/mspowerpoint
            /// </summary>
            ApplicationMspowerpoint = 4,

            /// <summary>
            /// Enum ApplicationMsword for value: application/msword
            /// </summary>
            ApplicationMsword = 5,

            /// <summary>
            /// Enum ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation for value: application/vnd.openxmlformats-officedocument.presentationml.presentation
            /// </summary>
            ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation = 6,

            /// <summary>
            /// Enum ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet for value: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet
            /// </summary>
            ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet = 7,

            /// <summary>
            /// Enum ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument for value: application/vnd.openxmlformats-officedocument.wordprocessingml.document
            /// </summary>
            ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument = 8,

            /// <summary>
            /// Enum ApplicationPdf for value: application/pdf
            /// </summary>
            ApplicationPdf = 9,

            /// <summary>
            /// Enum ApplicationPostscript for value: application/postscript
            /// </summary>
            ApplicationPostscript = 10,

            /// <summary>
            /// Enum ApplicationRtf for value: application/rtf
            /// </summary>
            ApplicationRtf = 11,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentChart for value: application/vnd.oasis.opendocument.chart
            /// </summary>
            ApplicationVndOasisOpendocumentChart = 12,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentFormula for value: application/vnd.oasis.opendocument.formula
            /// </summary>
            ApplicationVndOasisOpendocumentFormula = 13,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentGraphics for value: application/vnd.oasis.opendocument.graphics
            /// </summary>
            ApplicationVndOasisOpendocumentGraphics = 14,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentImage for value: application/vnd.oasis.opendocument.image
            /// </summary>
            ApplicationVndOasisOpendocumentImage = 15,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentPresentation for value: application/vnd.oasis.opendocument.presentation
            /// </summary>
            ApplicationVndOasisOpendocumentPresentation = 16,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentSpreadsheet for value: application/vnd.oasis.opendocument.spreadsheet
            /// </summary>
            ApplicationVndOasisOpendocumentSpreadsheet = 17,

            /// <summary>
            /// Enum ApplicationVndOasisOpendocumentText for value: application/vnd.oasis.opendocument.text
            /// </summary>
            ApplicationVndOasisOpendocumentText = 18,

            /// <summary>
            /// Enum ApplicationXml for value: application/xml
            /// </summary>
            ApplicationXml = 19,

            /// <summary>
            /// Enum ApplicationXLatex for value: application/x-latex
            /// </summary>
            ApplicationXLatex = 20,

            /// <summary>
            /// Enum ImageBmp for value: image/bmp
            /// </summary>
            ImageBmp = 21,

            /// <summary>
            /// Enum ImageXBmp for value: image/x-bmp
            /// </summary>
            ImageXBmp = 22,

            /// <summary>
            /// Enum ImageXMsBmp for value: image/x-ms-bmp
            /// </summary>
            ImageXMsBmp = 23,

            /// <summary>
            /// Enum ImageJpeg for value: image/jpeg
            /// </summary>
            ImageJpeg = 24,

            /// <summary>
            /// Enum ImagePng for value: image/png
            /// </summary>
            ImagePng = 25,

            /// <summary>
            /// Enum ImageSvgxml for value: image/svg+xml
            /// </summary>
            ImageSvgxml = 26,

            /// <summary>
            /// Enum ImageTiff for value: image/tiff
            /// </summary>
            ImageTiff = 27,

            /// <summary>
            /// Enum TextPlain for value: text/plain
            /// </summary>
            TextPlain = 28,

            /// <summary>
            /// Enum TextRichtext for value: text/richtext
            /// </summary>
            TextRichtext = 29,

            /// <summary>
            /// Enum TextRtf for value: text/rtf
            /// </summary>
            TextRtf = 30,

            /// <summary>
            /// Enum TextXml for value: text/xml
            /// </summary>
            TextXml = 31,

            /// <summary>
            /// Enum ImageHeif for value: image/heif
            /// </summary>
            ImageHeif = 32,

            /// <summary>
            /// Enum ImageHeic for value: image/heic
            /// </summary>
            ImageHeic = 33,

            /// <summary>
            /// Enum ImageGif for value: image/gif
            /// </summary>
            ImageGif = 34
        }

        /// <summary>
        /// Returns a <see cref="MimetypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static MimetypeEnum MimetypeEnumFromString(string value)
        {
            if (value.Equals("application/json"))
                return MimetypeEnum.ApplicationJson;

            if (value.Equals("application/zip"))
                return MimetypeEnum.ApplicationZip;

            if (value.Equals("application/msexcel"))
                return MimetypeEnum.ApplicationMsexcel;

            if (value.Equals("application/mspowerpoint"))
                return MimetypeEnum.ApplicationMspowerpoint;

            if (value.Equals("application/msword"))
                return MimetypeEnum.ApplicationMsword;

            if (value.Equals("application/vnd.openxmlformats-officedocument.presentationml.presentation"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation;

            if (value.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet;

            if (value.Equals("application/vnd.openxmlformats-officedocument.wordprocessingml.document"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument;

            if (value.Equals("application/pdf"))
                return MimetypeEnum.ApplicationPdf;

            if (value.Equals("application/postscript"))
                return MimetypeEnum.ApplicationPostscript;

            if (value.Equals("application/rtf"))
                return MimetypeEnum.ApplicationRtf;

            if (value.Equals("application/vnd.oasis.opendocument.chart"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentChart;

            if (value.Equals("application/vnd.oasis.opendocument.formula"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentFormula;

            if (value.Equals("application/vnd.oasis.opendocument.graphics"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentGraphics;

            if (value.Equals("application/vnd.oasis.opendocument.image"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentImage;

            if (value.Equals("application/vnd.oasis.opendocument.presentation"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentPresentation;

            if (value.Equals("application/vnd.oasis.opendocument.spreadsheet"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentSpreadsheet;

            if (value.Equals("application/vnd.oasis.opendocument.text"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentText;

            if (value.Equals("application/xml"))
                return MimetypeEnum.ApplicationXml;

            if (value.Equals("application/x-latex"))
                return MimetypeEnum.ApplicationXLatex;

            if (value.Equals("image/bmp"))
                return MimetypeEnum.ImageBmp;

            if (value.Equals("image/x-bmp"))
                return MimetypeEnum.ImageXBmp;

            if (value.Equals("image/x-ms-bmp"))
                return MimetypeEnum.ImageXMsBmp;

            if (value.Equals("image/jpeg"))
                return MimetypeEnum.ImageJpeg;

            if (value.Equals("image/png"))
                return MimetypeEnum.ImagePng;

            if (value.Equals("image/svg+xml"))
                return MimetypeEnum.ImageSvgxml;

            if (value.Equals("image/tiff"))
                return MimetypeEnum.ImageTiff;

            if (value.Equals("text/plain"))
                return MimetypeEnum.TextPlain;

            if (value.Equals("text/richtext"))
                return MimetypeEnum.TextRichtext;

            if (value.Equals("text/rtf"))
                return MimetypeEnum.TextRtf;

            if (value.Equals("text/xml"))
                return MimetypeEnum.TextXml;

            if (value.Equals("image/heif"))
                return MimetypeEnum.ImageHeif;

            if (value.Equals("image/heic"))
                return MimetypeEnum.ImageHeic;

            if (value.Equals("image/gif"))
                return MimetypeEnum.ImageGif;

            throw new NotImplementedException($"Could not convert value to type MimetypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="MimetypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static MimetypeEnum? MimetypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("application/json"))
                return MimetypeEnum.ApplicationJson;

            if (value.Equals("application/zip"))
                return MimetypeEnum.ApplicationZip;

            if (value.Equals("application/msexcel"))
                return MimetypeEnum.ApplicationMsexcel;

            if (value.Equals("application/mspowerpoint"))
                return MimetypeEnum.ApplicationMspowerpoint;

            if (value.Equals("application/msword"))
                return MimetypeEnum.ApplicationMsword;

            if (value.Equals("application/vnd.openxmlformats-officedocument.presentationml.presentation"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation;

            if (value.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet;

            if (value.Equals("application/vnd.openxmlformats-officedocument.wordprocessingml.document"))
                return MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument;

            if (value.Equals("application/pdf"))
                return MimetypeEnum.ApplicationPdf;

            if (value.Equals("application/postscript"))
                return MimetypeEnum.ApplicationPostscript;

            if (value.Equals("application/rtf"))
                return MimetypeEnum.ApplicationRtf;

            if (value.Equals("application/vnd.oasis.opendocument.chart"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentChart;

            if (value.Equals("application/vnd.oasis.opendocument.formula"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentFormula;

            if (value.Equals("application/vnd.oasis.opendocument.graphics"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentGraphics;

            if (value.Equals("application/vnd.oasis.opendocument.image"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentImage;

            if (value.Equals("application/vnd.oasis.opendocument.presentation"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentPresentation;

            if (value.Equals("application/vnd.oasis.opendocument.spreadsheet"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentSpreadsheet;

            if (value.Equals("application/vnd.oasis.opendocument.text"))
                return MimetypeEnum.ApplicationVndOasisOpendocumentText;

            if (value.Equals("application/xml"))
                return MimetypeEnum.ApplicationXml;

            if (value.Equals("application/x-latex"))
                return MimetypeEnum.ApplicationXLatex;

            if (value.Equals("image/bmp"))
                return MimetypeEnum.ImageBmp;

            if (value.Equals("image/x-bmp"))
                return MimetypeEnum.ImageXBmp;

            if (value.Equals("image/x-ms-bmp"))
                return MimetypeEnum.ImageXMsBmp;

            if (value.Equals("image/jpeg"))
                return MimetypeEnum.ImageJpeg;

            if (value.Equals("image/png"))
                return MimetypeEnum.ImagePng;

            if (value.Equals("image/svg+xml"))
                return MimetypeEnum.ImageSvgxml;

            if (value.Equals("image/tiff"))
                return MimetypeEnum.ImageTiff;

            if (value.Equals("text/plain"))
                return MimetypeEnum.TextPlain;

            if (value.Equals("text/richtext"))
                return MimetypeEnum.TextRichtext;

            if (value.Equals("text/rtf"))
                return MimetypeEnum.TextRtf;

            if (value.Equals("text/xml"))
                return MimetypeEnum.TextXml;

            if (value.Equals("image/heif"))
                return MimetypeEnum.ImageHeif;

            if (value.Equals("image/heic"))
                return MimetypeEnum.ImageHeic;

            if (value.Equals("image/gif"))
                return MimetypeEnum.ImageGif;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="MimetypeEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string MimetypeEnumToJsonValue(MimetypeEnum value)
        {
            if (value == MimetypeEnum.ApplicationJson)
                return "application/json";

            if (value == MimetypeEnum.ApplicationZip)
                return "application/zip";

            if (value == MimetypeEnum.ApplicationMsexcel)
                return "application/msexcel";

            if (value == MimetypeEnum.ApplicationMspowerpoint)
                return "application/mspowerpoint";

            if (value == MimetypeEnum.ApplicationMsword)
                return "application/msword";

            if (value == MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation)
                return "application/vnd.openxmlformats-officedocument.presentationml.presentation";

            if (value == MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet)
                return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            if (value == MimetypeEnum.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument)
                return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            if (value == MimetypeEnum.ApplicationPdf)
                return "application/pdf";

            if (value == MimetypeEnum.ApplicationPostscript)
                return "application/postscript";

            if (value == MimetypeEnum.ApplicationRtf)
                return "application/rtf";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentChart)
                return "application/vnd.oasis.opendocument.chart";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentFormula)
                return "application/vnd.oasis.opendocument.formula";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentGraphics)
                return "application/vnd.oasis.opendocument.graphics";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentImage)
                return "application/vnd.oasis.opendocument.image";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentPresentation)
                return "application/vnd.oasis.opendocument.presentation";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentSpreadsheet)
                return "application/vnd.oasis.opendocument.spreadsheet";

            if (value == MimetypeEnum.ApplicationVndOasisOpendocumentText)
                return "application/vnd.oasis.opendocument.text";

            if (value == MimetypeEnum.ApplicationXml)
                return "application/xml";

            if (value == MimetypeEnum.ApplicationXLatex)
                return "application/x-latex";

            if (value == MimetypeEnum.ImageBmp)
                return "image/bmp";

            if (value == MimetypeEnum.ImageXBmp)
                return "image/x-bmp";

            if (value == MimetypeEnum.ImageXMsBmp)
                return "image/x-ms-bmp";

            if (value == MimetypeEnum.ImageJpeg)
                return "image/jpeg";

            if (value == MimetypeEnum.ImagePng)
                return "image/png";

            if (value == MimetypeEnum.ImageSvgxml)
                return "image/svg+xml";

            if (value == MimetypeEnum.ImageTiff)
                return "image/tiff";

            if (value == MimetypeEnum.TextPlain)
                return "text/plain";

            if (value == MimetypeEnum.TextRichtext)
                return "text/richtext";

            if (value == MimetypeEnum.TextRtf)
                return "text/rtf";

            if (value == MimetypeEnum.TextXml)
                return "text/xml";

            if (value == MimetypeEnum.ImageHeif)
                return "image/heif";

            if (value == MimetypeEnum.ImageHeic)
                return "image/heic";

            if (value == MimetypeEnum.ImageGif)
                return "image/gif";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Mimetype
        /// </summary>
        [JsonPropertyName("mimetype")]
        public MimetypeEnum Mimetype { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        private string _fileName = string.Empty;

        /// <summary>
        /// Gets or Sets FileName
        /// </summary>
        [JsonPropertyName("fileName")]
        public string FileName
        {
            get => _fileName;
            set => _fileName = value?.Replace("\uFFFD", "") ?? string.Empty;
        }

        /// <summary>
        /// Gets or Sets FileSize
        /// </summary>
        [JsonPropertyName("fileSize")]
        public decimal FileSize { get; set; }

        /// <summary>
        /// Gets or Sets Type
        /// ETHIC_VOTE
        /// PROPOSAL_PDF
        /// CONTRACT_DRAFT
        /// GENERAL_APPENDIX
        /// FEASIBILITY_QUERY

        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Currently only delivered for reports. Please use uploads controller to get the download link for other uploads
        /// </summary>
        /// <value>Currently only delivered for reports. Please use uploads controller to get the download link for other uploads</value>
        [JsonPropertyName("downloadUrl")]
        public string? DownloadUrl { get; set; }
    }
}