
using System;
using System.Collections.Generic;
using AiResearchAgent.Data;
using Newtonsoft.Json;

namespace AiResearchAgent.Tools
{
    public class GetResearchPlansTool : ToolBase
    {
        public GetResearchPlansTool() : base(
            "get_research_plans",
            "Gets all stored research plans.",
            new Dictionary<string, string>())
        { }

        public override string Execute(string argumentsJson)
        {
            try
            {
                var result = ResearchPlanRepository.GetAll();
                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { status = "error", message = ex.Message });
            }
        }
    }
}
