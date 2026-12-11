using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Idea_Center_BE_Exam_Prep.Data_Transfer_Objects__DTO_
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("ideaId")]
        public string? IdeaId { get; set; }
    }
}
