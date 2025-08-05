
using System.Collections.Generic;
using AiResearchAgent.Tools;

namespace AiResearchAgent.Agents
{
    public abstract class AgentBase
    {
        protected Dictionary<string, ToolBase> Tools = new();

        public void RegisterTool(ToolBase tool)
        {
            Tools[tool.Name] = tool;
        }

        protected string ExecuteToolCall(string toolName, string argsJson)
        {
            if (!Tools.ContainsKey(toolName))
                return $"Unknown tool: {toolName}";

            return Tools[toolName].Execute(argsJson);
        }

        public abstract void Run();
    }
}
