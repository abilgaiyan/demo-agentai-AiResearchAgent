
using System;
using System.Collections.Generic;
using AiResearchAgent.Data;
using Newtonsoft.Json;

namespace AiResearchAgent.Tools
{
    public class DeleteResearchPlanTool : ToolBase
    {
        public DeleteResearchPlanTool() : base(
            "delete_research_plan",
            "Deletes a user's research plan.",
            new Dictionary<string, string> { { "id", "int" } })
        { }

        public override string Execute(string argumentsJson)
        {
            var args = JsonConvert.DeserializeObject<Dictionary<string, int>>(argumentsJson);
            try
            {
                ResearchPlanRepository.Delete(args["id"]);
                return JsonConvert.SerializeObject(new { status = "success" });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { status = "error", message = ex.Message });
            }
        }
    }
}
