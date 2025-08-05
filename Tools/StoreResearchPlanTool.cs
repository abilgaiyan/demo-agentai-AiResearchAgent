
using System;
using System.Collections.Generic;
using AiResearchAgent.Data;
using Newtonsoft.Json;

namespace AiResearchAgent.Tools
{
    public class StoreResearchPlanTool : ToolBase
    {
        public StoreResearchPlanTool() : base(
            "store_research_plan",
            "Stores a user's research plan.",
            new Dictionary<string, string>
            {
                { "short_summary", "string" },
                { "details", "string" }
            })
        { }

        public override string Execute(string argumentsJson)
        {
            var args = JsonConvert.DeserializeObject<Dictionary<string, string>>(argumentsJson);
            try
            {
                var result = ResearchPlanRepository.Add(args["short_summary"], args["details"]);
                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { status = "error", message = ex.Message });
            }
        }
    }
}
